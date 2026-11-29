using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.Entities;

[PrimaryKey(nameof(ChildProfileId), nameof(ProjectId), nameof(Stage))]
public sealed class ProjectNotebook
{
    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;
    [MaxLength(96)] public string ProjectId { get; set; } = "";
    public int Stage { get; set; }
    [MaxLength(16000)] public string Notes { get; set; } = "";
    [MaxLength(512)] public string Answer { get; set; } = "";
    public bool Complete { get; set; }
    [ConcurrencyCheck] public int Revision { get; set; }
    public DateTime UpdatedUtc { get; set; }
}
