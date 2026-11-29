using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Imports;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed class CodeLabService(IDbContextFactory<ExaLearnDbContext> factory)
{
    private static readonly CodeLesson[] BuiltIns = ReadBuiltIns();

    private static CodeLesson[] ReadBuiltIns()
    {
        using var contents = typeof(CodeLabService).Assembly.GetManifestResourceStream("ExaLearn.CodeLab.BuiltInLessons")
            ?? throw new InvalidOperationException("The built-in Python course is missing.");
        return JsonSerializer.Deserialize<CodeLesson[]>(contents, LessonPackage.Json)!;
    }

    public async Task<List<CodeLesson>> CourseAsync(int familyId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await CourseAsync(db, familyId);
    }

    internal static async Task<List<CodeLesson>> CourseAsync(ExaLearnDbContext db, int familyId)
    {
        var uploads = await db.CodeLabUploads.AsNoTracking().Where(row => row.FamilyAccountId == familyId)
            .OrderBy(row => row.Id).ToListAsync();
        var course = BuiltIns.ToList();
        // Replay insertions by stable anchor. Adding a lesson never rewrites another lesson or a child's progress keys.
        foreach (var row in uploads)
        {
            var lesson = JsonSerializer.Deserialize<CodeLesson>(row.LessonJson, LessonPackage.Json)!;
            var id = $"custom/{row.LessonKey}";
            var inserted = lesson with { Id = id, Exercises = lesson.Exercises.Select(e => e with { Id = $"{id}/{e.Id}" }).ToArray() };
            int position = course.FindIndex(l => l.Id == row.BeforeLesson);
            course.Insert(position < 0 ? course.Count : position, inserted);
        }
        // A yearless upload follows its next lesson, or the last teaching year at the end of the course.
        int year = course.Last(l => l.Year.HasValue).Year!.Value;
        for (int i = course.Count - 1; i >= 0; i--)
        {
            year = course[i].Year ?? year;
            if (course[i].Year is null) course[i] = course[i] with { Year = year };
        }
        return course;
    }

    public async Task AddAsync(int familyId, CodeLabPackage package, string? before)
    {
        var id = package.CodeLesson.Id;
        await using var db = await factory.CreateDbContextAsync();
        var existing = db.CodeLabUploads.Where(row => row.FamilyAccountId == familyId);
        if (await existing.AnyAsync(row => row.LessonKey == id))
            throw Duplicate();
        if (before != null && !BuiltIns.Any(l => l.Id == before) &&
            !(before.StartsWith("custom/", StringComparison.Ordinal) &&
              await existing.AnyAsync(row => row.LessonKey == before.Substring(7))))
            throw new InvalidDataException("Select a lesson in your family's current Code Lab order.");

        db.CodeLabUploads.Add(new CodeLabUpload { FamilyAccountId = familyId, LessonKey = id, BeforeLesson = before,
            LessonJson = JsonSerializer.Serialize(package.CodeLesson, LessonPackage.Json) });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            if (await existing.AnyAsync(row => row.LessonKey == id)) throw Duplicate();
            throw;
        }
    }

    private static InvalidDataException Duplicate() => new("Your family has already added a lesson with this ID.");
}
