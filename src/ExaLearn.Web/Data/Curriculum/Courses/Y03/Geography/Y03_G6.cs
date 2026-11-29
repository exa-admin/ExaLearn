namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_G6
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 3, Code: "Y3-G6",
        Title: "Weather diaries", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Read a local rainfall diary",
                SpecRef: "ExaLearn · Year 3 Geography · Rainfall totals",
                ConceptSummary: "A rain gauge collects rain at a particular place. A daily reading in millimetres measures the depth of rainfall over a period. Comparing or adding readings is meaningful when the place, measuring period and units are clear. A dry day contributes zero millimetres to the total. The two successive periods at one site give 2 + 5 = 7 mm.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="The two successive periods at one site give 2 + 5 = 7 mm.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">combined rainfall = first reading +</text>
                    <text x="178" y="98" fill="#182845" font-size="13">second reading</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The two successive periods at one site</text>
                    <text x="178" y="149" fill="#182845" font-size="13">give 2 + 5 = 7 mm.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">7</text>
                    </svg>
                    """,
                DiagramCaption: "The two successive periods at one site give 2 + 5 = 7 mm.",
                KeyRuleLabel: "Rainfall totals",
                KeyRuleFormula: "combined rainfall = first reading + second reading",
                KeyRuleNote: "A dry day contributes zero millimetres to the total.",
                ExamplePrompt: "Rain at school was 2 mm on Monday and 5 mm on Tuesday. What was the two-day total in mm?",
                Steps:
                [
                    new("Identify the quantities", "Rain at school was 2 mm on Monday and 5 mm on Tuesday. What was the two-day total in mm?"),
                    new("Choose a rule", "combined rainfall = first reading + second reading. A dry day contributes zero millimetres to the total."),
                    new("Calculate and interpret", "The two successive periods at one site give 2 + 5 = 7 mm.")
                ],
                CommonPitfall: "Adding readings from two different towns does not tell you the rainfall at either town.",
                Questions:
                [
                    new("Which instrument would you use?",
                        ["Rain gauge", "Compass", "Wind vane", "Stopwatch"], 0,
                        "A rain gauge measures precipitation over a chosen period."),
                    new("Rain at school was 0 mm on Monday and 8 mm on Tuesday. What was the two-day total in mm?",
                        ["0", "9", "10", "8"], 3,
                        "The two successive periods at one site give 0 + 8 = 8 mm."),
                    new("Rain at school was 3 mm on Monday and 4 mm on Tuesday. What was the two-day total in mm?",
                        ["4", "8", "7", "3"], 2,
                        "The two successive periods at one site give 3 + 4 = 7 mm."),
                    new("Why read at the same time daily?",
                        ["To measure height above sea level", "To compare equal time intervals", "To prevent all rain", "To change the wind"], 1,
                        "Regular readings make the periods comparable."),
                    new("Two days together brought 12 mm. The first day brought 4 mm. How many mm fell on day two?",
                        ["8", "16", "48", "12"], 0,
                        "Remove the 4 mm already accounted for from 12 mm to leave 8 mm."),
                    new("Rain at school was 6 mm on Monday and 6 mm on Tuesday. What was the two-day total in mm?",
                        ["0", "36", "6", "12"], 3,
                        "The two successive periods at one site give 6 + 6 = 12 mm."),
                    new("What does one dry day show?",
                        ["The whole country was dry", "It cannot rain tomorrow", "No measurable rain there during that period", "The place has a desert climate"], 2,
                        "A daily observation describes local weather over a short interval."),
                    new("Two days together brought 9 mm. The first day brought 9 mm. How many mm fell on day two?",
                        ["1", "0", "81", "9"], 1,
                        "Remove the 9 mm already accounted for from 9 mm to leave 0 mm."),
                    new("Rain at school was 1 mm on Monday and 9 mm on Tuesday. What was the two-day total in mm?",
                        ["10", "9", "1", "11"], 0,
                        "The two successive periods at one site give 1 + 9 = 10 mm."),
                    new("Two days together brought 8 mm. The first day brought 0 mm. How many mm fell on day two?",
                        ["0", "9", "10", "8"], 3,
                        "Remove the 0 mm already accounted for from 8 mm to leave 8 mm.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Choose instruments for a weather diary",
                SpecRef: "ExaLearn · Year 3 Geography · Evidence and reasoning",
                ConceptSummary: "A weather record is most useful when each observation names the thing measured and when and where it was measured. Check the scale before writing a number. Compare readings taken at the same place and time on different days. A class opens a weather station in its playground. Look at four notes from Monday and choose the right tool when a new question arrives.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Match the instrument to the question and record the unit.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Thermometer</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Air in the shade measured 12 °C.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Rain gauge</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The collector held 6 mm of rain.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Wind vane</text>
                    <text x="178" y="149" fill="#182845" font-size="13">The wind blew from the west.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Anemometer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The wind speed reached 10 km/h.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Match the instrument to the question and record the unit.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Match the instrument to the question and record the unit.",
                KeyRuleNote: "A class opens a weather station in its playground. Look at four notes from Monday and choose the right tool when a new question arrives.",
                ExamplePrompt: "A class opens a weather station in its playground. Look at four notes from Monday and choose the right tool when a new question arrives.",
                Steps:
                [
                    new("Thermometer", "Air in the shade measured 12 °C. Temperature is read on a thermometer, usually in degrees Celsius."),
                    new("Rain gauge", "The collector held 6 mm of rain. A rain gauge collects rainfall and shows its depth."),
                    new("Wind vane", "The wind blew from the west. A vane turns with the wind and indicates its direction."),
                    new("Anemometer", "The wind speed reached 10 km/h. Wind speed and wind direction are different measurements.")
                ],
                CommonPitfall: "A forecast for tomorrow is different from a measurement taken today.",
                Questions:
                [
                    new("Is the air warmer at lunchtime? Which instrument fits?",
                        ["Rain gauge", "Wind vane", "Anemometer", "Thermometer"], 3,
                        "Temperature is read on a thermometer, usually in degrees Celsius."),
                    new("How much rain fell overnight? Which instrument fits?",
                        ["Wind vane", "Anemometer", "Thermometer", "Rain gauge"], 3,
                        "A rain gauge collects rainfall and shows its depth."),
                    new("From which direction is the wind blowing? Which instrument fits?",
                        ["Anemometer", "Thermometer", "Rain gauge", "Wind vane"], 3,
                        "A vane turns with the wind and indicates its direction."),
                    new("How quickly is the air moving? Which instrument fits?",
                        ["Thermometer", "Rain gauge", "Wind vane", "Anemometer"], 3,
                        "Wind speed and wind direction are different measurements."),
                    new("Why read the gauge at the same time daily?",
                        ["To stop all rain", "To measure wind instead", "To make days warmer", "To compare periods of equal length"], 3,
                        "Equal intervals make daily rainfall totals easier to compare."),
                    new("Which case note records air temperature?",
                        ["The wind blew from the west.", "The wind speed reached 10 km/h.", "Air in the shade measured 12 °C.", "The collector held 6 mm of rain."], 2,
                        "Temperature is read on a thermometer, usually in degrees Celsius. Air in the shade measured 12 °C."),
                    new("Which case note records a depth of water?",
                        ["The wind speed reached 10 km/h.", "Air in the shade measured 12 °C.", "The collector held 6 mm of rain.", "The wind blew from the west."], 2,
                        "A rain gauge collects rainfall and shows its depth. The collector held 6 mm of rain."),
                    new("Which case note identifies where the wind came from?",
                        ["Air in the shade measured 12 °C.", "The collector held 6 mm of rain.", "The wind blew from the west.", "The wind speed reached 10 km/h."], 2,
                        "A vane turns with the wind and indicates its direction. The wind blew from the west."),
                    new("Which case note measures how fast the wind is blowing?",
                        ["The collector held 6 mm of rain.", "The wind blew from the west.", "The wind speed reached 10 km/h.", "Air in the shade measured 12 °C."], 2,
                        "Wind speed and wind direction are different measurements. The wind speed reached 10 km/h."),
                    new("The gauge is empty after a dry day. What belongs in the diary?",
                        ["6 °C", "West", "0 mm", "No instrument exists"], 2,
                        "A measured zero records an observation, while an empty cell could mean nobody checked.")
                ])
        ]);
}
