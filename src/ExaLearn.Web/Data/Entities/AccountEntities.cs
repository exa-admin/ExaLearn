using System.ComponentModel.DataAnnotations;

namespace ExaLearn.Web.Data.Entities;

public class FamilyAccount
{
    public int Id { get; set; }

    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(64)]
    public string? GoogleSubjectId { get; set; }

    [Required, MaxLength(128)]
    public string ParentPinHash { get; set; } = string.Empty;

    public bool IsDefaultPin { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<ChildProfile> Children { get; set; } = [];
}

public class ChildProfile
{
    public int Id { get; set; }

    public int FamilyAccountId { get; set; }
    public FamilyAccount FamilyAccount { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// UK School Year Group: 3 to 11 (KS2: 3-6, KS3: 7-9, KS4/GCSE: 10-11).
    /// Home page defaults to this year automatically.
    /// </summary>
    [Range(3, 11)]
    public int RegisteredYear { get; set; } = 8;

    public bool IsDefaultActive { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<LessonProgress> LessonProgresses { get; set; } = [];
    public List<IqTestAttempt> IqTestAttempts { get; set; } = [];
    public List<WeeklyPlan> WeeklyPlans { get; set; } = [];
    public List<PointLedgerEntry> PointLedgerEntries { get; set; } = [];
    public List<ProgressResetLog> ResetLogs { get; set; } = [];

    public string KeyStageLabel => RegisteredYear switch
    {
        <= 6 => "Key Stage 2",
        <= 9 => "Key Stage 3",
        _ => "Key Stage 4 · GCSE"
    };

    public string PathwayLabel => RegisteredYear switch
    {
        3 => "Lower KS2 · Core Literacy, Numeracy & Discovery",
        4 => "KS2 · Fluency & Multiplication Tables Check Prep",
        5 => "Upper KS2 · Core Mastery & Early 11+ Reasoning",
        6 => "Year 6 · National SATs & 11+ Readiness",
        7 => "KS3 · Secondary Transition Foundations",
        8 => "KS3 · Core Mastery & Reasoning Foundations",
        9 => "KS3 · Pre-GCSE Bridge & Option Readiness",
        10 => "GCSE · Year 10 Paper 1 & Mock Mastery",
        _ => "GCSE · Year 11 Final Exam Mastery"
    };
}
