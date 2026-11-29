namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_C4
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 5, Code: "Y5-C4",
        Title: "Quiz host workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Specify a fair text-matching rule",
                SpecRef: "ExaLearn · Year 5 Computing · Project rule",
                ConceptSummary: "People sometimes type spaces or use different capital letters. A marking rule can ignore those differences. Strip only the ends, then use lowercase so internal spaces in a place name are preserved. Remove outer whitespace and ignore capitalisation while preserving the text inside. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line. Inside quotation marks, · shows each space.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Quiz host test table. Remove outer whitespace and ignore capitalisation while preserving the text inside.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">“··OtTer··”</text>
                    <text x="178" y="81" fill="#182845" font-size="13">otter</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">“Red··Fox”</text>
                    <text x="178" y="115" fill="#182845" font-size="13">“red··fox”</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">owl</text>
                    <text x="178" y="149" fill="#182845" font-size="13">owl</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">TREE</text>
                    <text x="178" y="183" fill="#182845" font-size="13">tree</text>
                    </svg>
                    """,
                DiagramCaption: "Quiz host test table. Remove outer whitespace and ignore capitalisation while preserving the text inside.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Remove outer whitespace and ignore capitalisation while preserving the text inside.",
                KeyRuleNote: "Read one line and print it in lowercase with leading and trailing spaces removed. Keep internal spaces.",
                ExamplePrompt: "Write a rule card for a quiz judge. Try the same place name in capitals and with spaces at its ends. Mark which differences should be ignored and which should remain visible. Use the rule card to test your normaliser.",
                Steps:
                [
                    new("Contains outer spaces on both sides", "“··OtTer··” gives otter. Stripping the edges removes both padding spaces and lowercase normalises the letters."),
                    new("Contains two internal spaces", "“Red··Fox” gives “red··fox”. Both spaces between the words are inside the answer and are retained."),
                    new("Is already in the required form", "owl gives owl. An already lowercase word without padding is unchanged."),
                    new("Contains capitals only and no spaces", "TREE gives tree. Only the letter case changes for this input.")
                ],
                CommonPitfall: "Removing every space would turn a two-word answer into a different string.",
                Questions:
                [
                    new("What should the program print for this input? Sea Bird",
                        ["“red··fox”", "owl", "sea bird", "otter"], 2,
                        "The initial padding is removed and both capital letters become lowercase."),
                    new("What should the program print for this input? BOX",
                        ["owl", "box", "otter", "“red··fox”"], 1,
                        "Lowercase conversion affects all three letters of BOX."),
                    new("What should the program print for this input? “Green···Leaf”",
                        ["“green···leaf”", "otter", "“red··fox”", "owl"], 0,
                        "The three internal spaces remain because only the ends are stripped."),
                    new("What should the program print for this input? “··i··”",
                        ["otter", "“red··fox”", "owl", "i"], 3,
                        "After the padding is removed the existing lowercase letter remains."),
                    new("Which two answers should remain different after cleaning?",
                        ["Bee and BEE", "Cat and cat", "red fox and redfox", "OWL and owl"], 2,
                        "Deleting an internal word boundary is outside the specified rule."),
                    new("Which of the four test inputs contains outer spaces on both sides?",
                        ["TREE", "“··OtTer··”", "“Red··Fox”", "owl"], 1,
                        "Stripping the edges removes both padding spaces and lowercase normalises the letters."),
                    new("Which of the four test inputs contains two internal spaces?",
                        ["“··OtTer··”", "“Red··Fox”", "owl", "TREE"], 1,
                        "Both spaces between the words are inside the answer and are retained."),
                    new("Which of the four test inputs is already in the required form?",
                        ["“Red··Fox”", "owl", "TREE", "“··OtTer··”"], 1,
                        "An already lowercase word without padding is unchanged."),
                    new("Which of the four test inputs contains capitals only and no spaces?",
                        ["owl", "TREE", "“··OtTer··”", "“Red··Fox”"], 1,
                        "Only the letter case changes for this input."),
                    new("Why apply the same rule to the answer key?",
                        ["The key determines the player’s name.", "The key can have the same formatting variations as a response.", "Every key must be uppercase.", "A response never contains spaces."], 1,
                        "Normalising both sides makes the comparison consistent.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Separate normalisation from marking",
                SpecRef: "ExaLearn · Year 5 Computing · Project rule",
                ConceptSummary: "A marking function can normalise both strings before comparing them. Returning a result keeps the comparison separate from the printed message, so another part of the program can reuse it. Compare the two cleaned strings for equality. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line. Inside quotation marks, · shows each space.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Quiz host test table. Compare the two cleaned strings for equality.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">OWL ↵ owl</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Correct</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">pearl ↵ pears</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Retry</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">“··Oak··” ↵ Oak</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Correct</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Sea Gull ↵ Seagull</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Retry</text>
                    </svg>
                    """,
                DiagramCaption: "Quiz host test table. Compare the two cleaned strings for equality.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Compare the two cleaned strings for equality.",
                KeyRuleNote: "Read an answer key then a response, on separate lines. Ignore case and outer spaces in both. Print Correct when they match, otherwise Retry. Internal spaces count.",
                ExamplePrompt: "Create a table of answer-key and response pairs. Predict the displayed verdict before running any code. Include one pair of equally long words with different letters and one pair that differs only in case.",
                Steps:
                [
                    new("Changes only the letter case", "OWL ↵ owl gives Correct. After conversion to lowercase both values are owl."),
                    new("Changes an actual letter", "pearl ↵ pears gives Retry. The final letters differ even after both values are normalised."),
                    new("Adds spaces only around the key", "“··Oak··” ↵ Oak gives Correct. Stripping the key makes it equal to the unchanged response."),
                    new("Changes an internal word boundary", "Sea Gull ↵ Seagull gives Retry. The space between the words remains significant under the matching rule.")
                ],
                CommonPitfall: "Two words can contain the same number of characters while spelling different answers.",
                Questions:
                [
                    new("What should the program print for this input? Green Lake ↵ green lake",
                        ["Match", "Correct", "Retry", "False"], 1,
                        "The key and response differ only in case, so their cleaned strings match."),
                    new("What should the program print for this input? map ↵ mat",
                        ["Retry", "Correct", "False", "Match"], 0,
                        "The last letters differ despite equal lengths."),
                    new("What should the program print for this input? “··Star” ↵ “STAR··”",
                        ["Retry", "False", "Match", "Correct"], 3,
                        "Both strings reduce to star after case and whitespace normalisation."),
                    new("What should the program print for this input? “Sea··Bird” ↵ sea bird",
                        ["False", "Match", "Retry", "Correct"], 2,
                        "Two internal spaces remain different from one internal space."),
                    new("Which pair exposes a judge that checks only string length?",
                        ["owl and owl", "ship and shop", "bee and BEE", "fox and FOX"], 1,
                        "Two four-letter words with different letters should receive Retry."),
                    new("Which of the four test inputs changes only the letter case?",
                        ["OWL ↵ owl", "pearl ↵ pears", "“··Oak··” ↵ Oak", "Sea Gull ↵ Seagull"], 0,
                        "After conversion to lowercase both values are owl."),
                    new("Which of the four test inputs changes an actual letter?",
                        ["pearl ↵ pears", "“··Oak··” ↵ Oak", "Sea Gull ↵ Seagull", "OWL ↵ owl"], 0,
                        "The final letters differ even after both values are normalised."),
                    new("Which of the four test inputs adds spaces only around the key?",
                        ["“··Oak··” ↵ Oak", "Sea Gull ↵ Seagull", "OWL ↵ owl", "pearl ↵ pears"], 0,
                        "Stripping the key makes it equal to the unchanged response."),
                    new("Which of the four test inputs changes an internal word boundary?",
                        ["Sea Gull ↵ Seagull", "OWL ↵ owl", "pearl ↵ pears", "“··Oak··” ↵ Oak"], 0,
                        "The space between the words remains significant under the matching rule."),
                    new("Which result should the display receive from a reusable marking decision?",
                        ["Whether the responses match", "The keyboard colour", "A list of every possible word", "The number of quiz players"], 0,
                        "The comparison determines the verdict independently of how the interface phrases it.")
                ]),
            new LessonSpec(
                Code: "4.3",
                Title: "Trace a round with a score table",
                SpecRef: "ExaLearn · Year 5 Computing · Project rule",
                ConceptSummary: "Repeat the marking rule for several questions. Add a mark only for an exact match after cleaning. Comparing pairs as they arrive means the program does not have to save everyone’s answers. The denominator counts questions; the numerator counts correct responses. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Quiz host test table. The denominator counts questions; the numerator counts correct responses.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">0/0</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">1 ↵ tea ↵ ten</text>
                    <text x="178" y="115" fill="#182845" font-size="13">0/1</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">2 ↵ Red ↵ red ↵</text>
                    <text x="14" y="166" fill="#182845" font-size="13">Blue ↵ BLUE</text>
                    <text x="178" y="149" fill="#182845" font-size="13">2/2</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">2 ↵ oak ↵ ash ↵</text>
                    <text x="14" y="217" fill="#182845" font-size="13">elm ↵ ELM</text>
                    <text x="178" y="200" fill="#182845" font-size="13">1/2</text>
                    </svg>
                    """,
                DiagramCaption: "Quiz host test table. The denominator counts questions; the numerator counts correct responses.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "The denominator counts questions; the numerator counts correct responses.",
                KeyRuleNote: "Read a question count, then one key line and one response line per question. Ignore case and outer spaces. Print the score as S/N with no spaces. A zero-question round prints 0/0.",
                ExamplePrompt: "Draw columns for question number, verdict and running score. Enter three pairs of answers and update the score only after comparing each complete pair. Check both the numerator and denominator before printing the result.",
                Steps:
                [
                    new("Has no questions at all", "0 gives 0/0. The required display for an empty round is a count pair without division."),
                    new("Has just one wrong answer", "1 ↵ tea ↵ ten gives 0/1. One question was asked but the different final letter earns no mark."),
                    new("Has two correct answers", "2 ↵ Red ↵ red ↵ Blue ↵ BLUE gives 2/2. Both pairs match after normalisation so the score reaches two."),
                    new("Has an incorrect answer followed by a correct one", "2 ↵ oak ↵ ash ↵ elm ↵ ELM gives 1/2. The second pair contributes one mark after the first pair contributes none.")
                ],
                CommonPitfall: "Resetting the score inside the question loop loses earlier marks.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ x",
                        ["2/3", "0/0", "0/1", "2/2"], 0,
                        "The first two comparisons match and the third does not."),
                    new("What should the program print for this input? 2 ↵ red ↵ blue ↵ owl ↵ fox",
                        ["0/0", "0/1", "2/2", "0/2"], 3,
                        "Neither response matches, although both questions count in the denominator."),
                    new("What should the program print for this input? 1 ↵ bee ↵ “·BEE·”",
                        ["0/1", "2/2", "1/1", "0/0"], 2,
                        "The only pair matches after cleaning the response."),
                    new("What should the program print for this input? 3 ↵ A ↵ B ↵ C ↵ D ↵ E ↵ e",
                        ["2/2", "1/3", "0/0", "0/1"], 1,
                        "Only the third response earns a mark in this round."),
                    new("Why is 0/0 safe to display in this task?",
                        ["It represents two counts joined as text.", "A computer can divide zero by zero.", "It represents full marks.", "It means there was one question."], 0,
                        "Constructing a score label does not perform a division."),
                    new("Which of the four test inputs has no questions at all?",
                        ["1 ↵ tea ↵ ten", "2 ↵ Red ↵ red ↵ Blue ↵ BLUE", "2 ↵ oak ↵ ash ↵ elm ↵ ELM", "0"], 3,
                        "The required display for an empty round is a count pair without division."),
                    new("Which of the four test inputs has just one wrong answer?",
                        ["2 ↵ Red ↵ red ↵ Blue ↵ BLUE", "2 ↵ oak ↵ ash ↵ elm ↵ ELM", "0", "1 ↵ tea ↵ ten"], 3,
                        "One question was asked but the different final letter earns no mark."),
                    new("Which of the four test inputs has two correct answers?",
                        ["2 ↵ oak ↵ ash ↵ elm ↵ ELM", "0", "1 ↵ tea ↵ ten", "2 ↵ Red ↵ red ↵ Blue ↵ BLUE"], 3,
                        "Both pairs match after normalisation so the score reaches two."),
                    new("Which of the four test inputs has an incorrect answer followed by a correct one?",
                        ["0", "1 ↵ tea ↵ ten", "2 ↵ Red ↵ red ↵ Blue ↵ BLUE", "2 ↵ oak ↵ ash ↵ elm ↵ ELM"], 3,
                        "The second pair contributes one mark after the first pair contributes none."),
                    new("What should happen when an answer is wrong?",
                        ["Reset the whole score.", "Decrease the question count.", "End the round immediately.", "Leave score unchanged and move to the next pair."], 3,
                        "An incorrect answer earns no mark while the question still counts.")
                ]),
            new LessonSpec(
                Code: "4.4",
                Title: "Test the score and review list together",
                SpecRef: "ExaLearn · Year 5 Computing · Project rule",
                ConceptSummary: "A quiz report should tell the player what to revisit. Track each missed question by its one-based number as you score the round. Produce a different message when there are no mistakes to review. For every mismatch, keep its one-based question number in the original order. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Quiz host test table. For every mismatch, keep its one-based question number in the original order.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">2 ↵ a ↵ x ↵ b ↵ B</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1/2 ↵ Review 1</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">3 ↵ a ↵ a ↵ b ↵ B</text>
                    <text x="14" y="132" fill="#182845" font-size="13">↵ c ↵ z</text>
                    <text x="178" y="115" fill="#182845" font-size="13">2/3 ↵ Review 3</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">1 ↵ Elm ↵ ELM</text>
                    <text x="178" y="166" fill="#182845" font-size="13">1/1 ↵ Perfect</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">2 ↵ a ↵ q ↵ b ↵ r</text>
                    <text x="178" y="200" fill="#182845" font-size="13">0/2 ↵ Review 1 2</text>
                    </svg>
                    """,
                DiagramCaption: "Quiz host test table. For every mismatch, keep its one-based question number in the original order.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "For every mismatch, keep its one-based question number in the original order.",
                KeyRuleNote: "Read a positive question count then a key and a response per question. Ignore case and outer spaces. Print S/N on line one. On line two print Perfect or Review followed by the missed question numbers in order, separated by spaces.",
                ExamplePrompt: "Make a three-question paper quiz. Mark it twice using two different sets of responses. For each run, write the score and the exact question numbers to review. Test both outputs, including the case in which no review is needed.",
                Steps:
                [
                    new("Misses only the first question", "2 ↵ a ↵ x ↵ b ↵ B gives 1/2 ↵ Review 1. Question one is the only mismatch and question two earns the mark."),
                    new("Misses only the last question of three", "3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ z gives 2/3 ↵ Review 3. The first two responses match and the final response needs review."),
                    new("Gets every answer right", "1 ↵ Elm ↵ ELM gives 1/1 ↵ Perfect. The only answer matches so no question number belongs in a review list."),
                    new("Misses every question in a two-question round", "2 ↵ a ↵ q ↵ b ↵ r gives 0/2 ↵ Review 1 2. Both question numbers must be preserved in their original order.")
                ],
                CommonPitfall: "Listing the wrong answers themselves does not tell the pupil which numbered questions to revisit.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ a ↵ A ↵ b ↵ x ↵ c ↵ C",
                        ["1/2 ↵ Review 1", "2/3 ↵ Review 3", "1/1 ↵ Perfect", "2/3 ↵ Review 2"], 3,
                        "Only question two needs review while the other two earn marks."),
                    new("What should the program print for this input? 2 ↵ Bee ↵ Fox ↵ Jay ↵ JAY",
                        ["1/1 ↵ Perfect", "0/2 ↵ Review 1 2", "1/2 ↵ Review 1", "2/3 ↵ Review 3"], 2,
                        "The failed first comparison is recorded with number one."),
                    new("What should the program print for this input? 2 ↵ a ↵ A ↵ b ↵ B",
                        ["1/1 ↵ Perfect", "2/2 ↵ Perfect", "1/2 ↵ Review 1", "2/3 ↵ Review 3"], 1,
                        "Both comparisons match so there are no numbers to review."),
                    new("What should the program print for this input? 3 ↵ a ↵ z ↵ b ↵ z ↵ c ↵ c",
                        ["1/3 ↵ Review 1 2", "1/2 ↵ Review 1", "2/3 ↵ Review 3", "1/1 ↵ Perfect"], 0,
                        "Only the third comparison matches and the first two numbers are listed."),
                    new("What check connects the two outputs?",
                        ["The score equals the length of every answer.", "Question numbers must start at zero.", "Every round must say Perfect.", "Score plus missed count equals the number of questions."], 3,
                        "Each question belongs to exactly one of the correct and missed groups."),
                    new("Which of the four test inputs misses only the first question?",
                        ["1 ↵ Elm ↵ ELM", "2 ↵ a ↵ q ↵ b ↵ r", "2 ↵ a ↵ x ↵ b ↵ B", "3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ z"], 2,
                        "Question one is the only mismatch and question two earns the mark."),
                    new("Which of the four test inputs misses only the last question of three?",
                        ["2 ↵ a ↵ q ↵ b ↵ r", "2 ↵ a ↵ x ↵ b ↵ B", "3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ z", "1 ↵ Elm ↵ ELM"], 2,
                        "The first two responses match and the final response needs review."),
                    new("Which of the four test inputs gets every answer right?",
                        ["2 ↵ a ↵ x ↵ b ↵ B", "3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ z", "1 ↵ Elm ↵ ELM", "2 ↵ a ↵ q ↵ b ↵ r"], 2,
                        "The only answer matches so no question number belongs in a review list."),
                    new("Which of the four test inputs misses every question in a two-question round?",
                        ["3 ↵ a ↵ a ↵ b ↵ B ↵ c ↵ z", "1 ↵ Elm ↵ ELM", "2 ↵ a ↵ q ↵ b ↵ r", "2 ↵ a ↵ x ↵ b ↵ B"], 2,
                        "Both question numbers must be preserved in their original order."),
                    new("Two rounds have the same score. Why test their review lists separately?",
                        ["Both lists must be empty.", "The player name controls the score.", "They may have missed different questions.", "The score can never be repeated."], 2,
                        "A correct count alone cannot validate which questions were missed.")
                ])
        ]);
}
