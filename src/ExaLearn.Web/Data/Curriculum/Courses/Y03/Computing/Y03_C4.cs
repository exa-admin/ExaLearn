namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_C4
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 3, Code: "Y3-C4",
        Title: "Pattern postcard workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Design a repeatable tile",
                SpecRef: "ExaLearn · Year 3 Computing · Project rule",
                ConceptSummary: "Multiplying a string by a whole number repeats it. A two-character pattern repeats as a pair. Try changing the characters and the count separately so you can see which part each input controls. Repeat every character in the tile as a group. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Pattern postcard test table. Repeat every character in the tile as a group.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">ab ↵ 2</text>
                    <text x="178" y="81" fill="#182845" font-size="13">abab</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">xy ↵ 1</text>
                    <text x="178" y="115" fill="#182845" font-size="13">xy</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Q ↵ 0</text>
                    <text x="178" y="149" fill="#182845" font-size="13">⟨empty⟩</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">+ ↵ 4</text>
                    <text x="178" y="183" fill="#182845" font-size="13">++++</text>
                    </svg>
                    """,
                DiagramCaption: "Pattern postcard test table. Repeat every character in the tile as a group.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Repeat every character in the tile as a group.",
                KeyRuleNote: "Read a pattern, then a whole number from 0 to 8. Print that many copies of the entire pattern on one line.",
                ExamplePrompt: "Draw a small tile on squared paper. Copy it twice, then five times without changing the tile itself. Write down the two inputs a printer needs and predict the four strips before building the printer in Code Lab.",
                Steps:
                [
                    new("Repeats a two-letter tile twice", "ab ↵ 2 gives abab. Both complete copies of ab must appear in the original order."),
                    new("Prints one copy without alteration", "xy ↵ 1 gives xy. One repetition preserves the entire original tile."),
                    new("Requests zero copies", "Q ↵ 0 gives ⟨empty⟩. Zero copies leave the printed line empty."),
                    new("Repeats a single symbol four times", "+ ↵ 4 gives ++++. The tile contains one plus sign and is used four times.")
                ],
                CommonPitfall: "A two-character tile repeated three times produces six characters, not three.",
                Questions:
                [
                    new("What should the program print for this input? +- ↵ 3",
                        ["+-+-+-", "abab", "xy", "⟨empty⟩"], 0,
                        "Three copies of the two-symbol tile contain six symbols in alternating order."),
                    new("What should the program print for this input? hey ↵ 2",
                        ["abab", "xy", "⟨empty⟩", "heyhey"], 3,
                        "The whole three-letter word repeats twice without a separator."),
                    new("What should the program print for this input? z ↵ 5",
                        ["xy", "⟨empty⟩", "zzzzz", "abab"], 2,
                        "Five copies of a single letter form a five-letter strip."),
                    new("What should the program print for this input? go ↵ 0",
                        ["++++", "⟨empty⟩", "abab", "xy"], 1,
                        "No copies of go remain when the repeat count is zero."),
                    new("Which pair of inputs changes the length while keeping the tile fixed?",
                        ["ab with 2, then ab with 3", "ab with 2, then cd with 2", "ab with 2, then a with 4", "ab with 2, then xy with 2"], 0,
                        "Only the repeat count changes in the first pair."),
                    new("Which of the four test inputs repeats a two-letter tile twice?",
                        ["xy ↵ 1", "Q ↵ 0", "+ ↵ 4", "ab ↵ 2"], 3,
                        "Both complete copies of ab must appear in the original order."),
                    new("Which of the four test inputs prints one copy without alteration?",
                        ["Q ↵ 0", "+ ↵ 4", "ab ↵ 2", "xy ↵ 1"], 3,
                        "One repetition preserves the entire original tile."),
                    new("Which of the four test inputs requests zero copies?",
                        ["+ ↵ 4", "ab ↵ 2", "xy ↵ 1", "Q ↵ 0"], 3,
                        "Zero copies leave the printed line empty."),
                    new("Which of the four test inputs repeats a single symbol four times?",
                        ["ab ↵ 2", "xy ↵ 1", "Q ↵ 0", "+ ↵ 4"], 3,
                        "The tile contains one plus sign and is used four times."),
                    new("Why keep the tile in a variable?",
                        ["A variable makes every strip the same length.", "Tiles cannot contain letters.", "A variable removes the need for a count.", "The same instructions can print different designs."], 3,
                        "Using an input value lets the printer work with more than one tile.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Make an underline fit the message",
                SpecRef: "ExaLearn · Year 3 Computing · Project rule",
                ConceptSummary: "A border can fit a message automatically. len counts characters including spaces. Save the message before measuring it so you can also print it unchanged. The underline length equals the character count of the original message. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Pattern postcard test table. The underline length equals the character count of the original message.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">A B</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A B ↵ ===</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Z</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Z ↵ =</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Hey!</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Hey! ↵ ====</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">River</text>
                    <text x="178" y="183" fill="#182845" font-size="13">River ↵ =====</text>
                    </svg>
                    """,
                DiagramCaption: "Pattern postcard test table. The underline length equals the character count of the original message.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "The underline length equals the character count of the original message.",
                KeyRuleNote: "Read one non-empty greeting. Print it unchanged and then print one = character per character in the greeting on a second line.",
                ExamplePrompt: "Write a greeting on squared paper with one character in each square, including spaces. Draw a mark underneath every occupied square. Test a one-letter greeting and a greeting containing a space before implementing the underline.",
                Steps:
                [
                    new("Contains a space between two letters", "A B gives A B ↵ ===. The space fills a square just like either letter."),
                    new("Is a single-character message", "Z gives Z ↵ =. One character needs exactly one underline mark."),
                    new("Contains punctuation as its final character", "Hey! gives Hey! ↵ ====. The exclamation mark contributes one of the four characters."),
                    new("Uses five letters with no spaces", "River gives River ↵ =====. The five letters need five underline marks.")
                ],
                CommonPitfall: "Counting only letters shortens the underline when a greeting contains a space.",
                Questions:
                [
                    new("What should the program print for this input? Bye",
                        ["A B ↵ ===", "Z ↵ =", "Hey! ↵ ====", "Bye ↵ ==="], 3,
                        "Three letters require three marks on the second line."),
                    new("What should the program print for this input? Hi Al",
                        ["Z ↵ =", "Hey! ↵ ====", "Hi Al ↵ =====", "A B ↵ ==="], 2,
                        "The greeting contains two letters, a space and two more letters."),
                    new("What should the program print for this input? OK?",
                        ["Hey! ↵ ====", "OK? ↵ ===", "A B ↵ ===", "Z ↵ ="], 1,
                        "The question mark is included when measuring all three characters."),
                    new("What should the program print for this input? Panda",
                        ["Panda ↵ =====", "A B ↵ ===", "Z ↵ =", "Hey! ↵ ===="], 0,
                        "Five letters produce a second line of five equals signs."),
                    new("Which design would work for a message you have never seen?",
                        ["Always draw five marks.", "Use only the first letter.", "Remove all spaces first.", "Measure the message at run time."], 3,
                        "Run-time measurement adapts to the actual message."),
                    new("Which of the four test inputs contains a space between two letters?",
                        ["Hey!", "River", "A B", "Z"], 2,
                        "The space fills a square just like either letter."),
                    new("Which of the four test inputs is a single-character message?",
                        ["River", "A B", "Z", "Hey!"], 2,
                        "One character needs exactly one underline mark."),
                    new("Which of the four test inputs contains punctuation as its final character?",
                        ["A B", "Z", "Hey!", "River"], 2,
                        "The exclamation mark contributes one of the four characters."),
                    new("Which of the four test inputs uses five letters with no spaces?",
                        ["Z", "Hey!", "River", "A B"], 2,
                        "The five letters need five underline marks."),
                    new("A message has two letters and two internal spaces. How many marks are needed?",
                        ["3", "5", "4", "2"], 2,
                        "Both spaces and both letters occupy character positions.")
                ]),
            new LessonSpec(
                Code: "4.3",
                Title: "Sketch a frame with equal-width edges",
                SpecRef: "ExaLearn · Year 3 Computing · Project rule",
                ConceptSummary: "Side borders add two characters to a line. Build the middle line first and measure that finished line. You can reuse the same edge above and below, so both edges stay the same length. Frame width equals message length plus the two side bars. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Pattern postcard test table. Frame width equals message length plus the two side bars.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Q</text>
                    <text x="178" y="81" fill="#182845" font-size="13">### ↵ |Q| ↵ ###</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Go</text>
                    <text x="178" y="115" fill="#182845" font-size="13">#### ↵ |Go| ↵ ####</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">I go</text>
                    <text x="178" y="149" fill="#182845" font-size="13">###### ↵ |I go| ↵ ######</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Hazel</text>
                    <text x="178" y="183" fill="#182845" font-size="13">####### ↵ |Hazel| ↵ #######</text>
                    </svg>
                    """,
                DiagramCaption: "Pattern postcard test table. Frame width equals message length plus the two side bars.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Frame width equals message length plus the two side bars.",
                KeyRuleNote: "Read one non-empty word or message. Print a row of # characters, then |message|, then the same row of #. Each line must have the same width.",
                ExamplePrompt: "Make a three-row layout on paper. Put a vertical bar on each side of a word in the middle row. Mark the width of that whole row before drawing the top and bottom borders. Try the same plan with a longer message.",
                Steps:
                [
                    new("Frames just one letter", "Q gives ### ↵ |Q| ↵ ###. One letter and its two side bars need three border marks."),
                    new("Frames a pair of letters", "Go gives #### ↵ |Go| ↵ ####. Two letters and two side bars give a four-character middle line."),
                    new("Includes an internal space", "I go gives ###### ↵ |I go| ↵ ######. The four-character message plus the two bars needs six marks."),
                    new("Frames a five-letter name", "Hazel gives ####### ↵ |Hazel| ↵ #######. Five letters require a seven-character edge after the two bars are added.")
                ],
                CommonPitfall: "Using only the width of the word makes each horizontal edge two characters too short.",
                Questions:
                [
                    new("What should the program print for this input? Up!",
                        ["#### ↵ |Go| ↵ ####", "###### ↵ |I go| ↵ ######", "##### ↵ |Up!| ↵ #####", "### ↵ |Q| ↵ ###"], 2,
                        "Three message characters and two side bars require five border marks."),
                    new("What should the program print for this input? A to B",
                        ["###### ↵ |I go| ↵ ######", "######## ↵ |A to B| ↵ ########", "### ↵ |Q| ↵ ###", "#### ↵ |Go| ↵ ####"], 1,
                        "The six-character message includes both spaces before the side bars are added."),
                    new("What should the program print for this input? Me",
                        ["#### ↵ |Me| ↵ ####", "### ↵ |Q| ↵ ###", "#### ↵ |Go| ↵ ####", "###### ↵ |I go| ↵ ######"], 0,
                        "A two-letter middle needs four marks on each horizontal edge."),
                    new("What should the program print for this input? H",
                        ["### ↵ |Q| ↵ ###", "#### ↵ |Go| ↵ ####", "###### ↵ |I go| ↵ ######", "### ↵ |H| ↵ ###"], 3,
                        "A single letter still needs both of the side bars."),
                    new("Which check catches a missing side bar?",
                        ["Check only the first letter.", "Look only at the top edge.", "Compare the middle-row length with both edge lengths.", "Count only the lines."], 2,
                        "A missing bar changes the middle width while the frame should have equal line lengths."),
                    new("Which of the four test inputs frames just one letter?",
                        ["Hazel", "Q", "Go", "I go"], 1,
                        "One letter and its two side bars need three border marks."),
                    new("Which of the four test inputs frames a pair of letters?",
                        ["Q", "Go", "I go", "Hazel"], 1,
                        "Two letters and two side bars give a four-character middle line."),
                    new("Which of the four test inputs includes an internal space?",
                        ["Go", "I go", "Hazel", "Q"], 1,
                        "The four-character message plus the two bars needs six marks."),
                    new("Which of the four test inputs frames a five-letter name?",
                        ["I go", "Hazel", "Q", "Go"], 1,
                        "Five letters require a seven-character edge after the two bars are added."),
                    new("Where can the same calculated value be reused?",
                        ["The font size", "The top and bottom borders", "The two input names", "Each message character"], 1,
                        "Both horizontal borders have identical contents and width.")
                ]),
            new LessonSpec(
                Code: "4.4",
                Title: "Test a personalised postcard",
                SpecRef: "ExaLearn · Year 3 Computing · Project rule",
                ConceptSummary: "A reusable design can change its greeting and decoration together. Build the full personalised line first. Its length sets the width of the decorative edge for any recipient. Measure the completed greeting and reuse its border above and below. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Pattern postcard test table. Measure the completed greeting and reuse its border above and below.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Q ↵ Max ↵ +</text>
                    <text x="178" y="81" fill="#182845" font-size="13">+++++ ↵ Hi Q! ↵ +++++ ↵ From Max</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">A B ↵ Bo ↵ *</text>
                    <text x="178" y="115" fill="#182845" font-size="13">******* ↵ Hi A B! ↵ ******* ↵ From Bo</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Jo ↵ Jo ↵ #</text>
                    <text x="178" y="149" fill="#182845" font-size="13">###### ↵ Hi Jo! ↵ ###### ↵ From Jo</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">May ↵ Elizabeth ↵</text>
                    <text x="14" y="200" fill="#182845" font-size="13">=</text>
                    <text x="178" y="183" fill="#182845" font-size="13">======= ↵ Hi May! ↵ ======= ↵ From</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Elizabeth</text>
                    </svg>
                    """,
                DiagramCaption: "Pattern postcard test table. Measure the completed greeting and reuse its border above and below.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Measure the completed greeting and reuse its border above and below.",
                KeyRuleNote: "Read a recipient, a sender and one decoration character on separate lines. Print a border, then Hi RECIPIENT!, the same border again, and From SENDER. Make the borders as wide as the greeting.",
                ExamplePrompt: "Design a postcard for two classmates with different length names. Predict the greeting, the decorative border and the signature before printing either card. Ask a partner to check all four lines against the specification.",
                Steps:
                [
                    new("Uses the shortest recipient name here", "Q ↵ Max ↵ + gives +++++ ↵ Hi Q! ↵ +++++ ↵ From Max. Hi, the space, the name and the exclamation mark together occupy five characters."),
                    new("Uses a recipient with an internal space", "A B ↵ Bo ↵ * gives ******* ↵ Hi A B! ↵ ******* ↵ From Bo. The internal space must survive inside the greeting and its measured width."),
                    new("Uses the same sender and recipient", "Jo ↵ Jo ↵ # gives ###### ↵ Hi Jo! ↵ ###### ↵ From Jo. Matching names still appear in their two distinct roles."),
                    new("Uses a longer sender and an equals-sign edge", "May ↵ Elizabeth ↵ = gives ======= ↵ Hi May! ↵ ======= ↵ From Elizabeth. Only the greeting determines the seven-character border.")
                ],
                CommonPitfall: "The sender can be longer than the recipient without changing the width of the greeting border.",
                Questions:
                [
                    new("What should the program print for this input? Li ↵ Mia ↵ +",
                        ["###### ↵ Hi Jo! ↵ ###### ↵ From Jo", "++++++ ↵ Hi Li! ↵ ++++++ ↵ From Mia", "+++++ ↵ Hi Q! ↵ +++++ ↵ From Max", "******* ↵ Hi A B! ↵ ******* ↵ From Bo"], 1,
                        "Hi Li! has six characters, and the sender appears only on the last line."),
                    new("What should the program print for this input? Ali ↵ J ↵ *",
                        ["******* ↵ Hi Ali! ↵ ******* ↵ From J", "+++++ ↵ Hi Q! ↵ +++++ ↵ From Max", "******* ↵ Hi A B! ↵ ******* ↵ From Bo", "###### ↵ Hi Jo! ↵ ###### ↵ From Jo"], 0,
                        "The three-letter recipient needs a seven-character edge."),
                    new("What should the program print for this input? E ↵ Tom ↵ #",
                        ["+++++ ↵ Hi Q! ↵ +++++ ↵ From Max", "******* ↵ Hi A B! ↵ ******* ↵ From Bo", "###### ↵ Hi Jo! ↵ ###### ↵ From Jo", "##### ↵ Hi E! ↵ ##### ↵ From Tom"], 3,
                        "One recipient letter makes a five-character greeting including punctuation."),
                    new("What should the program print for this input? Jo Li ↵ Bo ↵ =",
                        ["******* ↵ Hi A B! ↵ ******* ↵ From Bo", "###### ↵ Hi Jo! ↵ ###### ↵ From Jo", "========= ↵ Hi Jo Li! ↵ ========= ↵ From Bo", "+++++ ↵ Hi Q! ↵ +++++ ↵ From Max"], 2,
                        "The internal space is part of the five-character recipient name."),
                    new("Which change should alter only the last line?",
                        ["Add a character to the greeting.", "Change the sender name.", "Change the recipient name.", "Change the decoration."], 1,
                        "The signature uses the sender while the greeting and border are independent of it."),
                    new("Which of the four test inputs uses the shortest recipient name here?",
                        ["Q ↵ Max ↵ +", "A B ↵ Bo ↵ *", "Jo ↵ Jo ↵ #", "May ↵ Elizabeth ↵ ="], 0,
                        "Hi, the space, the name and the exclamation mark together occupy five characters."),
                    new("Which of the four test inputs uses a recipient with an internal space?",
                        ["A B ↵ Bo ↵ *", "Jo ↵ Jo ↵ #", "May ↵ Elizabeth ↵ =", "Q ↵ Max ↵ +"], 0,
                        "The internal space must survive inside the greeting and its measured width."),
                    new("Which of the four test inputs uses the same sender and recipient?",
                        ["Jo ↵ Jo ↵ #", "May ↵ Elizabeth ↵ =", "Q ↵ Max ↵ +", "A B ↵ Bo ↵ *"], 0,
                        "Matching names still appear in their two distinct roles."),
                    new("Which of the four test inputs uses a longer sender and an equals-sign edge?",
                        ["May ↵ Elizabeth ↵ =", "Q ↵ Max ↵ +", "A B ↵ Bo ↵ *", "Jo ↵ Jo ↵ #"], 0,
                        "Only the greeting determines the seven-character border."),
                    new("What is the most useful test after the first card looks right?",
                        ["Try another name length and decoration.", "Print the same card four times.", "Delete the signature.", "Check only the colour of the screen."], 0,
                        "Varying inputs can reveal a fixed width or a hard-coded symbol.")
                ])
        ]);
}
