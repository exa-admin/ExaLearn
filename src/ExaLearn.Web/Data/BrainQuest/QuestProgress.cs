using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.BrainQuest;

[PrimaryKey(nameof(ChildProfileId), nameof(SchoolYear))]
public sealed class QuestProgress
{
    public int ChildProfileId { get; set; }
    public ChildProfile ChildProfile { get; set; } = null!;
    public int SchoolYear { get; set; }
    public Guid RoundId { get; set; }
    public string PuzzlesJson { get; set; } = "";
    [MaxLength(QuestPuzzles.Count)] public string Answers { get; set; } = "";
    public int Completed { get; set; }
    public int LastScore { get; set; }
    public int BestScore { get; set; }
    [ConcurrencyCheck] public int Revision { get; set; }
    [NotMapped] public bool Finished => Answers.Length == QuestPuzzles.Count;
    public QuestPuzzle[] ReadPuzzles() => JsonSerializer.Deserialize<QuestPuzzle[]>(PuzzlesJson)!;

    public static Task EnsureSchemaAsync(ExaLearnDbContext db) => db.Database.ExecuteSqlRawAsync(db.Database.IsSqlServer()
        ? """
          IF OBJECT_ID(N'exalearn.BrainQuests', N'U') IS NULL
              CREATE TABLE [exalearn].[BrainQuests] (
                  [ChildProfileId] int NOT NULL REFERENCES [exalearn].[ChildProfiles]([Id]) ON DELETE CASCADE,
                  [SchoolYear] int NOT NULL, [RoundId] uniqueidentifier NOT NULL, [PuzzlesJson] nvarchar(max) NOT NULL,
                  [Answers] nvarchar(10) NOT NULL, [Completed] int NOT NULL, [LastScore] int NOT NULL,
                  [BestScore] int NOT NULL, [Revision] int NOT NULL, PRIMARY KEY ([ChildProfileId], [SchoolYear]));
          """
        : """
          CREATE TABLE IF NOT EXISTS BrainQuests (
              ChildProfileId INTEGER NOT NULL REFERENCES ChildProfiles(Id) ON DELETE CASCADE,
              SchoolYear INTEGER NOT NULL, RoundId TEXT NOT NULL, PuzzlesJson TEXT NOT NULL,
              Answers TEXT NOT NULL, Completed INTEGER NOT NULL, LastScore INTEGER NOT NULL,
              BestScore INTEGER NOT NULL, Revision INTEGER NOT NULL, PRIMARY KEY (ChildProfileId, SchoolYear));
          """);
}
