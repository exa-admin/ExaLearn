using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS3 (Years 7–9) verbal reasoning: analogies, meanings, classification, letter codes and short logic problems.</summary>
public static class Ks3Verbal
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS3", "Verbal", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("AUTHOR is to NOVEL as COMPOSER is to ___", ["ORCHESTRA", "SYMPHONY", "PIANO", "CONDUCTOR"], 1,
            "An author creates a novel; a composer creates a symphony. An orchestra and a conductor perform the music rather than being the thing created."),
        Q("Which word is closest in meaning to RELUCTANT?", ["EAGER", "CARELESS", "SILENT", "UNWILLING"], 3,
            "Reluctant means not wanting to do something, which is unwilling. Eager is its opposite."),
        Q("Which word is most nearly opposite in meaning to ABUNDANT?", ["PLENTIFUL", "SCARCE", "HEAVY", "GENEROUS"], 1,
            "Abundant means existing in large amounts. Scarce means in short supply. Plentiful is a synonym, not an opposite."),
        Q("Which word is the odd one out?  WATER,  OXYGEN,  NITROGEN,  HELIUM", ["WATER", "OXYGEN", "NITROGEN", "HELIUM"], 0,
            "Oxygen, nitrogen and helium are chemical elements. Water is a compound made of hydrogen and oxygen."),
        Q("Which letter comes next?  B,  E,  H,  K,  ?", ["L", "M", "N", "O"], 2,
            "Each letter is three places further on: B (cd) E (fg) H (ij) K (lm) N."),
        Q("In a code, each letter is replaced by the letter two places later in the alphabet, so CAB becomes ECD. What does FACE become?", ["HCEG", "GBDF", "HCEH", "DYAC"], 0,
            "Move each letter on two places: F → H, A → C, C → E, E → G, giving HCEG. GBDF moves only one place and DYAC moves backwards."),
        Q("In a code, each letter is replaced by the letter two places later in the alphabet. Which word has been written as VKOG?", ["TAME", "TIME", "TILE", "XMQI"], 1,
            "To decode, move each letter back two places: V → T, K → I, O → M, G → E, giving TIME. XMQI comes from moving forwards again instead of backwards."),
        Q("THERMOMETER is to TEMPERATURE as SCALES are to ___", ["LENGTH", "KITCHEN", "WEIGHT", "BALANCE"], 2,
            "A thermometer measures temperature; scales measure weight. A kitchen is where scales might be kept, not what they measure."),
        Q("All squares are rectangles. All rectangles have four sides. Which statement must be true?", ["All rectangles are squares", "All four-sided shapes are rectangles", "All squares have four sides", "No rectangles are squares"], 2,
            "Squares sit inside the group of rectangles, and every rectangle has four sides, so every square has four sides. The other statements reverse a link, which is not guaranteed."),
        Q("Which word can follow all three to make new words?  SUN___,  DAY___,  MOON___", ["SHINE", "TIME", "LIGHT", "RISE"], 2,
            "LIGHT makes sunlight, daylight and moonlight. SHINE and RISE work with sun and moon but not with day."),
        Q("Tom is taller than Raj. Raj is taller than Eve. Mia is taller than Tom. Who is the second tallest?", ["Mia", "Raj", "Eve", "Tom"], 3,
            "Put them in order: Mia, Tom, Raj, Eve. Mia is tallest, so Tom is second tallest."),
        Q("Which word is the odd one out?  SONNET,  NOVEL,  HAIKU,  LIMERICK", ["SONNET", "NOVEL", "HAIKU", "LIMERICK"], 1,
            "A sonnet, a haiku and a limerick are all forms of poem. A novel is a long work of prose."),
        Q("DROUGHT is to RAIN as FAMINE is to ___", ["HUNGER", "DESERT", "HARVEST", "FOOD"], 3,
            "A drought is a severe lack of rain; a famine is a severe lack of food. Hunger is the result of famine, not the thing that is missing."),
        Q("Rearrange the letters of LISTEN to make a word meaning 'making no sound'. Which word is it?", ["TINSEL", "ENLIST", "SILENT", "INLETS"], 2,
            "All four words use the letters of LISTEN, but only SILENT means making no sound."),
        Q("Which pair of words has the same relationship as PETAL : FLOWER?", ["SPOKE : WHEEL", "BARK : DOG", "RIVER : SEA", "PAINT : BRUSH"], 0,
            "A petal is one of the parts of a flower, and a spoke is one of the parts of a wheel. A bark is a sound a dog makes, not a part of it."),
        Q("Which pair of letters comes next?  AZ,  BY,  CX,  DW,  ?", ["EV", "EU", "FV", "EX"], 0,
            "The first letter moves forwards through the alphabet (A, B, C, D, E) while the second moves backwards (Z, Y, X, W, V), giving EV."),
        Q("Which word is closest in meaning to METICULOUS?", ["HASTY", "GENEROUS", "CAREFUL", "NERVOUS"], 2,
            "Meticulous means paying great attention to every detail, so careful is closest. Hasty is nearly the opposite."),
        Q("Some flurbs are zeps, and all zeps are green. Which statement must be true?", ["All flurbs are green", "Some flurbs are green", "No flurbs are green", "All green things are zeps"], 1,
            "The flurbs that are zeps must be green, so at least some flurbs are green. Nothing is said about the other flurbs, so 'all' goes too far."),
    ];
}
