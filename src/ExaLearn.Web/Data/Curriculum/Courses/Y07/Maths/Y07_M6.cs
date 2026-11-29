namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_M6
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 7, Code: "Y7-M6",
        Title: "Patterns and algebra", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Find terms in an arithmetic sequence",
                SpecRef: "ExaLearn · Year 7 Maths · Term position",
                ConceptSummary: "Term numbers start at one. In a sequence with first term 4, reaching term n takes n minus one equal jumps. A positive common difference moves up the number line. The first term is reached before making any jumps. Starting at 4, take one fewer jump than the position 4. Each jump is 3, giving 13.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Starting at 4, take one fewer jump than the position 4. Each jump is 3, giving 13.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">term = first + (position − 1) ×</text>
                    <text x="178" y="98" fill="#182845" font-size="13">difference</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Starting at 4, take one fewer jump than</text>
                    <text x="178" y="149" fill="#182845" font-size="13">the position 4. Each jump is 3, giving</text>
                    <text x="178" y="166" fill="#182845" font-size="13">13.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">13</text>
                    </svg>
                    """,
                DiagramCaption: "Starting at 4, take one fewer jump than the position 4. Each jump is 3, giving 13.",
                KeyRuleLabel: "Term position",
                KeyRuleFormula: "term = first + (position − 1) × difference",
                KeyRuleNote: "The first term is reached before making any jumps.",
                ExamplePrompt: "A sequence starts at 4 and increases by 3. What is term 4?",
                Steps:
                [
                    new("Identify the quantities", "A sequence starts at 4 and increases by 3. What is term 4?"),
                    new("Choose a rule", "term = first + (position − 1) × difference. The first term is reached before making any jumps."),
                    new("Calculate and interpret", "Starting at 4, take one fewer jump than the position 4. Each jump is 3, giving 13.")
                ],
                CommonPitfall: "Taking n jumps overshoots the target by one term.",
                Questions:
                [
                    new("Which is always constant in an arithmetic sequence?",
                        ["Difference between neighbours", "Ratio of neighbours", "Sum of all terms", "Position number"], 0,
                        "Every step adds the same signed difference."),
                    new("A sequence starts at 4 and increases by 5. What is term 6?",
                        ["5", "6", "30", "29"], 3,
                        "Starting at 4, take one fewer jump than the position 6. Each jump is 5, giving 29."),
                    new("A sequence starts at 4 and increases by 2. What is term 7?",
                        ["14", "2", "16", "9"], 2,
                        "Starting at 4, take one fewer jump than the position 7. Each jump is 2, giving 16."),
                    new("Term 1 is 9. How many jumps reach term 6?",
                        ["15", "5", "6", "9"], 1,
                        "There are five intervals between positions one and six."),
                    new("Term 1 is 4 and term 2 is 3. What is the signed common difference?",
                        ["-1", "4", "3", "0"], 0,
                        "Subtract the first term 4 from the second term 3 to get a change of -1."),
                    new("A sequence starts at 4 and increases by 8. What is term 3?",
                        ["8", "3", "21", "20"], 3,
                        "Starting at 4, take one fewer jump than the position 3. Each jump is 8, giving 20."),
                    new("Which sequence has difference −2?",
                        ["7, 4, 1", "2, 2, 2", "7, 5, 3", "2, 4, 6"], 2,
                        "Both successive subtractions reduce the value by two."),
                    new("Term 1 is 7 and term 2 is 5. What is the signed common difference?",
                        ["35", "-2", "2", "12"], 1,
                        "Subtract the first term 7 from the second term 5 to get a change of -2."),
                    new("A sequence starts at 4 and increases by 4. What is term 9?",
                        ["36", "13", "4", "9"], 0,
                        "Starting at 4, take one fewer jump than the position 9. Each jump is 4, giving 36."),
                    new("Term 1 is 9 and term 2 is 2. What is the signed common difference?",
                        ["9", "2", "-6", "-7"], 3,
                        "Subtract the first term 9 from the second term 2 to get a change of -7.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Evaluate a two-step rule",
                SpecRef: "ExaLearn · Year 7 Maths · Function machine",
                ConceptSummary: "A function machine takes an input, applies two operations in order and produces an output. Write the intermediate value before doing the second operation. Reverse the operations in reverse order to recover a missing input. Undo addition before undoing multiplication. Triple 3 first, then add 4. The final output is 13.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Triple 3 first, then add 4. The final output is 13.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">output = 3 × input + offset</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Triple 3 first, then add 4. The final</text>
                    <text x="178" y="132" fill="#182845" font-size="13">output is 13.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">13</text>
                    </svg>
                    """,
                DiagramCaption: "Triple 3 first, then add 4. The final output is 13.",
                KeyRuleLabel: "Function machine",
                KeyRuleFormula: "output = 3 × input + offset",
                KeyRuleNote: "Undo addition before undoing multiplication.",
                ExamplePrompt: "A rule triples input 3 then adds 4. What is the output?",
                Steps:
                [
                    new("Identify the quantities", "A rule triples input 3 then adds 4. What is the output?"),
                    new("Choose a rule", "output = 3 × input + offset. Undo addition before undoing multiplication."),
                    new("Calculate and interpret", "Triple 3 first, then add 4. The final output is 13.")
                ],
                CommonPitfall: "Subtracting the offset after dividing the output reverses the steps in the wrong order.",
                Questions:
                [
                    new("Which word describes the value before the machine operates?",
                        ["Output", "Remainder", "Product only", "Input"], 3,
                        "The input is the value supplied to a rule."),
                    new("A rule triples input 5 then adds 6. What is the output?",
                        ["6", "22", "21", "5"], 2,
                        "Triple 5 first, then add 6. The final output is 21."),
                    new("A rule triples input 2 then adds 7. What is the output?",
                        ["2", "13", "9", "14"], 1,
                        "Triple 2 first, then add 7. The final output is 13."),
                    new("How do you undo multiplication by three?",
                        ["Divide by three", "Subtract three", "Add three", "Square the number"], 0,
                        "Division reverses multiplication by the same nonzero factor."),
                    new("A rule triples a number and adds 2, giving 17. What was the input?",
                        ["17", "2", "6", "5"], 3,
                        "Subtract the offset 2 from 17, then divide by three to recover 5."),
                    new("A rule triples input 8 then adds 3. What is the output?",
                        ["3", "28", "27", "8"], 2,
                        "Triple 8 first, then add 3. The final output is 27."),
                    new("For output = 3x + 5, increasing x by one increases the output by how much?",
                        ["8", "3", "1", "5"], 1,
                        "The offset stays fixed while the product increases by three."),
                    new("A rule triples a number and adds 7, giving 22. What was the input?",
                        ["5", "29", "154", "22"], 0,
                        "Subtract the offset 7 from 22, then divide by three to recover 5."),
                    new("A rule triples input 4 then adds 9. What is the output?",
                        ["13", "36", "4", "21"], 3,
                        "Triple 4 first, then add 9. The final output is 21."),
                    new("A rule triples a number and adds 1, giving 10. What was the input?",
                        ["1", "4", "3", "10"], 2,
                        "Subtract the offset 1 from 10, then divide by three to recover 3.")
                ])
        ]);
}
