using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS4 (Years 10–11) verbal reasoning: precise vocabulary, analogies, codes with changing rules and formal logic.</summary>
public static class Ks4Verbal
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS4", "Verbal", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("EPHEMERAL is to PERMANENT as FRUGAL is to ___", ["THRIFTY", "EXTRAVAGANT", "MEAGRE", "CAUTIOUS"], 1,
            "Ephemeral (short-lived) and permanent are opposites. Frugal means careful with money, so its opposite is extravagant. Thrifty is a synonym."),
        Q("Which word is closest in meaning to AMBIVALENT?", ["INDIFFERENT", "HOSTILE", "CONFLICTED", "CERTAIN"], 2,
            "Ambivalent means having mixed, opposing feelings about something, so conflicted is closest. Indifferent means not caring either way, which is a different idea."),
        Q("Which word is most nearly opposite in meaning to MITIGATE?", ["ALLEVIATE", "INVESTIGATE", "POSTPONE", "AGGRAVATE"], 3,
            "To mitigate is to make something less severe; to aggravate is to make it worse. Alleviate is a synonym of mitigate."),
        Q("No reptiles are mammals. All snakes are reptiles. Which conclusion must follow?", ["No snakes are mammals", "Some mammals are snakes", "All reptiles are snakes", "Some snakes are mammals"], 0,
            "Every snake is a reptile and no reptile is a mammal, so no snake can be a mammal. 'All reptiles are snakes' reverses the second statement, which is not valid."),
        Q("CARTOGRAPHER is to MAP as LEXICOGRAPHER is to ___", ["LAW", "LANGUAGE", "DICTIONARY", "GRAMMAR"], 2,
            "A cartographer compiles maps; a lexicographer compiles dictionaries. Language is the subject studied, not the thing produced."),
        Q("In a code, each letter is swapped with the letter the same distance from the other end of the alphabet (A ↔ Z, B ↔ Y, C ↔ X). How is GOLD written?", ["TOLW", "HPME", "TLOX", "TLOW"], 3,
            "G is the 7th letter, so it becomes the 7th from the end, T. In the same way O → L, L → O and D → W, giving TLOW."),
        Q("Which word is the odd one out?  METAPHOR,  SIMILE,  PARAGRAPH,  PERSONIFICATION", ["METAPHOR", "SIMILE", "PARAGRAPH", "PERSONIFICATION"], 2,
            "Metaphor, simile and personification are figurative language techniques. A paragraph is a unit of structure."),
        Q("The statement 'If it rains, the match is cancelled' is true. Which statement must also be true?", ["If the match is cancelled, it rained", "If it does not rain, the match is not cancelled", "If the match is not cancelled, it did not rain", "The match is only ever cancelled because of rain"], 2,
            "Only the contrapositive is guaranteed: rain always causes cancellation, so a match that went ahead cannot have had rain. The match could still be cancelled for another reason, which rules out the other three."),
        Q("Which letter comes next?  C,  F,  J,  O,  ?", ["T", "U", "V", "S"], 1,
            "The jumps grow by one each time: +3, +4, +5, so next is +6. O is the 15th letter and the 21st is U."),
        Q("Which pair of words has the same relationship as CATALYST : REACTION?", ["FERTILISER : GROWTH", "BRAKE : CAR", "THERMOMETER : HEAT", "MAP : JOURNEY"], 0,
            "A catalyst speeds up a reaction, and fertiliser speeds up growth. A brake slows a car, and a thermometer only measures."),
        Q("Five runners finish a race. Dev beats Ana. Ana beats Ben. Cal finishes after Ana but before Ben. Eli finishes last. Who comes third?", ["Cal", "Ana", "Ben", "Dev"], 0,
            "The order is Dev, Ana, Cal, Ben, Eli: Cal is placed between Ana and Ben, and Eli is last. So Cal is third."),
        Q("Which word is closest in meaning to PRAGMATIC?", ["IDEALISTIC", "STUBBORN", "DRAMATIC", "PRACTICAL"], 3,
            "Pragmatic means dealing with things sensibly and realistically, so practical is closest. Idealistic is close to its opposite."),
        Q("SYMPHONY is to MOVEMENT as PLAY is to ___", ["ACT", "ACTOR", "STAGE", "SCRIPT"], 0,
            "A symphony is divided into movements; a play is divided into acts. The relationship is a whole work and its main sections."),
        Q("Which word can be placed in front of all three to make new words?  ___LINE,  ___ACHE,  ___PHONE", ["BACK", "HEAD", "EAR", "TOOTH"], 1,
            "HEAD makes headline, headache and headphone. EAR makes earache and earphone but not a word with LINE."),
        Q("Some critics are novelists. All novelists are writers. Which statement must be true?", ["All critics are writers", "All writers are critics", "No critics are writers", "Some critics are writers"], 3,
            "The critics who are novelists must also be writers, so some critics are writers. We know nothing about the remaining critics, so 'all' cannot be concluded."),
        Q("Which word is the odd one out?  MASS,  VELOCITY,  FORCE,  ACCELERATION", ["MASS", "VELOCITY", "FORCE", "ACCELERATION"], 0,
            "Velocity, force and acceleration are vector quantities: they have a direction as well as a size. Mass is a scalar, with size only."),
        Q("Which word is most nearly opposite in meaning to VERBOSE?", ["WORDY", "FLUENT", "CONCISE", "SILENT"], 2,
            "Verbose means using more words than needed; concise means expressing a lot in few words. Silent means using no words at all, which is not the opposite of a style of speaking."),
        Q("In a code the shift grows by one with each letter (+1, +2, +3, +4, +5), so MOUSE is written NQXWJ. How is TIGER written?", ["UJHFS", "UKJIW", "UKJIV", "VLKJX"], 1,
            "T + 1 = U, I + 2 = K, G + 3 = J, E + 4 = I, R + 5 = W, giving UKJIW. UJHFS shifts every letter by only one."),
    ];
}
