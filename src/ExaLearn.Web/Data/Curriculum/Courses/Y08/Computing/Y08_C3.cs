namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 8, Code: "Y8-C3",
        Title: "Parcel sorter workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Design a parcel-label data record",
                SpecRef: "ExaLearn · Year 8 Computing · Project rule",
                ConceptSummary: "A structured label can be split into fields at a delimiter that does not occur in either field. Keep the reference as text because leading zeros may be meaningful. The mass field can be converted to a number. Split at the colon and convert only the mass field to a number. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Parcel sorter test table. Split at the colon and convert only the mass field to a number.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">0007:12</text>
                    <text x="178" y="81" fill="#182845" font-size="13">0007 12</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">BOX:0030</text>
                    <text x="178" y="115" fill="#182845" font-size="13">BOX 30</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">A1:1</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A1 1</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">00:004</text>
                    <text x="178" y="183" fill="#182845" font-size="13">00 4</text>
                    </svg>
                    """,
                DiagramCaption: "Parcel sorter test table. Split at the colon and convert only the mass field to a number.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Split at the colon and convert only the mass field to a number.",
                KeyRuleNote: "Read one reference:grams string. The reference has no colon and grams is a positive integer, possibly with leading zeros. Print reference and integer grams separated by a space, preserving the reference exactly.",
                ExamplePrompt: "Design a two-field shipping label. Explain why the reference is stored as text while mass is a number. Send a record with leading zeros through the parser and compare the printed record with the original fields.",
                Steps:
                [
                    new("Uses a numeric-looking reference with three leading zeros", "0007:12 gives 0007 12. Reference text must keep every zero regardless of its appearance."),
                    new("Uses leading zeros only in the mass", "BOX:0030 gives BOX 30. Integer conversion normalises the numeric mass while BOX remains text."),
                    new("Uses an alphanumeric reference and the minimum mass", "A1:1 gives A1 1. Letters and digits can coexist in an identifier and one gram is valid."),
                    new("Uses zeros in both fields", "00:004 gives 00 4. Only the mass loses its leading zeros because the two fields have different types.")
                ],
                CommonPitfall: "Converting both fields to numbers can destroy a reference such as 0007.",
                Questions:
                [
                    new("What should the program print for this input? 002:0008",
                        ["0007 12", "BOX 30", "A1 1", "002 8"], 3,
                        "The reference retains its zeros and the mass becomes the integer eight."),
                    new("What should the program print for this input? R7:300",
                        ["BOX 30", "A1 1", "R7 300", "0007 12"], 2,
                        "The alphanumeric reference is copied and the numeric mass is printed."),
                    new("What should the program print for this input? 00A:0020",
                        ["A1 1", "00A 20", "0007 12", "BOX 30"], 1,
                        "A text label can have leading zeros even when it also contains a letter."),
                    new("What should the program print for this input? 0:0101",
                        ["0 101", "0007 12", "BOX 30", "A1 1"], 0,
                        "The single reference character is retained and the mass becomes 101."),
                    new("What makes a colon usable as the separator here?",
                        ["It is always the first character.", "It counts as a gram.", "It sorts before every letter.", "It cannot occur inside a reference or the numeric mass."], 3,
                        "A reserved delimiter makes the two fields unambiguous."),
                    new("Which of the four test inputs uses a numeric-looking reference with three leading zeros?",
                        ["A1:1", "00:004", "0007:12", "BOX:0030"], 2,
                        "Reference text must keep every zero regardless of its appearance."),
                    new("Which of the four test inputs uses leading zeros only in the mass?",
                        ["00:004", "0007:12", "BOX:0030", "A1:1"], 2,
                        "Integer conversion normalises the numeric mass while BOX remains text."),
                    new("Which of the four test inputs uses an alphanumeric reference and the minimum mass?",
                        ["0007:12", "BOX:0030", "A1:1", "00:004"], 2,
                        "Letters and digits can coexist in an identifier and one gram is valid."),
                    new("Which of the four test inputs uses zeros in both fields?",
                        ["BOX:0030", "A1:1", "00:004", "0007:12"], 2,
                        "Only the mass loses its leading zeros because the two fields have different types."),
                    new("Why must references 01 and 1 remain distinguishable?",
                        ["They weigh one gram.", "Leading zeros never carry information.", "They can identify different parcels.", "All identifiers are quantities."], 2,
                        "An identifier distinguishes items even when its textual digits have the same numeric value.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Test the mass-routing boundaries",
                SpecRef: "ExaLearn · Year 8 Computing · Project rule",
                ConceptSummary: "A routing table turns mass intervals into named lanes. Check the intervals in order so that each parcel gets exactly one lane. Test both sides of each boundary. Use S for up to 500 g, M for 501–2000 g and L above 2000 g. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Parcel sorter test table. Use S for up to 500 g, M for 501–2000 g and L above 2000 g.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">500</text>
                    <text x="178" y="81" fill="#182845" font-size="13">S</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">501</text>
                    <text x="178" y="115" fill="#182845" font-size="13">M</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">2000</text>
                    <text x="178" y="149" fill="#182845" font-size="13">M</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2001</text>
                    <text x="178" y="183" fill="#182845" font-size="13">L</text>
                    </svg>
                    """,
                DiagramCaption: "Parcel sorter test table. Use S for up to 500 g, M for 501–2000 g and L above 2000 g.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Use S for up to 500 g, M for 501–2000 g and L above 2000 g.",
                KeyRuleNote: "Read a positive whole mass in grams. Print S for up to 500, M for 501–2000 and L for more than 2000.",
                ExamplePrompt: "Draw a routing table with no gaps or overlaps. For each threshold place a parcel just below, exactly on and just above it. Annotate the row to show which comparison owns the boundary value.",
                Steps:
                [
                    new("Tests the upper boundary of S", "500 gives S. Five hundred grams is included in the small lane."),
                    new("Tests the first mass belonging to M", "501 gives M. The small lane ends at five hundred grams so the next integer enters M."),
                    new("Tests the upper boundary of M", "2000 gives M. Two thousand grams still belongs to the medium lane."),
                    new("Tests the first mass belonging to L", "2001 gives L. The first whole gram beyond two thousand belongs to the large lane.")
                ],
                CommonPitfall: "Checking less than 2000 instead of less than or equal to 2000 sends one boundary mass to the wrong lane.",
                Questions:
                [
                    new("What should the program print for this input? 499",
                        ["L", "Unassigned", "S", "M"], 2,
                        "Four hundred and ninety-nine grams is below the upper S boundary."),
                    new("What should the program print for this input? 999",
                        ["Unassigned", "M", "S", "L"], 1,
                        "A mass above five hundred and below two thousand belongs in M."),
                    new("What should the program print for this input? 1999",
                        ["M", "S", "L", "Unassigned"], 0,
                        "One gram below the upper M boundary still belongs in the medium lane."),
                    new("What should the program print for this input? 5000",
                        ["S", "M", "Unassigned", "L"], 3,
                        "Five thousand grams exceeds the medium lane’s upper limit."),
                    new("Which pair best exposes a mistake at the upper M boundary?",
                        ["1 and 50", "3000 and 4000", "2000 and 2001", "1000 and 1500"], 2,
                        "Adjacent values straddling a class boundary should take different routes."),
                    new("Which of the four test inputs tests the upper boundary of S?",
                        ["2001", "500", "501", "2000"], 1,
                        "Five hundred grams is included in the small lane."),
                    new("Which of the four test inputs tests the first mass belonging to M?",
                        ["500", "501", "2000", "2001"], 1,
                        "The small lane ends at five hundred grams so the next integer enters M."),
                    new("Which of the four test inputs tests the upper boundary of M?",
                        ["501", "2000", "2001", "500"], 1,
                        "Two thousand grams still belongs to the medium lane."),
                    new("Which of the four test inputs tests the first mass belonging to L?",
                        ["2000", "2001", "500", "501"], 1,
                        "The first whole gram beyond two thousand belongs to the large lane."),
                    new("Why can the second branch omit a lower-bound check after S fails?",
                        ["The earlier branch raised the mass.", "Mass must already be greater than 500.", "Every remaining mass belongs to L.", "The scanner has removed the grams."], 1,
                        "Ordered mutually exclusive conditions carry information from the failed first comparison.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Keep arrival order inside each lane",
                SpecRef: "ExaLearn · Year 8 Computing · Project rule",
                ConceptSummary: "A lane can hold several references in arrival order. Append each reference to its own lane list. Empty lanes still need an entry on the report so staff know they were checked. Append to the lane named in each record; report references in arrival order. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Parcel sorter test table. Append to the lane named in each record; report references in arrival order.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">3 ↵ S Z9 ↵ L B1 ↵</text>
                    <text x="14" y="98" fill="#182845" font-size="13">S A2 ↵ S</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Z9 A2</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">1 ↵ M K ↵ S</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Empty</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">1 ↵ L 007 ↵ L</text>
                    <text x="178" y="166" fill="#182845" font-size="13">007</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">0 ↵ M</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Empty</text>
                    </svg>
                    """,
                DiagramCaption: "Parcel sorter test table. Append to the lane named in each record; report references in arrival order.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Append to the lane named in each record; report references in arrival order.",
                KeyRuleNote: "Read a count, then that many lane reference lines (lane is S, M or L), then a requested lane. Print its references in arrival order separated by spaces, or Empty.",
                ExamplePrompt: "Represent the three lanes with three paper queues. Feed in an interleaved scan log, append every reference to its labelled lane and read back one requested queue. Test an empty lane even when other lanes are busy.",
                Steps:
                [
                    new("Interleaves two small parcels with another lane", "3 ↵ S Z9 ↵ L B1 ↵ S A2 ↵ S gives Z9 A2. The S queue keeps its two references in their original arrival order."),
                    new("Asks for a lane absent from a non-empty log", "1 ↵ M K ↵ S gives Empty. The single record belongs to M so S has no references."),
                    new("Retrieves the only parcel in L", "1 ↵ L 007 ↵ L gives 007. The large-lane queue contains one reference including its leading zeros."),
                    new("Asks for a lane when there were no scans", "0 ↵ M gives Empty. All three lane queues start empty before any scan.")
                ],
                CommonPitfall: "Alphabetically sorting the manifest changes the order in which handlers will encounter parcels.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ L X ↵ L A ↵ M B ↵ L",
                        ["007", "X A", "Z9 A2", "Empty"], 1,
                        "The large queue contains X then A in their arrival order."),
                    new("What should the program print for this input? 2 ↵ S R ↵ M Q ↵ M",
                        ["Q", "Z9 A2", "Empty", "007"], 0,
                        "Only the second record was routed to the requested medium lane."),
                    new("What should the program print for this input? 2 ↵ L 01 ↵ L 02 ↵ S",
                        ["Z9 A2", "007", "A2 Z9", "Empty"], 3,
                        "Neither of the two records belongs to S."),
                    new("What should the program print for this input? 3 ↵ M Z ↵ S A ↵ M R ↵ S",
                        ["Empty", "007", "A", "Z9 A2"], 2,
                        "The one small parcel stays separate from both medium parcels."),
                    new("Which data structure naturally preserves the lane order?",
                        ["A sorted list of all lane names", "A list appended to on each scan", "An unordered set of masses", "A single last-seen reference"], 1,
                        "Appending records to a list preserves their sequence."),
                    new("Which of the four test inputs interleaves two small parcels with another lane?",
                        ["3 ↵ S Z9 ↵ L B1 ↵ S A2 ↵ S", "1 ↵ M K ↵ S", "1 ↵ L 007 ↵ L", "0 ↵ M"], 0,
                        "The S queue keeps its two references in their original arrival order."),
                    new("Which of the four test inputs asks for a lane absent from a non-empty log?",
                        ["1 ↵ M K ↵ S", "1 ↵ L 007 ↵ L", "0 ↵ M", "3 ↵ S Z9 ↵ L B1 ↵ S A2 ↵ S"], 0,
                        "The single record belongs to M so S has no references."),
                    new("Which of the four test inputs retrieves the only parcel in L?",
                        ["1 ↵ L 007 ↵ L", "0 ↵ M", "3 ↵ S Z9 ↵ L B1 ↵ S A2 ↵ S", "1 ↵ M K ↵ S"], 0,
                        "The large-lane queue contains one reference including its leading zeros."),
                    new("Which of the four test inputs asks for a lane when there were no scans?",
                        ["0 ↵ M", "3 ↵ S Z9 ↵ L B1 ↵ S A2 ↵ S", "1 ↵ M K ↵ S", "1 ↵ L 007 ↵ L"], 0,
                        "All three lane queues start empty before any scan."),
                    new("Why test with references Z9 and A2 arriving in that order?",
                        ["Sorting alphabetically would visibly change the result.", "Those are valid masses.", "Both must be rejected.", "Both belong to every lane."], 0,
                        "A deliberately non-alphabetical input order exposes accidental sorting.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Run a duplicate-safe dispatch desk",
                SpecRef: "ExaLearn · Year 8 Computing · Project rule",
                ConceptSummary: "Duplicate scans must not put the same parcel into two lanes. The first accepted appearance owns its reference. Route by mass and keep a separate count of repeated scans while preserving arrival order within each lane. The first occurrence of each text reference is routed; later scans only increase the duplicate count. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Parcel sorter test table. The first occurrence of each text reference is routed; later scans only increase the duplicate count.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">2 ↵ A:10 ↵ A:3000</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A ↵ - ↵ - ↵ 1</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">0</text>
                    <text x="178" y="115" fill="#182845" font-size="13">- ↵ - ↵ - ↵ 0</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">2 ↵ 01:501 ↵</text>
                    <text x="14" y="166" fill="#182845" font-size="13">1:2001</text>
                    <text x="178" y="149" fill="#182845" font-size="13">- ↵ 01 ↵ 1 ↵ 0</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">4 ↵ Z:5 ↵ A:6 ↵</text>
                    <text x="14" y="217" fill="#182845" font-size="13">Z:7 ↵ A:8</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Z A ↵ - ↵ - ↵ 2</text>
                    </svg>
                    """,
                DiagramCaption: "Parcel sorter test table. The first occurrence of each text reference is routed; later scans only increase the duplicate count.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "The first occurrence of each text reference is routed; later scans only increase the duplicate count.",
                KeyRuleNote: "Read a count then that many reference:grams labels with positive masses. Keep the first occurrence of each reference. Use S ≤500, M ≤2000 otherwise L. Print four lines: the S, M and L references in arrival order (a dash for an empty lane), then the number of duplicate scans.",
                ExamplePrompt: "Prepare a mixed manifest with two readings for the same reference but different masses. Predict which lane owns the parcel and count the rejected scans. At the end, reconcile accepted references plus duplicates against the total number of incoming records.",
                Steps:
                [
                    new("Rescans a small parcel with a large mass", "2 ↵ A:10 ↵ A:3000 gives A ↵ - ↵ - ↵ 1. The later scan must not move or duplicate the original small parcel."),
                    new("Has no incoming scans", "0 gives - ↵ - ↵ - ↵ 0. An empty day produces three empty lane markers and zero duplicates."),
                    new("Keeps numeric-looking references distinct", "2 ↵ 01:501 ↵ 1:2001 gives - ↵ 01 ↵ 1 ↵ 0. The different text references are accepted separately into M and L."),
                    new("Preserves order and counts two repeat scans", "4 ↵ Z:5 ↵ A:6 ↵ Z:7 ↵ A:8 gives Z A ↵ - ↵ - ↵ 2. Z and A enter S once each; the final two scans are duplicates.")
                ],
                CommonPitfall: "Deduplicating separately inside each lane allows a rescanned parcel with a new mass into two lanes.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ P:501 ↵ P:500 ↵ Q:2001",
                        ["- ↵ P ↵ Q ↵ 1", "A ↵ - ↵ - ↵ 1", "- ↵ - ↵ - ↵ 0", "- ↵ 01 ↵ 1 ↵ 0"], 0,
                        "P stays in M after its repeat scan while Q is accepted into L."),
                    new("What should the program print for this input? 2 ↵ 2:500 ↵ 02:500",
                        ["A ↵ - ↵ - ↵ 1", "- ↵ - ↵ - ↵ 0", "- ↵ 01 ↵ 1 ↵ 0", "2 02 ↵ - ↵ - ↵ 0"], 3,
                        "The two distinct text references both enter S in their arrival order."),
                    new("What should the program print for this input? 3 ↵ A:2000 ↵ B:499 ↵ C:2001",
                        ["- ↵ - ↵ - ↵ 0", "- ↵ 01 ↵ 1 ↵ 0", "B ↵ A ↵ C ↵ 0", "A ↵ - ↵ - ↵ 1"], 2,
                        "Each boundary or near-boundary mass maps to a different lane."),
                    new("What should the program print for this input? 3 ↵ X:2 ↵ X:3 ↵ X:4",
                        ["- ↵ 01 ↵ 1 ↵ 0", "X ↵ - ↵ - ↵ 2", "A ↵ - ↵ - ↵ 1", "- ↵ - ↵ - ↵ 0"], 1,
                        "Only X’s first scan is accepted and the next two increase the duplicate count."),
                    new("Which reconciliation should hold after every run?",
                        ["Accepted parcel count plus duplicate count equals scan count.", "All lanes contain the same number.", "The largest lane must contain L.", "Duplicate count equals accepted count."], 0,
                        "Every input scan follows exactly one of the accepted or duplicate paths."),
                    new("Which of the four test inputs rescans a small parcel with a large mass?",
                        ["0", "2 ↵ 01:501 ↵ 1:2001", "4 ↵ Z:5 ↵ A:6 ↵ Z:7 ↵ A:8", "2 ↵ A:10 ↵ A:3000"], 3,
                        "The later scan must not move or duplicate the original small parcel."),
                    new("Which of the four test inputs has no incoming scans?",
                        ["2 ↵ 01:501 ↵ 1:2001", "4 ↵ Z:5 ↵ A:6 ↵ Z:7 ↵ A:8", "2 ↵ A:10 ↵ A:3000", "0"], 3,
                        "An empty day produces three empty lane markers and zero duplicates."),
                    new("Which of the four test inputs keeps numeric-looking references distinct?",
                        ["4 ↵ Z:5 ↵ A:6 ↵ Z:7 ↵ A:8", "2 ↵ A:10 ↵ A:3000", "0", "2 ↵ 01:501 ↵ 1:2001"], 3,
                        "The different text references are accepted separately into M and L."),
                    new("Which of the four test inputs preserves order and counts two repeat scans?",
                        ["2 ↵ A:10 ↵ A:3000", "0", "2 ↵ 01:501 ↵ 1:2001", "4 ↵ Z:5 ↵ A:6 ↵ Z:7 ↵ A:8"], 3,
                        "Z and A enter S once each; the final two scans are duplicates."),
                    new("Where should the set of seen references be shared?",
                        ["Separately for each mass", "Only within the S queue", "Only for the final scan", "Across the whole manifest"], 3,
                        "A repeated reference is a duplicate even if its later mass points to a different lane.")
                ])
        ]);
}
