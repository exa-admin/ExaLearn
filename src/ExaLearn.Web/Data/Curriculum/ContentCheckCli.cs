using System.Text.Json;

namespace ExaLearn.Web.Data.Curriculum;

/// <summary>
/// Command-line content check, shared by the app (<c>dotnet run -- --check-content</c>) and by
/// tools/content-check, which compiles a few topic files on their own so authors can check them
/// without building the whole site.
/// </summary>
public static class ContentCheckCli
{
    /// <returns>0 when there are no errors, 1 otherwise.</returns>
    public static int Run(TextWriter output, string[] args)
    {
        var legacy = CourseRegistry.GetLegacyTopics();

        if (args.Contains("--dump-models"))
        {
            var diagrams = CourseRegistry.Merge(legacy, CourseRegistry.GetCourseTopics())
                .SelectMany(topic => topic.Lessons.Select(lesson => new
                {
                    Lesson = $"{topic.Code} {lesson.Code}",
                    Html = lesson.RenderDiagram()
                }))
                .Where(item => item.Html.StartsWith("<div class=\"lesson-model\"", StringComparison.Ordinal));
            output.WriteLine(JsonSerializer.Serialize(diagrams));
            return 0;
        }

        if (args.Contains("--dump-legacy"))
        {
            var dump = legacy.Select(t => new
            {
                t.SubjectCode,
                t.YearGroup,
                t.Code,
                t.Title,
                t.DisplayOrder,
                Lessons = t.Lessons.Select(l => new { l.Code, l.Title, Questions = l.Questions.Length, HasStory = l.StoryPassage is not null, HasExperiment = l.Experiment is not null })
            });
            output.WriteLine(JsonSerializer.Serialize(dump, new JsonSerializerOptions { WriteIndented = true }));
            return 0;
        }

        List<TopicSpec> courses;
        List<Entities.IqQuestion> iq;
        try
        {
            courses = CourseRegistry.GetCourseTopics();
            iq = CourseRegistry.GetCourseIqQuestions();
        }
        catch (Exception ex)
        {
            output.WriteLine($"ERROR  Could not load content: {(ex.InnerException ?? ex).Message}");
            return 1;
        }

        var issues = ContentValidator.ValidateCourseTopics(courses, legacy);
        issues.AddRange(ContentValidator.ValidateIq(iq, IqBankCurriculum.GetLegacyQuestions()));

        output.WriteLine($"Course topics: {courses.Count} ({courses.Sum(t => t.Lessons.Length)} lessons, {courses.Sum(t => t.Lessons.Sum(l => l.Questions.Length))} quiz questions)");
        foreach (var t in courses)
            output.WriteLine($"  {t.Code,-7} order {t.DisplayOrder,2}  {t.Lessons.Length} lessons  {t.Title}");
        if (iq.Count > 0)
            output.WriteLine($"IQ questions added: {iq.Count} ({string.Join(", ", iq.GroupBy(q => q.KeyStage + " " + q.Battery).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}"))})");

        if (args.Contains("--summary"))
        {
            output.WriteLine();
            output.WriteLine("Lessons per year once course topics are applied:");
            var merged = CourseRegistry.Merge(legacy, courses);
            foreach (var year in merged.GroupBy(t => t.YearGroup).OrderBy(g => g.Key))
                output.WriteLine($"  Year {year.Key,2}: " + string.Join("  ", year.GroupBy(t => t.SubjectCode)
                    .Select(g => $"{g.Key} {g.Count()}t/{g.Sum(t => t.Lessons.Length)}l")));
        }

        output.WriteLine();
        int errors = issues.Count(i => i.IsError), warnings = issues.Count - errors;
        foreach (var issue in issues.OrderByDescending(i => i.IsError)) output.WriteLine(issue);
        output.WriteLine(errors == 0 ? $"OK: no errors ({warnings} warnings)." : $"FAILED: {errors} errors, {warnings} warnings.");
        return errors == 0 ? 0 : 1;
    }
}
