using System.ComponentModel.DataAnnotations;

namespace ExaLearn.Web.Data.Entities;

public sealed class GrammarSource
{
    public Guid Id { get; set; }
    public int FamilyAccountId { get; set; }
    public FamilyAccount FamilyAccount { get; set; } = null!;
    [MaxLength(100)] public string Title { get; set; } = "";
    [MaxLength(16)] public string School { get; set; } = "";
    public int Year { get; set; }
    public byte[] Document { get; set; } = [];
    public string MapJson { get; set; } = "";
    [ConcurrencyCheck] public int Edition { get; set; }
}

public sealed class FamilyGrammarPaper
{
    [Key, MaxLength(96)] public string Id { get; set; } = "";
    public int FamilyAccountId { get; set; }
    public FamilyAccount FamilyAccount { get; set; } = null!;
    public Guid? SourceId { get; set; }
    [MaxLength(16)] public string School { get; set; } = "";
    public int Year { get; set; }
    [MaxLength(160)] public string Title { get; set; } = "";
    public string PaperJson { get; set; } = "";
    public DateTime CreatedUtc { get; set; }
}
