using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum;

/// <summary>One problem found in lesson or IQ content. Errors block the content; warnings are worth a look.</summary>
public sealed record ContentIssue(string Where, string Message, bool IsError)
{
    public override string ToString() => $"{(IsError ? "ERROR" : "warn ")}  {Where}: {Message}";
}

/// <summary>
/// Checks course topics and IQ questions against the rules in docs/content-authoring.md and the database's
/// column limits (Azure SQL enforces them; local SQLite does not, so a too-long field only fails in production).
/// </summary>
public static partial class ContentValidator
{
    public const int QuestionsPerLesson = 10;
    public const int OptionsPerQuestion = 4;
    public const int MinConceptSummaryLength = 250;

    public static readonly IReadOnlyDictionary<string, char> SubjectLetters = new Dictionary<string, char>
    {
        ["MATHS"] = 'M', ["ENGLISH"] = 'E', ["SCIENCE"] = 'S', ["GEOG"] = 'G', ["HIST"] = 'H', ["COMP"] = 'C'
    };

    /// <summary>
    /// Years whose original topics are being reworked separately: course topics may add to these years but
    /// must not replace an original topic.
    /// </summary>
    public static readonly IReadOnlySet<int> AddOnlyYears = new HashSet<int> { 3 };

    [GeneratedRegex(@"^Y(\d{1,2})-([MESGHC])(\d{1,2})$")]
    private static partial Regex TopicCodePattern();

    [GeneratedRegex(@"^(\d{1,2})\.(\d{1,2})$")]
    private static partial Regex LessonCodePattern();

    public static List<ContentIssue> ValidateCourseTopics(IReadOnlyList<TopicSpec> courses, IReadOnlyList<TopicSpec> legacy)
    {
        var issues = new List<ContentIssue>();
        var legacyByKey = new Dictionary<(string, int, string), TopicSpec>();
        foreach (var t in legacy) legacyByKey.TryAdd((t.SubjectCode, t.YearGroup, t.Code), t);

        var seenTopics = new Dictionary<(string, int, string), string>();
        var seenSvgs = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var topic in courses)
        {
            string tw = $"{topic.Code} ({topic.SubjectCode} Y{topic.YearGroup})";
            void Err(string where, string msg) => issues.Add(new ContentIssue(where, msg, true));
            void Warn(string where, string msg) => issues.Add(new ContentIssue(where, msg, false));

            if (!SubjectLetters.TryGetValue(topic.SubjectCode, out var letter))
            {
                Err(tw, $"SubjectCode must be one of {string.Join(", ", SubjectLetters.Keys)}.");
                continue;
            }

            if (topic.YearGroup is < 3 or > 11) Err(tw, "YearGroup must be 3 to 11.");

            var tm = TopicCodePattern().Match(topic.Code ?? "");
            if (!tm.Success)
                Err(tw, "Topic code must look like Y8-M5 (year, subject letter, number).");
            else
            {
                if (int.Parse(tm.Groups[1].Value) != topic.YearGroup) Err(tw, "Topic code year does not match YearGroup.");
                if (tm.Groups[2].Value[0] != letter) Err(tw, $"Topic code letter must be {letter} for {topic.SubjectCode}.");
            }

            var key = (topic.SubjectCode, topic.YearGroup, topic.Code ?? "");
            if (seenTopics.TryGetValue(key, out var other)) Err(tw, $"Topic code is defined twice (also in {other}).");
            seenTopics[key] = tw;

            CheckLength(issues, tw, "Topic title", topic.Title, 180, required: true);
            if (topic.DisplayOrder < 1) Err(tw, "DisplayOrder must be 1 or more.");
            if (topic.Lessons is null || topic.Lessons.Length == 0) { Err(tw, "Topic has no lessons."); continue; }

            bool upgradesOriginal = legacyByKey.TryGetValue(key, out var original);
            if (upgradesOriginal && AddOnlyYears.Contains(topic.YearGroup))
                Err(tw, $"Year {topic.YearGroup}'s original topics are being reworked separately. Add a new topic code instead of replacing {topic.Code}.");

            if (upgradesOriginal)
            {
                if (original!.DisplayOrder != topic.DisplayOrder)
                    Err(tw, $"An upgraded topic keeps its original DisplayOrder ({original.DisplayOrder}).");
                var codes = topic.Lessons.Select(l => l.Code).ToHashSet();
                foreach (var ol in original.Lessons.Where(ol => !codes.Contains(ol.Code)))
                    Err(tw, $"Original lesson {ol.Code} \"{ol.Title}\" is missing. Keep every original lesson code so children's progress still matches.");
            }

            var lessonCodes = new HashSet<string>();
            var originalCodes = upgradesOriginal ? original!.Lessons.Select(l => l.Code).ToHashSet() : [];
            foreach (var lesson in topic.Lessons)
            {
                string lw = $"{topic.Code} lesson {lesson.Code}";
                var lm = LessonCodePattern().Match(lesson.Code ?? "");
                if (!lm.Success) Err(lw, "Lesson code must look like 5.2 (topic order, then lesson number).");
                else if (!originalCodes.Contains(lesson.Code!) && int.Parse(lm.Groups[1].Value) != topic.DisplayOrder)
                    Err(lw, $"New lesson codes start with the topic's DisplayOrder ({topic.DisplayOrder}.n).");
                if (!lessonCodes.Add(lesson.Code ?? "")) Err(lw, "Lesson code is used twice in this topic.");

                ValidateLesson(issues, lw, lesson, seenSvgs);
            }

            if (topic.Lessons.Length < 2) Warn(tw, "A topic usually has 2 to 4 lessons.");
        }

        // Display slots must be unique within a subject and year once course topics are applied.
        foreach (var group in CourseRegistry.Merge(legacy, courses).GroupBy(t => (t.SubjectCode, t.YearGroup)))
        {
            foreach (var dup in group.GroupBy(t => t.DisplayOrder).Where(g => g.Count() > 1))
            {
                if (dup.Any(t => courses.Contains(t)))
                    issues.Add(new ContentIssue($"{group.Key.SubjectCode} Y{group.Key.YearGroup}",
                        $"DisplayOrder {dup.Key} is shared by {string.Join(", ", dup.Select(t => t.Code))}.", true));
            }
        }

        return issues;
    }

    private static void ValidateLesson(List<ContentIssue> issues, string lw, LessonSpec l, Dictionary<string, string> seenSvgs)
    {
        void Err(string msg) => issues.Add(new ContentIssue(lw, msg, true));

        CheckLength(issues, lw, "Title", l.Title, 200, required: true);
        CheckLength(issues, lw, "SpecRef", l.SpecRef, 120, required: true);
        CheckLength(issues, lw, "DiagramCaption", l.DiagramCaption, 300, required: true);
        CheckLength(issues, lw, "KeyRuleLabel", l.KeyRuleLabel, 120, required: true);
        CheckLength(issues, lw, "KeyRuleFormula", l.KeyRuleFormula, 240, required: true);
        CheckLength(issues, lw, "KeyRuleNote", l.KeyRuleNote, 320, required: true);
        CheckLength(issues, lw, "CommonPitfall", l.CommonPitfall, 400, required: true);

        if (string.IsNullOrWhiteSpace(l.ConceptSummary) || l.ConceptSummary.Trim().Length < MinConceptSummaryLength)
            Err($"ConceptSummary is too short ({l.ConceptSummary?.Trim().Length ?? 0} characters; at least {MinConceptSummaryLength}). Explain the idea fully.");
        if (string.IsNullOrWhiteSpace(l.ExamplePrompt)) Err("ExamplePrompt is empty.");

        if (l.Steps is null || l.Steps.Length < 3 || l.Steps.Length > 6)
            Err($"The worked example needs 3 to 6 steps (has {l.Steps?.Length ?? 0}).");
        else
            foreach (var (s, i) in l.Steps.Select((s, i) => (s, i)))
                if (string.IsNullOrWhiteSpace(s.Label) || string.IsNullOrWhiteSpace(s.Detail)) Err($"Step {i + 1} needs a label and working.");

        if (string.IsNullOrWhiteSpace(l.DiagramSvg)) Err("DiagramSvg is empty. Every lesson needs its own diagram.");
        else
        {
            var svg = l.DiagramSvg.Trim();
            if (svg.StartsWith("<div", StringComparison.OrdinalIgnoreCase))
                Err("Put the labelled <svg> in DiagramSvg and set ModelKey to register an interactive version.");
            else foreach (var p in SvgProblems(svg)) Err($"Diagram: {p}");
            if (seenSvgs.TryGetValue(svg, out var firstUse)) Err($"Diagram is a copy of the one in {firstUse}. Each lesson draws its own.");
            else seenSvgs[svg] = lw;
        }

        if (l.Questions is null || l.Questions.Length != QuestionsPerLesson)
            Err($"The quiz needs exactly {QuestionsPerLesson} questions (has {l.Questions?.Length ?? 0}).");
        if (l.Questions is not null)
        {
            var prompts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (q, i) in l.Questions.Select((q, i) => (q, i)))
            {
                string qw = $"Q{i + 1}";
                if (string.IsNullOrWhiteSpace(q.Prompt)) Err($"{qw} has no question text.");
                else if (!prompts.Add(q.Prompt.Trim())) Err($"{qw} repeats an earlier question.");
                if (q.Options is { Length: 1 })
                {
                    if (q.CorrectIndex != 0 || !Spelling.IsWord(q.Options[0])) Err($"{qw} needs one spelling word and correct index zero.");
                }
                else CheckOptions(issues, $"{lw} {qw}", q.Options, q.CorrectIndex);
                if (string.IsNullOrWhiteSpace(q.Explanation) || q.Explanation.Trim().Length < 30)
                    Err($"{qw} needs an explanation of at least 30 characters that shows why the answer is right.");
            }
        }

        if (l.StoryPassage is not null)
        {
            if (string.IsNullOrWhiteSpace(l.StoryPassage)) Err("StoryPassage is empty; leave it null instead.");
            if (l.SummaryKeyPoints is null || l.SummaryKeyPoints.Length < 3)
                Err("A story lesson needs at least 3 SummaryKeyPoints (pipe-separated synonyms, e.g. \"storm|gear|snapped\").");
        }

        if (l.Experiment is { } e)
        {
            if (new[] { e.Aim, e.IndependentVar, e.DependentVar, e.ExpectedObservation, e.ScientificConclusion }.Any(string.IsNullOrWhiteSpace)
                || e.Apparatus is not { Length: > 0 } || e.ControlVars is not { Length: > 0 } || e.MethodSteps is not { Length: >= 3 })
                Err("Experiment needs an aim, apparatus, variables, at least 3 method steps, an observation and a conclusion.");
        }

        foreach (var text in AllText(l))
        {
            if (text.Contains("lorem", StringComparison.OrdinalIgnoreCase) || text.Contains("TODO", StringComparison.Ordinal)
                || text.Contains('�'))
            {
                Err("Contains placeholder text (lorem, TODO or a broken character).");
                break;
            }
        }
    }

    private static IEnumerable<string> AllText(LessonSpec l)
    {
        yield return l.Title; yield return l.ConceptSummary; yield return l.DiagramCaption;
        yield return l.KeyRuleLabel; yield return l.KeyRuleFormula; yield return l.KeyRuleNote;
        yield return l.ExamplePrompt; yield return l.CommonPitfall;
        foreach (var s in l.Steps ?? []) { yield return s.Label; yield return s.Detail; }
        foreach (var q in l.Questions ?? [])
        {
            yield return q.Prompt; yield return q.Explanation;
            foreach (var o in q.Options ?? []) yield return o;
        }
    }

    public static List<ContentIssue> ValidateIq(IReadOnlyList<IqQuestion> added, IReadOnlyList<IqQuestion> original)
    {
        var issues = new List<ContentIssue>();
        var prompts = new HashSet<string>(original.Select(q => q.KeyStage + "::" + q.Prompt.Trim()), StringComparer.OrdinalIgnoreCase);
        var seenSvgs = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (q, i) in added.Select((q, i) => (q, i)))
        {
            string w = $"IQ {q.KeyStage}/{q.Battery} #{i + 1} \"{Shorten(q.Prompt)}\"";
            void Err(string msg) => issues.Add(new ContentIssue(w, msg, true));

            if (!IqItem.KeyStages.Contains(q.KeyStage)) Err($"KeyStage must be one of {string.Join(", ", IqItem.KeyStages)}.");
            if (!IqItem.Batteries.Contains(q.Battery)) Err($"Battery must be one of {string.Join(", ", IqItem.Batteries)}.");
            if (string.IsNullOrWhiteSpace(q.Prompt)) Err("Prompt is empty.");
            else if (!prompts.Add(q.KeyStage + "::" + q.Prompt.Trim()))
                Err("Another question in this key stage has the same prompt. Make each prompt unique (the bank is keyed by key stage and prompt).");

            string[]? options = null;
            try { options = JsonSerializer.Deserialize<string[]>(q.OptionsJson); } catch (JsonException) { }
            CheckOptions(issues, w, options, q.CorrectIndex);
            if (string.IsNullOrWhiteSpace(q.Explanation) || q.Explanation.Trim().Length < 20) Err("Explanation must state the rule (20+ characters).");

            bool visual = q.Battery is "NonVerbal" or "Spatial";
            if (visual && string.IsNullOrWhiteSpace(q.DiagramSvg)) Err("NonVerbal and Spatial questions need a diagram.");
            if (!string.IsNullOrWhiteSpace(q.DiagramSvg))
            {
                foreach (var p in SvgProblems(q.DiagramSvg.Trim())) Err($"Diagram: {p}");
                if (!seenSvgs.Add(q.DiagramSvg.Trim())) Err("Diagram is a copy of another question's diagram.");
            }
        }

        return issues;
    }

    private static void CheckOptions(List<ContentIssue> issues, string where, string[]? options, int correctIndex)
    {
        if (options is null || options.Length != OptionsPerQuestion)
        {
            issues.Add(new ContentIssue(where, $"Needs exactly {OptionsPerQuestion} options (has {options?.Length ?? 0}).", true));
            return;
        }
        if (options.Any(string.IsNullOrWhiteSpace)) issues.Add(new ContentIssue(where, "An option is empty.", true));
        if (options.Select(o => o.Trim().ToLowerInvariant()).Distinct().Count() != options.Length)
            issues.Add(new ContentIssue(where, "Two options are the same.", true));
        if (correctIndex < 0 || correctIndex >= options.Length)
            issues.Add(new ContentIssue(where, $"CorrectIndex {correctIndex} is outside 0–{options.Length - 1}.", true));
        if (options.Any(o => o.Contains("all of the above", StringComparison.OrdinalIgnoreCase) || o.Contains("none of the above", StringComparison.OrdinalIgnoreCase)))
            issues.Add(new ContentIssue(where, "Options are shuffled, so \"all/none of the above\" cannot be used.", true));
    }

    private static void CheckLength(List<ContentIssue> issues, string where, string field, string? value, int max, bool required)
    {
        if (required && string.IsNullOrWhiteSpace(value)) issues.Add(new ContentIssue(where, $"{field} is empty.", true));
        else if (value is not null && value.Length > max)
            issues.Add(new ContentIssue(where, $"{field} is {value.Length} characters; the database holds {max}.", true));
    }

    /// <summary>Problems that would stop a diagram from showing safely and consistently in a lesson.</summary>
    public static List<string> SvgProblems(string svg)
    {
        var problems = new List<string>();
        var doc = new XmlDocument { XmlResolver = null };
        try
        {
            using var reader = XmlReader.Create(new StringReader(svg), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
            doc.Load(reader);
        }
        catch (XmlException ex)
        {
            problems.Add($"not well-formed XML ({ex.Message}). Escape & as &amp; and < as &lt; inside text, and close every tag.");
            return problems;
        }

        var root = doc.DocumentElement!;
        if (root.LocalName != "svg") { problems.Add("the root element must be <svg>."); return problems; }
        if (!(root.GetAttribute("class") ?? "").Split(' ').Contains("diagram-svg")) problems.Add("the <svg> needs class=\"diagram-svg\".");
        if (string.IsNullOrWhiteSpace(root.GetAttribute("viewBox"))) problems.Add("the <svg> needs a viewBox (e.g. 0 0 400 200).");
        if (root.GetAttribute("role") != "img") problems.Add("the <svg> needs role=\"img\".");
        if (string.IsNullOrWhiteSpace(root.GetAttribute("aria-label"))) problems.Add("the <svg> needs an aria-label describing the picture.");
        if (root.HasAttribute("width") || root.HasAttribute("height")) problems.Add("leave width and height off the <svg>; the page sizes it from the viewBox.");

        foreach (XmlElement el in doc.GetElementsByTagName("*"))
        {
            var name = el.LocalName.ToLowerInvariant();
            if (name is "script" or "foreignobject" or "iframe" or "style")
                problems.Add($"<{el.LocalName}> is not allowed in a lesson diagram.");
            foreach (XmlAttribute a in el.Attributes)
            {
                if (a.LocalName.StartsWith("on", StringComparison.OrdinalIgnoreCase)) problems.Add($"event attribute {a.LocalName} is not allowed.");
                if (a.LocalName == "href" && !a.Value.StartsWith('#')) problems.Add("links to other files are not allowed; draw everything inline.");
            }
        }

        return problems.Distinct().ToList();
    }

    private static string Shorten(string? s) => s is null ? "" : s.Length <= 50 ? s : s[..50] + "…";
}
