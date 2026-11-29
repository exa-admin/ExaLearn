using System.ComponentModel.DataAnnotations;

namespace ExaLearn.Web.Data.Entities;

public class Subject
{
    public int Id { get; set; }

    [Required, MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(32)]
    public string AccentHex { get; set; } = "#2563EB";

    public int DisplayOrder { get; set; }

    public List<Topic> Topics { get; set; } = [];
}

public class Topic
{
    public int Id { get; set; }

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    [Range(3, 11)]
    public int YearGroup { get; set; }

    [Required, MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public List<Lesson> Lessons { get; set; } = [];
}

[Microsoft.EntityFrameworkCore.Index(nameof(OwnerFamilyId), nameof(TopicId), nameof(Code), IsUnique = true)]
public class Lesson
{
    public int Id { get; set; }

    public int? OwnerFamilyId { get; set; }
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;

    [Required, MaxLength(32)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(120)]
    public string SpecRef { get; set; } = string.Empty;

    [Required]
    public string ConceptSummary { get; set; } = string.Empty;

    [Required]
    public string DiagramSvg { get; set; } = string.Empty;

    [MaxLength(300)]
    public string DiagramCaption { get; set; } = string.Empty;

    [MaxLength(120)]
    public string KeyRuleLabel { get; set; } = string.Empty;

    [MaxLength(240)]
    public string KeyRuleFormula { get; set; } = string.Empty;

    [MaxLength(320)]
    public string KeyRuleNote { get; set; } = string.Empty;

    [Required]
    public string ExamplePrompt { get; set; } = string.Empty;

    /// <summary>JSON array of { Label, Detail } worked example steps.</summary>
    [Required]
    public string ExampleStepsJson { get; set; } = "[]";

    [MaxLength(400)]
    public string CommonPitfall { get; set; } = string.Empty;

    /// <summary>Optional full reading story passage for English comprehension & "Write in short" exercises.</summary>
    public string? StoryPassage { get; set; }

    /// <summary>Optional JSON array of key concepts checked when student writes a short summary.</summary>
    public string? SummaryKeyPointsJson { get; set; }

    /// <summary>Optional JSON object with structured Science Experiment lab details (apparatus, variables, method, observation).</summary>
    public string? ExperimentJson { get; set; }

    /// <summary>Total points awarded for completing Quiz + IQ test on this lesson (1 pt = 1p).</summary>
    public int PointsReward { get; set; } = 80;

    public int DisplayOrder { get; set; }

    public List<QuizQuestion> QuizQuestions { get; set; } = [];
}

public class QuizQuestion
{
    public int Id { get; set; }

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    [Required]
    public string Prompt { get; set; } = string.Empty;

    /// <summary>JSON array of 4 answer option strings.</summary>
    [Required]
    public string OptionsJson { get; set; } = "[]";

    public int CorrectIndex { get; set; }

    [Required]
    public string Explanation { get; set; } = string.Empty;

    public int OrderIndex { get; set; }
}

public class IqQuestion
{
    public int Id { get; set; }

    /// <summary>KS2 (Years 3-6), KS3 (Years 7-9), KS4 (Years 10-11).</summary>
    [Required, MaxLength(16)]
    public string KeyStage { get; set; } = "KS3";

    /// <summary>Verbal, Quantitative, NonVerbal, Spatial.</summary>
    [Required, MaxLength(32)]
    public string Battery { get; set; } = "NonVerbal";

    [Required]
    public string Prompt { get; set; } = string.Empty;

    public string? DiagramSvg { get; set; }

    [Required]
    public string OptionsJson { get; set; } = "[]";

    public int CorrectIndex { get; set; }

    [Required]
    public string Explanation { get; set; } = string.Empty;
}
