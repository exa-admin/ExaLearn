using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.Entities;

[PrimaryKey(nameof(ChildProfileId), nameof(ActivityKey))]
public sealed class ActivityCompletion
{
    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;

    [MaxLength(140)]
    public string ActivityKey { get; set; } = "";

    [MaxLength(48)]
    public string Category { get; set; } = "";

    [MaxLength(200)]
    public string Title { get; set; } = "";

    public int BestScorePct { get; set; }
    public int PointsAwarded { get; set; }
    public DateTime CompletedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}
