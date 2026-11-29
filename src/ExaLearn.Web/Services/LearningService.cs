using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Imports;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public record SubjectProgressSummary(
    Subject Subject,
    int TotalLessons,
    int MasteredLessons,
    int MasteryPct,
    int? AvgQuizPct,
    int? LatestSas);

public record PlanItemStatus(
    PlanResource Resource,
    int OrderIndex,
    LessonProgress? Progress,
    bool IsCompleted);

public record DashboardSnapshot(
    ChildProfile Child,
    int UnpaidPoints,
    int WeeklyPointsEarned,
    WeeklyPlan? ActivePlan,
    List<PlanItemStatus> PlanItems,
    List<SubjectProgressSummary> Subjects,
    int? AvgExamScorePct,
    int? LatestSas,
    IqTestAttempt? LatestIqAttempt);

public record QuizSubmissionResult(
    int ScorePct,
    int CorrectCount,
    int TotalCount,
    bool Passed,
    int PointsAwarded,
    bool WeeklyBonusAwarded,
    int WeeklyBonusPoints,
    Dictionary<int, SpellingMark>? Spellings = null);

public record SpellingMark(string Answer, bool Correct);

public record IqSubmissionResult(
    IqTestAttempt Attempt,
    int PointsAwarded,
    bool WeeklyBonusAwarded,
    int WeeklyBonusPoints);

public record SummaryEvaluationResult(
    int ScorePct,
    int WordCount,
    bool IsConcise,
    List<string> MatchedPoints,
    List<string> MissingPoints,
    int PointsAwarded);

public class LearningService(IDbContextFactory<ExaLearnDbContext> dbFactory)
{
    public async Task<DashboardSnapshot> GetDashboardAsync(int childId, int? overrideYear = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var child = await db.ChildProfiles.FirstAsync(c => c.Id == childId);
        int year = overrideYear ?? child.RegisteredYear;

        var unpaidPoints = await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
            .SumAsync(e => (int?)e.Points) ?? 0;

        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var weeklyPoints = await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && e.CreatedAtUtc >= weekAgo)
            .SumAsync(e => (int?)e.Points) ?? 0;

        var subjects = await db.Subjects.OrderBy(s => s.DisplayOrder).ToListAsync();
        var yearLessons = await db.LessonsForFamily(child.FamilyAccountId)
            .Include(l => l.Topic)
            .Where(l => l.Topic.YearGroup == year)
            .ToListAsync();

        var progresses = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId)
            .ToDictionaryAsync(p => p.LessonId);

        var latestIq = await db.IqTestAttempts
            .Where(a => a.ChildProfileId == childId)
            .OrderByDescending(a => a.CompletedAtUtc)
            .FirstOrDefaultAsync();

        var subjectSummaries = new List<SubjectProgressSummary>();
        foreach (var subj in subjects)
        {
            var sLessons = yearLessons.Where(l => l.Topic.SubjectId == subj.Id).ToList();
            int mastered = 0;
            var quizScores = new List<int>();
            var sasScores = new List<int>();

            foreach (var l in sLessons)
            {
                if (progresses.TryGetValue(l.Id, out var p))
                {
                    if (p.IsFullyMastered || p.QuizPassed) mastered++;
                    if (p.BestQuizScorePct.HasValue) quizScores.Add(p.BestQuizScorePct.Value);
                    if (p.BestIqSas.HasValue) sasScores.Add(p.BestIqSas.Value);
                }
            }

            int pct = sLessons.Count > 0 ? (int)Math.Round(mastered * 100.0 / sLessons.Count) : 0;
            subjectSummaries.Add(new SubjectProgressSummary(
                subj,
                sLessons.Count,
                mastered,
                pct,
                quizScores.Count > 0 ? (int)Math.Round(quizScores.Average()) : null,
                sasScores.Count > 0 ? (int)Math.Round(sasScores.Average()) : latestIq?.SasScore));
        }

        var activePlan = await db.WeeklyPlans
            .Include(w => w.Items.OrderBy(i => i.OrderIndex))
                .ThenInclude(i => i.Lesson)
                    .ThenInclude(l => l.Topic)
                        .ThenInclude(t => t.Subject)
            .Where(w => w.ChildProfileId == childId && w.IsActive)
            .OrderByDescending(w => w.CreatedAtUtc)
            .FirstOrDefaultAsync();

        var planItems = new List<PlanItemStatus>();
        if (activePlan is not null)
        {
            foreach (var item in activePlan.Items)
            {
                progresses.TryGetValue(item.LessonId, out var prog);
                bool completed = prog is not null && prog.QuizPassed && prog.IqPassed;
                var l = item.Lesson;
                var resource = PlanResource.Curriculum(l.Id, l.Title, l.Topic.Subject.Name, l.Topic.Title, l.Topic.YearGroup,
                    l.PointsReward, l.Topic.Subject.AccentHex);
                planItems.Add(new(resource, item.OrderIndex, prog, completed));
            }
            var activities = WeeklyPlanCatalogue.Activities(activePlan);
            var completedActivities = await WeeklyPlanProgress.CompletedAsync(db, childId, activities);
            planItems.AddRange(activities.Select(a => new PlanItemStatus(a.Resource, a.OrderIndex, null, completedActivities.Contains(a.Resource.Key))));
            planItems.Sort((a, b) => a.OrderIndex.CompareTo(b.OrderIndex));
        }

        var allQuizScores = progresses.Values
            .Where(p => p.BestQuizScorePct.HasValue)
            .Select(p => p.BestQuizScorePct!.Value)
            .ToList();

        int? avgExam = allQuizScores.Count > 0 ? (int)Math.Round(allQuizScores.Average()) : null;

        return new DashboardSnapshot(
            child,
            unpaidPoints,
            weeklyPoints,
            activePlan,
            planItems,
            subjectSummaries,
            avgExam,
            latestIq?.SasScore,
            latestIq);
    }

    public async Task<List<Subject>> GetSubjectsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Subjects.OrderBy(s => s.DisplayOrder).ToListAsync();
    }

    public async Task<(List<Topic> Topics, Dictionary<int, LessonProgress> Progress)> GetCoursesForYearAndSubjectAsync(
        int childId, int year, string subjectCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var familyId = await db.ChildProfiles.Where(c => c.Id == childId).Select(c => c.FamilyAccountId).SingleAsync();
        var visible = db.LessonsForFamily(familyId).Select(l => l.Id);
        var topics = await db.Topics
            .Include(t => t.Subject)
            .Include(t => t.Lessons.Where(l => visible.Contains(l.Id)).OrderBy(l => l.DisplayOrder))
            .Where(t => t.YearGroup == year && t.Subject.Code == subjectCode)
            .OrderBy(t => t.DisplayOrder)
            .ToListAsync();

        var lessonIds = topics.SelectMany(t => t.Lessons).Select(l => l.Id).ToList();
        var progress = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId && lessonIds.Contains(p.LessonId))
            .ToDictionaryAsync(p => p.LessonId);

        return (topics, progress);
    }

    public async Task<(Lesson? Lesson, LessonProgress? Progress)> GetLessonAsync(int childId, int lessonId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var lesson = await db.Lessons
            .Include(l => l.Topic)
                .ThenInclude(t => t.Subject)
            .Include(l => l.QuizQuestions.OrderBy(q => q.OrderIndex))
            .FirstOrDefaultAsync(l => l.Id == lessonId && (l.OwnerFamilyId == null || db.ChildProfiles.Any(c => c.Id == childId && c.FamilyAccountId == l.OwnerFamilyId)));

        if (lesson is null) return (null, null);

        var progress = await db.LessonProgresses
            .FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId);

        if (progress is null)
        {
            progress = new LessonProgress
            {
                ChildProfileId = childId,
                LessonId = lessonId,
                ExplanationRead = true,
                UpdatedAtUtc = DateTime.UtcNow
            };
            db.LessonProgresses.Add(progress);
            await db.SaveChangesAsync();
        }
        else if (!progress.ExplanationRead)
        {
            progress.ExplanationRead = true;
            progress.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        return (lesson, progress);
    }

    public Task<QuizSubmissionResult> SubmitQuizAsync(int childId, PracticeSession session, Dictionary<int, int> answers,
        string? workingNotes, Dictionary<int, string>? writtenAnswers = null) =>
        SubmitPracticeAsync(childId, session, "quiz", db =>
        {
            var questions = session.Content.Questions;
            var marks = new Dictionary<int, SpellingMark>();
            int correct = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                var q = questions[i];
                if (q.IsSpelling)
                {
                    if (writtenAnswers == null || !writtenAnswers.TryGetValue(i, out var answer) ||
                        string.IsNullOrWhiteSpace(answer) || answer.Length > Spelling.MaxLength)
                        throw new InvalidDataException("Write a word for each spelling before submitting.");
                    bool matches = Spelling.Matches(answer, q.Options[0]);
                    marks.Add(i, new(answer.Trim(), matches));
                    if (matches) correct++;
                }
                else if (MarkChoice(q, answers, i)) correct++;
            }
            if (answers.Count != questions.Length - marks.Count || (writtenAnswers?.Count ?? 0) != marks.Count)
                throw new InvalidDataException("The answers do not match this quiz.");
            return RecordQuizAsync(db, childId, session.LessonId!.Value, questions.Length, correct, workingNotes, marks, session.Choice.SetKey);
        }, result => result.ScorePct);

    private static bool MarkChoice(PracticeQuestion q, Dictionary<int, int> answers, int index)
    {
        if (!answers.TryGetValue(index, out var answer) || answer < 0 || answer >= q.Options.Length)
            throw new InvalidDataException("Answer each question before submitting.");
        return q.CorrectIndex == answer;
    }

    private static async Task<QuizSubmissionResult> RecordQuizAsync(ExaLearnDbContext db, int childId, int lessonId,
        int total, int correct, string? workingNotes, Dictionary<int, SpellingMark> marks, string setKey)
    {
        var lesson = await db.Lessons.Include(l => l.Topic).ThenInclude(t => t.Subject).SingleAsync(l => l.Id == lessonId);
        int scorePct = total > 0 ? (int)Math.Round(correct * 100.0 / total) : 0;
        bool passed = scorePct >= 67; // 2/3 or higher

        var progress = await db.LessonProgresses
            .FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId);

        if (progress is null)
        {
            progress = new LessonProgress { ChildProfileId = childId, LessonId = lessonId, ExplanationRead = true };
            db.LessonProgresses.Add(progress);
        }

        progress.BestQuizScorePct = Math.Max(progress.BestQuizScorePct ?? 0, scorePct);
        progress.QuizPassed = progress.QuizPassed || passed;
        progress.LastWorkingNotes = workingNotes;
        progress.UpdatedAtUtc = DateTime.UtcNow;

        int maxPoints = lesson.PointsReward / 2;
        int earned = marks.Count > 0 ? maxPoints * correct / total : passed ? maxPoints : 0;
        // Older attempts recorded only the flag for a fully paid reward.
        int awarded = progress.QuizRewardAwarded ? 0 : Math.Max(0, earned - progress.QuizPointsEarned);
        if (awarded > 0)
        {
            progress.QuizPointsEarned += awarded;
            progress.QuizRewardAwarded = progress.QuizPointsEarned >= maxPoints;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"{lesson.Topic.Subject.Name} · {lesson.Title} (Quiz {scorePct}%)",
                Points = awarded
            });
        }

        await db.SaveChangesAsync();

        var (bonusAwarded, bonusPts) = await WeeklyPlanProgress.CheckAsync(db, childId, passed ? PlanResource.PracticeKey("quiz", lessonId, setKey) : null);
        return new QuizSubmissionResult(scorePct, correct, total, passed, awarded, bonusAwarded, bonusPts, marks.Count > 0 ? marks : null);
    }

    /// <summary>Questions from each reasoning type in one IQ test.</summary>
    public const int IqQuestionsPerBattery = 3;

    private static readonly string[] IqBatteryOrder = ["Verbal", "Quantitative", "NonVerbal", "Spatial"];

    /// <summary>
    /// A fresh IQ test for the child's key stage: up to <see cref="IqQuestionsPerBattery"/> questions picked at
    /// random from each reasoning type, so repeating the test after another lesson gives new puzzles.
    /// </summary>
    public async Task<List<IqQuestion>> GetIqQuestionsForYearAsync(int yearGroup)
    {
        string ks = yearGroup <= 6 ? "KS2" : (yearGroup <= 9 ? "KS3" : "KS4");
        await using var db = await dbFactory.CreateDbContextAsync();
        var bank = await db.IqQuestions.Where(q => q.KeyStage == ks).ToListAsync();
        return bank
            .GroupBy(q => q.Battery)
            .OrderBy(g => Array.IndexOf(IqBatteryOrder, g.Key) is var i and >= 0 ? i : int.MaxValue)
            .SelectMany(g => g.OrderBy(_ => Random.Shared.Next()).Take(IqQuestionsPerBattery))
            .ToList();
    }

    private Task<T> SubmitPracticeAsync<T>(int childId, PracticeSession session, string kind,
        Func<ExaLearnDbContext, Task<T>> record, Func<T, int> score)
    {
        if (session.Content.Kind != kind || session.Content.Questions.Length == 0)
            throw new InvalidDataException("This practice set is unavailable.");
        return PracticeService.AtomicAsync(dbFactory, async db =>
        {
            if (!await db.ChildProfiles.AnyAsync(c => c.Id == childId && c.FamilyAccountId == session.FamilyId))
                throw new InvalidDataException("This practice belongs to another family.");
            var previous = await db.PracticeAttempts.FindAsync(session.AttemptId);
            if (previous != null && previous.ChildId == childId) return JsonSerializer.Deserialize<T>(previous.ResultJson)!;
            var result = await record(db);
            db.PracticeAttempts.Add(new PracticeAttempt
            {
                Id = session.AttemptId, ChildId = childId, LessonId = session.LessonId, SetKey = session.Choice.SetKey,
                Kind = kind, Name = session.Content.Name, Version = session.Choice.Version, ScorePct = score(result),
                FinishedUtc = DateTime.UtcNow, ContentJson = JsonSerializer.Serialize(session.Content, LessonPackage.Json),
                ResultJson = JsonSerializer.Serialize(result)
            });
            return result;
        });
    }

    public Task<IqSubmissionResult> SubmitIqTestAsync(int childId, PracticeSession session, Dictionary<int, int> answers) =>
        SubmitPracticeAsync(childId, session, "iq", db =>
        {
            var questions = session.Content.Questions;
            if (answers.Count != questions.Length) throw new InvalidDataException("Answer each question before submitting.");
            int correct = questions.Where((q, i) => MarkChoice(q, answers, i)).Count();
            return RecordIqAsync(db, childId, session, answers, correct);
        }, result => result.Attempt.ScorePct);

    private static async Task<IqSubmissionResult> RecordIqAsync(ExaLearnDbContext db, int childId, PracticeSession session,
        Dictionary<int, int> answers, int correct)
    {
        int yearGroup = session.Year;
        int? lessonId = session.LessonId;
        var questions = session.Content.Questions;
        var batterySas = questions.Select((q, i) => (q, i)).GroupBy(item => item.q.Battery!)
            .ToDictionary(g => g.Key, g => (int)Math.Round(94 + 30.0 * g.Count(item => item.q.CorrectIndex == answers[item.i]) / g.Count()));
        int BatterySas(string battery) => batterySas.TryGetValue(battery, out var s) ? s : 100;
        int verbal = BatterySas("Verbal"), quant = BatterySas("Quantitative"), nvr = BatterySas("NonVerbal"), spatial = BatterySas("Spatial");

        int total = questions.Length;
        int scorePct = (int)Math.Round(correct * 100.0 / total);
        int sas = batterySas.Count > 0 ? (int)Math.Round(batterySas.Values.Average()) : 100;

        // Correlate IQ SAS + student's recent curriculum quiz mastery into Predicted Exam Score (%)
        var avgQuiz = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId && p.BestQuizScorePct != null)
            .AverageAsync(p => (double?)p.BestQuizScorePct) ?? scorePct;

        int predictedExam = Math.Clamp((int)Math.Round(((sas - 70) / 65.0 * 50.0) + (avgQuiz * 0.50)), 42, 99);

        var attempt = new IqTestAttempt
        {
            ChildProfileId = childId,
            LessonId = lessonId,
            YearGroup = yearGroup,
            RawCorrect = correct,
            TotalQuestions = total,
            ScorePct = scorePct,
            SasScore = sas,
            VerbalSas = verbal,
            QuantitativeSas = quant,
            NonVerbalSas = nvr,
            SpatialSas = spatial,
            PredictedExamPct = predictedExam,
            CompletedAtUtc = DateTime.UtcNow
        };
        db.IqTestAttempts.Add(attempt);

        int pointsAwarded = 0;
        if (lessonId.HasValue)
        {
            var lesson = await db.Lessons.Include(l => l.Topic).ThenInclude(t => t.Subject).FirstOrDefaultAsync(l => l.Id == lessonId.Value);
            var prog = await db.LessonProgresses.FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId.Value);
            if (prog is null)
            {
                prog = new LessonProgress { ChildProfileId = childId, LessonId = lessonId.Value, ExplanationRead = true };
                db.LessonProgresses.Add(prog);
            }
            prog.BestIqSas = Math.Max(prog.BestIqSas ?? 0, sas);
            prog.IqPassed = true;
            prog.UpdatedAtUtc = DateTime.UtcNow;

            if (!prog.IqRewardAwarded && lesson is not null)
            {
                pointsAwarded = lesson.PointsReward - (lesson.PointsReward / 2);
                prog.IqRewardAwarded = true;
                db.PointLedgerEntries.Add(new PointLedgerEntry
                {
                    ChildProfileId = childId,
                    Description = $"{lesson.Topic.Subject.Name} · {lesson.Title} (IQ SAS {sas})",
                    Points = pointsAwarded
                });
            }
        }
        else if (scorePct >= 50)
        {
            pointsAwarded = 40;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"Year {yearGroup} IQ Test (SAS {sas} · Exam {predictedExam}%)",
                Points = pointsAwarded
            });
        }

        await db.SaveChangesAsync();

        var (bonusAwarded, bonusPts) = await WeeklyPlanProgress.CheckAsync(db, childId,
            lessonId is int id ? PlanResource.PracticeKey("iq", id, session.Choice.SetKey) : "iq");
        return new IqSubmissionResult(attempt, pointsAwarded, bonusAwarded, bonusPts);
    }

    public async Task<SummaryEvaluationResult> SubmitStorySummaryAsync(
        int childId,
        int lessonId,
        string summaryText)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var lesson = await db.Lessons
            .Include(l => l.Topic).ThenInclude(t => t.Subject)
            .FirstAsync(l => l.Id == lessonId);

        var keyPoints = ParseOptions(lesson.SummaryKeyPointsJson ?? "[]");
        var cleaned = summaryText.Trim();
        var lower = cleaned.ToLowerInvariant();
        var words = cleaned.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        int wordCount = words.Length;
        bool isConcise = wordCount is >= 12 and <= 80;

        var matched = new List<string>();
        var missing = new List<string>();

        foreach (var kp in keyPoints)
        {
            // Each keypoint can have pipe-separated synonyms, e.g. "lighthouse|tower|beacon"
            var variants = kp.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var label = variants[0];
            bool hit = variants.Any(v => lower.Contains(v.ToLowerInvariant()));
            if (hit) matched.Add(label);
            else missing.Add(label);
        }

        double coverage = keyPoints.Count > 0 ? (matched.Count * 100.0 / keyPoints.Count) : 100.0;
        int scorePct = (int)Math.Round(coverage * (isConcise ? 1.0 : 0.75));
        scorePct = Math.Clamp(scorePct, 0, 100);

        var progress = await db.LessonProgresses
            .FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId);
        if (progress is null)
        {
            progress = new LessonProgress { ChildProfileId = childId, LessonId = lessonId, ExplanationRead = true };
            db.LessonProgresses.Add(progress);
        }

        int awarded = 0;
        bool firstTimeGood = scorePct >= 60 && (progress.StorySummaryScorePct ?? 0) < 60;
        progress.StorySummaryText = cleaned;
        progress.StorySummaryScorePct = Math.Max(progress.StorySummaryScorePct ?? 0, scorePct);
        progress.UpdatedAtUtc = DateTime.UtcNow;

        if (firstTimeGood)
        {
            awarded = 25;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"English Summary · {lesson.Title} ({scorePct}%)",
                Points = awarded
            });
        }

        await db.SaveChangesAsync();
        return new SummaryEvaluationResult(scorePct, wordCount, isConcise, matched, missing, awarded);
    }

    public Task<int> AwardActivityPointsAsync(int childId, string description, int points, string? planKey = null) =>
        PracticeService.AtomicAsync(dbFactory, async db =>
        {
            if (points <= 0) return 0;
            db.PointLedgerEntries.Add(new PointLedgerEntry { ChildProfileId = childId, Description = description, Points = points });
            if (planKey != null) await WeeklyPlanProgress.CheckAsync(db, childId, planKey, onlyIfAssigned: true);
            return points;
        });

    public static List<WorkedStep> ParseSteps(string json) =>
        JsonSerializer.Deserialize<List<WorkedStep>>(json) ?? [];

    public static List<string> ParseOptions(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];

    public static Data.Curriculum.ExperimentSpec? ParseExperiment(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Data.Curriculum.ExperimentSpec>(json);
}
