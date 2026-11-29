using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ExaLearn.Web.Data.Entities;

public sealed class GrammarAttempt
{
    public Guid Id { get; set; }
    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;
    [MaxLength(96)] public string PaperId { get; set; } = "";
    public DateTime StartedUtc { get; set; }
    public DateTime? DeadlineUtc { get; set; }
    public DateTime? FinishedUtc { get; set; }
    public string AnswersJson { get; set; } = "{}";
    public int Correct { get; set; }
    [ConcurrencyCheck] public int Revision { get; set; }
    [NotMapped] public Dictionary<int,string> Answers => JsonSerializer.Deserialize<Dictionary<int,string>>(AnswersJson)!;
}
