namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_G2
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 10, Code: "Y10-G2",
        Title: "Urban fieldwork", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Use pedestrian flow samples",
                SpecRef: "ExaLearn · Year 10 Geography · Flow rate",
                ConceptSummary: "A short pedestrian count measures movement past a defined line. Standardising counts to a common duration helps compare sites. Extrapolation assumes the observed rate continues, so a brief lunchtime peak can produce a misleading hourly estimate. Use the same counting rule and note time of day at each site. Divide the 84 recorded crossings by the 7-minute period to get 12 per minute.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Divide the 84 recorded crossings by the 7-minute period to get 12 per minute.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">people per minute = observed count ÷</text>
                    <text x="178" y="98" fill="#182845" font-size="13">minutes</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Divide the 84 recorded crossings by the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">7-minute period to get 12 per minute.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Divide the 84 recorded crossings by the 7-minute period to get 12 per minute.",
                KeyRuleLabel: "Flow rate",
                KeyRuleFormula: "people per minute = observed count ÷ minutes",
                KeyRuleNote: "Use the same counting rule and note time of day at each site.",
                ExamplePrompt: "At one site 84 pedestrians cross a line in 7 minutes. What is the mean flow per minute?",
                Steps:
                [
                    new("Identify the quantities", "At one site 84 pedestrians cross a line in 7 minutes. What is the mean flow per minute?"),
                    new("Choose a rule", "people per minute = observed count ÷ minutes. Use the same counting rule and note time of day at each site."),
                    new("Calculate and interpret", "Divide the 84 recorded crossings by the 7-minute period to get 12 per minute.")
                ],
                CommonPitfall: "Do not confuse the number of people living nearby with the flow past a point.",
                Questions:
                [
                    new("Which comparison is fairest?",
                        ["Only the busiest minute", "Same duration and comparable times at both sites", "Monday lunch against Sunday dawn", "Different counting definitions"], 1,
                        "Timing and method can both affect the observed flow."),
                    new("At one site 75 pedestrians cross a line in 5 minutes. What is the mean flow per minute?",
                        ["15", "70", "80", "375"], 0,
                        "Divide the 75 recorded crossings by the 5-minute period to get 15 per minute."),
                    new("At one site 120 pedestrians cross a line in 8 minutes. What is the mean flow per minute?",
                        ["112", "128", "960", "15"], 3,
                        "Divide the 120 recorded crossings by the 8-minute period to get 15 per minute."),
                    new("How could reliability be improved?",
                        ["Change the boundary each minute", "Record only large groups", "Repeat the count at planned times", "Delete low counts"], 2,
                        "Repeated samples reveal variability across times and days."),
                    new("A site averages 12 crossings per minute. If sustained for 10 minutes, how many crossings would be expected?",
                        ["121", "120", "12", "10"], 1,
                        "The estimate assumes a steady rate of 12 for 10 minutes and gives 120 crossings."),
                    new("At one site 45 pedestrians cross a line in 3 minutes. What is the mean flow per minute?",
                        ["15", "42", "48", "135"], 0,
                        "Divide the 45 recorded crossings by the 3-minute period to get 15 per minute."),
                    new("Why define a counting line?",
                        ["To exclude every walker", "To measure temperature", "To replace the timer", "To decide consistently when a crossing occurs"], 3,
                        "A consistent boundary makes the event being counted explicit."),
                    new("A site averages 7 crossings per minute. If sustained for 15 minutes, how many crossings would be expected?",
                        ["15", "106", "105", "7"], 2,
                        "The estimate assumes a steady rate of 7 for 15 minutes and gives 105 crossings."),
                    new("At one site 144 pedestrians cross a line in 12 minutes. What is the mean flow per minute?",
                        ["1728", "12", "132", "156"], 1,
                        "Divide the 144 recorded crossings by the 12-minute period to get 12 per minute."),
                    new("A site averages 15 crossings per minute. If sustained for 20 minutes, how many crossings would be expected?",
                        ["300", "15", "20", "301"], 0,
                        "The estimate assumes a steady rate of 15 for 20 minutes and gives 300 crossings.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Design a pedestrian-count sample",
                SpecRef: "ExaLearn · Year 10 Geography · Evidence and reasoning",
                ConceptSummary: "A fieldwork design needs to specify which places and times are eligible and how observations will be selected. Different questions require different designs. Record duration and weather so that any comparison can be interpreted alongside conditions. Plan a town-centre pedestrian study. The area contains shopping streets, housing and a bus station, and flows vary through the day.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Link the sampling design to the pattern you intend to investigate.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Systematic</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Count at every third marked site along a</text>
                    <text x="178" y="98" fill="#182845" font-size="13">route.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Random</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Draw eligible site numbers using a</text>
                    <text x="178" y="149" fill="#182845" font-size="13">random generator.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Stratified</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Sample separately inside each land-use</text>
                    <text x="178" y="200" fill="#182845" font-size="13">zone.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Convenience</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Count only outside the school gate</text>
                    <text x="178" y="251" fill="#182845" font-size="13">because it is close.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Link the sampling design to the pattern you intend to investigate.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Link the sampling design to the pattern you intend to investigate.",
                KeyRuleNote: "Plan a town-centre pedestrian study. The area contains shopping streets, housing and a bus station, and flows vary through the day.",
                ExamplePrompt: "Plan a town-centre pedestrian study. The area contains shopping streets, housing and a bus station, and flows vary through the day.",
                Steps:
                [
                    new("Systematic", "Count at every third marked site along a route. Systematic sampling selects observations at regular intervals."),
                    new("Random", "Draw eligible site numbers using a random generator. Random selection reduces the observer’s role in choosing sites."),
                    new("Stratified", "Sample separately inside each land-use zone. Stratification divides the area into relevant groups before sampling."),
                    new("Convenience", "Count only outside the school gate because it is close. Convenient locations may differ systematically from the rest of the study area.")
                ],
                CommonPitfall: "Repeating one busy location many times does not represent every land-use zone.",
                Questions:
                [
                    new("A team makes a count every 100 metres. Which sampling design fits?",
                        ["Systematic", "Random", "Stratified", "Convenience"], 0,
                        "Systematic sampling selects observations at regular intervals."),
                    new("A team randomly draws ten numbered junctions. Which sampling design fits?",
                        ["Random", "Stratified", "Convenience", "Systematic"], 0,
                        "Random selection reduces the observer’s role in choosing sites."),
                    new("A team ensures housing, shops and offices are each represented. Which sampling design fits?",
                        ["Stratified", "Convenience", "Systematic", "Random"], 0,
                        "Stratification divides the area into relevant groups before sampling."),
                    new("A team uses the easiest corner to reach. Which sampling design fits?",
                        ["Convenience", "Systematic", "Random", "Stratified"], 0,
                        "Convenient locations may differ systematically from the rest of the study area."),
                    new("Why standardise each count to five minutes?",
                        ["So counts refer to comparable durations", "To guarantee identical flows", "To avoid recording the time", "To erase all bias"], 0,
                        "Different observation lengths can produce different totals without a difference in flow rate."),
                    new("Which case note uses a fixed interval?",
                        ["Draw eligible site numbers using a random generator.", "Sample separately inside each land-use zone.", "Count only outside the school gate because it is close.", "Count at every third marked site along a route."], 3,
                        "Systematic sampling selects observations at regular intervals. Count at every third marked site along a route."),
                    new("Which case note gives eligible sites a chance through random selection?",
                        ["Sample separately inside each land-use zone.", "Count only outside the school gate because it is close.", "Count at every third marked site along a route.", "Draw eligible site numbers using a random generator."], 3,
                        "Random selection reduces the observer’s role in choosing sites. Draw eligible site numbers using a random generator."),
                    new("Which case note builds group representation into the selection?",
                        ["Count only outside the school gate because it is close.", "Count at every third marked site along a route.", "Draw eligible site numbers using a random generator.", "Sample separately inside each land-use zone."], 3,
                        "Stratification divides the area into relevant groups before sampling. Sample separately inside each land-use zone."),
                    new("Which case note is particularly vulnerable to access bias?",
                        ["Count at every third marked site along a route.", "Draw eligible site numbers using a random generator.", "Sample separately inside each land-use zone.", "Count only outside the school gate because it is close."], 3,
                        "Convenient locations may differ systematically from the rest of the study area. Count only outside the school gate because it is close."),
                    new("What would test whether noon reflects the whole day?",
                        ["Enlarge the map", "Ignore weekends", "Change the count unit each hour", "Repeat at several preselected times"], 3,
                        "Repeated time slots reveal variation hidden by a single snapshot.")
                ])
        ]);
}
