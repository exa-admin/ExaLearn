using System.Data;
using System.Net;
using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Imports;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public record SetChoice(string Kind, string SetKey, int Version, string Name);
public record PracticeSelection(string Kind, string Name, string? OverwriteKey = null, int ExpectedVersion = 0);
public record PracticeSession(Guid AttemptId, int FamilyId, int? LessonId, int Year, SetChoice Choice, PracticeSet Content);
public record AttemptSummary(Guid Id, string Kind, string SetKey, string Name, int Version, int ScorePct, DateTime FinishedUtc);

public class PracticeService(IDbContextFactory<ExaLearnDbContext> factory, LearningService learning)
{
    public const string Original = "original";

    public static async Task<T> AtomicAsync<T>(IDbContextFactory<ExaLearnDbContext> factory, Func<ExaLearnDbContext, Task<T>> action)
    {
        await using var outer = await factory.CreateDbContextAsync();
        return await outer.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var db = await factory.CreateDbContextAsync();
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var result = await action(db);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return result;
        });
    }

    public async Task<List<Topic>> CoursesAsync(int year, int familyId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var visible = db.LessonsForFamily(familyId).Select(l => l.Id);
        return await db.Topics.AsNoTracking().Include(t => t.Subject)
            .Include(t => t.Lessons.Where(l => visible.Contains(l.Id)).OrderBy(l => l.DisplayOrder))
            .Where(t => t.YearGroup == year).OrderBy(t => t.Subject.DisplayOrder).ThenBy(t => t.DisplayOrder).ToListAsync();
    }

    private static async Task<List<SetChoice>> ChoicesAsync(ExaLearnDbContext db, int familyId, int lessonId)
    {
        var rows = await db.PracticeRevisions.Where(r => r.FamilyId == familyId && r.LessonId == lessonId)
            .OrderByDescending(r => r.Version).Select(r => new SetChoice(r.Kind, r.SetKey, r.Version, r.Name)).ToListAsync();
        rows.Add(new("quiz", Original, 0, "Lesson quiz"));
        rows.Add(new("iq", Original, 0, "IQ practice"));
        return rows.DistinctBy(r => (r.Kind, r.SetKey)).OrderBy(r => r.SetKey != Original).ThenBy(r => r.Name).ToList();
    }

    public async Task<List<SetChoice>> ChoicesAsync(int familyId, int lessonId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await ChoicesAsync(db, familyId, lessonId);
    }

    /// <param name="childId">The child taking the practice, so an IQ test can avoid questions they have already had.</param>
    public async Task<PracticeSession> OpenAsync(int familyId, int? lessonId, int year, string kind, string key = Original, int? childId = null)
    {
        await using var db = await factory.CreateDbContextAsync();
        Lesson? lesson = null;
        if (lessonId.HasValue)
        {
            lesson = await db.LessonsForFamily(familyId).Include(l => l.Topic).Include(l => l.QuizQuestions)
                .SingleOrDefaultAsync(l => l.Id == lessonId) ?? throw new InvalidDataException("Lesson is unavailable.");
            year = lesson.Topic.YearGroup;
            var revision = await db.PracticeRevisions.Where(r => r.FamilyId == familyId && r.LessonId == lessonId &&
                r.Kind == kind && r.SetKey == key).OrderByDescending(r => r.Version).FirstOrDefaultAsync();
            if (revision != null)
                return new(Guid.NewGuid(), familyId, lessonId, year, new(kind, key, revision.Version, revision.Name),
                    JsonSerializer.Deserialize<PracticeSet>(revision.ContentJson, LessonPackage.Json)!);
        }
        if (key != Original) throw new InvalidDataException("Practice set is unavailable.");
        var content = kind switch
        {
            "quiz" when lesson != null => new PracticeSet(kind, "Lesson quiz", lesson.QuizQuestions.OrderBy(q => q.OrderIndex)
                .Select(q => new PracticeQuestion(q.Prompt, [.. LearningService.ParseOptions(q.OptionsJson)], q.CorrectIndex, q.Explanation)).ToArray()),
            "iq" => new PracticeSet(kind, "IQ practice", (await learning.GetIqQuestionsForYearAsync(year, childId))
                .Select(q => new PracticeQuestion(q.Prompt, [.. LearningService.ParseOptions(q.OptionsJson)], q.CorrectIndex, q.Explanation, q.Battery, q.DiagramSvg)).ToArray()),
            _ => throw new InvalidDataException("Choose a lesson quiz or IQ set.")
        };
        return new(Guid.NewGuid(), familyId, lessonId, year, new(kind, key, 0, content.Name), content);
    }

    public async Task<List<AttemptSummary>> HistoryAsync(int childId, int? lessonId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.PracticeAttempts.Where(a => a.ChildId == childId && a.LessonId == lessonId)
            .OrderByDescending(a => a.FinishedUtc)
            .Select(a => new AttemptSummary(a.Id, a.Kind, a.SetKey, a.Name, a.Version, a.ScorePct, a.FinishedUtc)).ToListAsync();
    }

    public async Task<PracticeSet> ExportAttemptAsync(int childId, Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var json = await db.PracticeAttempts.Where(a => a.ChildId == childId && a.Id == id).Select(a => a.ContentJson).SingleAsync();
        return JsonSerializer.Deserialize<PracticeSet>(json, LessonPackage.Json)!;
    }

    public static string Export(params PracticeSet[] sets) =>
        JsonSerializer.Serialize(new LessonPackage(1, Sets: sets), LessonPackage.Json);

    public Task<int> ImportAsync(int familyId, int year, int topicId, int number, LessonPackage package, PracticeSelection[] selections)
    {
        if (number is < 1 or > 99) throw new InvalidDataException("Choose a lesson number between 1 and 99.");
        return AtomicAsync(factory, async db =>
        {
            var topic = await db.Topics.SingleOrDefaultAsync(t => t.Id == topicId && t.YearGroup == year)
                ?? throw new InvalidDataException("Select an existing course in this year.");
            var code = $"{topic.DisplayOrder}.{number}";
            var lesson = await db.LessonsForFamily(familyId).SingleOrDefaultAsync(l => l.TopicId == topicId && l.Code == code);
            if (package.Lesson is { } full)
            {
                if (lesson != null) throw new InvalidDataException($"Lesson {code} already exists. Choose an available number.");
                full.Validate();
                var drawing = full.Diagram.Render();
                // Imported SVG is embedded as an image even on the legacy MarkupString lesson surface.
                if (full.Diagram.Kind == "fractionBars") drawing = ImportedDiagram.SafeSvg(drawing);
                lesson = new Lesson
                {
                    TopicId = topicId, OwnerFamilyId = familyId, Code = code, DisplayOrder = number,
                    Title = full.Title, SpecRef = full.SpecRef, ConceptSummary = full.ConceptSummary,
                    DiagramSvg = $"<img class='diagram-svg' src='{ImportedDiagram.ImageUrl(drawing)}' alt='{WebUtility.HtmlEncode(full.Diagram.AltText)}'/>",
                    DiagramCaption = full.Diagram.Caption, KeyRuleLabel = full.KeyRule.Label, KeyRuleFormula = full.KeyRule.Formula,
                    KeyRuleNote = full.KeyRule.Note, ExamplePrompt = full.WorkedExample.Prompt,
                    ExampleStepsJson = JsonSerializer.Serialize(full.WorkedExample.Steps), CommonPitfall = full.CommonPitfall,
                    StoryPassage = full.StoryPassage, SummaryKeyPointsJson = full.SummaryKeyPoints == null ? null : JsonSerializer.Serialize(full.SummaryKeyPoints),
                    ExperimentJson = full.Experiment == null ? null : JsonSerializer.Serialize(full.Experiment),
                    PointsReward = year <= 6 ? 60 : year <= 9 ? 80 : 100,
                    QuizQuestions = full.Questions.Select((q, i) => new QuizQuestion { Prompt = q.Prompt, OptionsJson = JsonSerializer.Serialize(q.Options),
                        CorrectIndex = q.CorrectIndex, Explanation = q.Explanation, OrderIndex = i + 1 }).ToList()
                };
                db.Lessons.Add(lesson);
                await db.SaveChangesAsync();
                return lesson.Id;
            }

            if (lesson == null) throw new InvalidDataException("Choose an existing lesson for practice sets.");
            var choices = await ChoicesAsync(db, familyId, lesson.Id);
            foreach (var set in package.Sets!)
            {
                set.Validate();
                var selection = selections.SingleOrDefault(s => s.Kind == set.Kind) ?? throw new InvalidDataException("Choose a destination for each set.");
                var name = selection.Name.Trim();
                LessonPackage.Text(name, 200, "Set name");
                var current = choices.SingleOrDefault(c => c.Kind == set.Kind && c.SetKey == selection.OverwriteKey);
                if (selection.OverwriteKey != null && (current == null || current.Version != selection.ExpectedVersion))
                    throw new InvalidDataException("The selected set changed. Reload the selections before overwriting.");
                if (choices.Any(c => c.Kind == set.Kind && c.SetKey != selection.OverwriteKey && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidDataException($"A {set.Kind} set called '{name}' already exists. Choose another name or overwrite that set.");
                db.PracticeRevisions.Add(new PracticeRevision
                {
                    FamilyId = familyId, LessonId = lesson.Id, Kind = set.Kind,
                    SetKey = current?.SetKey ?? Guid.NewGuid().ToString("N"), Version = (current?.Version ?? 0) + 1, Name = name,
                    ContentJson = JsonSerializer.Serialize(set with { Name = name, Questions = set.Questions.Select(q => q.PrepareForImport()).ToArray() }, LessonPackage.Json)
                });
            }
            return lesson.Id;
        });
    }
}
