namespace ExaLearn.Web.Data.BrainQuest;

public static partial class QuestPuzzles
{
    // The first two entries in each row are the two puzzle families used in the original release.
    private static readonly string[][] Families = [
        ["sequence", "shapes", "staircase", "function", "interleave", "cycles", "growing-tiles"],
        ["order", "undo", "lockers", "balance", "outfits", "queues", "shared-sets"],
        ["groups", "fractions", "shopping", "journey", "mean", "ratio", "recipe"],
        ["word-meaning", "word-link", "alphabetise", "cipher", "opposites", "word-parts", "dictionary"],
        ["turns", "coordinates", "layers", "perimeter", "mirror", "route", "scale"]
    ];

    public static QuestPuzzle[] Draw(int year, Random random) => Draw(year, random, [], "");

    public static QuestPuzzle[] Draw(int year, Random random, QuestPuzzle[] previous, string answers)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 3);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 11);
        var round = new List<QuestPuzzle>(Count);
        var originals = new Dictionary<int, QuestPuzzle[]>();
        for (int c = 0; c < Categories.Length; c++)
        {
            string category = Categories[c];
            var last = previous.Where(p => p.Category == category).ToArray();
            var (level, streak) = NextChallenge(category, previous, answers);
            var families = Families[c];
            var lastIds = last.Select((p, i) => p.Family.Length == 0 ? families[i] : p.Family).ToArray();
            var available = families.Except(lastIds).Except(last.Select(p => p.PreviousFamily)).ToArray();
            random.Shuffle(available);
            var generator = new QuestGenerator(year, level, random, category);
            for (int i = 0; i < 2; i++)
            {
                string family = available[i];
                int slot = Array.IndexOf(families, family);
                QuestPuzzle puzzle;
                if (slot < 2)
                {
                    if (!originals.TryGetValue(level, out var bank))
                        originals.Add(level, bank = OriginalPuzzles(year, level, random));
                    puzzle = bank[c * 2 + slot];
                    if (category == "Words" && slot == 1 && year + level - 1 >= 7)
                        puzzle = generator.Analogy();
                }
                else puzzle = generator.Make(family);
                round.Add(puzzle with { Family = family, PreviousFamily = lastIds.ElementAtOrDefault(i) ?? "", Level = level, Streak = streak });
            }
        }
        var puzzles = round.ToArray();
        random.Shuffle(puzzles);
        return puzzles;
    }

    public static (int Level, int Streak) NextChallenge(string category, QuestPuzzle[] previous, string answers)
    {
        var pair = previous.Select((p, index) => (p, index)).Where(q => q.p.Category == category).ToArray();
        if (pair.Length != 2) return (1, 0);
        int level = pair[0].p.Level, streak = pair[0].p.Streak;
        if (answers.Length != Count) return (level, streak);
        int correct = pair.Count(q => q.p.CorrectIndex == answers[q.index] - '0');
        int direction = correct - 1;
        streak = direction == 0 ? 0 : Math.Sign(streak) == direction ? streak + direction : direction;
        if (Math.Abs(streak) < 2) return (level, streak);
        return (Math.Clamp(level + direction, 1, 3), 0);
    }
}
