namespace ExaLearn.Web.Data.Curriculum;

public record QuestionSpec(
    string Prompt,
    string[] Options,
    int CorrectIndex,
    string Explanation)
{
    // A single answer is a word the learner writes. Four answers are displayed as choices.
    public static QuestionSpec Spelling(string prompt, string word, string explanation) =>
        new(prompt, [word], 0, explanation);
}

public static class Spelling
{
    public const int MaxLength = 80;

    public static bool IsWord(string? word) => word is { Length: > 0 and <= MaxLength }
        && char.IsLetter(word[0]) && char.IsLetter(word[^1])
        && word.All(c => char.IsLetter(c) || c is '\'' or '’' or '-');

    public static bool Matches(string answer, string word) =>
        string.Equals(answer.Trim().Replace('’', '\''), word.Replace('’', '\''), StringComparison.OrdinalIgnoreCase);
}

public record ExperimentSpec(
    string Aim,
    string[] Apparatus,
    string IndependentVar,
    string DependentVar,
    string[] ControlVars,
    string[] MethodSteps,
    string ExpectedObservation,
    string ScientificConclusion);

public record LessonSpec(
    string Code,
    string Title,
    string SpecRef,
    string ConceptSummary,
    string DiagramSvg,
    string DiagramCaption,
    string KeyRuleLabel,
    string KeyRuleFormula,
    string KeyRuleNote,
    string ExamplePrompt,
    WorkedStep[] Steps,
    string CommonPitfall,
    QuestionSpec[] Questions,
    string? StoryPassage = null,
    string[]? SummaryKeyPoints = null,
    ExperimentSpec? Experiment = null,
    string? ModelKey = null)
{
    public string RenderDiagram() => ModelKey is null ? DiagramSvg : LessonModels.Model(ModelKey, DiagramSvg);
}

public record TopicSpec(
    string SubjectCode,
    int YearGroup,
    string Code,
    string Title,
    int DisplayOrder,
    LessonSpec[] Lessons);
