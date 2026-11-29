using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Linq;
using ExaLearn.Web.Data.Curriculum;

namespace ExaLearn.Web.Data.Imports;

public sealed record LessonPackage(int FormatVersion, ImportedLesson? Lesson = null, PracticeSet[]? Sets = null,
    JsonElement? Source = null)
{
    public const int FileLimit = 2 * 1024 * 1024;
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static LessonPackage Read(string text)
    {
        if (Encoding.UTF8.GetByteCount(text) > FileLimit) throw new InvalidDataException("Choose a JSON file under 2 MB.");
        var package = JsonSerializer.Deserialize<LessonPackage>(text, Json) ?? throw new InvalidDataException("The file is empty.");
        Require(package.FormatVersion == 1, "Expected formatVersion 1.");
        if (package.Lesson is { } lesson)
        {
            Require(package.Sets is null, "Upload a full lesson or practice sets in one file.");
            lesson.Validate();
        }
        else
        {
            Require(package.Sets is { Length: >= 1 and <= 2 }, "Include one quiz, one IQ set, or one of each.");
            var kinds = new HashSet<string>();
            foreach (var set in package.Sets!)
            {
                Require(set != null && kinds.Add(set.Kind), "Each practice type can occur once in a file.");
                set!.Validate();
            }
        }
        return package;
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }

    internal static void Text(string? value, int max, string field) =>
        Require(!string.IsNullOrWhiteSpace(value) && value.Length <= max, $"{field} is required (maximum {max} characters).");
}

public sealed record ImportedRule(string Label, string Formula, string Note);
public sealed record ImportedExample(string Prompt, WorkedStep[] Steps);
public sealed record ImportedLesson(string Title, string SpecRef, string ConceptSummary, ImportedDiagram Diagram,
    ImportedRule KeyRule, ImportedExample WorkedExample, string CommonPitfall, PracticeQuestion[] Questions,
    string? StoryPassage = null, string[]? SummaryKeyPoints = null, ExperimentSpec? Experiment = null)
{
    public void Validate()
    {
        LessonPackage.Text(Title, 200, "Lesson title");
        LessonPackage.Text(SpecRef, 120, "Curriculum reference");
        LessonPackage.Text(ConceptSummary, 1200, "Concept summary");
        LessonPackage.Text(CommonPitfall, 400, "Common mistake");
        LessonPackage.Text(KeyRule?.Label, 120, "Rule label");
        LessonPackage.Text(KeyRule?.Formula, 240, "Rule");
        LessonPackage.Text(KeyRule?.Note, 320, "Rule note");
        LessonPackage.Text(WorkedExample?.Prompt, 3000, "Example prompt");
        LessonPackage.Require(WorkedExample!.Steps is { Length: >= 3 and <= 6 }, "Provide 3–6 worked steps.");
        foreach (var step in WorkedExample.Steps)
        {
            LessonPackage.Text(step?.Label, 160, "Step label");
            LessonPackage.Text(step?.Detail, 1200, "Step detail");
        }
        LessonPackage.Require(Diagram != null, "Provide a lesson diagram.");
        LessonPackage.Text(Diagram!.Caption, 300, "Diagram caption");
        Diagram.Render();
        new PracticeSet("quiz", Title, Questions).Validate();
        if (StoryPassage != null || SummaryKeyPoints != null)
            LessonPackage.Require(!string.IsNullOrWhiteSpace(StoryPassage) && SummaryKeyPoints is { Length: > 0 } &&
                SummaryKeyPoints.All(s => !string.IsNullOrWhiteSpace(s)), "Provide the reading passage and its summary key points.");
        if (Experiment is { } e)
            LessonPackage.Require(new[] { e.Aim, e.IndependentVar, e.DependentVar, e.ExpectedObservation, e.ScientificConclusion }.All(s => !string.IsNullOrWhiteSpace(s))
                && new[] { e.Apparatus, e.ControlVars, e.MethodSteps }.All(a => a is { Length: > 0 } && a.All(s => !string.IsNullOrWhiteSpace(s)))
                && e.MethodSteps.Length >= 3, "Complete the experiment fields and provide at least three method steps.");
    }
}

public sealed record PracticeSet(string Kind, string Name, PracticeQuestion[] Questions, string? Refresher = null)
{
    public void Validate()
    {
        LessonPackage.Require(Kind is "quiz" or "iq", "Set kind must be quiz or iq.");
        LessonPackage.Text(Name, 200, "Set name");
        LessonPackage.Require(Kind == "quiz" ? Questions is { Length: 10 } : Questions is { Length: >= 1 and <= 48 },
            Kind == "quiz" ? "A new lesson quiz needs exactly 10 questions." : "Provide 1–48 IQ questions.");
        var prompts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in Questions)
        {
            LessonPackage.Text(q?.Prompt, 4000, "Question");
            LessonPackage.Require(prompts.Add(q!.Prompt.Trim()), "Duplicate question prompt.");
            if (Kind == "quiz" && q.IsSpelling)
                LessonPackage.Require(q.CorrectIndex == 0 && Spelling.IsWord(q.Options[0]), "A spelling question needs one word and correctIndex 0.");
            else
                LessonPackage.Require(q.Options is { Length: 4 } && q.Options.All(o => !string.IsNullOrWhiteSpace(o)) &&
                    q.Options.Select(o => o.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 4 &&
                    q.CorrectIndex is >= 0 and < 4, "A choice question needs four distinct options and a correctIndex from 0 to 3.");
            LessonPackage.Text(q.Explanation, 4000, "Answer explanation");
            if (Kind == "iq")
            {
                LessonPackage.Require(q.Battery is "Verbal" or "Quantitative" or "NonVerbal" or "Spatial", "Choose an IQ reasoning type for each question.");
                if (q.Battery is "NonVerbal" or "Spatial") LessonPackage.Require(q.DiagramSvg != null, "Visual IQ questions need a diagram.");
            }
            else LessonPackage.Require(q.Battery == null && q.DiagramSvg == null, "Lesson quiz questions must be self-contained text.");
            if (q.DiagramSvg != null) ImportedDiagram.SafeSvg(q.DiagramSvg);
        }
    }
}

public sealed record PracticeQuestion(string Prompt, string[] Options, [property: JsonRequired] int CorrectIndex, string Explanation,
    string? Battery = null, string? DiagramSvg = null)
{
    [JsonIgnore] public bool IsSpelling => Options is { Length: 1 };
    public PracticeQuestion PrepareForImport() => DiagramSvg == null ? this : this with { DiagramSvg = ImportedDiagram.SafeSvg(DiagramSvg) };
}

public sealed record FractionBar(string Label, int EqualParts, int ShadedParts);
public sealed record ImportedDiagram(string Kind, string Caption, string AltText, FractionBar[]? Bars = null,
    bool? EqualWholeLengths = null, string? Svg = null)
{
    private static readonly HashSet<string> Elements = [.. "svg g rect circle ellipse line polyline polygon path text tspan title desc defs marker".Split(' ')];
    private static readonly HashSet<string> Attributes = [.. ("viewBox class role aria-label x y x1 y1 x2 y2 cx cy rx ry r width height points d fill stroke stroke-width " +
        "stroke-linecap stroke-linejoin stroke-dasharray opacity fill-opacity stroke-opacity text-anchor dominant-baseline font-family font-size font-style font-weight " +
        "transform dx dy id marker-end marker-start markerWidth markerHeight refX refY orient markerUnits").Split(' ')];

    public string Render()
    {
        LessonPackage.Text(AltText, 1000, "Diagram description");
        if (Kind == "svg" && Svg != null) return SafeSvg(Svg);
        LessonPackage.Require(Kind == "fractionBars" && EqualWholeLengths == true && Bars is { Length: >= 1 and <= 8 },
            "Use an SVG diagram or equally long fraction bars.");
        var svg = new StringBuilder($"<svg class='diagram-svg' role='img' aria-label='{WebUtility.HtmlEncode(AltText)}' viewBox='0 0 400 {Bars!.Length * 38 + 10}'>");
        for (int i = 0; i < Bars.Length; i++)
        {
            var b = Bars[i];
            LessonPackage.Require(b != null && b.EqualParts is >= 1 and <= 64 && b.ShadedParts >= 0 && b.ShadedParts <= b.EqualParts, "Invalid fraction bar.");
            LessonPackage.Text(b!.Label, 16, "Bar label");
            svg.Append($"<text x='4' y='{i * 38 + 25}'>{WebUtility.HtmlEncode(b.Label)}</text>");
            for (int j = 0; j < b.EqualParts; j++)
            {
                double width = 310.0 / b.EqualParts;
                svg.Append(FormattableString.Invariant($"<rect x='{78 + j * width:F3}' y='{i * 38 + 6}' width='{width:F3}' height='26' fill='{(j < b.ShadedParts ? "#BFDBFE" : "#FFFFFF")}' stroke='#365E77'/>"));
            }
        }
        return svg.Append("</svg>").ToString();
    }

    // Uploaded drawings are displayed as an isolated image, including on the existing inline lesson surface.
    public static string SafeSvg(string svg)
    {
        LessonPackage.Require(svg.Length <= 200_000, "Diagram is too large.");
        using var reader = XmlReader.Create(new StringReader(svg), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 200_000 });
        var root = XDocument.Load(reader).Root;
        LessonPackage.Require(root?.Name.LocalName == "svg", "Expected an SVG diagram.");

        foreach (var node in root!.DescendantsAndSelf())
        {
            LessonPackage.Require((node.Name.NamespaceName is "" or "http://www.w3.org/2000/svg") &&
                Elements.Contains(node.Name.LocalName), "Unsupported diagram element.");
            foreach (var a in node.Attributes())
            {
                if (a.IsNamespaceDeclaration) continue;
                LessonPackage.Require(a.Name.NamespaceName == "" && Attributes.Contains(a.Name.LocalName) &&
                    (!a.Value.Contains("url", StringComparison.OrdinalIgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(a.Value, @"^url\(#[A-Za-z0-9_-]+\)$")),
                    $"Unsupported SVG attribute {a.Name.LocalName}.");
            }
        }
        foreach (var n in root.DescendantsAndSelf()) n.Name = XName.Get(n.Name.LocalName, "http://www.w3.org/2000/svg");
        return root.ToString(SaveOptions.DisableFormatting);
    }

    public static string ImageUrl(string svg) => "data:image/svg+xml;base64," +
        Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
}
