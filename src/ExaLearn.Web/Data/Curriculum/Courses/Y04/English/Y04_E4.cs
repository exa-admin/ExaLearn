namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_E4
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 4, Code: "Y4-E4",
        Title: "Spelling workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Spelling words that sound alike",
                SpecRef: "English · Year 4 · Spelling",
                ConceptSummary: "Read this sentence aloud. The bike needs a new brake. Break and brake sound alike, so listening alone cannot tell you which letters to write. Picture the part that slows down a wheel. The spelling for that part is brake.\n\nRead the whole sentence before you fill a gap. Look for a clue that tells you what the word means. Try your spelling in the sentence and check the meaning again.",
                DiagramSvg: SpellingDiagram.WordParts("bike part", "slows a wheel", "brake", "The bike part that slows a wheel is a brake."),
                DiagramCaption: "The bike part that slows a wheel is a brake.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "Read the sentence, find the meaning, then spell the word.",
                KeyRuleNote: "A word that sounds right may have a different meaning.",
                ExamplePrompt: "The bike mechanic fixed the front ___. The missing word sounds like break.",
                Steps:
                [
                    new("Picture the scene", "The mechanic is fixing the part of the bike that slows it down."),
                    new("Choose the meaning", "A brake slows a wheel. A break can be a pause."),
                    new("Write and check", "The mechanic fixed the front brake.")
                ],
                CommonPitfall: "A sound can fit two words. Check what the speaker means before you choose the letters.",
                Questions:
                [
                    QuestionSpec.Spelling("The missing word sounds like see. Our boat floated on the open ___.", "sea", "Sea is the water a boat sails on. The word ends in ea."),
                    QuestionSpec.Spelling("The missing word sounds like pear. I bought a ___ of socks.", "pair", "A pair is a set of two. Write ai in the middle of the word."),
                    QuestionSpec.Spelling("The missing word sounds like blew. The sky was bright ___.", "blue", "The colour blue ends in ue. Blew describes what the wind did."),
                    QuestionSpec.Spelling("The missing word sounds like flour. A bee landed on the yellow ___.", "flower", "A petal belongs to a flower. Flower ends with the letters wer."),
                    QuestionSpec.Spelling("The missing word sounds like hear. Come and stand ___ beside me.", "here", "Here names a place close to the speaker. It ends in ere."),
                    QuestionSpec.Spelling("The missing word sounds like piece. After the noisy game, we enjoyed some ___ and quiet.", "peace", "Peace means calm. Use ea after p and finish with ce."),
                    QuestionSpec.Spelling("The missing word sounds like tale. The puppy wagged its ___.", "tail", "An animal has a tail. Use ai for the vowel sound in this word."),
                    QuestionSpec.Spelling("The missing word sounds like mail. The zoo has one ___ lion and two lionesses.", "male", "Male describes the lion in this sentence. The final e goes after the l."),
                    QuestionSpec.Spelling("The missing word sounds like grate. The author wrote a ___ story that everyone loved.", "great", "Great describes something very good. Keep ea in the middle."),
                    QuestionSpec.Spelling("The missing word sounds like knot. The little torch did ___ work in the dark.", "not", "Not makes the sentence negative. The spelling has three letters.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Joining prefixes to root words",
                SpecRef: "English · Year 4 · Spelling",
                ConceptSummary: "A prefix is a piece that goes before a word. To wrap a parcel again is to rewrap it. Write re, then wrap. The silent w stays in place because it belongs to the root word.\n\nTry un- to reverse an action, dis- for an opposite, and mis- when something goes wrong. Keep both parts complete, even when the last letter of the prefix meets the same letter at the start of the root.",
                DiagramSvg: SpellingDiagram.WordParts("re", "wrap", "rewrap", "The prefix re joins wrap. The silent w stays in rewrap."),
                DiagramCaption: "The prefix re joins wrap. The silent w stays in rewrap.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "Write the prefix and keep the root word whole.",
                KeyRuleNote: "Read the meaning back to check that the prefix fits.",
                ExamplePrompt: "Write a single word that means ‘wrap again’.",
                Steps:
                [
                    new("Start with the action", "The root word is wrap, with a silent w."),
                    new("Show it happens again", "The prefix for again is re-."),
                    new("Join and check", "re + wrap makes rewrap. Check the w after re.")
                ],
                CommonPitfall: "In misspell there are two s letters at the join. One ends mis- and one starts spell.",
                Questions:
                [
                    QuestionSpec.Spelling("Use re- and fill. Please ___ my empty bottle.", "refill", "Join re to fill. Keep both l letters at the end of fill."),
                    QuestionSpec.Spelling("Use un- and lock. Turn the key to ___ the door.", "unlock", "Join un to lock. The ck at the end of lock stays together."),
                    QuestionSpec.Spelling("Use dis- and agree. Two friends can ___ politely.", "disagree", "Join dis to agree. The two e letters still end the word."),
                    QuestionSpec.Spelling("Use mis- and read. I might ___ a sign in small print.", "misread", "Join mis to read. The ea in the root stays together."),
                    QuestionSpec.Spelling("Use re- and build. We will ___ the wall after the storm.", "rebuild", "Join re to build. The root word keeps ui in the middle."),
                    QuestionSpec.Spelling("Use un- and tie. Please ___ the knot in my lace.", "untie", "Join un to tie. Keep the letters i and e in that order."),
                    QuestionSpec.Spelling("Use dis- and appear. The rabbit will ___ behind the curtain.", "disappear", "Dis ends in one s. Keep both p letters from appear."),
                    QuestionSpec.Spelling("Use mis- and place. If I ___ my ticket, I will have to look for it.", "misplace", "Mis joins the whole word place, including its final e."),
                    QuestionSpec.Spelling("Use un- and necessary. A scarf is ___ on this hot day.", "unnecessary", "The n at the end of un meets the n at the start of necessary."),
                    QuestionSpec.Spelling("Use mis- and spell. Check twice so you do not ___ a name.", "misspell", "The s at the end of mis meets the s at the start of spell.")
                ])
        ]);
}
