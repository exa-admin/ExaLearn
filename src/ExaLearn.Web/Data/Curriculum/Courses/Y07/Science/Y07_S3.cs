namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_S3
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 7, Code: "Y7-S3",
        Title: "Describing motion", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Compare average speeds",
                SpecRef: "ExaLearn · Year 7 Science · Average speed",
                ConceptSummary: "Average speed describes a complete interval using total distance and total time. An object can stop or vary its speed during the journey. Convert both measurements to compatible units before comparing its average with another journey. A value in metres per second tells how many metres per second the average represents. Divide 12 metres by 4 seconds to obtain an average speed of 3 m/s.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Divide 12 metres by 4 seconds to obtain an average speed of 3 m/s.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">speed = distance ÷ time</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Divide 12 metres by 4 seconds to obtain</text>
                    <text x="178" y="132" fill="#182845" font-size="13">an average speed of 3 m/s.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">3</text>
                    </svg>
                    """,
                DiagramCaption: "Divide 12 metres by 4 seconds to obtain an average speed of 3 m/s.",
                KeyRuleLabel: "Average speed",
                KeyRuleFormula: "speed = distance ÷ time",
                KeyRuleNote: "A value in metres per second tells how many metres per second the average represents.",
                ExamplePrompt: "A trolley travels 12 m in 4 s. What is its average speed in m/s?",
                Steps:
                [
                    new("Identify the quantities", "A trolley travels 12 m in 4 s. What is its average speed in m/s?"),
                    new("Choose a rule", "speed = distance ÷ time. A value in metres per second tells how many metres per second the average represents."),
                    new("Calculate and interpret", "Divide 12 metres by 4 seconds to obtain an average speed of 3 m/s.")
                ],
                CommonPitfall: "An average for a whole journey is not always the speed shown at any particular instant.",
                Questions:
                [
                    new("Which pair of units gives m/s directly?",
                        ["Metres and seconds", "Kilometres and hours", "Centimetres and minutes", "Metres and hours"], 0,
                        "The distance and time must already use metres and seconds."),
                    new("A trolley travels 45 m in 9 s. What is its average speed in m/s?",
                        ["405", "45", "9", "5"], 3,
                        "Divide 45 metres by 9 seconds to obtain an average speed of 5 m/s."),
                    new("A trolley travels 56 m in 7 s. What is its average speed in m/s?",
                        ["7", "9", "8", "56"], 2,
                        "Divide 56 metres by 7 seconds to obtain an average speed of 8 m/s."),
                    new("A runner covers the same distance in less time. What happens to average speed?",
                        ["It stays fixed", "It increases", "It decreases", "It is zero"], 1,
                        "Dividing a fixed distance by a smaller positive time gives a greater speed."),
                    new("An object travels at 3 m/s for 8 s. What distance does it cover in metres?",
                        ["24", "3", "8", "25"], 0,
                        "Each of the 8 seconds contributes 3 metres, giving 24 metres altogether."),
                    new("A trolley travels 21 m in 3 s. What is its average speed in m/s?",
                        ["18", "24", "63", "7"], 3,
                        "Divide 21 metres by 3 seconds to obtain an average speed of 7 m/s."),
                    new("Which measurement is needed alongside a stopwatch?",
                        ["Mass alone", "Air pressure alone", "Distance travelled", "Colour of the wheels"], 2,
                        "Time alone does not give a speed without the corresponding distance."),
                    new("An object travels at 7 m/s for 4 s. What distance does it cover in metres?",
                        ["29", "28", "7", "4"], 1,
                        "Each of the 4 seconds contributes 7 metres, giving 28 metres altogether."),
                    new("A trolley travels 36 m in 6 s. What is its average speed in m/s?",
                        ["6", "216", "36", "7"], 0,
                        "Divide 36 metres by 6 seconds to obtain an average speed of 6 m/s."),
                    new("An object travels at 5 m/s for 9 s. What distance does it cover in metres?",
                        ["5", "9", "46", "45"], 3,
                        "Each of the 9 seconds contributes 5 metres, giving 45 metres altogether.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Interpret sections of a distance–time graph",
                SpecRef: "ExaLearn · Year 7 Science · Evidence and reasoning",
                ConceptSummary: "A distance–time graph shows how far an object has travelled by each time. Average speed is the increase in distance divided by elapsed time. Steepness describes speed only when the axes and scales represent comparable quantities. A walker covers 60 metres in the first minute, rests, then covers 120 metres in another minute. Compare individual sections and a curved section from a second walk.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Read both axis scales before comparing gradients.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">At rest</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The distance stays at 60 m for a minute.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Steady speed</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Distance increases evenly by 60 m each</text>
                    <text x="178" y="132" fill="#182845" font-size="13">minute.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Faster steady</text>
                    <text x="14" y="183" fill="#182845" font-size="13">speed</text>
                    <text x="178" y="166" fill="#182845" font-size="13">The walker covers 120 m in one minute</text>
                    <text x="178" y="183" fill="#182845" font-size="13">instead of 60 m.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Increasing speed</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Equal time intervals add 5 m, then 8 m,</text>
                    <text x="178" y="234" fill="#182845" font-size="13">then 11 m.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Read both axis scales before comparing gradients.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Read both axis scales before comparing gradients.",
                KeyRuleNote: "A walker covers 60 metres in the first minute, rests, then covers 120 metres in another minute. Compare individual sections and a curved section from a second walk.",
                ExamplePrompt: "A walker covers 60 metres in the first minute, rests, then covers 120 metres in another minute. Compare individual sections and a curved section from a second walk.",
                Steps:
                [
                    new("At rest", "The distance stays at 60 m for a minute. No extra distance travelled over an interval means zero speed."),
                    new("Steady speed", "Distance increases evenly by 60 m each minute. A constant positive gradient gives constant speed."),
                    new("Faster steady speed", "The walker covers 120 m in one minute instead of 60 m. A greater rise in the same time means greater speed."),
                    new("Increasing speed", "Equal time intervals add 5 m, then 8 m, then 11 m. Increasing gradient means speed is increasing.")
                ],
                CommonPitfall: "A flat section means the recorded distance is constant, not that the walker is travelling along level ground.",
                Questions:
                [
                    new("A graph remains horizontal while time increases. Which description fits?",
                        ["Steady speed", "Faster steady speed", "Increasing speed", "At rest"], 3,
                        "No extra distance travelled over an interval means zero speed."),
                    new("Equal time intervals add equal nonzero distances. Which description fits?",
                        ["Faster steady speed", "Increasing speed", "At rest", "Steady speed"], 3,
                        "A constant positive gradient gives constant speed."),
                    new("Another straight segment rises twice as much in the same time. Which description fits?",
                        ["Increasing speed", "At rest", "Steady speed", "Faster steady speed"], 3,
                        "A greater rise in the same time means greater speed."),
                    new("Successive equal intervals show growing distance increments. Which description fits?",
                        ["At rest", "Steady speed", "Faster steady speed", "Increasing speed"], 3,
                        "Increasing gradient means speed is increasing."),
                    new("A walker covers 90 metres in 30 seconds. What is the average speed?",
                        ["30 m/s", "60 m/s", "120 m/s", "3 m/s"], 3,
                        "Average speed equals distance divided by time, so 90 divided by 30 is 3."),
                    new("Which case note has zero gradient?",
                        ["The walker covers 120 m in one minute instead of 60 m.", "Equal time intervals add 5 m, then 8 m, then 11 m.", "The distance stays at 60 m for a minute.", "Distance increases evenly by 60 m each minute."], 2,
                        "No extra distance travelled over an interval means zero speed. The distance stays at 60 m for a minute."),
                    new("Which case note shows a straight rising segment?",
                        ["Equal time intervals add 5 m, then 8 m, then 11 m.", "The distance stays at 60 m for a minute.", "Distance increases evenly by 60 m each minute.", "The walker covers 120 m in one minute instead of 60 m."], 2,
                        "A constant positive gradient gives constant speed. Distance increases evenly by 60 m each minute."),
                    new("Which case note compares two positive gradients?",
                        ["The distance stays at 60 m for a minute.", "Distance increases evenly by 60 m each minute.", "The walker covers 120 m in one minute instead of 60 m.", "Equal time intervals add 5 m, then 8 m, then 11 m."], 2,
                        "A greater rise in the same time means greater speed. The walker covers 120 m in one minute instead of 60 m."),
                    new("Which case note describes a graph that gets progressively steeper?",
                        ["Distance increases evenly by 60 m each minute.", "The walker covers 120 m in one minute instead of 60 m.", "Equal time intervals add 5 m, then 8 m, then 11 m.", "The distance stays at 60 m for a minute."], 2,
                        "Increasing gradient means speed is increasing. Equal time intervals add 5 m, then 8 m, then 11 m."),
                    new("Why include resting time in the whole-journey speed?",
                        ["A rest changes the metre", "The graph loses its axes", "It is part of the total elapsed time", "Rest adds distance"], 2,
                        "Whole-journey average speed uses the complete journey duration.")
                ])
        ]);
}
