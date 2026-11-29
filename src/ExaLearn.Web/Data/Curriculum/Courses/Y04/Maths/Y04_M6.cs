namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_M6
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 4, Code: "Y4-M6",
        Title: "Timetables and scale drawings", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Read a timetable across the hour",
                SpecRef: "ExaLearn · Year 4 Maths · Elapsed minutes",
                ConceptSummary: "Minute numbers restart at zero when the hour changes. Split a journey into the minutes before the next hour and the minutes after it. Keeping duration separate from time of day makes a timetable much easier to interpret. There are 60 minutes in one hour. There are 60 − 45 minutes to ten o’clock and then 12 more minutes, giving 27 minutes.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="There are 60 − 45 minutes to ten o’clock and then 12 more minutes, giving 27 minutes.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">duration = minutes to the hour + minutes</text>
                    <text x="178" y="98" fill="#182845" font-size="13">after</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">There are 60 − 45 minutes to ten o’clock</text>
                    <text x="178" y="149" fill="#182845" font-size="13">and then 12 more minutes, giving 27</text>
                    <text x="178" y="166" fill="#182845" font-size="13">minutes.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">27</text>
                    </svg>
                    """,
                DiagramCaption: "There are 60 − 45 minutes to ten o’clock and then 12 more minutes, giving 27 minutes.",
                KeyRuleLabel: "Elapsed minutes",
                KeyRuleFormula: "duration = minutes to the hour + minutes after",
                KeyRuleNote: "There are 60 minutes in one hour.",
                ExamplePrompt: "A bus leaves at 09:45 and arrives at 10:12. How many minutes does it travel?",
                Steps:
                [
                    new("Identify the quantities", "A bus leaves at 09:45 and arrives at 10:12. How many minutes does it travel?"),
                    new("Choose a rule", "duration = minutes to the hour + minutes after. There are 60 minutes in one hour."),
                    new("Calculate and interpret", "There are 60 − 45 minutes to ten o’clock and then 12 more minutes, giving 27 minutes.")
                ],
                CommonPitfall: "Subtracting the minute displays directly loses the hour crossing.",
                Questions:
                [
                    new("How many minutes pass from 08:59 to 09:00?",
                        ["41", "59", "100", "1"], 3,
                        "The minute after 08:59 is the first minute of the next hour."),
                    new("A bus leaves at 09:50 and arrives at 10:05. How many minutes does it travel?",
                        ["5", "16", "15", "50"], 2,
                        "There are 60 − 50 minutes to ten o’clock and then 5 more minutes, giving 15 minutes."),
                    new("A bus leaves at 09:59 and arrives at 10:01. How many minutes does it travel?",
                        ["59", "2", "58", "60"], 1,
                        "There are 60 − 59 minutes to ten o’clock and then 1 more minutes, giving 2 minutes."),
                    new("Which is a duration?",
                        ["25 minutes", "09:25", "Tuesday", "noon"], 0,
                        "A duration measures elapsed time rather than a moment on a clock."),
                    new("A train departs at 11:50. It takes 17 minutes. What is the minute part of its arrival time?",
                        ["50", "17", "8", "7"], 3,
                        "Add 17 minutes to minute 50 and count on into the next hour to reach minute 7."),
                    new("A bus leaves at 09:35 and arrives at 10:15. How many minutes does it travel?",
                        ["35", "15", "40", "525"], 2,
                        "There are 60 − 35 minutes to ten o’clock and then 15 more minutes, giving 40 minutes."),
                    new("Which is a useful estimate from 10:40 to 11:10?",
                        ["A whole day", "Half an hour", "Two hours", "Ten minutes"], 1,
                        "Twenty minutes to eleven plus another ten is thirty minutes."),
                    new("A train departs at 11:42. It takes 18 minutes. What is the minute part of its arrival time?",
                        ["0", "24", "60", "756"], 0,
                        "Add 18 minutes to minute 42 and count on into the next hour to reach minute 0."),
                    new("A bus leaves at 09:20 and arrives at 10:03. How many minutes does it travel?",
                        ["20", "3", "44", "43"], 3,
                        "There are 60 − 20 minutes to ten o’clock and then 3 more minutes, giving 43 minutes."),
                    new("A train departs at 11:55. It takes 29 minutes. What is the minute part of its arrival time?",
                        ["84", "1595", "24", "26"], 2,
                        "Add 29 minutes to minute 55 and count on into the next hour to reach minute 24.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Scale a playground plan",
                SpecRef: "ExaLearn · Year 4 Maths · Map scale",
                ConceptSummary: "Each square on a plan can stand for the same real distance. Count the spaces crossed along a straight side and multiply by the scale. Count intervals between grid lines carefully: four lines mark only three intervals. Use metres for the final real length and squares for a length on the drawing. Multiply 3 squares by 4 metres in each square to obtain 12 metres.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Multiply 3 squares by 4 metres in each square to obtain 12 metres.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">real length = plan squares × metres per</text>
                    <text x="178" y="98" fill="#182845" font-size="13">square</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Multiply 3 squares by 4 metres in each</text>
                    <text x="178" y="149" fill="#182845" font-size="13">square to obtain 12 metres.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Multiply 3 squares by 4 metres in each square to obtain 12 metres.",
                KeyRuleLabel: "Map scale",
                KeyRuleFormula: "real length = plan squares × metres per square",
                KeyRuleNote: "Use metres for the final real length and squares for a length on the drawing.",
                ExamplePrompt: "On a playground plan 3 squares represent a path. Each square is 4 metres long. How long is the path in metres?",
                Steps:
                [
                    new("Identify the quantities", "On a playground plan 3 squares represent a path. Each square is 4 metres long. How long is the path in metres?"),
                    new("Choose a rule", "real length = plan squares × metres per square. Use metres for the final real length and squares for a length on the drawing."),
                    new("Calculate and interpret", "Multiply 3 squares by 4 metres in each square to obtain 12 metres.")
                ],
                CommonPitfall: "Counting both end grid lines as whole squares gives one extra interval.",
                Questions:
                [
                    new("Five consecutive grid lines mark how many spaces?",
                        ["6", "10", "4", "5"], 2,
                        "Only the gaps between adjacent lines count as spaces."),
                    new("On a playground plan 5 squares represent a path. Each square is 6 metres long. How long is the path in metres?",
                        ["31", "30", "5", "6"], 1,
                        "Multiply 5 squares by 6 metres in each square to obtain 30 metres."),
                    new("On a playground plan 2 squares represent a path. Each square is 7 metres long. How long is the path in metres?",
                        ["14", "9", "2", "7"], 0,
                        "Multiply 2 squares by 7 metres in each square to obtain 14 metres."),
                    new("What must be consistent across the same plan?",
                        ["Number of trees", "Length of all paths", "Colour of each square", "Scale"], 3,
                        "One square must represent the same distance wherever it appears."),
                    new("A path is 24 m long and each square represents 4 m. How many squares do you draw?",
                        ["28", "96", "6", "20"], 2,
                        "Divide the real distance 24 by 4 metres per square to draw 6 squares."),
                    new("On a playground plan 8 squares represent a path. Each square is 3 metres long. How long is the path in metres?",
                        ["25", "24", "8", "3"], 1,
                        "Multiply 8 squares by 3 metres in each square to obtain 24 metres."),
                    new("If each square stands for more metres, the same path takes how many squares?",
                        ["Fewer", "More", "Always the same", "Zero in every case"], 0,
                        "Each square covers more of the fixed real distance."),
                    new("A path is 35 m long and each square represents 5 m. How many squares do you draw?",
                        ["30", "40", "175", "7"], 3,
                        "Divide the real distance 35 by 5 metres per square to draw 7 squares."),
                    new("On a playground plan 4 squares represent a path. Each square is 9 metres long. How long is the path in metres?",
                        ["4", "9", "36", "13"], 2,
                        "Multiply 4 squares by 9 metres in each square to obtain 36 metres."),
                    new("A path is 18 m long and each square represents 3 m. How many squares do you draw?",
                        ["18", "6", "21", "54"], 1,
                        "Divide the real distance 18 by 3 metres per square to draw 6 squares.")
                ])
        ]);
}
