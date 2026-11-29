using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.Entities;

[Index(nameof(FamilyAccountId), nameof(LessonKey), IsUnique = true)]
public sealed class CodeLabUpload
{
    public int Id { get; set; }
    public int FamilyAccountId { get; set; }
    public FamilyAccount FamilyAccount { get; set; } = null!;
    [MaxLength(64)] public string LessonKey { get; set; } = "";
    [MaxLength(80)] public string? BeforeLesson { get; set; }
    public string LessonJson { get; set; } = "";
}
