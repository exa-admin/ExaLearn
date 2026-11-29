using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.BrainQuest;
using ExaLearn.Web.Services;
using Microsoft.EntityFrameworkCore;

internal static class BrainQuestChecks
{
    public static async Task RunAsync(IDbContextFactory<ExaLearnDbContext> factory)
    {
        for (int year = 3; year <= 11; year++) CheckDraws(year);
        await using var db = await factory.CreateDbContextAsync();
        var child = await db.ChildProfiles.AsNoTracking().FirstAsync();
        var service = new BrainQuestService(factory);
        var legacy = QuestPuzzles.Draw(child.RegisteredYear, new Random(14)).Select(q =>
            new { q.Prompt, q.Category, q.Options, q.CorrectIndex, q.Explanation, q.Display }).ToArray();
        var old = new QuestProgress {
            ChildProfileId = child.Id, SchoolYear = child.RegisteredYear, RoundId = Guid.NewGuid(),
            PuzzlesJson = JsonSerializer.Serialize(legacy), Answers = legacy[0].CorrectIndex.ToString()
        };
        db.BrainQuests.Add(old);
        await db.SaveChangesAsync();
        var resumed = await service.StartAsync(child, null);
        Require(resumed.PuzzlesJson == old.PuzzlesJson && resumed.Answers == old.Answers, "legacy quest resumed");
        Require(resumed.ReadPuzzles().All(q => q.Level == 1), "legacy level defaults");
        for (int i = 1; i < legacy.Length; i++)
            await service.AnswerAsync(child, old.RoundId, i, legacy[i].CorrectIndex);
        var current = await service.StartAsync(child, old.RoundId);
        Require(current.Completed == 1 && current.LastScore == 10 && current.ReadPuzzles().All(q => q.Streak == 1), "first perfect run");
        Require((await service.StartAsync(child, old.RoundId)).PuzzlesJson == current.PuzzlesJson, "second device retains draw and streak");
        var set = current.ReadPuzzles();
        for (int i = 0; i < set.Length; i++)
        {
            int choice = set[i].Category == "Maths" ? set[i].CorrectIndex : (set[i].CorrectIndex + 1) % 4;
            await service.AnswerAsync(child, current.RoundId, i, choice);
        }
        var next = await service.StartAsync(child, current.RoundId);
        Require(next.Completed == 2 && next.BestScore == 10, "saved results survive new draw");
        Require(next.ReadPuzzles().All(q => q.Level == (q.Category == "Maths" ? 2 : 1)), "independent saved levels");
        Console.WriteLine("Passed Brain Quest rotation, progression and legacy cross-device resume.");
    }

    private static void CheckDraws(int year)
    {
        var rng = new Random(year);
        var seen = new HashSet<string>[3] { [], [], [] };
        QuestPuzzle[] last = [], older = [];
        string answers = "";
        for (int r = 0; r < 360; r++)
        {
            var round = QuestPuzzles.Draw(year, rng, last, answers);
            int phase = r % 12;
            int expected = phase switch { 0 or 1 or 10 or 11 => 1, 2 or 3 or 8 or 9 => 2, _ => 3 };
            Require(round.Length == 10 && round.All(p => p.Level == expected), $"level in year {year} round {r}");
            Require(QuestPuzzles.Categories.All(c => round.Count(p => p.Category == c) == 2), "balance");
            var ids = round.Select(q => q.Family).ToHashSet();
            Require(ids.Count == 10 && !last.Concat(older).Any(q => ids.Contains(q.Family)), "two-round repeat");
            foreach (var p in round)
            {
                Require(p.Options.Distinct().Count() == 4 && p.Options.Length == 4 && (uint)p.CorrectIndex < 4 && p.Explanation.Length > 0, p.Family);
                seen[expected - 1].Add(p.Family);
            }
            // Six perfect rounds and six missed rounds exercise both boundaries and reversals.
            answers = string.Concat(round.Select(p => phase < 6 ? p.CorrectIndex : (p.CorrectIndex + 1) % 4));
            older = last;
            last = round;
        }
        Require(seen.All(s => s.Count == 35), $"coverage across all levels for year {year}");
        var mixed = last.Select(p => p.Category == "Maths" ? p with { Level = 2, Streak = 1 } : p).ToArray();
        int wrong = Array.FindIndex(mixed, p => p.Category == "Maths");
        string half = string.Concat(mixed.Select((p, i) => i == wrong ? (p.CorrectIndex + 1) % 4 : p.CorrectIndex));
        Require(QuestPuzzles.NextChallenge("Maths", mixed, half) == (2, 0), "mixed performance holds level");
        Require(QuestPuzzles.NextChallenge("Maths", mixed, "") == (2, 1), "unfinished round retains level");
    }

    private static void Require(bool valid, string condition)
    {
        if (!valid) throw new Exception($"Brain Quest check failed: {condition}");
    }
}
