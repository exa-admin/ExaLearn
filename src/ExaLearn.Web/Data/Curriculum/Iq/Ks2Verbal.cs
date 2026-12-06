using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS2 (Years 3–6) verbal reasoning: word analogies, odd one out, meanings, letter patterns and word codes.</summary>
public static class Ks2Verbal
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS2", "Verbal", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("PUPPY is to DOG as KITTEN is to ___", ["MOUSE", "CAT", "FUR", "PET"], 1,
            "A puppy is a young dog, so the match is the animal a kitten grows into: a cat."),
        Q("HOT is to COLD as DAY is to ___", ["SUN", "WARM", "NIGHT", "LIGHT"], 2,
            "Hot and cold are opposites. The opposite of day is night."),
        Q("BIRD is to NEST as BEE is to ___", ["HONEY", "WING", "FLOWER", "HIVE"], 3,
            "A bird lives in a nest. A bee lives in a hive. Honey is what bees make, not where they live."),
        Q("Which word is the odd one out?  APPLE,  BANANA,  CARROT,  GRAPE", ["APPLE", "BANANA", "CARROT", "GRAPE"], 2,
            "Apple, banana and grape are fruits. A carrot is a vegetable, so it is the odd one out."),
        Q("Which word is the odd one out?  TABLE,  HAMMER,  SAW,  SPANNER", ["TABLE", "HAMMER", "SAW", "SPANNER"], 0,
            "A hammer, a saw and a spanner are tools. A table is furniture."),
        Q("Which word means nearly the same as HAPPY?", ["TIRED", "ANGRY", "CHEERFUL", "QUIET"], 2,
            "Cheerful means happy and in a good mood. The other words describe different feelings."),
        Q("Which word is the opposite of ANCIENT?", ["OLD", "HUGE", "BROKEN", "MODERN"], 3,
            "Ancient means very old. Modern means new and up to date. Old means almost the same as ancient, so it is not the opposite."),
        Q("Which letter comes next?  A,  C,  E,  G,  ?", ["H", "I", "J", "K"], 1,
            "The pattern skips one letter each time: A (b) C (d) E (f) G (h) I."),
        Q("In a code, each letter moves on one place in the alphabet, so CAT is written DBU. How is DOG written?", ["EPH", "CNF", "EPG", "DPH"], 0,
            "Move every letter on one place: D becomes E, O becomes P, G becomes H. That spells EPH."),
        Q("FINGER is to HAND as TOE is to ___", ["LEG", "SHOE", "FOOT", "NAIL"], 2,
            "Fingers are part of a hand. Toes are part of a foot."),
        Q("Which word can go in front of all three to make new words?  ___BALL,  ___PRINT,  ___STEP", ["HAND", "FOOT", "SNOW", "BASKET"], 1,
            "FOOT makes football, footprint and footstep. Snow makes snowball, but snowprint and snowstep are not words."),
        Q("Rearrange the letters of TEAM to make something you can eat. Which word is it?", ["MEAT", "MATE", "TAME", "MEET"], 0,
            "T, E, A, M can be rearranged into MEAT. Mate and tame use the same letters but are not food, and MEET needs two Es."),
        Q("Which word is the odd one out?  SHOUT,  WHISPER,  YELL,  SCREAM", ["SHOUT", "WHISPER", "YELL", "SCREAM"], 1,
            "Shout, yell and scream are all loud. A whisper is very quiet."),
        Q("BOOK is to READ as SONG is to ___", ["MUSIC", "DANCE", "LOUD", "SING"], 3,
            "You read a book. You sing a song. The answer has to be the thing you do with it."),
        Q("Which pair of words are opposites?", ["big / large", "start / begin", "empty / full", "quick / fast"], 2,
            "Empty and full are opposites. The other pairs mean almost the same as each other."),
        Q("Which pair of letters comes next?  AB,  CD,  EF,  GH,  ?", ["HI", "JK", "IK", "IJ"], 3,
            "The alphabet is being split into pairs with no letter used twice: AB, CD, EF, GH, IJ."),
        Q("A four-letter word is hidden where two words meet in:  WE MUST OPEN THE GATE.  Which word is it?", ["SPOT", "TOPS", "STOP", "POTS"], 2,
            "Look at the end of MUST and the start of OPEN: muST OPen. The hidden word is STOP."),
        Q("TALL is to SHORT as WIDE is to ___", ["NARROW", "LONG", "BROAD", "HIGH"], 0,
            "Tall and short are opposites. The opposite of wide is narrow. Broad means the same as wide."),
        Q("Which word belongs with these?  ROSE,  DAISY,  TULIP", ["OAK", "GRASS", "LEAF", "DAFFODIL"], 3,
            "Rose, daisy and tulip are all flowers. A daffodil is a flower too. An oak is a tree."),
        Q("If A = 1, B = 2, C = 3 and so on, which word has letters that add up to 6?", ["BAD", "ACE", "CAB", "BED"], 2,
            "CAB is 3 + 1 + 2 = 6. BAD is 2 + 1 + 4 = 7, ACE is 1 + 3 + 5 = 9 and BED is 2 + 5 + 4 = 11."),
        Q("KNIFE is to CUT as PEN is to ___", ["INK", "WRITE", "PAPER", "PENCIL"], 1,
            "A knife is used to cut. A pen is used to write. Ink and paper go with a pen, but they are not what it does."),
        Q("Which word is the odd one out?  CUBE,  TRIANGLE,  SQUARE,  CIRCLE", ["CUBE", "TRIANGLE", "SQUARE", "CIRCLE"], 0,
            "A triangle, a square and a circle are flat shapes. A cube is a solid 3D shape."),
        Q("Take one letter away from BRAIN and the letters left spell something that falls from clouds. Which letter do you take away?", ["R", "B", "N", "A"], 1,
            "Take away the B and BRAIN becomes RAIN, which falls from clouds."),
        Q("MONDAY is to TUESDAY as MARCH is to ___", ["FEBRUARY", "MAY", "APRIL", "WEDNESDAY"], 2,
            "Tuesday is the day straight after Monday. April is the month straight after March."),
    ];
}
