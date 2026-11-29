namespace ExaLearn.Web.Data.BrainQuest;

internal sealed partial class QuestGenerator
{
    // Neighbouring words share longer prefixes as the dictionary tasks become harder.
    private static readonly string[][] Dictionaries = [
        ["apple","bench","brush","cabin","drum","grape","lemon","panda","peach","shell","toast","train"],
        ["bacon","badge","baker","balloon","bamboo","banana","band","basket","beach","bead","beam","bean"],
        ["cradle","craft","crane","crash","crate","crawl","crayon","cream","create","creek","creep","crest"],
        ["plant","plaster","plastic","plate","platform","platoon","platter","playful","playground","playing","playmate","playtime"],
        ["compress","compression","comprise","compromise","compute","computer","conceal","concede","conceit","conceive","concept","concern"],
        ["transact","transcribe","transcript","transfer","transform","transfusion","transient","transit","translate","transmit","transparent","transport"]
    ];

    private string[] WordSample()
    {
        var words = (string[])Dictionaries[Depth].Clone();
        random.Shuffle(words);
        return words.Take(6).Order(StringComparer.Ordinal).ToArray();
    }

    private QuestPuzzle Alphabetise()
    {
        var words = WordSample();
        int position = level == 1 ? 0 : level == 2 ? 1 : random.Next(2, 5);
        string[] labels = ["first", "second", "third", "fourth", "fifth"];
        string sorted = string.Join(", ", words);
        var scrambled = (string[])words.Clone();
        random.Shuffle(scrambled);
        return Choice($"Put these words in alphabetical order. Which comes {labels[position]}?", words[position], words,
            $"Compare the first letter where two words differ. The order is {sorted}.", string.Join(" · ", scrambled));
    }

    private QuestPuzzle DictionaryRange()
    {
        var words = WordSample();
        int selected = random.Next(1, 5);
        return Choice($"A dictionary page starts with “{words[selected - 1]}” and ends with “{words[selected + 1]}”. Which word comes between them?",
            words[selected], words.Where((w, i) => Math.Abs(i - selected) > 1),
            $"In alphabetical order the three words read {words[selected - 1]}, {words[selected]}, {words[selected + 1]}.");
    }

    private QuestPuzzle Cipher()
    {
        string word = Dictionaries[Depth][random.Next(Dictionaries[Depth].Length)].ToUpperInvariant();
        int shift = Small() - 1;
        string Shift(string source, int amount) => new(source.Select(c => (char)('A' + (c - 'A' + amount + 26) % 26)).ToArray());
        bool reverse = level > 1;
        string message = level == 3 ? new string(word.Reverse().ToArray()) : word;
        string coded = Shift(message, shift);
        string answer = reverse ? word : coded;
        string instruction = $"Move every letter {shift} place{(shift == 1 ? "" : "s")} forward in the alphabet, wrapping from Z to A.";
        string prompt = level == 3 ? $"To send a message, reverse its letters, then apply this rule: {instruction} The coded message is {coded}. What was the original?"
            : reverse ? $"{instruction} The coded word is {coded}. Which word was sent?"
            : $"{instruction} How is {word} written in code?";
        return Choice(prompt, answer, new[] { -2, -1, 1, 2, 3 }.Select(d => Shift(answer, d)),
            (level == 3 ? $"Reversing {word} gives {message}. " : "") + $"Shifting each letter of {message} forward by {shift} spells {coded}.");
    }

    private sealed record WordContrast(string Word, string Meaning, string Opposite);
    private static readonly WordContrast[][] Contrasts = [
        [new("empty","holding nothing","full"),new("rough","uneven to touch","smooth"),new("noisy","making a lot of sound","quiet"),new("narrow","having little width","wide")],
        [new("fragile","easy to break","sturdy"),new("cheerful","feeling happy","gloomy"),new("generous","willing to give","selfish"),new("ancient","very old","modern")],
        [new("scarce","hard to find","plentiful"),new("timid","easily frightened","bold"),new("temporary","lasting for a limited time","permanent"),new("visible","able to be seen","invisible")],
        [new("cautious","careful to avoid risks","reckless"),new("flexible","able to bend","rigid"),new("gradual","happening a little at a time","sudden"),new("sincere","expressing genuine feelings","insincere")],
        [new("reluctant","unwilling to act","eager"),new("impartial","judging fairly","biased"),new("vivid","bright and distinct","faint"),new("durable","able to withstand wear","flimsy")],
        [new("explicit","stated directly","implicit"),new("coherent","logically connected","disjointed"),new("plausible","reasonable to believe","implausible"),new("unanimous","in complete agreement","divided")]
    ];

    private QuestPuzzle Opposites()
    {
        var entries = Contrasts[Depth];
        var target = entries[random.Next(entries.Length)];
        string clue = level == 1 ? $"Which word means the opposite of “{target.Word}”?" : $"Find the word opposite in meaning to this clue: “{target.Meaning}”.";
        return Choice(clue, target.Opposite, entries.Select(x => x.Opposite),
            $"“{target.Word}” means {target.Meaning}. Its opposite here is “{target.Opposite}”.");
    }

    private sealed record Affix(string Word, string Part, string Meaning);
    private static readonly Affix[][] Parts = [
        [new("replay","re-","again"),new("untie","un-","reverse an action"),new("helpful","-ful","full of"),new("careless","-less","without")],
        [new("preview","pre-","before"),new("misread","mis-","incorrectly"),new("redo","re-","again"),new("hopeless","-less","without")],
        [new("submarine","sub-","under"),new("bicycle","bi-","two"),new("triangle","tri-","three"),new("intercity","inter-","between")],
        [new("autobiography","auto-","self"),new("microscope","micro-","small"),new("multicoloured","multi-","many"),new("semicircle","semi-","half")],
        [new("monolingual","mono-","one"),new("postwar","post-","after"),new("antisocial","anti-","against"),new("transatlantic","trans-","across")],
        [new("hyperactive","hyper-","excessively"),new("intracellular","intra-","within"),new("counterargument","counter-","opposing"),new("retrospective","retro-","backwards")]
    ];

    private QuestPuzzle WordParts()
    {
        var entries = Parts[Depth];
        var t = entries[random.Next(entries.Length)];
        return level == 1
            ? Choice($"In “{t.Word}”, what does the part “{t.Part}” mean?", t.Meaning, entries.Select(x => x.Meaning),
                $"The part “{t.Part}” carries the meaning “{t.Meaning}” in “{t.Word}”.")
            : Choice($"Which word contains a word part meaning “{t.Meaning}”?", t.Word, entries.Select(x => x.Word),
                $"In “{t.Word}”, the part “{t.Part}” means “{t.Meaning}”.");
    }

    private sealed record Pair(string Left, string Right);
    private static readonly Pair[][] Relations = [
        [new("key","unlock"),new("sieve","strain"),new("ruler","measure"),new("whisk","beat")],
        [new("seed","plant"),new("tadpole","frog"),new("caterpillar","butterfly"),new("acorn","oak")],
        [new("poem","stanza"),new("novel","chapter"),new("play","act"),new("symphony","movement")],
        [new("thermometer","temperature"),new("barometer","pressure"),new("speedometer","speed"),new("ammeter","electric current")],
        [new("sketch","drawing"),new("outline","essay"),new("blueprint","building"),new("storyboard","film")],
        [new("botanist","plants"),new("geologist","rocks"),new("entomologist","insects"),new("seismologist","earthquakes")]
    ];
    private static readonly string[] RelationRules = ["Each tool is paired with an action it helps to perform.", "The first can develop into the second.", "The second names a section of the first.", "Each instrument measures the quantity paired with it.", "The first helps plan the second.", "Each researcher studies the subject paired with them."];
    public QuestPuzzle Analogy()
    {
        var entries = (Pair[])Relations[Depth].Clone();
        random.Shuffle(entries);
        var example = entries[0]; var target = entries[1];
        return Choice($"{example.Left} is to {example.Right} as {target.Left} is to which word?", target.Right,
            entries.Select(e => e.Right), $"{RelationRules[Depth]} This pairs {target.Left} with {target.Right}.");
    }
}
