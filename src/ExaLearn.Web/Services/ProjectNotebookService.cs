using System.Globalization;
using System.Text.RegularExpressions;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed record NotebookEdit(string Notes, string Answer, bool Check, int Revision);
public sealed record NotebookPage(int Stage, string Notes, string Answer, bool Complete, int Revision);
public sealed record ProjectStageStatus(string ProjectId, int Stage, bool Complete, DateTime UpdatedUtc);
public sealed record SavedProject(SubjectProject Project, List<ProjectStageStatus> Stages)
{
    public int Completed => Stages.Count(s => s.Complete);
    public bool IsComplete => Completed >= Project.Lessons.Length;
    public int ResumeStage => Enumerable.Range(1, Project.Lessons.Length)
        .FirstOrDefault(i => Stages.All(s => s.Stage != i || !s.Complete), 1);
}

public sealed partial class ProjectNotebookService(IDbContextFactory<ExaLearnDbContext> factory)
{
    public const int StageRewardPoints = 15;

    [GeneratedRegex(@"^\s*([+-]?\d+(?:\.\d+)?)\s*(?:p|pence|cm|mm|m|km|g|kg|ml|l|litres?|years?|yrs?|hours?|hrs?|mins?|minutes?|seconds?|secs?|tiles?|squares?|apples?|pears?|%)?\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex NumericWithUnitPattern();

    public async Task<bool> BelongsToFamilyAsync(int childId, string email)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ChildProfiles.AnyAsync(c => c.Id == childId && c.FamilyAccount.Email == email);
    }

    public async Task<List<NotebookPage>> PagesAsync(int childId, string projectId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ProjectNotebooks.AsNoTracking().Where(n => n.ChildProfileId == childId && n.ProjectId == projectId)
            .OrderBy(n => n.Stage).Select(n => new NotebookPage(n.Stage, n.Notes, n.Answer, n.Complete, n.Revision)).ToListAsync();
    }

    public async Task<List<SavedProject>> ProgressAsync(int childId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var stages = await db.ProjectNotebooks.AsNoTracking().Where(n => n.ChildProfileId == childId
                && (n.Complete || n.Notes != "" || n.Answer != ""))
            .OrderByDescending(n => n.UpdatedUtc).ThenBy(n => n.ProjectId).ThenBy(n => n.Stage)
            .Select(n => new ProjectStageStatus(n.ProjectId, n.Stage, n.Complete, n.UpdatedUtc)).ToListAsync();
        var result = new List<SavedProject>();
        foreach (var group in stages.GroupBy(s => s.ProjectId))
            if (SubjectProjects.Find(group.Key) is { } project)
                result.Add(new(project, group.ToList()));
        return result;
    }

    public async Task<(bool Conflict, NotebookPage Page)> SaveAsync(int childId, SubjectProject project, int stage, NotebookEdit edit)
    {
        var (conflict, page, _) = await SaveWithPointsAsync(childId, project, stage, edit);
        return (conflict, page);
    }

    public async Task<(bool Conflict, NotebookPage Page, int PointsAwarded)> SaveWithPointsAsync(
        int childId, SubjectProject project, int stage, NotebookEdit edit)
    {
        var lesson = project.Lessons[stage - 1];
        var answer = edit.Answer.Trim();
        bool answerRight = Correct(lesson, answer);

        await using var db = await factory.CreateDbContextAsync();
        var row = await db.ProjectNotebooks.FindAsync(childId, project.Id, stage);

        // Passing an explicit check marks the lesson complete. Subsequent auto-saves (edit.Check == false)
        // preserve completion as long as the answer stays right — typing extra notes never wipes progress.
        bool complete = edit.Check
            ? answerRight
            : (row?.Complete == true && answerRight);

        bool Same(ProjectNotebook page) => page.Notes == edit.Notes && page.Answer == answer && page.Complete == complete;
        NotebookPage View(ProjectNotebook page) => new(stage, page.Notes, page.Answer, page.Complete, page.Revision);

        if (row is not null && Same(row))
        {
            int awarded = 0;
            if (complete)
            {
                awarded = await RecordProjectCompletionAsync(childId, project, stage, lesson);
                await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.StageKey(project.Id, stage));
            }
            return (false, View(row), awarded);
        }
        if ((row?.Revision ?? 0) != edit.Revision)
            return (true, row is null ? new(stage, "", "", false, 0) : View(row), 0);
        if (row is null)
        {
            if (edit.Notes.Length == 0 && answer.Length == 0) return (false, new(stage, "", "", false, 0), 0);
            row = new() { ChildProfileId = childId, ProjectId = project.Id, Stage = stage };
            db.ProjectNotebooks.Add(row);
        }
        row.Notes = edit.Notes;
        row.Answer = answer;
        row.Complete = complete;
        row.UpdatedUtc = DateTime.UtcNow;
        row.Revision++;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException
            || ex.InnerException is SqlException { Number: 2601 or 2627 }
            || ex.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 or 2067 })
        {
            // A second device inserted or advanced this lesson after our read.
            var latest = await db.ProjectNotebooks.AsNoTracking().SingleAsync(n =>
                n.ChildProfileId == childId && n.ProjectId == project.Id && n.Stage == stage);
            return (!Same(latest), View(latest), 0);
        }
        int pointsAwarded = 0;
        if (complete)
        {
            pointsAwarded = await RecordProjectCompletionAsync(childId, project, stage, lesson);
            await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.StageKey(project.Id, stage));
        }
        return (false, View(row), pointsAwarded);
    }

    private async Task<int> RecordProjectCompletionAsync(int childId, SubjectProject project, int stage, ProjectLesson lesson)
    {
        var key = PlanResource.StageKey(project.Id, stage);
        var category = project.Subject.StartsWith("PREP-", StringComparison.Ordinal) ? "Grammar Prep" : "Project";
        var title = $"{project.Title} · {lesson.Title}";
        return await PracticeService.AtomicAsync(factory, async db =>
        {
            var existing = await db.ActivityCompletions.FindAsync(childId, key);
            if (existing is not null)
            {
                existing.BestScorePct = 100;
                existing.UpdatedUtc = DateTime.UtcNow;
                return 0;
            }
            db.ActivityCompletions.Add(new ActivityCompletion
            {
                ChildProfileId = childId,
                ActivityKey = key,
                Category = category,
                Title = title,
                BestScorePct = 100,
                PointsAwarded = StageRewardPoints,
                CompletedUtc = DateTime.UtcNow,
                UpdatedUtc = DateTime.UtcNow
            });
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"{category} · {title}",
                Points = StageRewardPoints
            });
            return StageRewardPoints;
        });
    }

    public static bool Correct(ProjectLesson lesson, string answer)
    {
        var trimmed = answer.Trim();
        if (string.IsNullOrEmpty(trimmed)) return false;

        if (lesson.Options.Length > 0)
            return string.Equals(trimmed, lesson.Answer.Trim(), StringComparison.OrdinalIgnoreCase);

        const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        if (!decimal.TryParse(lesson.Answer.Trim(), style, CultureInfo.InvariantCulture, out var expected))
            return string.Equals(trimmed, lesson.Answer.Trim(), StringComparison.OrdinalIgnoreCase);

        var cleaned = trimmed.Replace('−', '-').Replace('–', '-').Replace(",", "");

        // Allow £0.39 when the question asks for pence (39)
        if (cleaned.StartsWith('£'))
        {
            var afterPound = cleaned[1..].Trim();
            if (decimal.TryParse(afterPound, style, CultureInfo.InvariantCulture, out var pounds))
            {
                if (pounds == expected) return true;
                if (lesson.Question.Contains("pence", StringComparison.OrdinalIgnoreCase) && pounds * 100m == expected)
                    return true;
            }
            return false;
        }

        // Allow plain numbers or numbers with natural UK units (39p, 14 cm, 260m, 500 years)
        var match = NumericWithUnitPattern().Match(cleaned);
        if (!match.Success) return false;
        return decimal.TryParse(match.Groups[1].Value, style, CultureInfo.InvariantCulture, out var value)
            && value == expected;
    }
}
