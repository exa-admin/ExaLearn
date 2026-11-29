using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ExaLearn.Web.Data.Imports;

public sealed record CodeCase(string Input, string Output);
public sealed record CodeExercise(string Id, string Title, string Task, string Starter, string Hint, CodeCase[] Cases);
public sealed record CodeLesson(string Id, string Title, string Concept, string Example, string ExampleOutput,
    CodeExercise[] Exercises, string? ExampleInput = null, int? Year = null, string? Project = null);

public sealed record CodeLabPackage(int FormatVersion, CodeLesson CodeLesson)
{
    public const int FileLimit = 256 * 1024;

    public static CodeLabPackage Read(string text)
    {
        if (Encoding.UTF8.GetByteCount(text) > FileLimit) throw new InvalidDataException("Choose a file of 256 KB or less.");
        var package = JsonSerializer.Deserialize<CodeLabPackage>(text, LessonPackage.Json);
        if (package is not { FormatVersion: 1, CodeLesson: { } lesson })
            throw new InvalidDataException("Expected formatVersion 1 and a codeLesson object.");

        CheckId(lesson.Id, "Lesson ID");
        if (lesson.Year is < 3 or > 11) throw new InvalidDataException("Choose a school year from 3 to 11.");
        if (lesson.Project is not null) LessonPackage.Text(lesson.Project, 80, "Project name");
        LessonPackage.Text(lesson.Title, 160, "Lesson title");
        LessonPackage.Text(lesson.Concept, 4000, "Concept");
        LessonPackage.Text(lesson.Example, 16000, "Example code");
        if (lesson.ExampleInput != null) CheckValue(lesson.ExampleInput, 4000, "Example input");
        CheckValue(lesson.ExampleOutput, 12000, "Example output");
        if (lesson.Exercises is not { Length: >= 1 and <= 12 })
            throw new InvalidDataException("Include 1 to 12 exercises.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var exercise in lesson.Exercises)
        {
            if (exercise == null) throw new InvalidDataException("Each exercise must be an object.");
            CheckId(exercise.Id, "Exercise ID");
            if (!ids.Add(exercise.Id)) throw new InvalidDataException("Each exercise needs its own ID.");
            LessonPackage.Text(exercise.Title, 160, "Exercise title");
            LessonPackage.Text(exercise.Task, 4000, "Exercise instructions");
            CheckValue(exercise.Starter, 16000, "Starter code");
            LessonPackage.Text(exercise.Hint, 2000, "Hint");
            if (exercise.Cases is not { Length: >= 1 and <= 12 })
                throw new InvalidDataException($"Include 1 to 12 checks for {exercise.Title}.");
            foreach (var test in exercise.Cases)
            {
                CheckValue(test?.Input, 4000, "Check input");
                CheckValue(test?.Output, 12000, "Check output");
            }
        }
        return package;
    }

    private static void CheckId(string? id, string field)
    {
        if (id is null || id.Length > 64 || !Regex.IsMatch(id, @"\A[a-z0-9]+(?:-[a-z0-9]+)*\z"))
            throw new InvalidDataException($"{field} must use up to 64 lowercase letters, digits and separating hyphens.");
    }

    private static void CheckValue(string? value, int max, string field)
    {
        if (value is null || value.Length > max || value.Contains('\r'))
            throw new InvalidDataException($"{field} requires a string of up to {max} characters with LF line breaks.");
    }
}
