namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_M4
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 10, Code: "Y10-M4",
        Title: "Quadratic structure", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Read roots from factors",
                SpecRef: "ExaLearn · Year 10 Maths · Zero product",
                ConceptSummary: "If the product of two factors is zero, at least one factor must be zero. In a factorised quadratic, set each linear factor equal to zero separately. A repeated factor gives a repeated root at the same x-coordinate. Substitute each candidate into its factor to check that the factor becomes zero. The two factors become zero at 3 and 4; adding these roots gives 7.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="The two factors become zero at 3 and 4; adding these roots gives 7.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">(x − p)(x − q) = 0 gives roots p and q</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The two factors become zero at 3 and 4;</text>
                    <text x="178" y="132" fill="#182845" font-size="13">adding these roots gives 7.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">7</text>
                    </svg>
                    """,
                DiagramCaption: "The two factors become zero at 3 and 4; adding these roots gives 7.",
                KeyRuleLabel: "Zero product",
                KeyRuleFormula: "(x − p)(x − q) = 0 gives roots p and q",
                KeyRuleNote: "Substitute each candidate into its factor to check that the factor becomes zero.",
                ExamplePrompt: "For (x − 3)(x − 4) = 0, what is the sum of its two roots?",
                Steps:
                [
                    new("Identify the quantities", "For (x − 3)(x − 4) = 0, what is the sum of its two roots?"),
                    new("Choose a rule", "(x − p)(x − q) = 0 gives roots p and q. Substitute each candidate into its factor to check that the factor becomes zero."),
                    new("Calculate and interpret", "The two factors become zero at 3 and 4; adding these roots gives 7.")
                ],
                CommonPitfall: "Reading the signs inside brackets directly can reverse the signs of the roots.",
                Questions:
                [
                    new("For (x + 4)(x − 1) = 0, which root comes from the first factor?",
                        ["−1", "−4", "4", "1"], 1,
                        "Substituting minus four makes x plus four equal zero."),
                    new("For (x − 5)(x − 6) = 0, what is the sum of its two roots?",
                        ["11", "5", "6", "12"], 0,
                        "The two factors become zero at 5 and 6; adding these roots gives 11."),
                    new("For (x − 2)(x − 7) = 0, what is the sum of its two roots?",
                        ["14", "2", "7", "9"], 3,
                        "The two factors become zero at 2 and 7; adding these roots gives 9."),
                    new("What does a repeated root look like in factorised form?",
                        ["Two nonzero constants only", "A linear term only", "The same factor occurs twice", "No brackets"], 2,
                        "A repeated linear factor has the same zero on both occurrences."),
                    new("The roots of a monic quadratic are 4 and 3. What is its constant term?",
                        ["13", "12", "4", "3"], 1,
                        "Expanding the two linear factors multiplies their constant parts to give 12."),
                    new("For (x − 8)(x − 3) = 0, what is the sum of its two roots?",
                        ["11", "8", "3", "12"], 0,
                        "The two factors become zero at 8 and 3; adding these roots gives 11."),
                    new("Why set each factor to zero?",
                        ["Both factors must always equal one", "Their sum must vanish", "The leading term disappears", "A zero product needs a zero factor"], 3,
                        "Two nonzero real numbers cannot multiply to zero."),
                    new("The roots of a monic quadratic are 7 and 5. What is its constant term?",
                        ["12", "7", "35", "2"], 2,
                        "Expanding the two linear factors multiplies their constant parts to give 35."),
                    new("For (x − 4)(x − 9) = 0, what is the sum of its two roots?",
                        ["9", "13", "36", "4"], 1,
                        "The two factors become zero at 4 and 9; adding these roots gives 13."),
                    new("The roots of a monic quadratic are 9 and 2. What is its constant term?",
                        ["18", "9", "2", "19"], 0,
                        "Expanding the two linear factors multiplies their constant parts to give 18.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Read a turning point",
                SpecRef: "ExaLearn · Year 10 Maths · Completed square",
                ConceptSummary: "The squared part of a completed-square expression is smallest when its contents equal zero. For a positive coefficient the graph opens upwards, so that point gives the minimum. The constant outside the square sets its height. Substitution on either side of h by the same distance gives equal heights. One unit away from 3, the square is one. Add 4 to obtain 5.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="One unit away from 3, the square is one. Add 4 to obtain 5.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">y = (x − h)² + k has minimum k at x = h</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">One unit away from 3, the square is one.</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Add 4 to obtain 5.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">5</text>
                    </svg>
                    """,
                DiagramCaption: "One unit away from 3, the square is one. Add 4 to obtain 5.",
                KeyRuleLabel: "Completed square",
                KeyRuleFormula: "y = (x − h)² + k has minimum k at x = h",
                KeyRuleNote: "Substitution on either side of h by the same distance gives equal heights.",
                ExamplePrompt: "For y = (x − 3)² + 4, what is y when x is one unit above 3?",
                Steps:
                [
                    new("Identify the quantities", "For y = (x − 3)² + 4, what is y when x is one unit above 3?"),
                    new("Choose a rule", "y = (x − h)² + k has minimum k at x = h. Substitution on either side of h by the same distance gives equal heights."),
                    new("Calculate and interpret", "One unit away from 3, the square is one. Add 4 to obtain 5.")
                ],
                CommonPitfall: "The horizontal shift has the opposite sign from the term written after x inside the bracket.",
                Questions:
                [
                    new("For y = (x − 2)² + 7, what is the minimum value?",
                        ["7", "2", "9", "−7"], 0,
                        "A square cannot be negative, so adding seven gives the lowest value seven."),
                    new("For y = (x − 5)² + 6, what is y when x is one unit above 5?",
                        ["5", "6", "8", "7"], 3,
                        "One unit away from 5, the square is one. Add 6 to obtain 7."),
                    new("For y = (x − 2)² + 7, what is y when x is one unit above 2?",
                        ["14", "2", "8", "9"], 2,
                        "One unit away from 2, the square is one. Add 7 to obtain 8."),
                    new("Which points have equal height on y = (x − 4)²?",
                        ["x = 5 and x = 7", "x = 3 and x = 5", "x = 2 and x = 3", "x = 0 and x = 4"], 1,
                        "Three and five are both one unit from the axis of symmetry at four."),
                    new("For y = (x − 4)² + 3, what x-coordinate gives its minimum?",
                        ["4", "3", "5", "6"], 0,
                        "The square becomes zero when x equals 4, so the minimum occurs at x = 4."),
                    new("For y = (x − 8)² + 3, what is y when x is one unit above 8?",
                        ["8", "3", "5", "4"], 3,
                        "One unit away from 8, the square is one. Add 3 to obtain 4."),
                    new("What changes if the coefficient of the square is negative?",
                        ["The square is never zero", "The graph has no turning point", "The turning point becomes a maximum", "The graph becomes a line"], 2,
                        "A negative squared term lowers the graph on either side of the turning point."),
                    new("For y = (x − 7)² + 5, what x-coordinate gives its minimum?",
                        ["35", "7", "2", "12"], 1,
                        "The square becomes zero when x equals 7, so the minimum occurs at x = 7."),
                    new("For y = (x − 4)² + 9, what is y when x is one unit above 4?",
                        ["10", "13", "36", "4"], 0,
                        "One unit away from 4, the square is one. Add 9 to obtain 10."),
                    new("For y = (x − 9)² + 2, what x-coordinate gives its minimum?",
                        ["2", "10", "11", "9"], 3,
                        "The square becomes zero when x equals 9, so the minimum occurs at x = 9.")
                ])
        ]);
}
