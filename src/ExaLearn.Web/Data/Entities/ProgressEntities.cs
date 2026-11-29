using System.ComponentModel.DataAnnotations;

namespace ExaLearn.Web.Data.Entities;

public class LessonProgress
{
    public int Id { get; set; }

    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public bool ExplanationRead { get; set; }
    public int? BestQuizScorePct { get; set; }
    public bool QuizPassed { get; set; }
    public bool QuizRewardAwarded { get; set; }
    public int QuizPointsEarned { get; set; }

    public int? BestIqSas { get; set; }
    public bool IqPassed { get; set; }
    public bool IqRewardAwarded { get; set; }

    public string? LastWorkingNotes { get; set; }
    public string? StorySummaryText { get; set; }
    public int? StorySummaryScorePct { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsFullyMastered => QuizPassed && IqPassed;
}

public class IqTestAttempt
{
    public int Id { get; set; }

    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    public int? LessonId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Lesson? Lesson { get; set; }

    public int YearGroup { get; set; }
    public int RawCorrect { get; set; }
    public int TotalQuestions { get; set; }
    public int ScorePct { get; set; }

    /// <summary>CAT4-style Standardised Age Score (Mean = 100, range 70..141).</summary>
    public int SasScore { get; set; }
    public int VerbalSas { get; set; }
    public int QuantitativeSas { get; set; }
    public int NonVerbalSas { get; set; }
    public int SpatialSas { get; set; }

    /// <summary>Correlated predicted UK Exam attainment percentage.</summary>
    public int PredictedExamPct { get; set; }

    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;
}

public class WeeklyPlan
{
    public int Id { get; set; }

    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    [MaxLength(120)]
    public string Title { get; set; } = "This week's plan";

    public DateOnly WeekStartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>Bonus points (1 pt = 1p) awarded when every item in the plan is completed.</summary>
    public int CompletionBonusPoints { get; set; } = 150;

    public bool BonusAwarded { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string? ActivitiesJson { get; set; }

    public List<WeeklyPlanItem> Items { get; set; } = [];
}

public class WeeklyPlanItem
{
    public int Id { get; set; }

    public int WeeklyPlanId { get; set; }
    public WeeklyPlan WeeklyPlan { get; set; } = null!;

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public int OrderIndex { get; set; }
}

public class PointLedgerEntry
{
    public int Id { get; set; }

    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    [Required, MaxLength(220)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Positive points earned (1 point = 1 pence = £0.01).</summary>
    public int Points { get; set; }

    public bool IsPaidOut { get; set; }
    public DateTime? PaidOutAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ProgressResetLog
{
    public int Id { get; set; }

    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    [Required, MaxLength(120)]
    public string Scope { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Details { get; set; } = string.Empty;

    public bool PointsCleared { get; set; }
    public DateTime ResetAtUtc { get; set; } = DateTime.UtcNow;
}
