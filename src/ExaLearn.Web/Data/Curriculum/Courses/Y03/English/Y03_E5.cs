namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_E5
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 3, Code: "Y3-E5",
        Title: "Spelling workshop", DisplayOrder: 5,
        Lessons:
        [
            new LessonSpec(
                Code: "5.1",
                Title: "Adding -ing to action words",
                SpecRef: "English · Year 3 · Spelling",
                ConceptSummary: "Picture a rabbit hopping past the gate. Start with hop and say its short vowel aloud. Hop has one syllable and ends in one vowel letter followed by one consonant. Double the p before adding -ing.\n\nOther words change differently. If a word ends in a silent e, like make, drop the e first. With a word like rain, the two vowel letters stay together and you can add -ing straight away.",
                DiagramSvg: SpellingDiagram.WordParts("hop", "-ing", "hopping", "Hop gains a second p before the ending -ing."),
                DiagramCaption: "Hop gains a second p before the ending -ing.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "hop → hopping     make → making     rain → raining",
                KeyRuleNote: "Check the end of the starting word before you add the ending.",
                ExamplePrompt: "A rabbit likes to hop. Finish the sentence ‘The rabbit is ___ past the gate.’",
                Steps:
                [
                    new("Find the starting word", "hop"),
                    new("Look at the ending", "One short vowel, o, is followed by one consonant, p."),
                    new("Add the ending", "Double the p and add -ing to make hopping.")
                ],
                CommonPitfall: "A single p changes the word. Hoping comes from hope. Hopping comes from hop.",
                Questions:
                [
                    QuestionSpec.Spelling("Use jump. The frog is ___ into the pond.", "jumping", "Jump ends in two consonants, m and p. Add -ing directly."),
                    QuestionSpec.Spelling("Use look. Nina is ___ under the bed.", "looking", "Look already has two vowel letters together. Keep oo and add -ing."),
                    QuestionSpec.Spelling("Use help. A friend is ___ me carry the bags.", "helping", "Help ends in two consonants, l and p. Keep them both and add -ing."),
                    QuestionSpec.Spelling("Use clap. The audience is ___ along.", "clapping", "Clap has a short a and ends in one p. Double the p before -ing."),
                    QuestionSpec.Spelling("Use run. The dog is ___ after the ball.", "running", "Run has a short u followed by one n. Write two n letters before -ing."),
                    QuestionSpec.Spelling("Use sit. The owl is ___ on the gate.", "sitting", "Sit has one short vowel before its final t. Double the t before -ing."),
                    QuestionSpec.Spelling("Use skip. We are ___ over a rope.", "skipping", "Skip ends in a short i and one p. The middle of skipping has pp."),
                    QuestionSpec.Spelling("Use smile. Dad is ___ for the photo.", "smiling", "Take the silent e off smile before you add the ending -ing."),
                    QuestionSpec.Spelling("Use ride. Leo is ___ his bike.", "riding", "Ride ends in a silent e. Remove the e and add -ing to make riding."),
                    QuestionSpec.Spelling("Use hope. We are ___ the clouds will clear.", "hoping", "Hope loses its silent e. One p keeps hoping different from hopping.")
                ]),
            new LessonSpec(
                Code: "5.2",
                Title: "Remembering tricky everyday words",
                SpecRef: "English · Year 3 · Spelling",
                ConceptSummary: "Say the word because. It is easy to miss a vowel when you write it from memory. Look at the letters in two pieces, be and cause. Cover the word, write both pieces together, then uncover it and check each letter.\n\nTry the same trick with other familiar words. Find the part that is easy to forget, such as the i in fruit. Say the whole word again after you write it.",
                DiagramSvg: SpellingDiagram.WordParts("be", "cause", "because", "The two chunks be and cause help you remember the vowels in because."),
                DiagramCaption: "The two chunks be and cause help you remember the vowels in because.",
                KeyRuleLabel: "Spelling pattern",
                KeyRuleFormula: "Look, cover, write, check.",
                KeyRuleNote: "Look for the small part you missed and try the whole word again.",
                ExamplePrompt: "Which word gives a reason in ‘I wore boots ___ the path was muddy’? It starts with b.",
                Steps:
                [
                    new("Say it", "We say because to give a reason."),
                    new("Look and cover", "Find be and cause, then hide both parts."),
                    new("Write and check", "Write because. Uncover it and check the order a, u after the c.")
                ],
                CommonPitfall: "Your voice can hide a letter. Say the word naturally, then look at the written chunks to find every letter.",
                Questions:
                [
                    QuestionSpec.Spelling("Write the whole word. An a__le is a crunchy fruit that grows on a tree.", "apple", "Apple has two p letters between the a and the l."),
                    QuestionSpec.Spelling("Fill in the missing letters and write the word. A fr__nd is someone you like and trust.", "friend", "Look for the chunk end. The letters before it are f, r and i."),
                    QuestionSpec.Spelling("Write the whole word. Grapes and pears are types of fr__t.", "fruit", "The middle of fruit has u followed by i, even though you hear one vowel sound."),
                    QuestionSpec.Spelling("Finish sch__l. This is the place where you go for lessons.", "school", "Use sch for the first three letters and oo before the final l."),
                    QuestionSpec.Spelling("Finish the word in ‘Wash your hands with w_t_r.’", "water", "Put a after the w and e between the t and r to write water."),
                    QuestionSpec.Spelling("Write the whole word. The number after seven is e___t.", "eight", "The number eight starts with the four-letter chunk eigh."),
                    QuestionSpec.Spelling("Write the whole word. Something lovely to look at can be called b__utiful.", "beautiful", "Beautiful starts with beau. Check that the e comes before the a and u."),
                    QuestionSpec.Spelling("Finish the word in ‘I would like to go there ag__n.’", "again", "The second part of again is gain. Keep the a before the i."),
                    QuestionSpec.Spelling("Write the whole word. Two halves of an apple make one wh_le apple.", "whole", "Whole means all of something. It starts with a silent w before h."),
                    QuestionSpec.Spelling("Finish the word in ‘We saw lots of pe__le at the fair.’", "people", "People starts with peo and ends with ple. Keep the o after the e.")
                ])
        ]);
}
