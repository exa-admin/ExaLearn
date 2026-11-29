namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_E4
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 5, Code: "Y5-E4",
        Title: "Spelling workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Remembering silent letters",
                SpecRef: "English · Year 5 · Spelling",
                ConceptSummary: "Some words keep a letter that you cannot hear when you say them. In knee, your voice begins at n, but your pencil must begin at k. Look for the same pair in kneel and kneecap. A family of words can help you remember a hidden letter.\n\nOther silent letters appear at the end of words, as in the b in comb. Say the word, picture its tricky letters, then cover it and write it from memory.",
                DiagramSvg: SpellingDiagram.WordParts("silent k", "nee", "knee", "The silent k sits before n in knee."),
                DiagramCaption: "The silent k sits before n in knee.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "Spot the silent letter, cover the word, then write it.",
                KeyRuleNote: "Check the silent letter even if your word sounded right when you read it aloud.",
                ExamplePrompt: "Write the name of the joint halfway down your leg. Which silent letter starts it?",
                Steps:
                [
                    new("Say the word", "You hear an n sound at the start of knee."),
                    new("Picture the letters", "The word starts with kn and ends with ee."),
                    new("Cover and write", "Write knee, then check that the k is there.")
                ],
                CommonPitfall: "Listening carefully will still leave out the k in knee. Use a picture of the spelling as well as the sound.",
                Questions:
                [
                    QuestionSpec.Spelling("Write the whole word. You use a _nife to slice a loaf.", "knife", "Knife begins with kn. Its k is silent when the word is spoken."),
                    QuestionSpec.Spelling("Write the whole word. A _rist is the joint between your hand and arm.", "wrist", "Wrist starts with wr, although the first sound you hear is r."),
                    QuestionSpec.Spelling("Write the whole word. A baby sheep is a lam_.", "lamb", "Lamb ends in mb. The b stays silent when you say the word."),
                    QuestionSpec.Spelling("Write the whole word. Turn the _nob to open the drawer.", "knob", "Knob begins with a silent k before the sound n."),
                    QuestionSpec.Spelling("Write the whole word. I need to _rap the present in paper.", "wrap", "Wrap begins with wr. The w belongs to the spelling of the action."),
                    QuestionSpec.Spelling("Write the whole word. We used a thum_ to press the clay flat.", "thumb", "Thumb ends with the letters mb. You hear m and write b after it."),
                    QuestionSpec.Spelling("Write the whole word. A plumber had to fix the leaking pipe. Use the name of the job in ‘She works in plum_ing’.", "plumbing", "Plumbing keeps the silent b from plumber before the ending -ing."),
                    QuestionSpec.Spelling("Write the whole word. There was no dou_t that the key fitted.", "doubt", "Doubt has a silent b between its u and t. Keep it in doubtful too."),
                    QuestionSpec.Spelling("Write the whole word. The hikers followed a marked path up the hillside to reach the top. They had to clim_.", "climb", "Climb keeps a silent b after m, including in the word climbing."),
                    QuestionSpec.Spelling("A notice on a wall is a si_n. Write the whole word. Its silent letter can be heard in signal.", "sign", "Sign ends in gn. The g is silent in sign but can be heard in signal.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Choosing -cial or -tial",
                SpecRef: "English · Year 5 · Spelling",
                ConceptSummary: "Say facial and partial aloud. Both endings sound like shul, but the spellings differ. Facial belongs to the face family. The c from face helps you remember facial. Partial belongs to the part family, so the t helps you remember partial.\n\nLooking at the word family often works better than guessing from the sound. When there is no obvious family clue, mark the final four letters and practise them as one chunk.",
                DiagramSvg: SpellingDiagram.WordParts("part", "-ial", "partial", "The t in part helps you remember the ending of partial."),
                DiagramCaption: "The t in part helps you remember the ending of partial.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "face → facial     part → partial",
                KeyRuleNote: "The ending -cial often follows a vowel letter. Exceptions such as financial are worth learning as whole words.",
                ExamplePrompt: "Use a word from the part family to finish ‘The team found a ___ solution.’",
                Steps:
                [
                    new("Find the meaning", "A partial solution solves only part of the problem."),
                    new("Find the family", "Keep the letters of part, including the t."),
                    new("Write and check", "Add ial to part to make partial.")
                ],
                CommonPitfall: "The sound shul can be written cial or tial. Writing shul misses the spelling shared with the word family.",
                Questions:
                [
                    QuestionSpec.Spelling("Write the whole word ending in -cial or -tial. A fa___ expression shows how you feel.", "facial", "Face and facial belong together. The c in face is a clue."),
                    QuestionSpec.Spelling("Write the whole word. Our club organised a so___ event so neighbours could meet.", "social", "Social keeps c before ial. The letters soci also begin society."),
                    QuestionSpec.Spelling("Write the whole word. Today was a spe___ occasion for the whole family.", "special", "Special ends in cial. Keep the same c when you write especially."),
                    QuestionSpec.Spelling("Write the whole word. A par___ refund returns only some of your money.", "partial", "Partial keeps the t from part. A partial refund is part of a refund."),
                    QuestionSpec.Spelling("Write the whole word. The judge must be impar___ and treat both sides fairly.", "impartial", "Impartial is im plus partial. Keep t before ial as in part."),
                    QuestionSpec.Spelling("Write the whole word. The referee made an offi___ announcement.", "official", "Official shares the letters offic with office. Finish with ial."),
                    QuestionSpec.Spelling("Write the whole word. A residen___ street has houses where people live.", "residential", "Resident ends in t. Keep that t and add ial to spell residential."),
                    QuestionSpec.Spelling("Write the whole word. Exercise can be benefi___ to your health.", "beneficial", "Beneficial has cial at the end. Check the c after the second i."),
                    QuestionSpec.Spelling("Write the whole word. The report about the budget was finan___.", "financial", "Financial shares financ with finance. It ends in cial after n."),
                    QuestionSpec.Spelling("Write the whole word. A letter meant only for you is confiden___.", "confidential", "Confidential ends with tial. Look for dent in the middle of the word.")
                ])
        ]);
}
