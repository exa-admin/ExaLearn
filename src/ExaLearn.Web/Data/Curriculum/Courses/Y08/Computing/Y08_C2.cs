namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 8, Code: "Y8-C2",
        Title: "Represent and process sensor data", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Budget a sequence of sampled readings",
                SpecRef: "ExaLearn · Year 8 Computing · Sample count",
                ConceptSummary: "A sampler records a reading at regular intervals. Sampling rate gives the number of readings each second, while bit depth gives the storage per reading. Work with a fixed duration and one channel before adding details such as metadata. A higher sample rate captures more time positions over the same recording. In each of 8 seconds the sensor records 5 samples, giving 40 samples.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="In each of 8 seconds the sensor records 5 samples, giving 40 samples.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">number of samples = samples per second ×</text>
                    <text x="178" y="98" fill="#182845" font-size="13">seconds</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">In each of 8 seconds the sensor records</text>
                    <text x="178" y="149" fill="#182845" font-size="13">5 samples, giving 40 samples.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">40</text>
                    </svg>
                    """,
                DiagramCaption: "In each of 8 seconds the sensor records 5 samples, giving 40 samples.",
                KeyRuleLabel: "Sample count",
                KeyRuleFormula: "number of samples = samples per second × seconds",
                KeyRuleNote: "A higher sample rate captures more time positions over the same recording.",
                ExamplePrompt: "A sensor records 5 samples per second for 8 seconds. How many samples does it collect?",
                Steps:
                [
                    new("Identify the quantities", "A sensor records 5 samples per second for 8 seconds. How many samples does it collect?"),
                    new("Choose a rule", "number of samples = samples per second × seconds. A higher sample rate captures more time positions over the same recording."),
                    new("Calculate and interpret", "In each of 8 seconds the sensor records 5 samples, giving 40 samples.")
                ],
                CommonPitfall: "Changing bit depth changes bits per sample, not the number of samples per second.",
                Questions:
                [
                    new("What does a sample capture?",
                        ["Every instant in continuous time", "The sensor’s purchase price", "Only the file label", "A measurement at one time position"], 3,
                        "Sampling measures at discrete positions along the time axis."),
                    new("A sensor records 20 samples per second for 3 seconds. How many samples does it collect?",
                        ["3", "61", "60", "20"], 2,
                        "In each of 3 seconds the sensor records 20 samples, giving 60 samples."),
                    new("A sensor records 8 samples per second for 10 seconds. How many samples does it collect?",
                        ["81", "80", "8", "10"], 1,
                        "In each of 10 seconds the sensor records 8 samples, giving 80 samples."),
                    new("Which could be missed between widely spaced readings?",
                        ["A brief spike", "The number of stored entries", "A written label", "Every constant value"], 0,
                        "A short-lived change may occur entirely between two sampling instants."),
                    new("A batch has 24 samples, each using 8 bits. How many bits store their values without metadata?",
                        ["16", "32", "24", "192"], 3,
                        "At 8 bits for each of 24 samples the storage requirement is 192 bits."),
                    new("A sensor records 12 samples per second for 4 seconds. How many samples does it collect?",
                        ["16", "12", "48", "8"], 2,
                        "In each of 4 seconds the sensor records 12 samples, giving 48 samples."),
                    new("With fixed rate and depth, doubling duration does what to raw storage?",
                        ["Squares it", "Doubles it", "Halves it", "Leaves it fixed"], 1,
                        "Twice the duration produces twice as many equally sized samples."),
                    new("A batch has 50 samples, each using 4 bits. How many bits store their values without metadata?",
                        ["200", "50", "4", "201"], 0,
                        "At 4 bits for each of 50 samples the storage requirement is 200 bits."),
                    new("A sensor records 2 samples per second for 45 seconds. How many samples does it collect?",
                        ["2", "45", "91", "90"], 3,
                        "In each of 45 seconds the sensor records 2 samples, giving 90 samples."),
                    new("A batch has 60 samples, each using 2 bits. How many bits store their values without metadata?",
                        ["2", "121", "120", "60"], 2,
                        "At 2 bits for each of 60 samples the storage requirement is 120 bits.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Choose a data structure for a sensor dashboard",
                SpecRef: "ExaLearn · Year 8 Computing · Computational thinking",
                ConceptSummary: "Choose a structure by the operations your dashboard needs. A single current temperature, an ordered sequence, a rectangular data set and a lookup by sensor name ask different questions. A suitable representation reduces unnecessary searching and helps prevent indexing errors. Design a classroom weather dashboard. Choose the representation that makes the named operation straightforward, then explain what information that structure retains.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Match the access pattern to a representation that retains the required information.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Scalar variable</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Store just the latest temperature in</text>
                    <text x="178" y="98" fill="#182845" font-size="13">current_temp.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Ordered list</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Append successive readings to a list in</text>
                    <text x="178" y="149" fill="#182845" font-size="13">time order.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Two-dimensional</text>
                    <text x="14" y="200" fill="#182845" font-size="13">grid</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Store one row per day and one column per</text>
                    <text x="178" y="200" fill="#182845" font-size="13">hourly slot.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Dictionary</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Associate each station name with its</text>
                    <text x="178" y="251" fill="#182845" font-size="13">latest reading.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Match the access pattern to a representation that retains the required information.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Match the access pattern to a representation that retains the required information.",
                KeyRuleNote: "Design a classroom weather dashboard. Choose the representation that makes the named operation straightforward, then explain what information that structure retains.",
                ExamplePrompt: "Design a classroom weather dashboard. Choose the representation that makes the named operation straightforward, then explain what information that structure retains.",
                Steps:
                [
                    new("Scalar variable", "Store just the latest temperature in current_temp. A scalar variable can hold the one current value."),
                    new("Ordered list", "Append successive readings to a list in time order. Appending to a list retains the order as well as the measurements."),
                    new("Two-dimensional grid", "Store one row per day and one column per hourly slot. Two indices identify the intersection of a row and a column."),
                    new("Dictionary", "Associate each station name with its latest reading. A dictionary associates values with keys rather than list positions.")
                ],
                CommonPitfall: "Using one variable for successive readings loses history unless earlier values are saved.",
                Questions:
                [
                    new("Which representation fits one current reading that is replaced each minute?",
                        ["Two-dimensional grid", "Dictionary", "Scalar variable", "Ordered list"], 2,
                        "A scalar variable can hold the one current value."),
                    new("Which structure preserves a sequence for a trend graph?",
                        ["Dictionary", "Scalar variable", "Ordered list", "Two-dimensional grid"], 2,
                        "Appending to a list retains the order as well as the measurements."),
                    new("Which structure naturally supports lookup by day and hour indexes?",
                        ["Scalar variable", "Ordered list", "Two-dimensional grid", "Dictionary"], 2,
                        "Two indices identify the intersection of a row and a column."),
                    new("Which structure supports direct lookup using a station name as key?",
                        ["Ordered list", "Two-dimensional grid", "Dictionary", "Scalar variable"], 2,
                        "A dictionary associates values with keys rather than list positions."),
                    new("What is the first index of a Python list?",
                        ["−2", "The list length", "0", "1"], 2,
                        "Python starts ordinary forward indexing at zero."),
                    new("Which design is enough when earlier readings are deliberately discarded?",
                        ["Associate each station name with its latest reading.", "Store just the latest temperature in current_temp.", "Append successive readings to a list in time order.", "Store one row per day and one column per hourly slot."], 1,
                        "A scalar variable can hold the one current value. Store just the latest temperature in current_temp."),
                    new("Which action lets an index select the third reading in a series?",
                        ["Store just the latest temperature in current_temp.", "Append successive readings to a list in time order.", "Store one row per day and one column per hourly slot.", "Associate each station name with its latest reading."], 1,
                        "Appending to a list retains the order as well as the measurements. Append successive readings to a list in time order."),
                    new("Which design lets a dashboard compare the same hour on different days?",
                        ["Append successive readings to a list in time order.", "Store one row per day and one column per hourly slot.", "Associate each station name with its latest reading.", "Store just the latest temperature in current_temp."], 1,
                        "Two indices identify the intersection of a row and a column. Store one row per day and one column per hourly slot."),
                    new("Which design lets a named station be found without knowing its position?",
                        ["Store one row per day and one column per hourly slot.", "Associate each station name with its latest reading.", "Store just the latest temperature in current_temp.", "Append successive readings to a list in time order."], 1,
                        "A dictionary associates values with keys rather than list positions. Associate each station name with its latest reading."),
                    new("Why specify row and column conventions?",
                        ["It makes all days identical", "Swapping them can return a different reading", "It changes every temperature", "It reduces all data to one bit"], 1,
                        "The same pair of numbers has different meaning when the axes are exchanged.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Specify and test a two-reading sensor alert",
                SpecRef: "ExaLearn · Year 8 Computing · Project brief",
                ConceptSummary: "A monitoring system can consider a sequence of readings before triggering. Define the meaning of the threshold, what happens when a reading falls below it and whether a continued high reading repeats an alert. A trace table can expose mistakes before implementation. Design an alert for two consecutive readings of at least 20. Start with a counter of zero, reset below 20 and emit an alert only when the counter becomes exactly two. Trace 19, 20, 21, 22, 18, 20, 20.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Update the consecutive count first and emit only when it reaches exactly two.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Reset</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Reading 19 sets the counter to zero.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Start a streak</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The first 20 after 19 sets the counter</text>
                    <text x="178" y="132" fill="#182845" font-size="13">to one.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Trigger</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Reading 21 raises the counter from one</text>
                    <text x="178" y="183" fill="#182845" font-size="13">to two and emits an alert.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Continue quietly</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Reading 22 raises the counter to three</text>
                    <text x="178" y="234" fill="#182845" font-size="13">without another alert.</text>
                    </svg>
                    """,
                DiagramCaption: "Update the consecutive count first and emit only when it reaches exactly two.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Update the consecutive count first and emit only when it reaches exactly two.",
                KeyRuleNote: "Update the consecutive count first and emit only when it reaches exactly two.",
                ExamplePrompt: "Design an alert for two consecutive readings of at least 20. Start with a counter of zero, reset below 20 and emit an alert only when the counter becomes exactly two. Trace 19, 20, 21, 22, 18, 20, 20.",
                Steps:
                [
                    new("Reset", "Reading 19 sets the counter to zero. A below-threshold reading ends a consecutive run."),
                    new("Start a streak", "The first 20 after 19 sets the counter to one. One qualifying reading is insufficient for a two-reading trigger."),
                    new("Trigger", "Reading 21 raises the counter from one to two and emits an alert. Reaching exactly two triggers the one-off event for that streak."),
                    new("Continue quietly", "Reading 22 raises the counter to three without another alert. A count greater than two belongs to a run that has already triggered.")
                ],
                CommonPitfall: "Checking count ≥ 2 would repeat the alert on every further high reading.",
                Questions:
                [
                    new("A low reading follows a streak of three highs. Which operation fits?",
                        ["Continue quietly", "Reset", "Start a streak", "Trigger"], 1,
                        "A below-threshold reading ends a consecutive run."),
                    new("A qualifying value arrives when the counter is zero. Which operation fits?",
                        ["Reset", "Start a streak", "Trigger", "Continue quietly"], 1,
                        "One qualifying reading is insufficient for a two-reading trigger."),
                    new("A second qualifying value follows the first without a gap. Which operation fits?",
                        ["Start a streak", "Trigger", "Continue quietly", "Reset"], 1,
                        "Reaching exactly two triggers the one-off event for that streak."),
                    new("A third qualifying reading immediately follows the alert. Which operation fits?",
                        ["Trigger", "Continue quietly", "Reset", "Start a streak"], 1,
                        "A count greater than two belongs to a run that has already triggered."),
                    new("At which one-based positions do alerts occur in the full trace?",
                        ["4 only", "3 and 7", "2 and 6", "3, 4 and 7"], 1,
                        "The first streak reaches two at position three and the second at position seven."),
                    new("Which case note breaks a streak?",
                        ["Reading 19 sets the counter to zero.", "The first 20 after 19 sets the counter to one.", "Reading 21 raises the counter from one to two and emits an alert.", "Reading 22 raises the counter to three without another alert."], 0,
                        "A below-threshold reading ends a consecutive run. Reading 19 sets the counter to zero."),
                    new("Which case note records one qualifying reading without an alert?",
                        ["The first 20 after 19 sets the counter to one.", "Reading 21 raises the counter from one to two and emits an alert.", "Reading 22 raises the counter to three without another alert.", "Reading 19 sets the counter to zero."], 0,
                        "One qualifying reading is insufficient for a two-reading trigger. The first 20 after 19 sets the counter to one."),
                    new("Which case note signals the first time the condition is satisfied?",
                        ["Reading 21 raises the counter from one to two and emits an alert.", "Reading 22 raises the counter to three without another alert.", "Reading 19 sets the counter to zero.", "The first 20 after 19 sets the counter to one."], 0,
                        "Reaching exactly two triggers the one-off event for that streak. Reading 21 raises the counter from one to two and emits an alert."),
                    new("Which case note suppresses repeated notifications for the same streak?",
                        ["Reading 22 raises the counter to three without another alert.", "Reading 19 sets the counter to zero.", "The first 20 after 19 sets the counter to one.", "Reading 21 raises the counter from one to two and emits an alert."], 0,
                        "A count greater than two belongs to a run that has already triggered. Reading 22 raises the counter to three without another alert."),
                    new("Which shortest test checks that equality qualifies?",
                        ["20, 20", "19, 19", "21", "18, 22"], 0,
                        "Two readings exactly at the boundary should produce one alert.")
                ])
        ]);
}
