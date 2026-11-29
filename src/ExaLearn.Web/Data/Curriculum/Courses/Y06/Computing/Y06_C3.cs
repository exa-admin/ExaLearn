namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 6, Code: "Y6-C3",
        Title: "Library shelf workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Design stable shelf addresses",
                SpecRef: "ExaLearn · Year 6 Computing · Project rule",
                ConceptSummary: "A shelf has numbered positions. Store book labels in order and translate Python’s zero-based index into the one-based position on the shelf. A missing title needs its own result. Public shelf number = list index + 1. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Library shelf test table. Public shelf number = list index + 1.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Bay Elm Ash ↵ Bay</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">A B C D ↵ D</text>
                    <text x="178" y="115" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Oak Bee ↵ Fox</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Missing</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Bee ↵ bee</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Missing</text>
                    </svg>
                    """,
                DiagramCaption: "Library shelf test table. Public shelf number = list index + 1.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Public shelf number = list index + 1.",
                KeyRuleNote: "Read a space-separated shelf of unique one-word book labels, then a target label on the next line. Print its one-based position or Missing. Matching is case-sensitive.",
                ExamplePrompt: "Label slots from one on a paper shelf and place a different book card in each slot. Locate cards at the first and last positions, then search for a missing title. Compare the address printed for a reader with the index used inside the program.",
                Steps:
                [
                    new("Finds the first of three books", "Bay Elm Ash ↵ Bay gives 1. The first book occupies list index zero but public slot one."),
                    new("Finds the last of four books", "A B C D ↵ D gives 4. The final list index is three and the public slot is four."),
                    new("Searches for an absent label", "Oak Bee ↵ Fox gives Missing. No slot contains Fox, so the desk must report a missing label."),
                    new("Uses a different letter case from the stored label", "Bee ↵ bee gives Missing. This catalogue uses exact case-sensitive labels.")
                ],
                CommonPitfall: "Returning zero for the first book exposes the internal list index instead of the printed shelf address.",
                Questions:
                [
                    new("What should the program print for this input? Moon Sun Star ↵ Sun",
                        ["Missing", "2", "1", "4"], 1,
                        "Sun is the second stored label, corresponding to public slot two."),
                    new("What should the program print for this input? X Y Z ↵ Z",
                        ["3", "1", "4", "Missing"], 0,
                        "The third position is printed as three in the public numbering."),
                    new("What should the program print for this input? Elm Bee ↵ bee",
                        ["1", "4", "0", "Missing"], 3,
                        "The lowercase search label does not exactly match Bee."),
                    new("What should the program print for this input? One ↵ One",
                        ["Missing", "0", "1", "4"], 2,
                        "The only item has index zero and public address one."),
                    new("Why check membership before finding the index?",
                        ["The first shelf slot is zero.", "An absent label has no valid list index.", "Labels always occur twice.", "Membership changes the shelf."], 1,
                        "A failed search needs its defined Missing result."),
                    new("Which of the four test inputs finds the first of three books?",
                        ["Bay Elm Ash ↵ Bay", "A B C D ↵ D", "Oak Bee ↵ Fox", "Bee ↵ bee"], 0,
                        "The first book occupies list index zero but public slot one."),
                    new("Which of the four test inputs finds the last of four books?",
                        ["A B C D ↵ D", "Oak Bee ↵ Fox", "Bee ↵ bee", "Bay Elm Ash ↵ Bay"], 0,
                        "The final list index is three and the public slot is four."),
                    new("Which of the four test inputs searches for an absent label?",
                        ["Oak Bee ↵ Fox", "Bee ↵ bee", "Bay Elm Ash ↵ Bay", "A B C D ↵ D"], 0,
                        "No slot contains Fox, so the desk must report a missing label."),
                    new("Which of the four test inputs uses a different letter case from the stored label?",
                        ["Bee ↵ bee", "Bay Elm Ash ↵ Bay", "A B C D ↵ D", "Oak Bee ↵ Fox"], 0,
                        "This catalogue uses exact case-sensitive labels."),
                    new("Which input best checks an off-by-one error?",
                        ["A book at the very first position", "A name absent from every slot", "An empty printer tray", "A misspelt title only"], 0,
                        "The first public slot should be one even though its internal index is zero.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Design a first-free placement rule",
                SpecRef: "ExaLearn · Year 6 Computing · Project rule",
                ConceptSummary: "A dot can mark an unused position in a fixed-size shelf. Find the first dot from the left and replace just that position. Joining the labels recreates the shelf display. Replace the leftmost dot; preserve the number and order of all other slots. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Library shelf test table. Replace the leftmost dot; preserve the number and order of all other slots.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">. A . B ↵ C</text>
                    <text x="178" y="81" fill="#182845" font-size="13">C A . B</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">A B . ↵ C</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A B C</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">A B ↵ C</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A B</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">. ↵ C</text>
                    <text x="178" y="183" fill="#182845" font-size="13">C</text>
                    </svg>
                    """,
                DiagramCaption: "Library shelf test table. Replace the leftmost dot; preserve the number and order of all other slots.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Replace the leftmost dot; preserve the number and order of all other slots.",
                KeyRuleNote: "Read shelf slots separated by spaces, then a new one-word book label absent from the shelf. Replace the first dot with the label. If there is no free slot leave the shelf unchanged. Print the slots separated by spaces.",
                ExamplePrompt: "Draw a shelf with two gaps. Use a paper token to trace how a returned book should occupy the first gap from the left. Run the same procedure on a full shelf and record whether any existing book moved.",
                Steps:
                [
                    new("Fills the leftmost of two gaps", ". A . B ↵ C gives C A . B. The first slot is free and the later gap must remain available."),
                    new("Fills the free slot at the right edge", "A B . ↵ C gives A B C. The only gap is after the two occupied slots."),
                    new("Leaves a full shelf alone", "A B ↵ C gives A B. Without an empty slot the original fixed-size shelf is preserved."),
                    new("Fills a one-slot empty shelf", ". ↵ C gives C. The only empty slot becomes occupied by the returned book.")
                ],
                CommonPitfall: "Appending a book to a full shelf invents extra capacity.",
                Questions:
                [
                    new("What should the program print for this input? A . C . ↵ Z",
                        ["A Z C .", "C A . B", "A B C", "A B"], 0,
                        "Z occupies the second slot, which is the first gap from the left."),
                    new("What should the program print for this input? . . A ↵ Q",
                        ["C A . B", "A B C", "A B", "Q . A"], 3,
                        "Only the first of the two leading gaps should be filled."),
                    new("What should the program print for this input? A B C ↵ D",
                        ["A B", "C", "A B C", "C A . B"], 2,
                        "There is no free slot for D, so the three labels remain in place."),
                    new("What should the program print for this input? A . ↵ C",
                        ["A B", "A C", "C A . B", "A B C"], 1,
                        "The returning book takes the only gap after A."),
                    new("Which invariant can you check after every return?",
                        ["The total number of slots is unchanged.", "There is always at least one dot.", "The final slot is always occupied.", "The labels are alphabetically sorted."], 0,
                        "A return replaces a slot value and never changes shelf capacity."),
                    new("Which of the four test inputs fills the leftmost of two gaps?",
                        ["A B . ↵ C", "A B ↵ C", ". ↵ C", ". A . B ↵ C"], 3,
                        "The first slot is free and the later gap must remain available."),
                    new("Which of the four test inputs fills the free slot at the right edge?",
                        ["A B ↵ C", ". ↵ C", ". A . B ↵ C", "A B . ↵ C"], 3,
                        "The only gap is after the two occupied slots."),
                    new("Which of the four test inputs leaves a full shelf alone?",
                        [". ↵ C", ". A . B ↵ C", "A B . ↵ C", "A B ↵ C"], 3,
                        "Without an empty slot the original fixed-size shelf is preserved."),
                    new("Which of the four test inputs fills a one-slot empty shelf?",
                        [". A . B ↵ C", "A B . ↵ C", "A B ↵ C", ". ↵ C"], 3,
                        "The only empty slot becomes occupied by the returned book."),
                    new("Why use a special marker that cannot be a book label?",
                        ["It makes the shelf longer.", "It automatically sorts the books.", "It removes the need for positions.", "A gap must be distinguishable from a real item."], 3,
                        "Ambiguous markers would make an occupied slot look free.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Preserve addresses when a book leaves",
                SpecRef: "ExaLearn · Year 6 Computing · Project rule",
                ConceptSummary: "An item that leaves a numbered shelf creates a gap. Replace its label with a dot rather than removing the list item, because the positions of the other books must stay the same. A loan changes an occupied slot to a dot without shifting its neighbours. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Library shelf test table. A loan changes an occupied slot to a dot without shifting its neighbours.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">R S T ↵ S</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Lent ↵ R . T</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Elm ↵ Elm</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Lent ↵ .</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">A B ↵ C</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Missing ↵ A B</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">. . ↵ C</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Missing ↵ . .</text>
                    </svg>
                    """,
                DiagramCaption: "Library shelf test table. A loan changes an occupied slot to a dot without shifting its neighbours.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A loan changes an occupied slot to a dot without shifting its neighbours.",
                KeyRuleNote: "Read shelf slots then a requested book label. If present, replace it with a dot and print Lent. Otherwise print Missing. On a second line always print the resulting shelf. Labels are unique and requests are never dots.",
                ExamplePrompt: "Number four slots and draw the shelf before and after lending a book from the middle. Verify that the book to its right still has the same number. Specify both the desk message and the shelf state for an unsuccessful request.",
                Steps:
                [
                    new("Removes the middle of three books", "R S T ↵ S gives Lent ↵ R . T. The middle label becomes a gap while the last book retains slot three."),
                    new("Lends the only book on a shelf", "Elm ↵ Elm gives Lent ↵ .. A successful loan leaves one empty slot at the original address."),
                    new("Asks for a missing book on a full shelf", "A B ↵ C gives Missing ↵ A B. An absent label causes a rejection without a state change."),
                    new("Asks for a missing book on an entirely empty shelf", ". . ↵ C gives Missing ↵ . .. There are no books available to lend in either slot.")
                ],
                CommonPitfall: "Removing the list element would move every later book to a different address.",
                Questions:
                [
                    new("What should the program print for this input? A B . ↵ A",
                        ["Lent ↵ R . T", "Lent ↵ .", "Missing ↵ A B", "Lent ↵ . B ."], 3,
                        "Lending the first book replaces that slot and preserves the other two."),
                    new("What should the program print for this input? X Y Z ↵ Z",
                        ["Lent ↵ .", "Missing ↵ A B", "Lent ↵ X Y .", "Lent ↵ R . T"], 2,
                        "The final slot becomes empty while the first two labels remain."),
                    new("What should the program print for this input? . Fox ↵ FOX",
                        ["Missing ↵ A B", "Missing ↵ . Fox", "Lent ↵ R . T", "Lent ↵ ."], 1,
                        "Case-sensitive matching does not find the uppercase request."),
                    new("What should the program print for this input? A . . ↵ B",
                        ["Missing ↵ A . .", "Lent ↵ R . T", "Lent ↵ .", "Missing ↵ A B"], 0,
                        "Spare space does not make an absent book available to lend."),
                    new("Which output proves a successful loan was recorded?",
                        ["Only the word Lent", "A shorter shelf", "A list sorted by title", "Both Lent and a gap in the correct slot"], 3,
                        "Testing the message and state detects a program that prints success without editing the shelf."),
                    new("Which of the four test inputs removes the middle of three books?",
                        ["A B ↵ C", ". . ↵ C", "R S T ↵ S", "Elm ↵ Elm"], 2,
                        "The middle label becomes a gap while the last book retains slot three."),
                    new("Which of the four test inputs lends the only book on a shelf?",
                        [". . ↵ C", "R S T ↵ S", "Elm ↵ Elm", "A B ↵ C"], 2,
                        "A successful loan leaves one empty slot at the original address."),
                    new("Which of the four test inputs asks for a missing book on a full shelf?",
                        ["R S T ↵ S", "Elm ↵ Elm", "A B ↵ C", ". . ↵ C"], 2,
                        "An absent label causes a rejection without a state change."),
                    new("Which of the four test inputs asks for a missing book on an entirely empty shelf?",
                        ["Elm ↵ Elm", "A B ↵ C", ". . ↵ C", "R S T ↵ S"], 2,
                        "There are no books available to lend in either slot."),
                    new("After lending B from A B C, where is C?",
                        ["Slot 1", "Outside the shelf", "Slot 3", "Slot 2"], 2,
                        "Replacing B with a dot preserves C’s original public address.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Audit a sequence of returns and loans",
                SpecRef: "ExaLearn · Year 6 Computing · Project rule",
                ConceptSummary: "A sequence of loans and returns shares one shelf. Validate each request against the current state. Reject duplicate returns, returns to a full shelf and loans of missing books without changing the shelf. Validate each request against the shelf left by the previous request. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Library shelf test table. Validate each request against the shelf left by the previous request.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">A . ↵ 0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A . ↵ 0</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">A . ↵ 2 ↵ L A ↵ R</text>
                    <text x="14" y="132" fill="#182845" font-size="13">A</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A . ↵ 0</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">A . ↵ 1 ↵ R A</text>
                    <text x="178" y="166" fill="#182845" font-size="13">A . ↵ 1</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">A ↵ 3 ↵ R B ↵ L A</text>
                    <text x="14" y="217" fill="#182845" font-size="13">↵ R B</text>
                    <text x="178" y="200" fill="#182845" font-size="13">B ↵ 1</text>
                    </svg>
                    """,
                DiagramCaption: "Library shelf test table. Validate each request against the shelf left by the previous request.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Validate each request against the shelf left by the previous request.",
                KeyRuleNote: "Read shelf slots, a command count, then that many lines of L label (lend) or R label (return). L leaves a dot. R uses the first dot only if the label is absent. Count rejected requests. Print the final shelf, then the rejection count on a new line.",
                ExamplePrompt: "Make a trace table with columns for the request, shelf after the request and total rejections. Use a return followed by a loan of that same book, then deliberately try a duplicate return. Check that the order of requests affects the outcome.",
                Steps:
                [
                    new("Runs a shift with no requests", "A . ↵ 0 gives A . ↵ 0. The initial shelf remains intact and there are no rejected requests."),
                    new("Lends and then returns the same book", "A . ↵ 2 ↵ L A ↵ R A gives A . ↵ 0. The loan frees the first slot and the return reuses it."),
                    new("Rejects a duplicate despite a free slot", "A . ↵ 1 ↵ R A gives A . ↵ 1. A second copy with the same label is disallowed even though a gap exists."),
                    new("Frees space after an unsuccessful return", "A ↵ 3 ↵ R B ↵ L A ↵ R B gives B ↵ 1. The first return fails on a full shelf; the later loan makes the final return possible.")
                ],
                CommonPitfall: "Rejecting a request must increase the rejection count without altering the shelf.",
                Questions:
                [
                    new("What should the program print for this input? A . ↵ 2 ↵ R B ↵ L B",
                        ["B ↵ 1", "A . ↵ 2", "A . ↵ 0", "A . ↵ 1"], 2,
                        "The return and subsequent loan both succeed and restore the initial state."),
                    new("What should the program print for this input? . A ↵ 2 ↵ L A ↵ L A",
                        ["B ↵ 1", ". . ↵ 1", "A . ↵ 0", "A . ↵ 1"], 1,
                        "The second loan fails because the first already removed A."),
                    new("What should the program print for this input? A B ↵ 2 ↵ R C ↵ L B",
                        ["A . ↵ 1", "A . ↵ 0", "B ↵ 1", "A . ↵ 2"], 0,
                        "The return fails on a full shelf, then the loan frees the second slot."),
                    new("What should the program print for this input? . . ↵ 3 ↵ R X ↵ R Y ↵ L X",
                        ["A . ↵ 0", "A . ↵ 1", "B ↵ 1", ". Y ↵ 0"], 3,
                        "Both returns occupy their leftmost gaps and lending X frees slot one."),
                    new("Which pair of operations can produce different results when reversed on a full shelf?",
                        ["Two checks of the same number", "Two attempts to lend the same absent title", "A loan of the present book and a return of a new book", "Two identical failed loans"], 2,
                        "A successful loan can create the capacity required by a later return."),
                    new("Which of the four test inputs runs a shift with no requests?",
                        ["A ↵ 3 ↵ R B ↵ L A ↵ R B", "A . ↵ 0", "A . ↵ 2 ↵ L A ↵ R A", "A . ↵ 1 ↵ R A"], 1,
                        "The initial shelf remains intact and there are no rejected requests."),
                    new("Which of the four test inputs lends and then returns the same book?",
                        ["A . ↵ 0", "A . ↵ 2 ↵ L A ↵ R A", "A . ↵ 1 ↵ R A", "A ↵ 3 ↵ R B ↵ L A ↵ R B"], 1,
                        "The loan frees the first slot and the return reuses it."),
                    new("Which of the four test inputs rejects a duplicate despite a free slot?",
                        ["A . ↵ 2 ↵ L A ↵ R A", "A . ↵ 1 ↵ R A", "A ↵ 3 ↵ R B ↵ L A ↵ R B", "A . ↵ 0"], 1,
                        "A second copy with the same label is disallowed even though a gap exists."),
                    new("Which of the four test inputs frees space after an unsuccessful return?",
                        ["A . ↵ 1 ↵ R A", "A ↵ 3 ↵ R B ↵ L A ↵ R B", "A . ↵ 0", "A . ↵ 2 ↵ L A ↵ R A"], 1,
                        "The first return fails on a full shelf; the later loan makes the final return possible."),
                    new("Why verify states after intermediate requests?",
                        ["Rejections should move shelf positions.", "Later operations can hide an earlier mistake.", "The final state has no meaning.", "Every valid request is rejected."], 1,
                        "Tracing each transition can reveal an error that a later edit cancels.")
                ])
        ]);
}
