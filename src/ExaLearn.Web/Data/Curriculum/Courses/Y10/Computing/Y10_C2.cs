namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 10, Code: "Y10-C2",
        Title: "Trace and compare algorithms", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Count comparisons in a linear search",
                SpecRef: "ExaLearn · Year 10 Computing · Linear search cost",
                ConceptSummary: "In an unsorted list, a sequential search can compare each element with a target and stop at the first match. A successful match at zero-based index k requires k plus one comparisons. If the target is absent, the search must inspect every item. Use the first occurrence when duplicates appear. The search stops as soon as it succeeds. Indices from zero through 4 are inspected inclusively, giving 5 comparisons.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Indices from zero through 4 are inspected inclusively, giving 5 comparisons.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">first match at index k → k + 1</text>
                    <text x="178" y="98" fill="#182845" font-size="13">comparisons</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Indices from zero through 4 are</text>
                    <text x="178" y="149" fill="#182845" font-size="13">inspected inclusively, giving 5</text>
                    <text x="178" y="166" fill="#182845" font-size="13">comparisons.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">5</text>
                    </svg>
                    """,
                DiagramCaption: "Indices from zero through 4 are inspected inclusively, giving 5 comparisons.",
                KeyRuleLabel: "Linear search cost",
                KeyRuleFormula: "first match at index k → k + 1 comparisons",
                KeyRuleNote: "Use the first occurrence when duplicates appear. The search stops as soon as it succeeds.",
                ExamplePrompt: "In a list of 12 items, the first match is at zero-based index 4. How many elements are inspected?",
                Steps:
                [
                    new("Identify the quantities", "In a list of 12 items, the first match is at zero-based index 4. How many elements are inspected?"),
                    new("Choose a rule", "first match at index k → k + 1 comparisons. Use the first occurrence when duplicates appear. The search stops as soon as it succeeds."),
                    new("Calculate and interpret", "Indices from zero through 4 are inspected inclusively, giving 5 comparisons.")
                ],
                CommonPitfall: "Confusing the zero-based index with the number of comparisons undercounts by one.",
                Questions:
                [
                    new("What is the best case for a nonempty list?",
                        ["The list must be reversed", "The first item matches", "The item is missing", "The final item matches"], 1,
                        "The first comparison immediately completes the search."),
                    new("In a list of 10 items, the first match is at zero-based index 0. How many elements are inspected?",
                        ["1", "0", "10", "2"], 0,
                        "Indices from zero through 0 are inspected inclusively, giving 1 comparisons."),
                    new("In a list of 8 items, the first match is at zero-based index 7. How many elements are inspected?",
                        ["7", "9", "10", "8"], 3,
                        "Indices from zero through 7 are inspected inclusively, giving 8 comparisons."),
                    new("Which search requires sorted data to discard half safely?",
                        ["A full scan counting matches", "A scan for the maximum", "Binary search", "Linear search"], 2,
                        "Binary search infers which half can contain the target from the order."),
                    new("A target is absent in each of 2 unsorted lists of length 9. How many equality checks does a full linear search of every list make?",
                        ["19", "18", "9", "2"], 1,
                        "Each unsuccessful search checks all 9 elements. Across 2 lists this gives 18 checks."),
                    new("In a list of 20 items, the first match is at zero-based index 10. How many elements are inspected?",
                        ["11", "200", "20", "10"], 0,
                        "Indices from zero through 10 are inspected inclusively, giving 11 comparisons."),
                    new("Which complexity describes a worst-case linear search on n items?",
                        ["O(1)", "O(log n)", "O(n²)", "O(n)"], 3,
                        "It may inspect each item once, so the work grows linearly."),
                    new("A target is absent in each of 4 unsorted lists of length 5. How many equality checks does a full linear search of every list make?",
                        ["5", "4", "20", "9"], 2,
                        "Each unsuccessful search checks all 5 elements. Across 4 lists this gives 20 checks."),
                    new("In a list of 15 items, the first match is at zero-based index 2. How many elements are inspected?",
                        ["15", "3", "17", "30"], 1,
                        "Indices from zero through 2 are inspected inclusively, giving 3 comparisons."),
                    new("A target is absent in each of 3 unsorted lists of length 12. How many equality checks does a full linear search of every list make?",
                        ["36", "12", "3", "37"], 0,
                        "Each unsuccessful search checks all 12 elements. Across 3 lists this gives 36 checks.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Explain an insertion-sort trace",
                SpecRef: "ExaLearn · Year 10 Computing · Computational thinking",
                ConceptSummary: "Insertion sort maintains a sorted prefix and extends it by one item. Save the new key before shifting larger values, otherwise its value can be overwritten. Tracing one pass separates movement inside the array from comparisons that decide when to stop. Trace inserting 4 into the sorted prefix [2, 5, 8]. The complete array begins [2, 5, 8, 4]. At each stage identify which operation protects the invariant that the completed prefix is sorted.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Computational thinking. Maintain a sorted prefix and insert one saved key into its correct gap.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Save the key</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Keep 4 in a separate variable.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Shift right</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Copy 8 and then 5 one position to the</text>
                    <text x="178" y="132" fill="#182845" font-size="13">right.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Stop the scan</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Stop on reaching 2 because 2 is no</text>
                    <text x="178" y="183" fill="#182845" font-size="13">greater than 4.</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Fill the gap</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Write 4 into the slot between 2 and 5.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Maintain a sorted prefix and insert one saved key into its correct gap.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Maintain a sorted prefix and insert one saved key into its correct gap.",
                KeyRuleNote: "Trace inserting 4 into the sorted prefix [2, 5, 8]. The complete array begins [2, 5, 8, 4]. At each stage identify which operation protects the invariant that the completed prefix is sorted.",
                ExamplePrompt: "Trace inserting 4 into the sorted prefix [2, 5, 8]. The complete array begins [2, 5, 8, 4]. At each stage identify which operation protects the invariant that the completed prefix is sorted.",
                Steps:
                [
                    new("Save the key", "Keep 4 in a separate variable. Saving the key preserves it while array slots are being reused."),
                    new("Shift right", "Copy 8 and then 5 one position to the right. Moving from right to left protects still-needed values during shifting."),
                    new("Stop the scan", "Stop on reaching 2 because 2 is no greater than 4. All earlier entries are at most two and can remain in place."),
                    new("Fill the gap", "Write 4 into the slot between 2 and 5. Placing the saved key in the gap restores a sorted prefix one element longer.")
                ],
                CommonPitfall: "A sorted prefix does not mean that the remaining suffix has already been sorted.",
                Questions:
                [
                    new("Which action avoids losing the incoming value during shifts?",
                        ["Save the key", "Shift right", "Stop the scan", "Fill the gap"], 0,
                        "Saving the key preserves it while array slots are being reused."),
                    new("Which operation opens room without discarding larger values?",
                        ["Shift right", "Stop the scan", "Fill the gap", "Save the key"], 0,
                        "Moving from right to left protects still-needed values during shifting."),
                    new("Which comparison shows that the insertion position has been found?",
                        ["Stop the scan", "Fill the gap", "Save the key", "Shift right"], 0,
                        "All earlier entries are at most two and can remain in place."),
                    new("Which operation completes the new sorted prefix?",
                        ["Fill the gap", "Save the key", "Shift right", "Stop the scan"], 0,
                        "Placing the saved key in the gap restores a sorted prefix one element longer."),
                    new("How many existing values shift when inserting 9 at the end of [2, 5, 8]?",
                        ["0", "1", "2", "3"], 0,
                        "No prefix value is greater than nine, so no existing value moves."),
                    new("Which operation must happen before its original slot is overwritten?",
                        ["Copy 8 and then 5 one position to the right.", "Stop on reaching 2 because 2 is no greater than 4.", "Write 4 into the slot between 2 and 5.", "Keep 4 in a separate variable."], 3,
                        "Saving the key preserves it while array slots are being reused. Keep 4 in a separate variable."),
                    new("Which action moves the two larger elements while keeping their order?",
                        ["Stop on reaching 2 because 2 is no greater than 4.", "Write 4 into the slot between 2 and 5.", "Keep 4 in a separate variable.", "Copy 8 and then 5 one position to the right."], 3,
                        "Moving from right to left protects still-needed values during shifting. Copy 8 and then 5 one position to the right."),
                    new("Which stage uses the fact that earlier prefix entries are already sorted?",
                        ["Write 4 into the slot between 2 and 5.", "Keep 4 in a separate variable.", "Copy 8 and then 5 one position to the right.", "Stop on reaching 2 because 2 is no greater than 4."], 3,
                        "All earlier entries are at most two and can remain in place. Stop on reaching 2 because 2 is no greater than 4."),
                    new("Which action gives the final array [2, 4, 5, 8]?",
                        ["Keep 4 in a separate variable.", "Copy 8 and then 5 one position to the right.", "Stop on reaching 2 because 2 is no greater than 4.", "Write 4 into the slot between 2 and 5."], 3,
                        "Placing the saved key in the gap restores a sorted prefix one element longer. Write 4 into the slot between 2 and 5."),
                    new("How can equal keys retain their original order?",
                        ["Always move equal keys too", "Reverse the prefix", "Discard duplicates", "Shift only keys strictly greater than the incoming key"], 3,
                        "Leaving equal earlier records in place makes insertion stable.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Choose a search strategy for a directory",
                SpecRef: "ExaLearn · Year 10 Computing · Project brief",
                ConceptSummary: "An algorithm choice depends on the assumptions you can guarantee and how often the task is repeated. Test more than a successful middle item. Missing targets, items at the ends and duplicate keys can expose undocumented behaviour. A directory contains 4, 9, 13, 21 and 30 in sorted order. The contract returns any matching zero-based index or −1 when absent. Trace binary search for 21 and 8, then design a test for a directory that receives unsorted entries.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="State the ordering precondition and specify the result for both success and failure.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Precondition</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The list must be sorted before binary</text>
                    <text x="178" y="98" fill="#182845" font-size="13">search.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Successful trace</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A lower midpoint of index 2 gives 13,</text>
                    <text x="178" y="149" fill="#182845" font-size="13">then index 3 gives 21.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Missing result</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A search for 8 ends with an empty</text>
                    <text x="178" y="200" fill="#182845" font-size="13">interval and returns −1.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Alternative</text>
                    <text x="14" y="251" fill="#182845" font-size="13">strategy</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Scan each entry when ordering is not</text>
                    <text x="178" y="251" fill="#182845" font-size="13">guaranteed.</text>
                    </svg>
                    """,
                DiagramCaption: "State the ordering precondition and specify the result for both success and failure.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "State the ordering precondition and specify the result for both success and failure.",
                KeyRuleNote: "State the ordering precondition and specify the result for both success and failure.",
                ExamplePrompt: "A directory contains 4, 9, 13, 21 and 30 in sorted order. The contract returns any matching zero-based index or −1 when absent. Trace binary search for 21 and 8, then design a test for a directory that receives unsorted entries.",
                Steps:
                [
                    new("Precondition", "The list must be sorted before binary search. Binary search relies on ordering to discard half the remaining positions."),
                    new("Successful trace", "A lower midpoint of index 2 gives 13, then index 3 gives 21. The search keeps the right interval and finds 21 at index three."),
                    new("Missing result", "A search for 8 ends with an empty interval and returns −1. An empty candidate interval means no matching key remains."),
                    new("Alternative strategy", "Scan each entry when ordering is not guaranteed. Linear search examines entries directly and works on an unsorted list.")
                ],
                CommonPitfall: "Choosing binary search for an unsorted directory breaks its elimination step even when some searches happen to succeed.",
                Questions:
                [
                    new("A new record is appended in the wrong place. Which decision fits?",
                        ["Successful trace", "Missing result", "Alternative strategy", "Precondition"], 3,
                        "Binary search relies on ordering to discard half the remaining positions."),
                    new("You trace the search for an existing key greater than the first midpoint. Which decision fits?",
                        ["Missing result", "Alternative strategy", "Precondition", "Successful trace"], 3,
                        "The search keeps the right interval and finds 21 at index three."),
                    new("The target is between stored values but never equals one. Which decision fits?",
                        ["Alternative strategy", "Precondition", "Successful trace", "Missing result"], 3,
                        "An empty candidate interval means no matching key remains."),
                    new("Updates leave the directory unsorted and it is searched only once. Which decision fits?",
                        ["Precondition", "Successful trace", "Missing result", "Alternative strategy"], 3,
                        "Linear search examines entries directly and works on an unsorted list."),
                    new("For [4, 9, 9, 21], which result satisfies the stated contract when searching for 9?",
                        ["Only index 0", "Only −1", "Both indices must be added", "Either index 1 or index 2"], 3,
                        "The contract permits any matching zero-based index."),
                    new("Which case note identifies an assumption that an update may break?",
                        ["A search for 8 ends with an empty interval and returns −1.", "Scan each entry when ordering is not guaranteed.", "The list must be sorted before binary search.", "A lower midpoint of index 2 gives 13, then index 3 gives 21."], 2,
                        "Binary search relies on ordering to discard half the remaining positions. The list must be sorted before binary search."),
                    new("Which case note shows the stored position of the requested key?",
                        ["Scan each entry when ordering is not guaranteed.", "The list must be sorted before binary search.", "A lower midpoint of index 2 gives 13, then index 3 gives 21.", "A search for 8 ends with an empty interval and returns −1."], 2,
                        "The search keeps the right interval and finds 21 at index three. A lower midpoint of index 2 gives 13, then index 3 gives 21."),
                    new("Which case note specifies the failure output?",
                        ["The list must be sorted before binary search.", "A lower midpoint of index 2 gives 13, then index 3 gives 21.", "A search for 8 ends with an empty interval and returns −1.", "Scan each entry when ordering is not guaranteed."], 2,
                        "An empty candidate interval means no matching key remains. A search for 8 ends with an empty interval and returns −1."),
                    new("Which case note avoids relying on a false ordering assumption?",
                        ["A lower midpoint of index 2 gives 13, then index 3 gives 21.", "A search for 8 ends with an empty interval and returns −1.", "Scan each entry when ordering is not guaranteed.", "The list must be sorted before binary search."], 2,
                        "Linear search examines entries directly and works on an unsorted list. Scan each entry when ordering is not guaranteed."),
                    new("Which test checks the empty directory case?",
                        ["Search [4,9] for 9", "Sort [4]", "Search [] for 4 and expect −1", "Search [4] for 4 and expect 0"], 2,
                        "An empty list should reach the failure result without reading an item.")
                ])
        ]);
}
