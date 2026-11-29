using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.Entities;

[Index(nameof(FamilyId), nameof(LessonId), nameof(Kind), nameof(SetKey), nameof(Version), IsUnique = true)]
public class PracticeRevision
{
    public int Id { get; set; }
    public int FamilyId { get; set; }
    public int LessonId { get; set; }
    [MaxLength(4)] public string Kind { get; set; } = "";
    [MaxLength(40)] public string SetKey { get; set; } = "";
    public int Version { get; set; }
    [MaxLength(200)] public string Name { get; set; } = "";
    public string ContentJson { get; set; } = "";
}

[Index(nameof(ChildId), nameof(LessonId))]
public class PracticeAttempt
{
    [Key] public Guid Id { get; set; }
    public int ChildId { get; set; }
    public int? LessonId { get; set; }
    [MaxLength(40)] public string SetKey { get; set; } = "";
    [MaxLength(4)] public string Kind { get; set; } = "";
    [MaxLength(200)] public string Name { get; set; } = "";
    public int Version { get; set; }
    public int ScorePct { get; set; }
    public DateTime FinishedUtc { get; set; }
    public string ContentJson { get; set; } = "";
    public string ResultJson { get; set; } = "";
}
