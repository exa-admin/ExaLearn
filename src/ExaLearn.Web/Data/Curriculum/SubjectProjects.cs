using System.Text.Json;

namespace ExaLearn.Web.Data.Curriculum;

public sealed record ProjectEvidence(string Label, string Text);
public sealed record ProjectSource(string Label, string Url);
public sealed record ProjectLesson(string Title, string Teaching, string Task, string Question, string[] Options, string Answer, string Feedback);
public sealed record SubjectProject(string Id, int Year, string Subject, string Title, string Outcome, string Materials,
    ProjectEvidence[] Evidence, ProjectSource[] Sources, ProjectLesson[] Lessons);

public static class SubjectProjects
{
    private static readonly SubjectProject[] Catalogue = Load();
    private static readonly ILookup<(int, string), SubjectProject> ByCourse = Catalogue.ToLookup(p => (p.Year, p.Subject));
    private static readonly Dictionary<string, SubjectProject> ById = Catalogue.ToDictionary(p => p.Id);

    public static IReadOnlyList<SubjectProject> All => Catalogue;
    public static int Count => Catalogue.Length;
    public static int LessonCount { get; } = Catalogue.Sum(p => p.Lessons.Length);

    public static IEnumerable<SubjectProject> ForCourse(int year, string subject) => ByCourse[(year, subject)];
    public static SubjectProject? Find(string id) => ById.GetValueOrDefault(id) ?? Grammar.GrammarCatalogue.Course(id);
    public static string SubjectName(string code) => code switch
    {
        "MATHS" => "Maths", "ENGLISH" => "English", "SCIENCE" => "Science",
        "GEOG" => "Geography", "HIST" => "History",
        "PREP-ENG" => "English", "PREP-MAT" => "Maths", "PREP-WORLD" => "Wider curriculum",
        "PREP-WRITE" => "Creative response", "PREP-VR" => "Verbal reasoning", "PREP-NVR" => "Non-verbal reasoning", _ => code
    };

    private static SubjectProject[] Load()
    {
        var assembly = typeof(SubjectProjects).Assembly;
        var projects = new List<SubjectProject>();
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        foreach (var name in assembly.GetManifestResourceNames().Where(n => n.StartsWith("ExaLearn.ProjectCourses.")))
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
            projects.AddRange(JsonSerializer.Deserialize<SubjectProject[]>(stream, options)!);
        }
        return projects.ToArray();
    }
}
