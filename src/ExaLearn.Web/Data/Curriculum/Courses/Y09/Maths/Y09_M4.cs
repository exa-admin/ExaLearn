namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_M4
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 9, Code: "Y9-M4",
        Title: "Linear graphs and rates", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Interpret a tariff graph",
                SpecRef: "ExaLearn · Year 9 Maths · Linear tariff",
                ConceptSummary: "A straight-line tariff has a fixed charge and a constant rate per unit. The fixed charge appears at zero use. On a graph it is the vertical intercept, while the rate determines how steeply the cost rises. Compare costs over the same change in units to identify the rate. Begin with the fixed £4 and add 4 units at £3 each, giving £16.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Begin with the fixed £4 and add 4 units at £3 each, giving £16.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">cost = fixed fee + units × rate</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Begin with the fixed £4 and add 4 units</text>
                    <text x="178" y="132" fill="#182845" font-size="13">at £3 each, giving £16.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">16</text>
                    </svg>
                    """,
                DiagramCaption: "Begin with the fixed £4 and add 4 units at £3 each, giving £16.",
                KeyRuleLabel: "Linear tariff",
                KeyRuleFormula: "cost = fixed fee + units × rate",
                KeyRuleNote: "Compare costs over the same change in units to identify the rate.",
                ExamplePrompt: "A service charges a fixed £4 plus £3 per unit. What does 4 units cost in pounds?",
                Steps:
                [
                    new("Identify the quantities", "A service charges a fixed £4 plus £3 per unit. What does 4 units cost in pounds?"),
                    new("Choose a rule", "cost = fixed fee + units × rate. Compare costs over the same change in units to identify the rate."),
                    new("Calculate and interpret", "Begin with the fixed £4 and add 4 units at £3 each, giving £16.")
                ],
                CommonPitfall: "Using the total charge as the rate ignores the fixed part of the bill.",
                Questions:
                [
                    new("Which point gives the fixed fee?",
                        ["The steepest point", "Where cost is greatest", "Where the line meets the cost axis", "The last printed point"], 2,
                        "At zero units the variable charge is zero."),
                    new("A service charges a fixed £4 plus £5 per unit. What does 6 units cost in pounds?",
                        ["35", "34", "5", "6"], 1,
                        "Begin with the fixed £4 and add 6 units at £5 each, giving £34."),
                    new("A service charges a fixed £4 plus £2 per unit. What does 7 units cost in pounds?",
                        ["18", "9", "14", "2"], 0,
                        "Begin with the fixed £4 and add 7 units at £2 each, giving £18."),
                    new("Which change shifts the whole line upwards without changing slope?",
                        ["Double the unit rate", "Halve the unit rate", "Reverse both axes", "Increase the fixed fee"], 3,
                        "Adding a constant raises every cost by the same amount."),
                    new("A bill of £19 includes a £4 fixed fee and £3 per unit. How many units were used?",
                        ["19", "3", "5", "57"], 2,
                        "Remove the £4 fixed fee then divide by £3 per unit to get 5 units."),
                    new("A service charges a fixed £4 plus £8 per unit. What does 3 units cost in pounds?",
                        ["29", "28", "8", "3"], 1,
                        "Begin with the fixed £4 and add 3 units at £8 each, giving £28."),
                    new("A straight tariff graph with zero fixed charge shows what relationship?",
                        ["Direct proportion", "Inverse proportion", "Quadratic growth", "A constant cost"], 0,
                        "A constant price per unit with zero intercept gives direct proportion."),
                    new("A bill of £32 includes a £4 fixed fee and £7 per unit. How many units were used?",
                        ["32", "7", "5", "4"], 3,
                        "Remove the £4 fixed fee then divide by £7 per unit to get 4 units."),
                    new("A service charges a fixed £4 plus £4 per unit. What does 9 units cost in pounds?",
                        ["36", "4", "40", "13"], 2,
                        "Begin with the fixed £4 and add 9 units at £4 each, giving £40."),
                    new("A bill of £22 includes a £4 fixed fee and £2 per unit. How many units were used?",
                        ["44", "9", "20", "24"], 1,
                        "Remove the £4 fixed fee then divide by £2 per unit to get 9 units.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Calculate a gradient from changes",
                SpecRef: "ExaLearn · Year 9 Maths · Gradient",
                ConceptSummary: "Gradient measures vertical change per unit horizontal change. Use two different points and subtract their coordinates in the same order. A downward slope has a negative gradient when moving to the right. A horizontal line has zero vertical change and therefore zero gradient. The signed rise 12 divided by the horizontal run 3 gives gradient 4.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="The signed rise 12 divided by the horizontal run 3 gives gradient 4.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">gradient = change in y ÷ change in x</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The signed rise 12 divided by the</text>
                    <text x="178" y="132" fill="#182845" font-size="13">horizontal run 3 gives gradient 4.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">4</text>
                    </svg>
                    """,
                DiagramCaption: "The signed rise 12 divided by the horizontal run 3 gives gradient 4.",
                KeyRuleLabel: "Gradient",
                KeyRuleFormula: "gradient = change in y ÷ change in x",
                KeyRuleNote: "A horizontal line has zero vertical change and therefore zero gradient.",
                ExamplePrompt: "A line changes vertically by 12 as x increases by 3. What is its gradient?",
                Steps:
                [
                    new("Identify the quantities", "A line changes vertically by 12 as x increases by 3. What is its gradient?"),
                    new("Choose a rule", "gradient = change in y ÷ change in x. A horizontal line has zero vertical change and therefore zero gradient."),
                    new("Calculate and interpret", "The signed rise 12 divided by the horizontal run 3 gives gradient 4.")
                ],
                CommonPitfall: "Taking one coordinate difference in the reverse order gives the wrong sign.",
                Questions:
                [
                    new("Which line has zero gradient?",
                        ["Any line through the origin", "A horizontal line", "A vertical line", "Every diagonal line"], 1,
                        "Its y-coordinate is constant as x changes."),
                    new("A line changes vertically by -10 as x increases by 2. What is its gradient?",
                        ["-5", "12", "-8", "-20"], 0,
                        "The signed rise -10 divided by the horizontal run 2 gives gradient -5."),
                    new("A line changes vertically by 0 as x increases by 5. What is its gradient?",
                        ["5", "1", "2", "0"], 3,
                        "The signed rise 0 divided by the horizontal run 5 gives gradient 0."),
                    new("A line slopes down as x rises. What sign is its gradient?",
                        ["Always zero", "Always undefined", "Negative", "Positive"], 2,
                        "Vertical change is negative while horizontal change is positive."),
                    new("A line has gradient 4. When x increases by 3, what is the signed change in y?",
                        ["13", "12", "4", "3"], 1,
                        "Each horizontal unit changes y by 4; over 3 units the total change is 12."),
                    new("A line changes vertically by 21 as x increases by 7. What is its gradient?",
                        ["3", "14", "28", "147"], 0,
                        "The signed rise 21 divided by the horizontal run 7 gives gradient 3."),
                    new("Why are two different x-values needed?",
                        ["To guarantee positive slope", "To make the line regular", "To find a square root", "To avoid a zero denominator"], 3,
                        "Division by zero cannot define the gradient of a vertical line."),
                    new("A line has gradient 7. When x increases by 5, what is the signed change in y?",
                        ["12", "7", "35", "2"], 2,
                        "Each horizontal unit changes y by 7; over 5 units the total change is 35."),
                    new("A line changes vertically by -18 as x increases by 6. What is its gradient?",
                        ["-108", "-3", "24", "-12"], 1,
                        "The signed rise -18 divided by the horizontal run 6 gives gradient -3."),
                    new("A line has gradient 9. When x increases by 2, what is the signed change in y?",
                        ["18", "9", "2", "19"], 0,
                        "Each horizontal unit changes y by 9; over 2 units the total change is 18.")
                ])
        ]);
}
