namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 7, Code: "Y7-C3",
        Title: "Team scoreboard workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Specify a scoreboard event",
                SpecRef: "ExaLearn · Year 7 Computing · Project rule",
                ConceptSummary: "A scoreboard event pairs a team name with a signed change. Parse the two fields separately and convert the points to an integer. A minus sign represents a penalty. New score equals previous score plus the signed change. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Team scoreboard test table. New score equals previous score plus the signed change.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">9 ↵ OWL -4</text>
                    <text x="178" y="81" fill="#182845" font-size="13">OWL 5</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">0 ↵ FOX 6</text>
                    <text x="178" y="115" fill="#182845" font-size="13">FOX 6</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">-2 ↵ BEE 0</text>
                    <text x="178" y="149" fill="#182845" font-size="13">BEE -2</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2 ↵ JAY -5</text>
                    <text x="178" y="183" fill="#182845" font-size="13">JAY -3</text>
                    </svg>
                    """,
                DiagramCaption: "Team scoreboard test table. New score equals previous score plus the signed change.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "New score equals previous score plus the signed change.",
                KeyRuleNote: "Read the current score, then a line containing a team name and a signed integer change. Print the team name and its updated score, separated by a space. Scores may become negative.",
                ExamplePrompt: "Create a record card with a team label and a signed points change. Trace a bonus, a penalty and a zero-point event starting from a known total. Record which fields change type during processing and which must remain text.",
                Steps:
                [
                    new("Applies a penalty to a positive starting score", "9 ↵ OWL -4 gives OWL 5. Adding negative four to nine reduces the score to five."),
                    new("Starts at zero and awards a bonus", "0 ↵ FOX 6 gives FOX 6. The first six-point bonus takes the team from zero to six."),
                    new("Applies a zero change to a negative score", "-2 ↵ BEE 0 gives BEE -2. A zero change preserves the signed starting value."),
                    new("Crosses from a positive score to a negative one", "2 ↵ JAY -5 gives JAY -3. The penalty exceeds the starting score by three points.")
                ],
                CommonPitfall: "Subtracting a negative penalty adds points instead of removing them.",
                Questions:
                [
                    new("What should the program print for this input? 6 ↵ RED 8",
                        ["RED 14", "OWL 5", "FOX 6", "BEE -2"], 0,
                        "The eight-point bonus increases the initial six points to fourteen."),
                    new("What should the program print for this input? 4 ↵ BLUE -9",
                        ["OWL 5", "FOX 6", "BEE -2", "BLUE -5"], 3,
                        "A nine-point penalty from four crosses zero and reaches negative five."),
                    new("What should the program print for this input? -3 ↵ GOLD 2",
                        ["FOX 6", "BEE -2", "GOLD -1", "OWL 5"], 2,
                        "The bonus reduces the size of the deficit but leaves the result below zero."),
                    new("What should the program print for this input? 0 ↵ PINK 0",
                        ["BEE -2", "PINK 0", "OWL 5", "FOX 6"], 1,
                        "Adding a zero change to a zero starting score preserves the score."),
                    new("Which field must allow negative values?",
                        ["The score change", "The team label", "The number of team names", "The output line count"], 0,
                        "A penalty must be representable as a signed change."),
                    new("Which of the four test inputs applies a penalty to a positive starting score?",
                        ["0 ↵ FOX 6", "-2 ↵ BEE 0", "2 ↵ JAY -5", "9 ↵ OWL -4"], 3,
                        "Adding negative four to nine reduces the score to five."),
                    new("Which of the four test inputs starts at zero and awards a bonus?",
                        ["-2 ↵ BEE 0", "2 ↵ JAY -5", "9 ↵ OWL -4", "0 ↵ FOX 6"], 3,
                        "The first six-point bonus takes the team from zero to six."),
                    new("Which of the four test inputs applies a zero change to a negative score?",
                        ["2 ↵ JAY -5", "9 ↵ OWL -4", "0 ↵ FOX 6", "-2 ↵ BEE 0"], 3,
                        "A zero change preserves the signed starting value."),
                    new("Which of the four test inputs crosses from a positive score to a negative one?",
                        ["9 ↵ OWL -4", "0 ↵ FOX 6", "-2 ↵ BEE 0", "2 ↵ JAY -5"], 3,
                        "The penalty exceeds the starting score by three points."),
                    new("Which test exposes a program that silently clamps scores to zero?",
                        ["A positive bonus from zero.", "A bonus after a large lead.", "A zero change from ten.", "A penalty larger than a positive starting score."], 3,
                        "The expected negative result reveals an incorrect lower bound.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Design a team-total lookup",
                SpecRef: "ExaLearn · Year 7 Computing · Project rule",
                ConceptSummary: "A dictionary stores each team’s own total. A team’s first event starts from zero. Later events must add to its previous score without clearing the scores of other teams. Each event updates one team using its previous total or a starting value of zero. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Team scoreboard test table. Each event updates one team using its previous total or a starting value of zero.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">3 ↵ A 6 ↵ B 8 ↵ A</text>
                    <text x="14" y="98" fill="#182845" font-size="13">-1 ↵ A</text>
                    <text x="178" y="81" fill="#182845" font-size="13">5</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">1 ↵ A 6 ↵ C</text>
                    <text x="178" y="132" fill="#182845" font-size="13">0</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">2 ↵ Z -2 ↵ Z -7 ↵</text>
                    <text x="14" y="183" fill="#182845" font-size="13">Z</text>
                    <text x="178" y="166" fill="#182845" font-size="13">-9</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">1 ↵ T 11 ↵ T</text>
                    <text x="178" y="217" fill="#182845" font-size="13">11</text>
                    </svg>
                    """,
                DiagramCaption: "Team scoreboard test table. Each event updates one team using its previous total or a starting value of zero.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Each event updates one team using its previous total or a starting value of zero.",
                KeyRuleNote: "Read an event count, that many team signed-change lines and then a requested team. Print its net score or 0 if it has no events.",
                ExamplePrompt: "Draw a two-column lookup table keyed by team. Update only the named row for each incoming event. Interleave two teams and then return to the first to see whether its previous score was retained.",
                Steps:
                [
                    new("Returns to team A after an event for B", "3 ↵ A 6 ↵ B 8 ↵ A -1 ↵ A gives 5. The two changes for A combine independently of B’s eight points."),
                    new("Looks up a team never seen in a non-empty log", "1 ↵ A 6 ↵ C gives 0. No event contributes points to C so its lookup defaults to zero."),
                    new("Sums two penalties for the same team", "2 ↵ Z -2 ↵ Z -7 ↵ Z gives -9. Both signed penalties contribute to Z’s negative total."),
                    new("Reads one positive event for the requested team", "1 ↵ T 11 ↵ T gives 11. With no earlier record the team starts at zero before the bonus.")
                ],
                CommonPitfall: "Setting a team total equal to its latest change loses all its earlier points.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ R 3 ↵ S 4 ↵ R 8 ↵ R",
                        ["5", "0", "-9", "11"], 3,
                        "Only the two events for R contribute to its total of eleven."),
                    new("What should the program print for this input? 2 ↵ X 6 ↵ X -6 ↵ X",
                        ["-9", "11", "0", "5"], 2,
                        "The signed changes cancel, leaving the recorded team on zero."),
                    new("What should the program print for this input? 2 ↵ A -2 ↵ B -3 ↵ B",
                        ["-9", "-3", "5", "0"], 1,
                        "Only B’s single negative event belongs in its lookup result."),
                    new("What should the program print for this input? 2 ↵ N 4 ↵ M 7 ↵ X",
                        ["0", "5", "-9", "11"], 0,
                        "The requested team does not appear and its lookup uses the zero default."),
                    new("Which dictionary key fits this design?",
                        ["The points delta", "The event count", "The current total", "The team name"], 3,
                        "Team names identify the entity whose running score is being updated."),
                    new("Which of the four test inputs returns to team A after an event for B?",
                        ["2 ↵ Z -2 ↵ Z -7 ↵ Z", "1 ↵ T 11 ↵ T", "3 ↵ A 6 ↵ B 8 ↵ A -1 ↵ A", "1 ↵ A 6 ↵ C"], 2,
                        "The two changes for A combine independently of B’s eight points."),
                    new("Which of the four test inputs looks up a team never seen in a non-empty log?",
                        ["1 ↵ T 11 ↵ T", "3 ↵ A 6 ↵ B 8 ↵ A -1 ↵ A", "1 ↵ A 6 ↵ C", "2 ↵ Z -2 ↵ Z -7 ↵ Z"], 2,
                        "No event contributes points to C so its lookup defaults to zero."),
                    new("Which of the four test inputs sums two penalties for the same team?",
                        ["3 ↵ A 6 ↵ B 8 ↵ A -1 ↵ A", "1 ↵ A 6 ↵ C", "2 ↵ Z -2 ↵ Z -7 ↵ Z", "1 ↵ T 11 ↵ T"], 2,
                        "Both signed penalties contribute to Z’s negative total."),
                    new("Which of the four test inputs reads one positive event for the requested team?",
                        ["1 ↵ A 6 ↵ C", "2 ↵ Z -2 ↵ Z -7 ↵ Z", "1 ↵ T 11 ↵ T", "3 ↵ A 6 ↵ B 8 ↵ A -1 ↵ A"], 2,
                        "With no earlier record the team starts at zero before the bonus."),
                    new("Two events have the same points but different team names. What should happen?",
                        ["They become a single team.", "One event cancels the other.", "Each team’s own total changes.", "Only the first event counts."], 2,
                        "Equal changes can belong to different keys in the lookup table.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Specify how to display a tie",
                SpecRef: "ExaLearn · Year 7 Computing · Project rule",
                ConceptSummary: "The largest score can be shared by several teams. First find its value, then collect every matching name. Alphabetical order makes a tie display independent of the event order. Find the maximum observed score, select every matching team, then alphabetise names. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Team scoreboard test table. Find the maximum observed score, select every matching team, then alphabetise names.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">3 ↵ C 4 ↵ A 4 ↵ B</text>
                    <text x="14" y="98" fill="#182845" font-size="13">4</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A B C</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">2 ↵ A -7 ↵ B -3</text>
                    <text x="178" y="132" fill="#182845" font-size="13">B</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">1 ↵ Y 0</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Y</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">3 ↵ D 9 ↵ A 2 ↵ B</text>
                    <text x="14" y="217" fill="#182845" font-size="13">2</text>
                    <text x="178" y="200" fill="#182845" font-size="13">D</text>
                    </svg>
                    """,
                DiagramCaption: "Team scoreboard test table. Find the maximum observed score, select every matching team, then alphabetise names.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Find the maximum observed score, select every matching team, then alphabetise names.",
                KeyRuleNote: "Read a positive number of distinct team-score rows, then the rows. Team names are uppercase single words. Print all names tied on the highest signed score alphabetically, separated by spaces.",
                ExamplePrompt: "Use score cards to build two tables with the same scores in different input orders. Write a rule that selects every leader and gives the same display for both tables. Use all-negative scores to test the starting assumption.",
                Steps:
                [
                    new("Contains a three-way tie", "3 ↵ C 4 ↵ A 4 ↵ B 4 gives A B C. All three scores match the maximum and the team names are sorted."),
                    new("Has a single leader with all scores negative", "2 ↵ A -7 ↵ B -3 gives B. Negative three is greater than negative seven."),
                    new("Has one team at zero", "1 ↵ Y 0 gives Y. The sole observed team is the leader even when its score is zero."),
                    new("Has a tie for second below a unique leader", "3 ↵ D 9 ↵ A 2 ↵ B 2 gives D. The lower-scoring tie is excluded because only the top score qualifies.")
                ],
                CommonPitfall: "Starting the maximum at zero fails when every team finished below zero.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ B 2 ↵ Z 8 ↵ A 8",
                        ["B", "Y", "A Z", "A B C"], 2,
                        "A and Z share the highest score and A comes first alphabetically."),
                    new("What should the program print for this input? 2 ↵ K -4 ↵ L -2",
                        ["Y", "L", "A B C", "B"], 1,
                        "Negative two outranks negative four, so only L is displayed."),
                    new("What should the program print for this input? 2 ↵ B 0 ↵ A 0",
                        ["A B", "A B C", "B", "Y"], 0,
                        "Both zero scores are tied for the maximum."),
                    new("What should the program print for this input? 3 ↵ X 6 ↵ Y 4 ↵ Z 4",
                        ["A B C", "B", "Y", "X"], 3,
                        "The tie below the maximum does not add teams to the leader list."),
                    new("Which change should preserve the display for a tied result?",
                        ["Remove one tied team.", "Rename a leader.", "Reorder the input rows.", "Raise just one tied team’s score."], 2,
                        "The tie rule uses scores and team names independently of input order."),
                    new("Which of the four test inputs contains a three-way tie?",
                        ["3 ↵ D 9 ↵ A 2 ↵ B 2", "3 ↵ C 4 ↵ A 4 ↵ B 4", "2 ↵ A -7 ↵ B -3", "1 ↵ Y 0"], 1,
                        "All three scores match the maximum and the team names are sorted."),
                    new("Which of the four test inputs has a single leader with all scores negative?",
                        ["3 ↵ C 4 ↵ A 4 ↵ B 4", "2 ↵ A -7 ↵ B -3", "1 ↵ Y 0", "3 ↵ D 9 ↵ A 2 ↵ B 2"], 1,
                        "Negative three is greater than negative seven."),
                    new("Which of the four test inputs has one team at zero?",
                        ["2 ↵ A -7 ↵ B -3", "1 ↵ Y 0", "3 ↵ D 9 ↵ A 2 ↵ B 2", "3 ↵ C 4 ↵ A 4 ↵ B 4"], 1,
                        "The sole observed team is the leader even when its score is zero."),
                    new("Which of the four test inputs has a tie for second below a unique leader?",
                        ["1 ↵ Y 0", "3 ↵ D 9 ↵ A 2 ↵ B 2", "3 ↵ C 4 ↵ A 4 ↵ B 4", "2 ↵ A -7 ↵ B -3"], 1,
                        "The lower-scoring tie is excluded because only the top score qualifies."),
                    new("A procedure stops at the first top score. What is missing?",
                        ["The spelling of the first team.", "Other teams sharing the highest score.", "The score of every losing team.", "Proof that scores are positive."], 1,
                        "Selecting one maximum entry cannot report all tied leaders.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Audit the standings from an event log",
                SpecRef: "ExaLearn · Year 7 Computing · Project rule",
                ConceptSummary: "A complete scoreboard combines event accumulation with a reproducible ranking. Rank by decreasing score, then increasing name for teams sharing a score. A tie-break changes display order without changing either score. Rank by descending net score and use ascending team name only within a tie. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Team scoreboard test table. Rank by descending net score and use ascending team name only within a tie.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Empty</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">3 ↵ Z 5 ↵ A 3 ↵ Z</text>
                    <text x="14" y="132" fill="#182845" font-size="13">-2</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A 3 ↵ Z 3</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">2 ↵ T 0 ↵ A -1</text>
                    <text x="178" y="166" fill="#182845" font-size="13">T 0 ↵ A -1</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">3 ↵ A 4 ↵ B 3 ↵ B</text>
                    <text x="14" y="217" fill="#182845" font-size="13">2</text>
                    <text x="178" y="200" fill="#182845" font-size="13">B 5 ↵ A 4</text>
                    </svg>
                    """,
                DiagramCaption: "Team scoreboard test table. Rank by descending net score and use ascending team name only within a tie.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Rank by descending net score and use ascending team name only within a tie.",
                KeyRuleNote: "Read an event count and that many TEAM signed-change lines. Add changes per team. Print one TEAM total line per team, highest score first and then alphabetical name on ties. Print Empty for no events.",
                ExamplePrompt: "Build a test log in which a penalty changes the leader and another team finishes on zero. Trace the team totals first and sort the finished table second. Compare every row and its position with the report your program prints.",
                Steps:
                [
                    new("Has an empty event log", "0 gives Empty. No team has appeared so there are no rankings to print."),
                    new("Creates a tie after a penalty", "3 ↵ Z 5 ↵ A 3 ↵ Z -2 gives A 3 ↵ Z 3. The penalty leaves both teams on three so A precedes Z."),
                    new("Leaves a recorded team on zero above a negative team", "2 ↵ T 0 ↵ A -1 gives T 0 ↵ A -1. A team on zero still appears and outranks a team below zero."),
                    new("Changes the leader with a late bonus", "3 ↵ A 4 ↵ B 3 ↵ B 2 gives B 5 ↵ A 4. B’s two events sum to five, moving it above A’s four.")
                ],
                CommonPitfall: "Sorting only by team name can put a low-scoring team above the winner.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ D 5 ↵ C 5 ↵ A 2",
                        ["T 0 ↵ A -1", "C 5 ↵ D 5 ↵ A 2", "Empty", "A 3 ↵ Z 3"], 1,
                        "The two leaders tie on five and are ordered by name before A."),
                    new("What should the program print for this input? 3 ↵ A 4 ↵ B 0 ↵ A -6",
                        ["B 0 ↵ A -2", "Empty", "A 3 ↵ Z 3", "T 0 ↵ A -1"], 0,
                        "A’s net score falls below the zero score recorded for B."),
                    new("What should the program print for this input? 1 ↵ Q -3",
                        ["Empty", "A 3 ↵ Z 3", "T 0 ↵ A -1", "Q -3"], 3,
                        "The single team remains in the table despite its negative score."),
                    new("What should the program print for this input? 3 ↵ W 4 ↵ X 1 ↵ X 5",
                        ["A 3 ↵ Z 3", "T 0 ↵ A -1", "X 6 ↵ W 4", "Empty"], 2,
                        "X’s bonus raises its total above W’s four points."),
                    new("Which result should remain invariant if all independent score events are reordered?",
                        ["The first team encountered", "The final ranked table", "The leading team after the first event", "The score after each event"], 1,
                        "Adding signed changes per team gives the same final totals in any event order."),
                    new("Which of the four test inputs has an empty event log?",
                        ["0", "3 ↵ Z 5 ↵ A 3 ↵ Z -2", "2 ↵ T 0 ↵ A -1", "3 ↵ A 4 ↵ B 3 ↵ B 2"], 0,
                        "No team has appeared so there are no rankings to print."),
                    new("Which of the four test inputs creates a tie after a penalty?",
                        ["3 ↵ Z 5 ↵ A 3 ↵ Z -2", "2 ↵ T 0 ↵ A -1", "3 ↵ A 4 ↵ B 3 ↵ B 2", "0"], 0,
                        "The penalty leaves both teams on three so A precedes Z."),
                    new("Which of the four test inputs leaves a recorded team on zero above a negative team?",
                        ["2 ↵ T 0 ↵ A -1", "3 ↵ A 4 ↵ B 3 ↵ B 2", "0", "3 ↵ Z 5 ↵ A 3 ↵ Z -2"], 0,
                        "A team on zero still appears and outranks a team below zero."),
                    new("Which of the four test inputs changes the leader with a late bonus?",
                        ["3 ↵ A 4 ↵ B 3 ↵ B 2", "0", "3 ↵ Z 5 ↵ A 3 ↵ Z -2", "2 ↵ T 0 ↵ A -1"], 0,
                        "B’s two events sum to five, moving it above A’s four."),
                    new("What two properties does a scoreboard acceptance test need to check?",
                        ["Final totals and row order", "Colour and font only", "Row count and font size", "Number of keystrokes and time of day"], 0,
                        "Correct arithmetic can still be displayed in the wrong ranking order.")
                ])
        ]);
}
