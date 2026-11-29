namespace ExaLearn.Web.Data.BrainQuest;

internal sealed partial class QuestGenerator(int year, int level, Random random, string category)
{
    private int Band => year <= 4 ? 0 : year <= 6 ? 1 : year <= 9 ? 2 : 3;
    private int Depth => Band + level - 1;
    private int Size() => random.Next(2 + level, 2 * year + level * 2);
    private int Small() => random.Next(2, 5 + Depth);
    private static string List(IEnumerable<int> values) => string.Join("  ·  ", values);

    private QuestPuzzle Choice(string prompt, string answer, IEnumerable<string> distractors, string why, string? display = null)
    {
        var wrong = distractors.Distinct().Where(x => x != answer).ToArray();
        random.Shuffle(wrong);
        var options = wrong.Take(3).Append(answer).ToArray();
        if (options.Length != 4) throw new InvalidOperationException("A puzzle needs three distinct distractors.");
        random.Shuffle(options);
        return new(category, prompt, options, Array.IndexOf(options, answer), why, display);
    }

    private QuestPuzzle Number(string prompt, int answer, string why, string? display = null)
        => Choice(prompt, answer.ToString(), new[] { 1, -1, 2, 3, -2, 5, 10 }
            .Select(n => answer + n).Where(n => answer < 0 || n >= 0).Select(n => n.ToString()), why, display);

    public QuestPuzzle Make(string family) => family switch
    {
        "staircase" => Staircase(), "function" => Function(), "interleave" => Interleave(),
        "cycles" => Cycles(), "growing-tiles" => GrowingTiles(),
        "lockers" => Lockers(), "balance" => Balance(), "outfits" => Outfits(),
        "queues" => Queues(), "shared-sets" => SharedSets(),
        "shopping" => Shopping(), "journey" => Journey(), "mean" => MissingAmount(),
        "ratio" => Ratio(), "recipe" => Recipe(),
        "alphabetise" => Alphabetise(), "cipher" => Cipher(), "opposites" => Opposites(),
        "word-parts" => WordParts(), "dictionary" => DictionaryRange(),
        "layers" => Layers(), "perimeter" => Perimeter(), "mirror" => Mirror(),
        "route" => Route(), "scale" => Scale(),
        _ => throw new ArgumentOutOfRangeException(nameof(family))
    };

    private QuestPuzzle Staircase()
    {
        int rows = Small() + Depth, first = Depth < 2 ? 1 : Small(), jump = Depth < 3 ? 1 : Small();
        var sizes = Enumerable.Range(0, rows).Select(i => first + i * jump).ToArray();
        var clue = Depth < 2 ? $"The rows have {List(sizes)} blocks." : $"The first row has {first} blocks. Every new row has {jump} more than the last.";
        return Number($"A staircase has {rows} rows. {clue} How many blocks are there altogether?", sizes.Sum(),
            $"Add the row sizes: {string.Join(" + ", sizes)} = {sizes.Sum()}.");
    }

    private QuestPuzzle Function()
    {
        int factor = Small(), add = Size(), input = Size();
        int Output(int n) => (Depth == 0 ? n : factor * n) + add;
        string rule = Depth == 0 ? $"add {add}" : $"multiply by {factor}, then add {add}";
        if (Depth >= 2)
            return Number($"A number machine must {rule}. The output is {Output(input)}. What went in?", input,
                $"Work backwards: take away {add} to get {input * factor}, then divide by {factor}.");
        return Number($"A number machine must {rule}. What comes out when {input} goes in?", Output(input),
            $"{input} becomes {Output(input)} when you {rule}.");
    }

    private QuestPuzzle Interleave()
    {
        int a = Small(), b = Size() + a + 5, step = Small(), jump = Depth < 2 ? step : step + 1;
        int n = Depth < 2 ? 3 : 4;
        var terms = Enumerable.Range(0, n).SelectMany(i => new[] { a + i * step, b + i * jump }).ToList();
        bool second = Depth >= 2 && random.Next(2) == 0;
        if (second) terms.Add(a + n * step);
        int first = second ? b : a, change = second ? jump : step;
        return Number("Two counting patterns take turns. Which number goes in the gap?", first + n * change,
            $"Read every other number starting at {first}. It increases by {change}, so the next is {first + n * change}.", List(terms) + "  ·  ?");
    }

    private QuestPuzzle Cycles()
    {
        int a = Small(), b = a + 1;
        if (Depth <= 1)
        {
            int count = 2 + level;
            return Number($"A light flashes every {a} seconds. It flashes now. How many seconds until it has flashed {count} more times?",
                a * count, $"Each wait is {a} seconds. There are {count} waits, making {a * count} seconds.");
        }
        return Number($"Two signals flash together now. One flashes every {a} seconds, the other every {b}. After how many seconds will they first flash together again?",
            a * b, $"The first shared positive multiple of {a} and {b} is {a * b}. The two intervals are consecutive numbers, so they share no factor above one.");
    }

    private QuestPuzzle GrowingTiles()
    {
        int step = Small(), figure = Small() + level, extra = Depth >= 2 ? Small() : 1;
        int blocks = figure * step + extra;
        if (level == 3)
        {
            int added = Small();
            return Number($"A mosaic has {blocks} tiles, including {extra} in its centre. Its arms are all the same size. Adding {added} more identical arms brings the total to {blocks + added * step}. How many arms did it have at first?",
                figure, $"The new arms used {added * step} tiles, or {step} each. The original arms had {blocks - extra} tiles between them, enough for {figure} arms.");
        }
        return Depth < 3
            ? Number($"A mosaic begins with {extra} centre tile(s). Each arm adds {step} tiles. How many tiles make a mosaic with {figure} arms?", blocks,
                $"The arms use {figure} × {step} = {figure * step} tiles. Add the {extra} in the centre.")
            : Number($"A mosaic has {blocks} tiles. Exactly {extra} are in the centre and each arm uses {step} more. How many arms are there?", figure,
                $"Remove the {extra} central tiles, then divide the remaining {figure * step} by {step}.");
    }

    private QuestPuzzle Lockers()
    {
        int start = Small(), answer = start + random.Next(4);
        string[] descriptions = ["even", "odd"];
        int pairStart = answer < start + 2 ? start : start + 2;
        string clue = Depth < 2 ? $"My number is {descriptions[answer % 2]} and is {(answer < start + 2 ? "smaller than" : "at least")} {start + 2}."
            : $"My number is {descriptions[answer % 2]}. Adding {start + 3} to it gives {(answer < start + 2 ? "less than" : "at least")} {2 * start + 5}.";
        return Choice($"Four lockers are numbered {start} to {start + 3}. {clue} Which is mine?", answer.ToString(),
            Enumerable.Range(start, 4).Select(n => n.ToString()), $"The size clue leaves {pairStart} and {pairStart + 1}. Only {answer} is {descriptions[answer % 2]}.");
    }

    private QuestPuzzle Balance()
    {
        int unit = Size(), boxes = Depth == 0 ? 2 : Small(), extra = Depth < 2 ? 0 : Small(), total = boxes * unit + extra;
        if (level == 3)
        {
            int otherBoxes = boxes + Small();
            return Number($"A parcel containing {boxes} identical boxes weighs {total} g, including {extra} g for the wrapper. What would a parcel of {otherBoxes} such boxes weigh with the same wrapper?",
                otherBoxes * unit + extra, $"Remove the wrapper and divide by {boxes} to get {unit} g per box. Multiply by {otherBoxes} and add back {extra} g.");
        }
        return Number($"{boxes} identical boxes{(extra == 0 ? "" : $" and a {extra} g weight")} balance {total} g. How many grams does one box weigh?", unit,
            $"The boxes together weigh {boxes * unit} g. Share this equally between {boxes} boxes to get {unit} g.");
    }

    private QuestPuzzle Outfits()
    {
        int shirts = Small(), hats = random.Next(2, 5), scarves = Depth < 2 ? 1 : random.Next(2, 5);
        int combinations = shirts * hats * scarves;
        bool exclude = level == 3 || Depth >= 4;
        return Number($"A costume needs one of {shirts} shirts and one of {hats} hats{(scarves == 1 ? "" : $", plus one of {scarves} scarves")}. " +
            (exclude ? "One particular shirt and hat cannot be worn together. " : "") + "How many different costumes can you make?",
            combinations - (exclude ? scarves : 0), $"Combining all choices gives {combinations} outfits." +
            (exclude ? $" The forbidden pair occurs with each of the {scarves} scarves, leaving {combinations - scarves}." : $" Each choice of shirt can be paired with every other item."));
    }

    private QuestPuzzle Queues()
    {
        int before = Size(), after = Small(), leave = Depth >= 2 ? Small() : 0;
        return Number($"There are {before} people ahead of Uma and {after} behind her in a queue." +
            (leave == 0 ? "" : $" Then {leave} more people join at the back.") + " How many people are in the queue now?",
            before + after + 1 + leave, $"Count the {before} ahead, Uma herself, and the {after + leave} now behind her.");
    }

    private QuestPuzzle SharedSets()
    {
        int justA = Size(), justB = Small(), both = Small();
        if (Depth < 2)
            return Number($"Some children do art only ({justA}), some do music only ({justB}), and {both} do both. How many children do at least one?", justA + justB + both,
                $"Count each group once: {justA} + {justB} + {both}.");
        return Number($"In a club, {justA + both} children do art and {justB + both} do music. All {justA + justB + both} children do at least one. How many do both?",
            both, $"Adding both lists gives {justA + justB + both * 2} places. The extra {both} places belong to children counted twice.");
    }

    private QuestPuzzle Shopping()
    {
        int price = Small() * 5, count = Depth == 0 ? 2 : Small(), discount = Depth >= 2 ? 5 * random.Next(1, 3) : 0;
        int cost = count * price - discount, paid = ((cost / 50) + 1) * 50;
        if (level > 1)
        {
            int bundle = level == 2 ? 2 : 3, extras = level - 1;
            int bundlePrice = bundle * price - 5;
            return Number($"One badge costs {price}p. A pack of {bundle} costs {bundlePrice}p. You need exactly {bundle * count + extras} badges. What is the lowest cost in pence?",
                count * bundlePrice + extras * price, $"Each full pack saves 5p. Buy {count} packs for {count * bundlePrice}p and {extras} single badge(s) for {extras * price}p.");
        }
        return Number($"You buy {count} badges at {price}p each." + (discount > 0 ? $" A voucher takes {discount}p off the bill." : "") +
            $" You pay {paid}p. How many pence do you get back?", paid - cost, $"The badges together cost {count * price}p. The final bill is {cost}p, leaving {paid - cost}p change.");
    }

    private QuestPuzzle Journey()
    {
        int start = 8 * 60 + random.Next(0, 12) * 5, ride = Small() * 5, walk = Depth >= 2 ? Small() : 0;
        string Clock(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";
        int finish = start + ride + walk;
        return Depth >= 3
            ? Choice($"You must arrive at {Clock(finish)}. The train takes {ride} minutes and the walk takes {walk} minutes. When must the train leave?", Clock(start),
                new[] { -10, 5, 10, 15 }.Select(n => Clock(start + n)), $"Count back {walk} minutes, then {ride} more, to reach {Clock(start)}.")
            : Choice($"A train leaves at {Clock(start)}. The ride takes {ride} minutes." + (walk > 0 ? $" Then you walk for {walk} more minutes." : "") + " When do you arrive?",
                Clock(finish), new[] { -5, 5, 10, 15 }.Select(n => Clock(finish + n)), $"Count forward {ride + walk} minutes from {Clock(start)} to {Clock(finish)}.");
    }

    private QuestPuzzle MissingAmount()
    {
        int middle = Size() + 5, diff = Small(), low = middle - diff, high = middle + diff;
        return Depth < 2
            ? Number($"Three jars hold {3 * middle} marbles altogether. One holds {low}, another holds {middle}. How many are in the third?", high,
                $"The first two jars hold {low + middle}. Subtract this from {3 * middle} to get {high}.")
            : Number($"The mean of three scores is {middle}. Two scores are {low} and {middle}. What is the third score?", high,
                $"The total must be 3 × {middle} = {3 * middle}. Subtract the two known scores to leave {high}.");
    }

    private QuestPuzzle Ratio()
    {
        int red = Small(), blue = Depth == 0 ? 1 : Small(), copies = Small();
        return Number($"Each strip has {red} red and {blue} blue squares. " +
            (Depth <= 1 ? $"You have {copies} identical strips." : $"The strips use {copies * blue} blue squares altogether.") + " How many red squares are there?",
            copies * red, $"There are {copies} strips. Each uses {red} red squares, giving {copies * red} in all.");
    }

    private QuestPuzzle Recipe()
    {
        int baseServings = 2 + Band, perPerson = Small() * 5, guests = Depth == 0 ? 2 * baseServings : Size();
        return Number($"A recipe for {baseServings} people uses {baseServings * perPerson} g of oats. How many grams are needed for {guests} people?",
            guests * perPerson, $"One person needs {perPerson} g, so {guests} people need {guests * perPerson} g.");
    }

    private QuestPuzzle Layers()
    {
        int length = Small(), width = random.Next(2, 5), height = Depth == 0 ? 1 : Small(), missing = Depth >= 3 ? width : 0;
        return Number($"A stack of cubes is {length} cubes long, {width} wide and {height} high." +
            (missing > 0 ? $" A row of {missing} cubes is taken off the top." : "") + " How many cubes are there now?",
            length * width * height - missing, $"Each layer holds {length * width} cubes. {height} layers make {length * width * height}." +
            (missing > 0 ? $" Subtract the {missing} removed." : ""));
    }

    private QuestPuzzle Perimeter()
    {
        int w = Small(), l = w + Small(), perimeter = 2 * (w + l);
        if (level == 3)
        {
            int extra = Small();
            return Number($"A rectangle has a perimeter of {perimeter} m and a width of {w} m. The length is increased by {extra} m. What is the new area in square metres?",
                (l + extra) * w, $"Half the perimeter is {l + w}. Subtract the width to find the original length of {l} m. The new length is {l + extra} m. Multiply it by {w}.");
        }
        return Depth <= 1
            ? Number($"A rectangular garden is {l} m long and {w} m wide. How many metres around its edge?", perimeter, $"Two long and two short sides give {l} + {w} + {l} + {w} metres.")
            : Number($"A rectangle has a perimeter of {perimeter} m. Its length is {l} m. How many metres wide is it?", w, $"Half the perimeter is {l + w} m. Subtract the length to find the width of {w} m.");
    }

    private QuestPuzzle Mirror()
    {
        int distance = Small(), axis = Size(), answer = axis + distance;
        if (level == 3)
        {
            int secondAxis = axis + distance + Small(), final = 2 * secondAxis - answer;
            return Number($"Start at {axis - distance} on a number line. Reflect the point in a mirror at {axis}, then reflect the result in a mirror at {secondAxis}. Where does the point finish?",
                final, $"The first reflection lands at {answer}. This is {secondAxis - answer} units left of the second mirror, so the final point is {final}.");
        }
        return Depth == 0
            ? Number($"A dot sits {distance} squares to the left of a mirror line. How many squares apart are the dot and its reflection?", 2 * distance,
                $"The reflection is {distance} squares to the right of the line. The gap is twice that distance.")
            : Number($"On a number line, a mirror stands at {axis}. A counter sits at {axis - distance}. At which number is its reflection?", answer,
                $"The counter is {distance} units left of the mirror. Count {distance} units right from {axis} to reach {answer}.");
    }

    private QuestPuzzle Route()
    {
        int east = Size(), west = random.Next(1, east), north = Small(), south = Depth >= 2 ? random.Next(1, north) : 0;
        return Number($"A robot goes {east} squares east, {north} north and {west} west." + (south > 0 ? $" It then goes {south} south." : "") +
            " What is the shortest way back in squares, moving only along grid lines?", east - west + north - south,
            $"To get back, move {east - west} squares west and {north - south} south. Add those two distances.");
    }

    private QuestPuzzle Scale()
    {
        int factor = Small(), a = Small(), b = Depth >= 2 ? Small() : 0;
        return Number($"On a trail map, each centimetre represents {factor} metres. A path measures {a} cm" +
            (b == 0 ? "." : $" before a bend and {b} cm after it.") + " How many metres long is the whole path?",
            (a + b) * factor, $"The map length is {a + b} cm. Multiply it by {factor} to get {(a + b) * factor} metres.");
    }
}
