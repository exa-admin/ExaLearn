using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Imports;
using ExaLearn.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var path = Path.Combine(Path.GetTempPath(), $"exalearn-practice-{Guid.NewGuid():N}.db");
var factory = new Factory(new DbContextOptionsBuilder<ExaLearnDbContext>().UseSqlite($"Data Source={path};Pooling=False").Options);
try
{
    var full = LessonPackage.Read(await File.ReadAllTextAsync(args.Single()));
    await using (var db = factory.CreateDbContext())
    {
        await db.Database.EnsureCreatedAsync();
        db.FamilyAccounts.AddRange(new FamilyAccount { Email = "one@example.test", Children = [new() { Name = "Child", RegisteredYear = 4 }] },
            new FamilyAccount { Email = "two@example.test", Children = [new() { Name = "Sibling", RegisteredYear = 4 }] });
        db.Topics.Add(new Topic { Code = "Y4-M3", DisplayOrder = 3, YearGroup = 4, Title = "Fractions", Subject = new() { Code = "MATHS", Name = "Maths" },
            Lessons = [new() { Code = "3.1", DisplayOrder = 1, Title = "Built in", PointsReward = 60, QuizQuestions =
                [new() { Prompt = "Legacy question", OptionsJson = """["A","B","C","D"]""", Explanation = "Original", CorrectIndex = 1 }] }] });
        db.IqQuestions.Add(new() { KeyStage = "KS2", Battery = "Quantitative", Prompt = "Continue 2, 4, 6", OptionsJson = """["8","9","10","12"]""", Explanation = "Add two." });
        await db.SaveChangesAsync();
        db.LessonProgresses.Add(new LessonProgress { ChildProfileId = 2, LessonId = 1, QuizPassed = true, BestQuizScorePct = 80, QuizRewardAwarded = true });
        db.PointLedgerEntries.Add(new PointLedgerEntry { ChildProfileId = 2, Description = "Earlier payout", Points = 30, IsPaidOut = true });
        await db.SaveChangesAsync();
        // Exercise upgrade of a populated installation before any of the new tables/columns existed.
        await db.Database.ExecuteSqlRawAsync("DROP TABLE PracticeAttempts; DROP TABLE PracticeRevisions; DROP INDEX IX_Lessons_OwnerFamilyId_TopicId_Code; ALTER TABLE Lessons DROP COLUMN OwnerFamilyId; ALTER TABLE LessonProgresses DROP COLUMN QuizPointsEarned; ALTER TABLE WeeklyPlans DROP COLUMN ActivitiesJson;");
        await PracticeSchema.EnsureAsync(db);
        await PracticeSchema.EnsureAsync(db);
        await PracticeSchema.EnsureQuizPointsAsync(db);
        await PracticeSchema.EnsureQuizPointsAsync(db);
        await PracticeSchema.EnsureWeeklyPlanActivitiesAsync(db);
        await PracticeSchema.EnsureWeeklyPlanActivitiesAsync(db);
        Check(await db.LessonProgresses.AnyAsync(p => p.ChildProfileId == 2 && p.BestQuizScorePct == 80 && p.QuizRewardAwarded)
              && await db.PointLedgerEntries.AnyAsync(e => e.ChildProfileId == 2 && e.IsPaidOut && e.Points == 30), "pre-upgrade scores and wallet");
    }
    var learning = new LearningService(factory);
    var practice = new PracticeService(factory, learning);
    var parent = new ParentService(factory);
    var original = await practice.OpenAsync(1, 1, 4, "quiz");
    var originalIq = await practice.OpenAsync(1, 1, 4, "iq");
    await parent.SaveWeeklyPlanAsync(1, [1], 150);
    var originalResult = await learning.SubmitQuizAsync(1, original, Answers(original), "original notes");
    var originalIqResult = await learning.SubmitIqTestAsync(1, originalIq, Answers(originalIq));
    Check(originalResult.PointsAwarded == 30 && originalIqResult.PointsAwarded == 30 && originalIqResult.WeeklyBonusPoints == 150, "original rewards and weekly plan");
    await parent.ApprovePayoutAsync(1);
    var quiz = new PracticeSet("quiz", "Missing numerators", full.Lesson!.Questions, "Start by doubling both parts.");
    var iq = new PracticeSet("iq", "Multiples", [new("Next after 7, 14, 21?", ["27","28","29","30"], 1, "Add seven each time.", "Quantitative")]);
    var both = LessonPackage.Read(PracticeService.Export(quiz, iq));
    await practice.ImportAsync(1, 4, 1, 1, both, [new("quiz", quiz.Name), new("iq", iq.Name)]);
    var choices = await practice.ChoicesAsync(1, 1);
    Check(choices.Count == 4 && (await practice.ChoicesAsync(2, 1)).Count == 2, "append both kinds privately");
    var selected = choices.Single(c => c.Name == quiz.Name);
    var inFlight = await practice.OpenAsync(1, 1, 4, "quiz", selected.SetKey);
    var iqSelected = choices.Single(c => c.Name == iq.Name);
    var iqBefore = await practice.OpenAsync(1, 1, 4, "iq", iqSelected.SetKey);
    var changed = quiz with { Questions = quiz.Questions.Select(q => q with { Options = [q.Options[3], .. q.Options[..3]], CorrectIndex = (q.CorrectIndex + 1) % 4 }).ToArray() };
    var revised = LessonPackage.Read(PracticeService.Export(changed, iq));
    await practice.ImportAsync(1, 4, 1, 1, revised, [new("quiz", "New focus", selected.SetKey, 1), new("iq", "IQ revision", iqSelected.SetKey, 1)]);
    await Reject(() => practice.ImportAsync(1, 4, 1, 1, revised, [new("quiz", "Stale", selected.SetKey, 1), new("iq","Stale IQ", iqSelected.SetKey, 1)]));
    await Reject(() => practice.ImportAsync(1, 4, 1, 1, both, [new("quiz","Half written"), new("iq","IQ revision")]));
    Check((await practice.ChoicesAsync(1, 1)).All(c => c.Name != "Half written"), "combined upload rollback");
    var after = await practice.OpenAsync(1, 1, 4, "quiz", selected.SetKey);
    Check(after.Choice.Version == 2 && after.Content.Name == "New focus", "named overwrite");
    var scored = await learning.SubmitQuizAsync(1, inFlight, Answers(inFlight), "old set");
    Check(scored.ScorePct == 100 && scored.PointsAwarded == 0, "open version uses its original answer key");
    await learning.SubmitQuizAsync(1, inFlight, Answers(inFlight), "retry");
    var low = await learning.SubmitQuizAsync(1, after, Answers(inFlight), "second");
    Check(low.ScorePct == 0, "new version has its own answer key");
    var iqScored = await learning.SubmitIqTestAsync(1, iqBefore, Answers(iqBefore));
    Check(iqScored.Attempt.RawCorrect == 1 && iqScored.PointsAwarded == 0, "IQ scoring without repeat reward");
    await practice.ImportAsync(1, 4, 1, 1, both, [new("quiz", "New base quiz", "original", 0), new("iq", "New base IQ", "original", 0)]);
    Check((await practice.OpenAsync(1, 1, 4, "quiz")).Content.Name == "New base quiz" && (await practice.OpenAsync(1, 1, 4, "iq")).Content.Name == "New base IQ", "overwrite original entry points");
    var history = await practice.HistoryAsync(1, 1);
    Check(history.Count == 5 && (await practice.ExportAttemptAsync(1, originalIq.AttemptId)).Questions.Single().Prompt == originalIq.Content.Questions[0].Prompt, "exact attempt export and retry idempotency");
    await using (var db = factory.CreateDbContext())
    {
        var progress = await db.LessonProgresses.SingleAsync(p => p.ChildProfileId == 1);
        Check(progress.IsFullyMastered && progress.BestQuizScorePct == 100 && progress.QuizRewardAwarded && progress.IqRewardAwarded, "mastery and bests");
        var entries = db.PointLedgerEntries.Where(e => e.ChildProfileId == 1);
        Check(await entries.CountAsync() == 3 && await entries.AllAsync(e => e.IsPaidOut) && await entries.SumAsync(e => e.Points) == 210, "paid ledger and bonuses");
    }
    var lessonId = await practice.ImportAsync(1, 4, 1, 3, full, []);
    await Reject(() => practice.ImportAsync(1, 4, 1, 3, full, []));
    await Reject(() => practice.ImportAsync(1, 5, 1, 4, full, []));
    Check((await learning.GetLessonAsync(1, lessonId)).Lesson?.QuizQuestions.Count == 10 && (await learning.GetLessonAsync(2, lessonId)).Lesson == null, "full lesson and family isolation");
    var other = await learning.GetCoursesForYearAndSubjectAsync(2, 4, "MATHS");
    Check(other.Topics.Single().Lessons.Count == 1, "private lessons excluded from other family courses");
    var raceOne = await practice.OpenAsync(1, lessonId, 4, "quiz");
    var raceTwo = await practice.OpenAsync(1, lessonId, 4, "quiz");
    var concurrent = await Task.WhenAll(new[] { raceOne, raceTwo }.Select(session =>
        Task.Run(() => learning.SubmitQuizAsync(1, session, Answers(session), null))));
    Check(concurrent.Sum(r => r.PointsAwarded) == 30, "two simultaneous submissions earn one lesson reward");
    await SpellingChecks.RunAsync(factory, full);
    await BrainQuestChecks.RunAsync(factory);
    await CheckProjectNotebooks(factory);
    await WeeklyPlanChecks.RunAsync(factory);
    Console.WriteLine("Passed: populated SQLite upgrade, full lesson, combined upload, append, overwrite, exact export, in-flight marking, replay, family isolation, mastery and paid ledger.");
}
finally { SqliteConnection.ClearAllPools(); File.Delete(path); }
static async Task CheckProjectNotebooks(Factory factory)
{
    var books = new ProjectNotebookService(factory);
    var project = SubjectProjects.ForCourse(4, "MATHS").First();
    var edit = new NotebookEdit("I used a number line.", project.Lessons[0].Answer, true, 0);
    var original = await books.SaveAsync(1, project, 1, edit);
    var retry = await books.SaveAsync(1, project, 1, edit);
    Check(original.Page.Complete && !retry.Conflict && original.Page == retry.Page, "idempotent notebook transfer");
    var stale = await books.SaveAsync(1, project, 1, edit with { Notes = "A different explanation" });
    Check(stale.Conflict && stale.Page == original.Page, "stale device retains the profile version");
    var invalid = await books.SaveAsync(1, project, 2, edit with { Answer = "incorrect" });
    Check(!invalid.Page.Complete, "server grades transferred checkpoints");

    await books.SaveAsync(2, project, 1, edit);
    await new ParentService(factory).ResetSubjectProgressAsync(1, 4, null, false);
    var reset = (await books.PagesAsync(1, project.Id)).Single(p => p.Stage == 1);
    Check(!reset.Complete && reset.Notes == edit.Notes && reset.Revision > original.Page.Revision,
        "reset keeps the notebook and invalidates stale edits");
    Check((await books.ProgressAsync(2)).Single().Completed == 1, "other child's completion survives reset");
    Console.WriteLine("Passed: profile notebook replay, conflicts, checkpoint grading and scoped resets.");
}
static Dictionary<int,int> Answers(PracticeSession s) => s.Content.Questions.Select((q,i) => (i,q.CorrectIndex)).ToDictionary(x => x.i, x => x.CorrectIndex);
static void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
static async Task Reject(Func<Task> action)
{
    try { await action(); }
    catch (InvalidDataException) { return; }
    throw new Exception("Expected validation failure.");
}
sealed class Factory(DbContextOptions<ExaLearnDbContext> options) : IDbContextFactory<ExaLearnDbContext>
{
    public ExaLearnDbContext CreateDbContext() => new(options);
}
