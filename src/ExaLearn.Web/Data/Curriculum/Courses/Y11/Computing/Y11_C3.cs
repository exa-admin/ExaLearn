namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 11, Code: "Y11-C3",
        Title: "Text comparison tool workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Specify the first-change boundary",
                SpecRef: "ExaLearn · Year 11 Computing · Project rule",
                ConceptSummary: "A character-by-character scan can isolate a common prefix before more expensive comparison. Stop when either string ends or the characters differ. The first differing position is zero-based and can equal the shorter length. Count a prefix only while both indices exist and the characters agree. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Text comparison tool test table. Count a prefix only while both indices exist and the characters agree.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">festival ↵ fest</text>
                    <text x="178" y="81" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Map ↵ map</text>
                    <text x="178" y="115" fill="#182845" font-size="13">0</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">echo ↵ echo</text>
                    <text x="178" y="149" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">abXde ↵ abYde</text>
                    <text x="178" y="183" fill="#182845" font-size="13">2</text>
                    </svg>
                    """,
                DiagramCaption: "Text comparison tool test table. Count a prefix only while both indices exist and the characters agree.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Count a prefix only while both indices exist and the characters agree.",
                KeyRuleNote: "Read two lines of text, either possibly empty. Print the number of matching consecutive characters from the start. Compare case and spaces exactly.",
                ExamplePrompt: "Annotate two word versions left to right. Mark matching positions until the first difference or the end of a string. Include an empty line and a pair in which the shorter text is an exact prefix before implementing the scan.",
                Steps:
                [
                    new("Has one text as a proper prefix of the other", "festival ↵ fest gives 4. All four characters of the shorter word match before it ends."),
                    new("Differs immediately by case", "Map ↵ map gives 0. Case-sensitive comparison fails at the first character."),
                    new("Matches completely across equal-length versions", "echo ↵ echo gives 4. All four characters agree and both strings end together."),
                    new("Has a mismatch followed by later matching characters", "abXde ↵ abYde gives 2. The prefix stops at the differing third character despite later agreement.")
                ],
                CommonPitfall: "Counting matches after the first difference measures something other than a common prefix.",
                Questions:
                [
                    new("What should the program print for this input? stone ↵ stove",
                        ["3", "4", "0", "2"], 0,
                        "The first three positions agree and the fourth characters differ."),
                    new("What should the program print for this input? book ↵ booking",
                        ["0", "2", "5", "4"], 3,
                        "The shorter text ends after four matching positions."),
                    new("What should the program print for this input? Talk ↵ talk",
                        ["2", "5", "0", "4"], 2,
                        "The different case at the first character ends the prefix immediately."),
                    new("What should the program print for this input? abcQp ↵ abcRp",
                        ["2", "3", "4", "0"], 1,
                        "The later common p is outside the initial matching run."),
                    new("What must be checked before reading the next pair of characters?",
                        ["The index exists in both strings.", "The two strings have equal length.", "Their last letters agree.", "Both contain a space."], 0,
                        "Bounds checks prevent access past the shorter string."),
                    new("Which of the four test inputs has one text as a proper prefix of the other?",
                        ["Map ↵ map", "echo ↵ echo", "abXde ↵ abYde", "festival ↵ fest"], 3,
                        "All four characters of the shorter word match before it ends."),
                    new("Which of the four test inputs differs immediately by case?",
                        ["echo ↵ echo", "abXde ↵ abYde", "festival ↵ fest", "Map ↵ map"], 3,
                        "Case-sensitive comparison fails at the first character."),
                    new("Which of the four test inputs matches completely across equal-length versions?",
                        ["abXde ↵ abYde", "festival ↵ fest", "Map ↵ map", "echo ↵ echo"], 3,
                        "All four characters agree and both strings end together."),
                    new("Which of the four test inputs has a mismatch followed by later matching characters?",
                        ["festival ↵ fest", "Map ↵ map", "echo ↵ echo", "abXde ↵ abYde"], 3,
                        "The prefix stops at the differing third character despite later agreement."),
                    new("A four-character prefix matches and the next characters differ. What is the zero-based index of the first change?",
                        ["3", "5", "0", "4"], 3,
                        "Positions zero through three have already matched.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Separate replacement from insertion",
                SpecRef: "ExaLearn · Year 11 Computing · Project rule",
                ConceptSummary: "When two strings have equal length and insertions or deletions are forbidden, each mismatched position needs one substitution. For unequal lengths the substitution-only problem has no solution. This limitation motivates a richer edit model. A substitution changes one character and preserves the length of the string. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Text comparison tool test table. A substitution changes one character and preserves the length of the string.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">coat ↵ cost</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">ab ↵ ba</text>
                    <text x="178" y="115" fill="#182845" font-size="13">2</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">net ↵ nest</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Length mismatch</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">⟨empty⟩ ↵ ⟨empty⟩</text>
                    <text x="178" y="183" fill="#182845" font-size="13">0</text>
                    </svg>
                    """,
                DiagramCaption: "Text comparison tool test table. A substitution changes one character and preserves the length of the string.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A substitution changes one character and preserves the length of the string.",
                KeyRuleNote: "Read two text lines. Print the number of mismatched positions if their lengths agree. Otherwise print Length mismatch. Matching is case-sensitive.",
                ExamplePrompt: "Align two strings in columns and count same-position mismatches. Try a second pair formed by inserting one character at the front. Write down why a substitution-only tool cannot handle that second pair before defining its failure message.",
                Steps:
                [
                    new("Has a single substitution in the middle", "coat ↵ cost gives 1. Only the third aligned position changes from a to s."),
                    new("Changes two letters by swapping their order", "ab ↵ ba gives 2. Both aligned positions differ and the model has no swap operation."),
                    new("Has unequal lengths after an insertion", "net ↵ nest gives Length mismatch. A substitution alone cannot increase a three-character string to four."),
                    new("Compares two empty strings", "⟨empty⟩ ↵ ⟨empty⟩ gives 0. There are no aligned positions to change in the empty pair.")
                ],
                CommonPitfall: "Pairing strings with zip before checking length can hide unmatched characters at the end.",
                Questions:
                [
                    new("What should the program print for this input? lamp ↵ limp",
                        ["2", "Length mismatch", "0", "1"], 3,
                        "Only the second aligned character differs."),
                    new("What should the program print for this input? AA ↵ aa",
                        ["Length mismatch", "0", "2", "1"], 2,
                        "Each uppercase letter differs from its lowercase counterpart."),
                    new("What should the program print for this input? rain ↵ train",
                        ["0", "Length mismatch", "1", "2"], 1,
                        "An extra leading character changes length beyond substitution-only rules."),
                    new("What should the program print for this input? book ↵ book",
                        ["0", "1", "2", "Length mismatch"], 0,
                        "Every aligned position already matches its counterpart."),
                    new("Why does adding one character at the front often disturb many aligned positions?",
                        ["Every original character is deleted.", "All character comparisons become case-insensitive.", "The two strings are still the same length.", "Later characters shift by one index."], 3,
                        "A fixed-position alignment cannot compensate for an insertion."),
                    new("Which of the four test inputs has a single substitution in the middle?",
                        ["net ↵ nest", "⟨empty⟩ ↵ ⟨empty⟩", "coat ↵ cost", "ab ↵ ba"], 2,
                        "Only the third aligned position changes from a to s."),
                    new("Which of the four test inputs changes two letters by swapping their order?",
                        ["⟨empty⟩ ↵ ⟨empty⟩", "coat ↵ cost", "ab ↵ ba", "net ↵ nest"], 2,
                        "Both aligned positions differ and the model has no swap operation."),
                    new("Which of the four test inputs has unequal lengths after an insertion?",
                        ["coat ↵ cost", "ab ↵ ba", "net ↵ nest", "⟨empty⟩ ↵ ⟨empty⟩"], 2,
                        "A substitution alone cannot increase a three-character string to four."),
                    new("Which of the four test inputs compares two empty strings?",
                        ["ab ↵ ba", "net ↵ nest", "⟨empty⟩ ↵ ⟨empty⟩", "coat ↵ cost"], 2,
                        "There are no aligned positions to change in the empty pair."),
                    new("For two equal-length texts under substitution-only rules, why is mismatch count minimal?",
                        ["The longest prefix always equals the full text.", "Substitutions can fix two places at once.", "Each mismatch needs one change and each change fixes one position.", "The words share a dictionary entry."], 2,
                        "There is both a lower bound of one change per mismatch and a construction attaining it.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Trace one row of the edit table",
                SpecRef: "ExaLearn · Year 11 Computing · Project rule",
                ConceptSummary: "A distance table compares prefixes. Extending the source by one character creates a new row. Each cell chooses the cheapest of deleting that character, inserting the target character, or matching/substituting the two characters. Build left to right so the new left neighbour already exists. A cell uses the minimum of top + 1, left + 1, and diagonal + match or substitution cost. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Text comparison tool test table. A cell uses the minimum of top + 1, left + 1, and diagonal + match or substitution cost.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">xy ↵ 0 1 2 ↵ x</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1 0 1</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">xy ↵ 1 0 1 ↵ y</text>
                    <text x="178" y="115" fill="#182845" font-size="13">2 1 0</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">⟨empty⟩ ↵ 1 ↵ z</text>
                    <text x="178" y="149" fill="#182845" font-size="13">2</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">a ↵ 0 1 ↵ b</text>
                    <text x="178" y="183" fill="#182845" font-size="13">1 1</text>
                    </svg>
                    """,
                DiagramCaption: "Text comparison tool test table. A cell uses the minimum of top + 1, left + 1, and diagonal + match or substitution cost.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A cell uses the minimum of top + 1, left + 1, and diagonal + match or substitution cost.",
                KeyRuleNote: "Read a target word (possibly empty), a row of space-separated distances for every target prefix including the empty prefix, and one new source character. Print the next row. Its first value is previous[0]+1; use unit insertion, deletion and substitution costs.",
                ExamplePrompt: "Draw the previous row of a prefix-distance table and add a blank row beneath it. Mark the top, left and diagonal predecessor for one cell. Fill from left to right, including the empty-target column, and explain the operation represented by the minimum.",
                Steps:
                [
                    new("Extends an empty source with the first target character", "xy ↵ 0 1 2 ↵ x gives 1 0 1. After adding x, the prefix x matches at zero cost and xy needs one insertion."),
                    new("Extends an exact one-character match into a two-character match", "xy ↵ 1 0 1 ↵ y gives 2 1 0. The diagonal match for y turns the final cell into zero."),
                    new("Uses an empty target with an existing source length of one", "⟨empty⟩ ↵ 1 ↵ z gives 2. Two source characters need two deletions to reach the empty target."),
                    new("Adds a mismatching first source character against a one-letter target", "a ↵ 0 1 ↵ b gives 1 1. Transforming b into a needs one substitution while transforming b into empty needs one deletion.")
                ],
                CommonPitfall: "Reusing the old left neighbour instead of the newly calculated left cell gives an incorrect insertion candidate.",
                Questions:
                [
                    new("What should the program print for this input? be ↵ 0 1 2 ↵ b",
                        ["2", "1 1", "1 0 1", "2 1 0"], 2,
                        "Matching the first target letter costs zero, then inserting e costs one."),
                    new("What should the program print for this input? be ↵ 1 0 1 ↵ e",
                        ["1 1", "2 1 0", "1 0 1", "2"], 1,
                        "Adding e completes be so the last cell falls to zero."),
                    new("What should the program print for this input? q ↵ 0 1 ↵ p",
                        ["1 1", "1 0 1", "2 1 0", "2"], 0,
                        "The new source p is one deletion from empty or one substitution from q."),
                    new("What should the program print for this input? ⟨empty⟩ ↵ 3 ↵ p",
                        ["1 0 1", "2 1 0", "2", "4"], 3,
                        "One more source character raises the deletion-only cost from three to four."),
                    new("Which entry must already be calculated in the new row?",
                        ["Every cell to the right.", "Only the final output.", "The cell immediately to the left.", "The next row’s final cell."], 2,
                        "The insertion candidate depends on the new row’s left neighbour."),
                    new("Which of the four test inputs extends an empty source with the first target character?",
                        ["a ↵ 0 1 ↵ b", "xy ↵ 0 1 2 ↵ x", "xy ↵ 1 0 1 ↵ y", "⟨empty⟩ ↵ 1 ↵ z"], 1,
                        "After adding x, the prefix x matches at zero cost and xy needs one insertion."),
                    new("Which of the four test inputs extends an exact one-character match into a two-character match?",
                        ["xy ↵ 0 1 2 ↵ x", "xy ↵ 1 0 1 ↵ y", "⟨empty⟩ ↵ 1 ↵ z", "a ↵ 0 1 ↵ b"], 1,
                        "The diagonal match for y turns the final cell into zero."),
                    new("Which of the four test inputs uses an empty target with an existing source length of one?",
                        ["xy ↵ 1 0 1 ↵ y", "⟨empty⟩ ↵ 1 ↵ z", "a ↵ 0 1 ↵ b", "xy ↵ 0 1 2 ↵ x"], 1,
                        "Two source characters need two deletions to reach the empty target."),
                    new("Which of the four test inputs adds a mismatching first source character against a one-letter target?",
                        ["⟨empty⟩ ↵ 1 ↵ z", "a ↵ 0 1 ↵ b", "xy ↵ 0 1 2 ↵ x", "xy ↵ 1 0 1 ↵ y"], 1,
                        "Transforming b into a needs one substitution while transforming b into empty needs one deletion."),
                    new("Why does an equal-character diagonal add zero?",
                        ["The prefixes must both be empty.", "The last character can be retained.", "A deletion has zero cost.", "Every operation costs zero."], 1,
                        "A character match extends the earlier transformation without requiring an edit.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Validate a minimum-edit tool",
                SpecRef: "ExaLearn · Year 11 Computing · Project rule",
                ConceptSummary: "Repeating the one-row update handles different lengths and shifted text. Initialise the cost of building each target prefix from an empty source. Keep only the previous and current row, then read the final cell after processing the entire source. The last cell after the final source character gives the minimum unit edit count. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Text comparison tool test table. The last cell after the final source character gives the minimum unit edit count.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">⟨empty⟩ ↵ elm</text>
                    <text x="178" y="81" fill="#182845" font-size="13">3</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">fern ↵ ⟨empty⟩</text>
                    <text x="178" y="115" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">pool ↵ pool</text>
                    <text x="178" y="149" fill="#182845" font-size="13">0</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">abc ↵ bcd</text>
                    <text x="178" y="183" fill="#182845" font-size="13">2</text>
                    </svg>
                    """,
                DiagramCaption: "Text comparison tool test table. The last cell after the final source character gives the minimum unit edit count.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "The last cell after the final source character gives the minimum unit edit count.",
                KeyRuleNote: "Read two text lines of at most 30 characters, including possibly empty lines. Print the minimum number of single-character insertions, deletions and substitutions to turn the first into the second. Each costs one. Matching costs zero; transposition is not a single edit.",
                ExamplePrompt: "Create a test suite that separates insertion, deletion, substitution and mixtures of edits. Hand-trace a small two-dimensional table, then compare it with the program that retains only two rows. Explain which result the smaller representation can still recover.",
                Steps:
                [
                    new("Needs only insertions from an empty source", "⟨empty⟩ ↵ elm gives 3. Producing three target characters from empty requires three insertions."),
                    new("Needs only deletions to reach an empty target", "fern ↵ ⟨empty⟩ gives 4. All four source characters must be deleted when the target is empty."),
                    new("Has equal strings with repeated characters", "pool ↵ pool gives 0. Every position matches and no edit is required."),
                    new("Changes a word by deleting one leading character and appending another", "abc ↵ bcd gives 2. Deleting a and inserting d preserves the shared bc subsequence at cost two.")
                ],
                CommonPitfall: "Treating two swapped characters as one operation answers a different problem from unit insertion, deletion and substitution.",
                Questions:
                [
                    new("What should the program print for this input? plane ↵ plan",
                        ["0", "1", "3", "4"], 1,
                        "Deleting the last letter is sufficient and the length difference requires at least one edit."),
                    new("What should the program print for this input? gum ↵ mug",
                        ["2", "3", "4", "0"], 0,
                        "Two substitutions change the end letters while the central u stays in place."),
                    new("What should the program print for this input? ⟨empty⟩ ↵ ox",
                        ["3", "4", "0", "2"], 3,
                        "Two insertions are needed to build the two-character target from empty."),
                    new("What should the program print for this input? green ↵ green",
                        ["4", "2", "0", "3"], 2,
                        "Identical strings require no insertion, deletion or substitution."),
                    new("What is lost when all earlier rows are discarded?",
                        ["The target string length.", "The stored table needed for straightforward backtracking of an edit script.", "The final distance itself.", "The ability to compare empty strings."], 1,
                        "Two rows retain costs for the next update but do not preserve every past decision."),
                    new("Which of the four test inputs needs only insertions from an empty source?",
                        ["⟨empty⟩ ↵ elm", "fern ↵ ⟨empty⟩", "pool ↵ pool", "abc ↵ bcd"], 0,
                        "Producing three target characters from empty requires three insertions."),
                    new("Which of the four test inputs needs only deletions to reach an empty target?",
                        ["fern ↵ ⟨empty⟩", "pool ↵ pool", "abc ↵ bcd", "⟨empty⟩ ↵ elm"], 0,
                        "All four source characters must be deleted when the target is empty."),
                    new("Which of the four test inputs has equal strings with repeated characters?",
                        ["pool ↵ pool", "abc ↵ bcd", "⟨empty⟩ ↵ elm", "fern ↵ ⟨empty⟩"], 0,
                        "Every position matches and no edit is required."),
                    new("Which of the four test inputs changes a word by deleting one leading character and appending another?",
                        ["abc ↵ bcd", "⟨empty⟩ ↵ elm", "fern ↵ ⟨empty⟩", "pool ↵ pool"], 0,
                        "Deleting a and inserting d preserves the shared bc subsequence at cost two."),
                    new("Which lower bound holds for this edit distance?",
                        ["The absolute difference in text lengths.", "Always the length of the longer text.", "Always the number of matching characters.", "Always the sum of the lengths."], 0,
                        "At least that many insertions or deletions are needed to reconcile unequal lengths.")
                ])
        ]);
}
