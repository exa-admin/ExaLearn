namespace ExaLearn.Web.Data.Curriculum;

public record QuestionSpec(
    string Prompt,
    string[] Options,
    int CorrectIndex,
    string Explanation);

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
