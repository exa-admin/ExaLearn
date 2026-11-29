namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_M5
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 6, Code: "Y6-M5",
        Title: "Ratio and coordinates", DisplayOrder: 5,
        Lessons:
        [
            new LessonSpec(
                Code: "5.1",
                Title: "Share a total in a ratio",
                SpecRef: "ExaLearn · Year 6 Maths · Ratio shares",
                ConceptSummary: "A ratio describes relative shares. For a split in the ratio 2 to 3 there are five equal units altogether. Find the value of one unit before combining two units for the smaller share or three for the larger share. For a 2 to 3 split, multiply one unit by two or three to obtain the required share. Five units share 30 counters. Multiplying one unit by 2 gives 12 counters.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Five units share 30 counters. Multiplying one unit by 2 gives 12 counters.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">one unit = total ÷ sum of ratio parts</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Five units share 30 counters.</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Multiplying one unit by 2 gives 12</text>
                    <text x="178" y="149" fill="#182845" font-size="13">counters.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Five units share 30 counters. Multiplying one unit by 2 gives 12 counters.",
                KeyRuleLabel: "Ratio shares",
                KeyRuleFormula: "one unit = total ÷ sum of ratio parts",
                KeyRuleNote: "For a 2 to 3 split, multiply one unit by two or three to obtain the required share.",
                ExamplePrompt: "Share 30 counters in the ratio 2 to 3. How many go to the group receiving 2 parts?",
                Steps:
                [
                    new("Identify the quantities", "Share 30 counters in the ratio 2 to 3. How many go to the group receiving 2 parts?"),
                    new("Choose a rule", "one unit = total ÷ sum of ratio parts. For a 2 to 3 split, multiply one unit by two or three to obtain the required share."),
                    new("Calculate and interpret", "Five units share 30 counters. Multiplying one unit by 2 gives 12 counters.")
                ],
                CommonPitfall: "Dividing by the difference between the ratio numbers gives the wrong unit size.",
                Questions:
                [
                    new("In a 3 to 4 ratio, how many units make the whole?",
                        ["4", "7", "1", "12"], 1,
                        "The total number of equal units is three plus four."),
                    new("Share 45 counters in the ratio 2 to 3. How many go to the group receiving 3 parts?",
                        ["27", "42", "48", "135"], 0,
                        "Five units share 45 counters. Multiplying one unit by 3 gives 27 counters."),
                    new("Share 65 counters in the ratio 2 to 3. How many go to the group receiving 2 parts?",
                        ["65", "2", "27", "26"], 3,
                        "Five units share 65 counters. Multiplying one unit by 2 gives 26 counters."),
                    new("Which ratio is equivalent to 2 to 3?",
                        ["2 to 6", "4 to 3", "4 to 6", "3 to 4"], 2,
                        "Both sides were multiplied by the same factor of two."),
                    new("In a 2 to 3 split, 12 counters represent 2 parts. How many counters were shared altogether?",
                        ["2", "30", "24", "12"], 1,
                        "One part is 12 divided by 2. All five parts together give 30 counters."),
                    new("Share 20 counters in the ratio 2 to 3. How many go to the group receiving 3 parts?",
                        ["12", "20", "3", "13"], 0,
                        "Five units share 20 counters. Multiplying one unit by 3 gives 12 counters."),
                    new("Two shares of 18 and 27 came from what total?",
                        ["9", "54", "36", "45"], 3,
                        "The original total is the sum of the two shares."),
                    new("In a 2 to 3 split, 21 counters represent 3 parts. How many counters were shared altogether?",
                        ["24", "63", "35", "18"], 2,
                        "One part is 21 divided by 3. All five parts together give 35 counters."),
                    new("Share 95 counters in the ratio 2 to 3. How many go to the group receiving 2 parts?",
                        ["95", "38", "97", "190"], 1,
                        "Five units share 95 counters. Multiplying one unit by 2 gives 38 counters."),
                    new("In a 2 to 3 split, 18 counters represent 2 parts. How many counters were shared altogether?",
                        ["45", "16", "20", "36"], 0,
                        "One part is 18 divided by 2. All five parts together give 45 counters.")
                ]),
            new LessonSpec(
                Code: "5.2",
                Title: "Translate points on a grid",
                SpecRef: "ExaLearn · Year 6 Maths · Translation",
                ConceptSummary: "A translation slides every point the same distance in the same direction. Horizontal motion changes the x-coordinate. The y-coordinate stays fixed in a horizontal slide, even if the point crosses the vertical axis. Use a signed movement: right is positive and left is negative. Add signed movement -5 to starting x = 3 to reach the new coordinate -2.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Add signed movement -5 to starting x = 3 to reach the new coordinate -2.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">new x = old x + horizontal movement</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Add signed movement -5 to starting x = 3</text>
                    <text x="178" y="132" fill="#182845" font-size="13">to reach the new coordinate -2.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">-2</text>
                    </svg>
                    """,
                DiagramCaption: "Add signed movement -5 to starting x = 3 to reach the new coordinate -2.",
                KeyRuleLabel: "Translation",
                KeyRuleFormula: "new x = old x + horizontal movement",
                KeyRuleNote: "Use a signed movement: right is positive and left is negative.",
                ExamplePrompt: "A point starts at x = 3 and moves horizontally by -5. What is its new x-coordinate?",
                Steps:
                [
                    new("Identify the quantities", "A point starts at x = 3 and moves horizontally by -5. What is its new x-coordinate?"),
                    new("Choose a rule", "new x = old x + horizontal movement. Use a signed movement: right is positive and left is negative."),
                    new("Calculate and interpret", "Add signed movement -5 to starting x = 3 to reach the new coordinate -2.")
                ],
                CommonPitfall: "Crossing an axis does not change the direction you were moving.",
                Questions:
                [
                    new("A point moves only left. Which coordinate stays fixed?",
                        ["y", "x", "Both must change", "Neither exists"], 0,
                        "A purely horizontal slide does not alter vertical position."),
                    new("A point starts at x = -4 and moves horizontally by 7. What is its new x-coordinate?",
                        ["-4", "7", "4", "3"], 3,
                        "Add signed movement 7 to starting x = -4 to reach the new coordinate 3."),
                    new("A point starts at x = 0 and moves horizontally by -3. What is its new x-coordinate?",
                        ["-2", "-1", "-3", "0"], 2,
                        "Add signed movement -3 to starting x = 0 to reach the new coordinate -3."),
                    new("Which operation reverses a slide of four units right?",
                        ["Four more right", "Four units left", "Four units down", "Four units up"], 1,
                        "Opposite movements of equal length cancel."),
                    new("A slide moves x = 2 to x = -4. What is its signed horizontal movement?",
                        ["-6", "-8", "2", "-4"], 0,
                        "Subtract starting x = 2 from final x = -4. The signed movement is -6."),
                    new("A point starts at x = 6 and moves horizontally by -6. What is its new x-coordinate?",
                        ["12", "-36", "6", "0"], 3,
                        "Add signed movement -6 to starting x = 6 to reach the new coordinate 0."),
                    new("What stays the same when a triangle is translated?",
                        ["All y-coordinates in every slide", "Its distance from the origin", "Side lengths", "All x-coordinates"], 2,
                        "The whole triangle moves together without stretching."),
                    new("A slide moves x = -3 to x = 5. What is its signed horizontal movement?",
                        ["-3", "8", "2", "-15"], 1,
                        "Subtract starting x = -3 from final x = 5. The signed movement is 8."),
                    new("A point starts at x = -2 and moves horizontally by -5. What is its new x-coordinate?",
                        ["-7", "-2", "-5", "-6"], 0,
                        "Add signed movement -5 to starting x = -2 to reach the new coordinate -7."),
                    new("A slide moves x = 7 to x = 7. What is its signed horizontal movement?",
                        ["49", "7", "1", "0"], 3,
                        "Subtract starting x = 7 from final x = 7. The signed movement is 0.")
                ])
        ]);
}
