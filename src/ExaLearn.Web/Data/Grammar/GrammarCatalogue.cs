using System.Globalization;
using System.Text.Json;
using ExaLearn.Web.Data.Curriculum;

namespace ExaLearn.Web.Data.Grammar;

public sealed record GrammarItem(string Skill, string Prompt, string Figure, string[] Options, string[] Answers, string Explanation, string? Topic = null)
{
    public bool IsWriting => Answers.Length == 0;

    public bool IsCorrect(string value)
    {
        static string Normalise(string s) => string.Join(' ', s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Replace('’', '\'');
        var answer = Normalise(value);
        return Answers.Any(key => Normalise(key).Equals(answer, StringComparison.OrdinalIgnoreCase)
            || (Options.Length == 0 && decimal.TryParse(key, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var n)
                && decimal.TryParse(answer, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var entered) && n == entered));
    }
}

public sealed record GrammarPaper(string Id, string School, int Year, string Title, int Minutes, string Context, GrammarItem[] Items)
{
    public int ObjectiveTotal => Items.Count(i => !i.IsWriting);
}

public static class GrammarCatalogue
{
    public static IReadOnlyList<SubjectProject> Courses { get; } = GrammarResources.Read<SubjectProject>("courses").Concat(GrammarStudio.Courses()).ToArray();
    public static IReadOnlyList<GrammarPaper> Papers { get; } = GrammarResources.Read<GrammarPaper>("papers").Concat(GrammarStudio.Papers()).ToArray();
    public static SubjectProject? Course(string id) => Courses.FirstOrDefault(c => c.Id == id);
    public static GrammarPaper? Paper(string id) => Papers.FirstOrDefault(p => p.Id == id);
    public static string SchoolName(string school) => school == "salisbury" ? "Bishop Wordsworth’s School" : "Reading School";
    public static string Track(string subject, string? school) => subject switch
    {
        "PREP-VR" or "PREP-NVR" => "salisbury",
        "PREP-WORLD" or "PREP-WRITE" => "reading",
        _ => school == "salisbury" ? "salisbury" : "reading"
    };
    public static string Hub(string school, int year) => $"/grammar-schools?school={school}&year={year}";

}

internal static class GrammarResources
{
    internal static T[] Read<T>(string name)
    {
        using var stream = typeof(GrammarCatalogue).Assembly.GetManifestResourceStream($"ExaLearn.Grammar.{name}.json")
            ?? throw new InvalidDataException($"Missing grammar school catalogue: {name}");
        return JsonSerializer.Deserialize<T[]>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
}
