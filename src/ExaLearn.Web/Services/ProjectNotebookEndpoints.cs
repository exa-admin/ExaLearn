using System.Security.Claims;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed record CodeExerciseCompletionRequest(string LessonId, string LessonTitle, string ExerciseId, string ExerciseTitle);

public static class ProjectNotebookEndpoints
{
    public static void MapProjectNotebooks(this WebApplication app)
    {
        var group = app.MapGroup("/api/project-notebooks/{childId:int}/{projectId}")
            .RequireAuthorization();
        group.AddEndpointFilter(async (context, next) =>
        {
            var http = context.HttpContext;
            http.Response.Headers.CacheControl = "no-store";
            var email = http.User.FindFirstValue(ClaimTypes.Email);
            var service = http.RequestServices.GetRequiredService<ProjectNotebookService>();
            if (email is null || !int.TryParse(http.Request.RouteValues["childId"]?.ToString(), out int id)
                || !await service.BelongsToFamilyAsync(id, email)) return Results.NotFound();
            if (SubjectProjects.Find((string)http.Request.RouteValues["projectId"]!) is null) return Results.NotFound();
            return await next(context);
        });
        group.MapGet("", (int childId, string projectId, ProjectNotebookService books) => books.PagesAsync(childId, projectId));
        group.MapPut("/{stage:int}", async (int childId, string projectId, int stage, NotebookEdit edit, ProjectNotebookService books) =>
        {
            var project = SubjectProjects.Find(projectId)!;
            if (stage < 1 || stage > project.Lessons.Length) return Results.NotFound();
            if (edit.Revision < 0 || edit.Notes is null || edit.Notes.Length > 16000 || edit.Answer is null || edit.Answer.Length > 512)
                return Results.BadRequest();
            var (conflict, page, pointsAwarded) = await books.SaveWithPointsAsync(childId, project, stage, edit);
            var payload = new
            {
                page.Stage,
                page.Notes,
                page.Answer,
                page.Complete,
                page.Revision,
                PointsAwarded = pointsAwarded
            };
            return conflict ? Results.Conflict(payload) : Results.Ok(payload);
        });

        // Server-backed Code Lab progress so Python exercises sync across devices, earn points once,
        // update Weekly Plans automatically, and show up in Parent Portal Learning Records.
        var codeGroup = app.MapGroup("/api/code-lab-progress/{childId:int}")
            .RequireAuthorization();
        codeGroup.AddEndpointFilter(async (context, next) =>
        {
            var http = context.HttpContext;
            http.Response.Headers.CacheControl = "no-store";
            var email = http.User.FindFirstValue(ClaimTypes.Email);
            var service = http.RequestServices.GetRequiredService<ProjectNotebookService>();
            if (email is null || !int.TryParse(http.Request.RouteValues["childId"]?.ToString(), out int id)
                || !await service.BelongsToFamilyAsync(id, email)) return Results.NotFound();
            return await next(context);
        });
        codeGroup.MapGet("", async (int childId, IDbContextFactory<ExaLearnDbContext> factory) =>
        {
            await using var db = await factory.CreateDbContextAsync();
            var keys = await db.ActivityCompletions.AsNoTracking()
                .Where(a => a.ChildProfileId == childId && a.ActivityKey.StartsWith("code-ex:"))
                .Select(a => a.ActivityKey.Substring("code-ex:".Length))
                .ToListAsync();
            return Results.Ok(keys);
        });
        codeGroup.MapPost("", async (int childId, CodeExerciseCompletionRequest req, IDbContextFactory<ExaLearnDbContext> factory, CodeLabService codeLab) =>
        {
            if (string.IsNullOrWhiteSpace(req.ExerciseId) || string.IsNullOrWhiteSpace(req.LessonId))
                return Results.BadRequest();

            var exKey = $"code-ex:{req.ExerciseId.Trim()}";
            var lessonKey = $"code:{req.LessonId.Trim()}";
            const int exercisePoints = 10;

            var awarded = await PracticeService.AtomicAsync(factory, async db =>
            {
                var existing = await db.ActivityCompletions.FindAsync(childId, exKey);
                int pts = 0;
                if (existing is null)
                {
                    pts = exercisePoints;
                    db.ActivityCompletions.Add(new ActivityCompletion
                    {
                        ChildProfileId = childId,
                        ActivityKey = exKey,
                        Category = "Code Lab",
                        Title = $"{req.LessonTitle} · {req.ExerciseTitle}",
                        BestScorePct = 100,
                        PointsAwarded = exercisePoints,
                        CompletedUtc = DateTime.UtcNow,
                        UpdatedUtc = DateTime.UtcNow
                    });
                    db.PointLedgerEntries.Add(new PointLedgerEntry
                    {
                        ChildProfileId = childId,
                        Description = $"Code Lab · {req.LessonTitle} ({req.ExerciseTitle})",
                        Points = exercisePoints
                    });
                }
                else
                {
                    existing.UpdatedUtc = DateTime.UtcNow;
                }
                return pts;
            });

            // If every exercise in this Code Lab lesson is now done, also mark the Weekly Plan item complete!
            var familyId = await GetFamilyIdAsync(factory, childId);
            if (familyId.HasValue)
            {
                var course = await codeLab.CourseAsync(familyId.Value);
                var lesson = course.FirstOrDefault(l => l.Id == req.LessonId);
                if (lesson is not null)
                {
                    await using var db = await factory.CreateDbContextAsync();
                    var doneKeys = (await db.ActivityCompletions.AsNoTracking()
                        .Where(a => a.ChildProfileId == childId && a.ActivityKey.StartsWith("code-ex:"))
                        .Select(a => a.ActivityKey)
                        .ToListAsync()).ToHashSet();
                    if (lesson.Exercises.All(e => doneKeys.Contains($"code-ex:{e.Id}")))
                    {
                        await WeeklyPlanProgress.RecordAsync(factory, childId, lessonKey);
                    }
                }
            }

            return Results.Ok(new { PointsAwarded = awarded });
        });
    }

    private static async Task<int?> GetFamilyIdAsync(IDbContextFactory<ExaLearnDbContext> factory, int childId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ChildProfiles.AsNoTracking()
            .Where(c => c.Id == childId)
            .Select(c => (int?)c.FamilyAccountId)
            .FirstOrDefaultAsync();
    }
}
