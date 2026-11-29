using ExaLearn.Web.Data.Grammar;

namespace ExaLearn.Web.Data.BrainQuest;

public sealed record QuestPuzzle(string Category, string Prompt, string[] Options, int CorrectIndex, string Explanation, string? Display = null)
{
    public string Family { get; init; } = "";
    public string PreviousFamily { get; init; } = "";
    public int Level { get; init; } = 1;
    public int Streak { get; init; }
}

public static partial class QuestPuzzles
{
    public const int Count = 10;
    public static readonly string[] Categories = ["Patterns", "Logic", "Maths", "Words", "Space"];

    private static QuestPuzzle[] OriginalPuzzles(int schoolYear, int level, Random random)
    {
        int year = schoolYear + level - 1;
        QuestPuzzle Pick(string category, string prompt, string answer, IEnumerable<string> alternatives, string why, string? display = null)
        {
            var wrong = alternatives.Where(s => s != answer).Distinct().ToArray();
            random.Shuffle(wrong);
            var options = wrong.Take(3).Append(answer).ToArray();
            random.Shuffle(options);
            return new(category, prompt, options, Array.IndexOf(options, answer), why, display);
        }

        QuestPuzzle Number(string category, string prompt, int answer, string why, string? display = null)
            => Pick(category, prompt, answer.ToString(), new[] { -1, 1, 2, 3, 5, 8 }.Select(d => (answer + d).ToString()), why, display);

        int start = random.Next(2, year * 3), step = random.Next(2, year + 2);
        int[] terms = Enumerable.Range(0, 5).Select(i => year switch
        {
            <= 4 => start + i * step,
            <= 6 => start + i / 2 * (step + 1) + i % 2 * step,
            <= 9 => start + i * step + i * (i - 1) / 2,
            _ => start * (1 << i) + step * ((1 << i) - 1)
        }).ToArray();
        string rule = year switch
        {
            <= 4 => $"Add {step} each time.",
            <= 6 => $"Add {step}, then add 1, and repeat those two steps.",
            <= 9 => $"The jumps begin at {step} and grow by one each time.",
            _ => $"Double each term and add {step}."
        };
        var sequence = Number("Patterns", "Which number comes next?", terms[4], $"{rule} The next number is {terms[4]}.",
            string.Join("   ·   ", terms[..4]) + "   ·   ?");

        string[] shapes = ["circle", "triangle", "square", "star"];
        random.Shuffle(shapes);
        int period = year <= 4 ? 3 : 4;
        string[] cycle = year <= 4 ? shapes[..3] : [shapes[0], shapes[1], shapes[0], shapes[2]];
        int position = year <= 4 ? random.Next(5, 11) : random.Next(year + 5, year * 5);
        var repeats = Pick("Patterns", $"The block below repeats. Counting the first shape as 1, which shape is in position {position}?",
            cycle[(position - 1) % period], shapes, $"The block has {period} shapes. Position {position} is in place {(position - 1) % period + 1} of its block.",
            string.Join("    ", cycle.Select(shape => shape switch { "circle" => "● circle", "square" => "■ square", "triangle" => "▲ triangle", _ => "★ star" })));

        string[] names = ["Mina", "Kit", "Jai", "Bea", "Sol", "Ada", "Zac", "Flo"];
        random.Shuffle(names);
        string orderPrompt = year <= 4
            ? $"{names[0]} finished before {names[1]}. {names[1]} finished before {names[2]}. Who finished first?"
            : $"{names[2]} finished just before {names[3]}. {names[0]} finished before {names[1]}, who finished before {names[2]}. Who finished second?";
        var race = Pick("Logic", orderPrompt, names[year <= 4 ? 0 : 1],
            year <= 4 ? [names[0], names[1], names[2], "There is a tie"] : names[..4],
            $"The order is {string.Join(", ", names.Take(year <= 4 ? 3 : 4))}.");

        int secret = random.Next(2 + year, 4 + 3 * year);
        string clue = year <= 4 ? $"I add 3 to a number and get {secret + 3}." :
            $"I multiply a number by {step} and then subtract {year}. The result is {secret * step - year}.";
        var reverse = Number("Logic", $"{clue} What was my starting number?", secret,
            year <= 4 ? $"Count back three from {secret + 3} to get {secret}." :
            $"Undo the subtraction by adding {year}. Divide {secret * step} by {step} to get {secret}.");

        int packs = random.Next(2, year + 2), perPack = random.Next(3, year + 4), spare = random.Next(1, perPack);
        var packsPuzzle = Number("Maths", year <= 4
            ? $"There are {packs} trays with {perPack} buns on each tray. How many buns are there?"
            : $"A baker has {packs * perPack + spare} buns. Each box holds {perPack}. How many full boxes can the baker pack?",
            year <= 4 ? packs * perPack : packs,
            $"{packs} groups of {perPack} make {packs * perPack}." + (year <= 4 ? "" : $" The other {spare} cannot fill a box."));
        int oneShare = random.Next(2, year * 3);
        int denominator = year <= 4 ? 2 : random.Next(3, year + 1);
        int numerator = year <= 6 ? 1 : random.Next(2, denominator);
        var fraction = Number("Maths", $"There are {oneShare * denominator} counters. You take {numerator}/{denominator} of them. How many do you take?",
            oneShare * numerator, $"One of {denominator} equal shares is {oneShare}. Taking {numerator} of these gives {oneShare * numerator}.");

        string[] compass = ["North", "East", "South", "West"];
        string[] arrows = ["↑", "→", "↓", "←"];
        int facing = random.Next(4), turns = year <= 4 ? 1 : random.Next(2, 4);
        bool clockwise = random.Next(2) == 0;
        int end = (facing + (clockwise ? turns : -turns) + 4) % 4;
        var turning = Pick("Space", $"Face {compass[facing].ToLowerInvariant()}. Make {turns} quarter-turn{(turns == 1 ? "" : "s")} {(clockwise ? "clockwise" : "anticlockwise")}. Which way do you face?",
            compass[end], compass, $"Follow the turns: {string.Join(" → ", Enumerable.Range(0, turns + 1).Select(i => compass[(facing + (clockwise ? i : -i) + 4) % 4]))}.", arrows[facing]);

        int x = random.Next(1, year + 1), y = random.Next(1, year + 1);
        int east = random.Next(1, year), north = random.Next(1, year);
        var grid = year <= 4
            ? Number("Space", $"You stand on square {x} of a numbered path. You hop {east} squares forward, then one back. Which square do you land on?",
                x + east - 1, $"The forward hops take you to {x + east}. One back lands on {x + east - 1}.")
            : year <= 8
            ? Pick("Space", $"On a grid, start at ({x}, {y}). Move {east} right and {north} up. Where do you finish?", $"({x+east}, {y+north})",
                [$"({x-east}, {y+north})", $"({x+east}, {y-north})", $"({x}, {y+north})"], $"Moving right adds {east} to x. Moving up adds {north} to y.")
            : Pick("Space", $"Reflect ({x}, {y}) in the vertical y-axis and then move {east} units right. What are the final coordinates?", $"({east-x}, {y})",
                [$"({x+east}, {y})", $"({east-x}, {-y})", $"({-x}, {y})"], $"The reflection gives ({-x}, {y}). The shift adds {east} to the first coordinate.");

        if (year >= 7 && random.Next(2) == 0)
        {
            int distance = random.Next(2, year), elapsed = random.Next(2, 6);
            packsPuzzle = Number("Maths", $"A cyclist covers {distance * elapsed} km in {elapsed * 10} minutes at a steady speed. How far would they travel in an hour?",
                distance * 6, $"Each ten minutes covers {distance} km. An hour has six such intervals.");
        }
        if (year >= 9)
        {
            int divisor = random.Next(2, year), remainder = random.Next(1, divisor);
            int lower = divisor * random.Next(2, year);
            reverse = Number("Logic", $"A number is greater than {lower} and less than {lower + divisor}. Dividing it by {divisor} leaves a remainder of {remainder}. What is it?",
                lower + remainder, $"{lower} is a multiple of {divisor}. Add the remainder, {remainder}, to find the only number in the interval that fits.");
        }
        if (year >= 10)
        {
            int blue = random.Next(2, 6), red = random.Next(2, 6);
            var total = (red + blue) * (red + blue - 1);
            int favourable = red * (red - 1);
            fraction = Pick("Maths", $"A bag holds {red} red beads and {blue} blue beads. You draw two beads at random without replacing the first. What is the probability both are red?",
                $"{favourable}/{total}", [$"{red * red}/{total}", $"{favourable}/{(red + blue) * (red + blue)}", $"{red}/{red + blue}"],
                $"The first chance is {red}/{red + blue}. With one red removed the next is {red - 1}/{red + blue - 1}. Multiply the two fractions.");
        }

        var words = WordPair(Math.Min(11, year), random);
        var questions = new[] { sequence, repeats, race, reverse, packsPuzzle, fraction, words[0], words[1], turning, grid };
        return questions;
    }

    private static QuestPuzzle[] WordPair(int year, Random random)
    {
        if (year <= 6)
        {
            return new[] { "vocab", "links" }.Select(key =>
            {
                var bank = GrammarStudio.Find(key)!.Bank(year);
                var item = bank[random.Next(bank.Length)];
                string correct = item.Answers.Single();
                var options = item.Options.Where(s => s != correct).Distinct().ToArray();
                random.Shuffle(options);
                options = [.. options.Take(3), correct];
                random.Shuffle(options);
                return new QuestPuzzle("Words", item.Prompt, options, Array.IndexOf(options, correct), item.Explanation);
            }).ToArray();
        }

        var bank = year <= 9 ? MiddleWords : UpperWords;
        var picked = (WordClue[])bank.Clone();
        random.Shuffle(picked);
        return picked.Take(2).Select(w =>
        {
            string[] options = [w.Answer, .. w.Distractors.Split('|')];
            random.Shuffle(options);
            return new QuestPuzzle("Words", w.Prompt, options, Array.IndexOf(options, w.Answer), w.Why);
        }).ToArray();
    }

    private sealed record WordClue(string Prompt, string Answer, string Distractors, string Why);
    private static readonly WordClue[] MiddleWords = [
        new("Her reply was concise. Which word describes her reply?", "Brief", "Doubtful|Polite|Delayed", "A concise reply uses few words to express its point."),
        new("A botanist studies plants. An astronomer studies what?", "Stars and planets", "Rocks and minerals|Insects and spiders|Clouds and rain", "Both pairs link a scientist to the subject they study."),
        new("The footpath diverges at the oak tree. What happens to it?", "It splits", "It ends|It narrows|It climbs", "When paths diverge, they branch off in different directions."),
        new("Which word is the opposite of scarce?", "Abundant", "Fragile|Essential|Ancient", "Something scarce is hard to find. Something abundant is present in large amounts."),
        new("Which word means a person watching an event?", "Spectator", "Competitor|Referee|Organiser", "A spectator watches. The other roles help run the event or take part."),
        new("A stanza is part of a poem. What is a chapter part of?", "A book", "A paragraph|A syllable|A phrase", "In both pairs, the first word names a section of the second.")
    ];
    private static readonly WordClue[] UpperWords = [
        new("The evidence corroborates the witness's account. What does the evidence do?", "Supports it", "Invents it|Obscures it|Contradicts it", "To corroborate a claim is to give independent support for it."),
        new("A speech that could be interpreted in two different ways is best described as what?", "Ambiguous", "Unanimous|Inaudible|Irrelevant", "Ambiguity allows more than one interpretation of the wording."),
        new("Which pair has the same relationship as conjecture and proof?", "Suspicion and confirmation", "Question and doubt|Conclusion and ending|Cause and effect", "Each pair moves from a tentative idea to evidence that establishes it."),
        new("A negotiator wants to mitigate a dispute. Which action fits that aim?", "Reduce its severity", "Deny it exists|Record its length|Prove its origin", "Mitigating something makes its harmful effects less severe."),
        new("Which word describes a conclusion that follows unavoidably from the premises?", "Necessary", "Plausible|Popular|Tentative", "A necessary conclusion must hold whenever the premises are true."),
        new("The writer calls the applause perfunctory. Which detail fits that choice?", "It was given out of duty", "It grew louder and warmer|It interrupted the speech|It lasted several minutes", "Perfunctory describes an action done mechanically or with little interest.")
    ];
}
