using System.Security.Claims;
using ExaLearn.Web.Data.Curriculum;

namespace ExaLearn.Web.Services;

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
            var result = await books.SaveAsync(childId, project, stage, edit);
            return result.Conflict ? Results.Conflict(result.Page) : Results.Ok(result.Page);
        });
    }
}
