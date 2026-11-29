using System.Globalization;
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
    public int ResumeStage => Stages.FirstOrDefault(s => !s.Complete)?.Stage
        ?? Enumerable.Range(1, Project.Lessons.Length).FirstOrDefault(i => Stages.All(s => s.Stage != i), 1);
}

public sealed class ProjectNotebookService(IDbContextFactory<ExaLearnDbContext> factory)
{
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
        var lesson = project.Lessons[stage - 1];
        var answer = edit.Answer.Trim();
        bool complete = edit.Check && !string.IsNullOrWhiteSpace(edit.Notes) && Correct(lesson, answer);
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.ProjectNotebooks.FindAsync(childId, project.Id, stage);
        bool Same(ProjectNotebook page) => page.Notes == edit.Notes && page.Answer == answer && page.Complete == complete;
        NotebookPage View(ProjectNotebook page) => new(stage, page.Notes, page.Answer, page.Complete, page.Revision);
        if (row is not null && Same(row))
        {
            if (complete) await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.StageKey(project.Id, stage));
            return (false, View(row));
        }
        if ((row?.Revision ?? 0) != edit.Revision)
            return (true, row is null ? new(stage, "", "", false, 0) : View(row));
        if (row is null)
        {
            if (edit.Notes.Length == 0 && answer.Length == 0) return (false, new(stage, "", "", false, 0));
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
            return (!Same(latest), View(latest));
        }
        if (complete) await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.StageKey(project.Id, stage));
        return (false, View(row));
    }

    private static bool Correct(ProjectLesson lesson, string answer)
    {
        if (lesson.Options.Length > 0) return answer == lesson.Answer;
        const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
        return decimal.TryParse(answer.Replace('−', '-'), style, CultureInfo.InvariantCulture, out var value)
            && decimal.TryParse(lesson.Answer, style, CultureInfo.InvariantCulture, out var expected) && value == expected;
    }
}
