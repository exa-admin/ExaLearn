namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 9, Code: "Y9-C2",
        Title: "Send and compress a message", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Estimate run-length compression",
                SpecRef: "ExaLearn · Year 9 Computing · Run-length representation",
                ConceptSummary: "Run-length encoding records one symbol and its consecutive repeat count per run. In a simplified fixed-width encoding each pair occupies two bytes. Long runs can save space, while alternating symbols can make the encoded data larger than the original. The encoding described here assumes every run count fits into its allocated count field. There are 4 symbol-count pairs at 2 bytes each, so the encoded row needs 8 bytes.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="There are 4 symbol-count pairs at 2 bytes each, so the encoded row needs 8 bytes.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">encoded bytes = runs × bytes per pair</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">There are 4 symbol-count pairs at 2</text>
                    <text x="178" y="132" fill="#182845" font-size="13">bytes each, so the encoded row needs 8</text>
                    <text x="178" y="149" fill="#182845" font-size="13">bytes.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">8</text>
                    </svg>
                    """,
                DiagramCaption: "There are 4 symbol-count pairs at 2 bytes each, so the encoded row needs 8 bytes.",
                KeyRuleLabel: "Run-length representation",
                KeyRuleFormula: "encoded bytes = runs × bytes per pair",
                KeyRuleNote: "The encoding described here assumes every run count fits into its allocated count field.",
                ExamplePrompt: "A row contains 4 runs. In this encoding each pair uses 2 bytes. How many encoded bytes are needed?",
                Steps:
                [
                    new("Identify the quantities", "A row contains 4 runs. In this encoding each pair uses 2 bytes. How many encoded bytes are needed?"),
                    new("Choose a rule", "encoded bytes = runs × bytes per pair. The encoding described here assumes every run count fits into its allocated count field."),
                    new("Calculate and interpret", "There are 4 symbol-count pairs at 2 bytes each, so the encoded row needs 8 bytes.")
                ],
                CommonPitfall: "Count changes between adjacent symbols: separate appearances of a symbol are separate runs.",
                Questions:
                [
                    new("How many runs are in AABBA?",
                        ["4", "5", "3", "2"], 2,
                        "AA, BB and the final A are three separate consecutive groups."),
                    new("A row contains 1 runs. In this encoding each pair uses 2 bytes. How many encoded bytes are needed?",
                        ["4", "2", "1", "3"], 1,
                        "There are 1 symbol-count pairs at 2 bytes each, so the encoded row needs 2 bytes."),
                    new("A row contains 12 runs. In this encoding each pair uses 2 bytes. How many encoded bytes are needed?",
                        ["24", "12", "2", "25"], 0,
                        "There are 12 symbol-count pairs at 2 bytes each, so the encoded row needs 24 bytes."),
                    new("Which row compresses best under a two-byte-per-run model?",
                        ["ABABABABAB", "ABCABCABCA", "ABCDEFGHIJ", "AAAAAAAAAA"], 3,
                        "One long run costs a single pair while frequent changes cost many pairs."),
                    new("A raw row occupies 20 bytes. Its encoded form occupies 8 bytes. How many bytes are saved, allowing a negative answer for expansion?",
                        ["160", "20", "12", "28"], 2,
                        "Subtract the encoded size of 8 bytes from the original 20 bytes. The signed saving is 12."),
                    new("A row contains 7 runs. In this encoding each pair uses 3 bytes. How many encoded bytes are needed?",
                        ["22", "21", "7", "3"], 1,
                        "There are 7 symbol-count pairs at 3 bytes each, so the encoded row needs 21 bytes."),
                    new("Why is this run-length method lossless?",
                        ["The original sequence can be reconstructed exactly", "It always reduces size", "It removes unpopular colours", "It always uses one bit"], 0,
                        "A sequence of symbols and exact run counts specifies every original position."),
                    new("A raw row occupies 8 bytes. Its encoded form occupies 12 bytes. How many bytes are saved, allowing a negative answer for expansion?",
                        ["4", "20", "96", "-4"], 3,
                        "Subtract the encoded size of 12 bytes from the original 8 bytes. The signed saving is -4."),
                    new("A row contains 9 runs. In this encoding each pair uses 2 bytes. How many encoded bytes are needed?",
                        ["2", "19", "18", "9"], 2,
                        "There are 9 symbol-count pairs at 2 bytes each, so the encoded row needs 18 bytes."),
                    new("A raw row occupies 10 bytes. Its encoded form occupies 10 bytes. How many bytes are saved, allowing a negative answer for expansion?",
                        ["10", "0", "20", "100"], 1,
                        "Subtract the encoded size of 10 bytes from the original 10 bytes. The signed saving is 0.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Follow packets from sender to receiver",
                SpecRef: "ExaLearn · Year 9 Computing · Computational thinking",
                ConceptSummary: "Packet switching breaks data into units that can be forwarded independently through a network. Address information guides delivery. A protocol can add sequencing and checks, depending on the service required. Do not assume that all packets arrive in order. Follow a classroom model in which a message is split, numbered, routed and reassembled. Match each piece of information or operation to the particular delivery problem it addresses.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Connect addressing, ordering and recovery to distinct delivery needs.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Destination</text>
                    <text x="14" y="98" fill="#182845" font-size="13">address</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The packet carries the intended</text>
                    <text x="178" y="98" fill="#182845" font-size="13">destination address.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Sequence</text>
                    <text x="14" y="149" fill="#182845" font-size="13">information</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Units are labelled 1, 2 and 3 for</text>
                    <text x="178" y="149" fill="#182845" font-size="13">reassembly.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Error check</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The receiver recalculates a check value</text>
                    <text x="178" y="200" fill="#182845" font-size="13">and compares it.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Retransmission</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A missing unit is requested again under</text>
                    <text x="178" y="251" fill="#182845" font-size="13">a reliable protocol.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Connect addressing, ordering and recovery to distinct delivery needs.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Connect addressing, ordering and recovery to distinct delivery needs.",
                KeyRuleNote: "Follow a classroom model in which a message is split, numbered, routed and reassembled. Match each piece of information or operation to the particular delivery problem it addresses.",
                ExamplePrompt: "Follow a classroom model in which a message is split, numbered, routed and reassembled. Match each piece of information or operation to the particular delivery problem it addresses.",
                Steps:
                [
                    new("Destination address", "The packet carries the intended destination address. The destination is used when choosing an appropriate next hop."),
                    new("Sequence information", "Units are labelled 1, 2 and 3 for reassembly. Sequence information distinguishes the original position of each unit."),
                    new("Error check", "The receiver recalculates a check value and compares it. An error-detection check can flag some transmission errors."),
                    new("Retransmission", "A missing unit is requested again under a reliable protocol. A reliable protocol can arrange another transmission when delivery fails.")
                ],
                CommonPitfall: "Detection alone does not automatically correct or retransmit a damaged packet.",
                Questions:
                [
                    new("Which header detail helps direct the packet towards its receiver?",
                        ["Retransmission", "Destination address", "Sequence information", "Error check"], 1,
                        "The destination is used when choosing an appropriate next hop."),
                    new("What helps restore order after packets arrive in a different sequence?",
                        ["Destination address", "Sequence information", "Error check", "Retransmission"], 1,
                        "Sequence information distinguishes the original position of each unit."),
                    new("Which operation can flag a change in the received data?",
                        ["Sequence information", "Error check", "Retransmission", "Destination address"], 1,
                        "An error-detection check can flag some transmission errors."),
                    new("Which mechanism recovers a missing piece in this model?",
                        ["Error check", "Retransmission", "Destination address", "Sequence information"], 1,
                        "A reliable protocol can arrange another transmission when delivery fails."),
                    new("Do packets from one message always follow identical routes?",
                        ["Packets cannot be forwarded", "No, routes can differ", "Yes, because they share text", "Only the first packet moves"], 1,
                        "Each unit may be forwarded according to the network state and routing decisions."),
                    new("Which item tells a forwarding device where the packet is headed?",
                        ["The packet carries the intended destination address.", "Units are labelled 1, 2 and 3 for reassembly.", "The receiver recalculates a check value and compares it.", "A missing unit is requested again under a reliable protocol."], 0,
                        "The destination is used when choosing an appropriate next hop. The packet carries the intended destination address."),
                    new("Which information lets a receiver put the parts back in order?",
                        ["Units are labelled 1, 2 and 3 for reassembly.", "The receiver recalculates a check value and compares it.", "A missing unit is requested again under a reliable protocol.", "The packet carries the intended destination address."], 0,
                        "Sequence information distinguishes the original position of each unit. Units are labelled 1, 2 and 3 for reassembly."),
                    new("Which action tests whether the received content matches its check value?",
                        ["The receiver recalculates a check value and compares it.", "A missing unit is requested again under a reliable protocol.", "The packet carries the intended destination address.", "Units are labelled 1, 2 and 3 for reassembly."], 0,
                        "An error-detection check can flag some transmission errors. The receiver recalculates a check value and compares it."),
                    new("Which action actually supplies another copy of a lost packet?",
                        ["A missing unit is requested again under a reliable protocol.", "The packet carries the intended destination address.", "Units are labelled 1, 2 and 3 for reassembly.", "The receiver recalculates a check value and compares it."], 0,
                        "A reliable protocol can arrange another transmission when delivery fails. A missing unit is requested again under a reliable protocol."),
                    new("What does a successful simple error check prove?",
                        ["It passed that check, though some errors can be undetected", "No error is mathematically possible", "It guarantees the sender’s identity", "The message arrived first"], 0,
                        "A check has a defined detection capability and should not be overinterpreted.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Design a reversible run-length message format",
                SpecRef: "ExaLearn · Year 9 Computing · Project brief",
                ConceptSummary: "A compression format must let a decoder recover the exact original symbols. Specify the alphabet and separators, split the input into consecutive runs and check the round trip. Short or alternating messages may grow when metadata is added. Use uppercase letters only. Encode each run as a decimal count, a colon and a letter, with commas between runs. Encode AAABBCCCC, decode the result and test alternating letters, a single letter and a run of length twelve.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="A successful round trip returns exactly the original message, including order and repeated symbols.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Find runs</text>
                    <text x="178" y="81" fill="#182845" font-size="13">AAABBCCCC splits into AAA, BB and CCCC.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Encode</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The agreed encoding is 3:A,2:B,4:C.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Decode</text>
                    <text x="178" y="149" fill="#182845" font-size="13">2:B expands to BB.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Verify</text>
                    <text x="14" y="200" fill="#182845" font-size="13">reversibility</text>
                    <text x="178" y="183" fill="#182845" font-size="13">ABAB must decode back to ABAB.</text>
                    </svg>
                    """,
                DiagramCaption: "A successful round trip returns exactly the original message, including order and repeated symbols.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "A successful round trip returns exactly the original message, including order and repeated symbols.",
                KeyRuleNote: "A successful round trip returns exactly the original message, including order and repeated symbols.",
                ExamplePrompt: "Use uppercase letters only. Encode each run as a decimal count, a colon and a letter, with commas between runs. Encode AAABBCCCC, decode the result and test alternating letters, a single letter and a run of length twelve.",
                Steps:
                [
                    new("Find runs", "AAABBCCCC splits into AAA, BB and CCCC. Runs end when the next symbol differs."),
                    new("Encode", "The agreed encoding is 3:A,2:B,4:C. The count and symbol together describe how to expand a run."),
                    new("Decode", "2:B expands to BB. Decoding reverses the representation of each group."),
                    new("Verify reversibility", "ABAB must decode back to ABAB. A round-trip comparison can detect changes in order or repetition.")
                ],
                CommonPitfall: "Counting all occurrences of a letter across the whole message loses the positions of separated runs.",
                Questions:
                [
                    new("You separate neighbouring groups of identical letters. Which design step fits?",
                        ["Find runs", "Encode", "Decode", "Verify reversibility"], 0,
                        "Runs end when the next symbol differs."),
                    new("You turn the groups into a string using the written format. Which design step fits?",
                        ["Encode", "Decode", "Verify reversibility", "Find runs"], 0,
                        "The count and symbol together describe how to expand a run."),
                    new("You reconstruct the original characters from a pair. Which design step fits?",
                        ["Decode", "Verify reversibility", "Find runs", "Encode"], 0,
                        "Decoding reverses the representation of each group."),
                    new("You compare the full decoded text with the original input. Which design step fits?",
                        ["Verify reversibility", "Find runs", "Encode", "Decode"], 0,
                        "A round-trip comparison can detect changes in order or repetition."),
                    new("Which encoding represents twelve consecutive Z characters?",
                        ["12:Z", "1:2Z", "Z:12:Z", "1:Z,2:Z"], 0,
                        "The separator makes a multi-digit decimal count distinct from the letter."),
                    new("Which case note identifies the three consecutive groups?",
                        ["The agreed encoding is 3:A,2:B,4:C.", "2:B expands to BB.", "ABAB must decode back to ABAB.", "AAABBCCCC splits into AAA, BB and CCCC."], 3,
                        "Runs end when the next symbol differs. AAABBCCCC splits into AAA, BB and CCCC."),
                    new("Which case note records count and symbol for each group?",
                        ["2:B expands to BB.", "ABAB must decode back to ABAB.", "AAABBCCCC splits into AAA, BB and CCCC.", "The agreed encoding is 3:A,2:B,4:C."], 3,
                        "The count and symbol together describe how to expand a run. The agreed encoding is 3:A,2:B,4:C."),
                    new("Which case note repeats a symbol the specified number of times?",
                        ["ABAB must decode back to ABAB.", "AAABBCCCC splits into AAA, BB and CCCC.", "The agreed encoding is 3:A,2:B,4:C.", "2:B expands to BB."], 3,
                        "Decoding reverses the representation of each group. 2:B expands to BB."),
                    new("Which case note checks that separated runs keep their order?",
                        ["AAABBCCCC splits into AAA, BB and CCCC.", "The agreed encoding is 3:A,2:B,4:C.", "2:B expands to BB.", "ABAB must decode back to ABAB."], 3,
                        "A round-trip comparison can detect changes in order or repetition. ABAB must decode back to ABAB."),
                    new("Why might ABAB take more storage in this format?",
                        ["It has no symbols", "There are no runs", "The decoder ignores A", "Every single-letter run needs its own count and separators"], 3,
                        "Per-run metadata can outweigh any saving when runs are short.")
                ])
        ]);
}
