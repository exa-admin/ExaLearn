namespace ExaLearn.Web.Data.Curriculum;

public record QuestionSpec(
    string Prompt,
    string[] Options,
    int CorrectIndex,
    string Explanation);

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
    QuestionSpec[] Questions);

public record TopicSpec(
    string SubjectCode,
    int YearGroup,
    string Code,
    string Title,
    int DisplayOrder,
    LessonSpec[] Lessons);
