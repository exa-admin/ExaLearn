namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_S2
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 11, Code: "Y11-S2",
        Title: "Waves and measurement", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Relate wave speed, frequency and wavelength",
                SpecRef: "ExaLearn · Year 11 Science · Wave equation",
                ConceptSummary: "A wave travels one wavelength in one period. Frequency counts how many complete cycles pass each second. Multiplying distance per cycle by cycles per second gives distance per second and connects a measurable pattern to its propagation speed. Use hertz and metres for a speed in metres per second. Each cycle spans 2 m and 6 cycles pass each second, giving 12 m/s.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Each cycle spans 2 m and 6 cycles pass each second, giving 12 m/s.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">speed = frequency × wavelength</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Each cycle spans 2 m and 6 cycles pass</text>
                    <text x="178" y="132" fill="#182845" font-size="13">each second, giving 12 m/s.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Each cycle spans 2 m and 6 cycles pass each second, giving 12 m/s.",
                KeyRuleLabel: "Wave equation",
                KeyRuleFormula: "speed = frequency × wavelength",
                KeyRuleNote: "Use hertz and metres for a speed in metres per second.",
                ExamplePrompt: "A wave has frequency 6 Hz and wavelength 2 m. What is its speed in m/s?",
                Steps:
                [
                    new("Identify the quantities", "A wave has frequency 6 Hz and wavelength 2 m. What is its speed in m/s?"),
                    new("Choose a rule", "speed = frequency × wavelength. Use hertz and metres for a speed in metres per second."),
                    new("Calculate and interpret", "Each cycle spans 2 m and 6 cycles pass each second, giving 12 m/s.")
                ],
                CommonPitfall: "Read wavelength between points in the same phase, such as a crest and the next crest.",
                Questions:
                [
                    new("Which distance is one wavelength in a repeating wave?",
                        ["Crest to next crest", "Crest to adjacent trough", "Centre line to crest", "Length of any drawn axis"], 0,
                        "Equivalent points one full cycle apart define wavelength."),
                    new("A wave has frequency 12 Hz and wavelength 3 m. What is its speed in m/s?",
                        ["12", "3", "37", "36"], 3,
                        "Each cycle spans 3 m and 12 cycles pass each second, giving 36 m/s."),
                    new("A wave has frequency 8 Hz and wavelength 5 m. What is its speed in m/s?",
                        ["8", "5", "40", "13"], 2,
                        "Each cycle spans 5 m and 8 cycles pass each second, giving 40 m/s."),
                    new("At constant speed, doubling frequency does what to wavelength?",
                        ["Leaves it fixed", "Halves it", "Doubles it", "Squares it"], 1,
                        "The product of frequency and wavelength must stay fixed."),
                    new("A wave travels at 60 m/s and has frequency 15 Hz. What is its wavelength in metres?",
                        ["4", "60", "15", "5"], 0,
                        "Divide 60 metres per second by 15 cycles per second to get 4 metres per cycle."),
                    new("A wave has frequency 15 Hz and wavelength 4 m. What is its speed in m/s?",
                        ["15", "4", "61", "60"], 3,
                        "Each cycle spans 4 m and 15 cycles pass each second, giving 60 m/s."),
                    new("What does amplitude measure?",
                        ["Distance per cycle", "Time per cycle", "Maximum displacement from equilibrium", "Cycles per second"], 2,
                        "Amplitude is the greatest displacement of the oscillation from its equilibrium."),
                    new("A wave travels at 24 m/s and has frequency 6 Hz. What is its wavelength in metres?",
                        ["6", "4", "144", "24"], 1,
                        "Divide 24 metres per second by 6 cycles per second to get 4 metres per cycle."),
                    new("A wave has frequency 25 Hz and wavelength 2 m. What is its speed in m/s?",
                        ["50", "25", "2", "51"], 0,
                        "Each cycle spans 2 m and 25 cycles pass each second, giving 50 m/s."),
                    new("A wave travels at 120 m/s and has frequency 20 Hz. What is its wavelength in metres?",
                        ["100", "140", "2400", "6"], 3,
                        "Divide 120 metres per second by 20 cycles per second to get 6 metres per cycle.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Reduce uncertainty when measuring a wave",
                SpecRef: "ExaLearn · Year 11 Science · Evidence and reasoning",
                ConceptSummary: "A wavelength is the separation of consecutive points in phase. A period is the time for one cycle. Measuring several complete intervals and dividing can reduce the fractional effect of ruler resolution or reaction time. Count intervals carefully before dividing. A wave image spans five crest-to-crest intervals over 40 cm. At one fixed point ten complete oscillations take 4.0 s. Use these observations to find wavelength, period, frequency and speed.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Measure several complete intervals and divide by the number of intervals.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Wavelength</text>
                    <text x="178" y="81" fill="#182845" font-size="13">40 cm divided by five intervals gives 8</text>
                    <text x="178" y="98" fill="#182845" font-size="13">cm.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Period</text>
                    <text x="178" y="132" fill="#182845" font-size="13">4.0 seconds divided by ten cycles gives</text>
                    <text x="178" y="149" fill="#182845" font-size="13">0.40 s.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Frequency</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Ten cycles in 4.0 s gives 2.5 Hz.</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Wave speed</text>
                    <text x="178" y="217" fill="#182845" font-size="13">2.5 Hz times 0.08 m gives 0.20 m/s.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Measure several complete intervals and divide by the number of intervals.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Measure several complete intervals and divide by the number of intervals.",
                KeyRuleNote: "A wave image spans five crest-to-crest intervals over 40 cm. At one fixed point ten complete oscillations take 4.0 s. Use these observations to find wavelength, period, frequency and speed.",
                ExamplePrompt: "A wave image spans five crest-to-crest intervals over 40 cm. At one fixed point ten complete oscillations take 4.0 s. Use these observations to find wavelength, period, frequency and speed.",
                Steps:
                [
                    new("Wavelength", "40 cm divided by five intervals gives 8 cm. One wavelength is the distance between adjacent points in the same phase."),
                    new("Period", "4.0 seconds divided by ten cycles gives 0.40 s. The period is the duration of one complete oscillation."),
                    new("Frequency", "Ten cycles in 4.0 s gives 2.5 Hz. Dividing the number of cycles by elapsed time gives frequency."),
                    new("Wave speed", "2.5 Hz times 0.08 m gives 0.20 m/s. A travelling wave moves one wavelength in one period.")
                ],
                CommonPitfall: "Six crests span five crest-to-crest intervals, so dividing that distance by six is incorrect.",
                Questions:
                [
                    new("You measure the spacing from one crest to the next. Which quantity fits?",
                        ["Period", "Frequency", "Wave speed", "Wavelength"], 3,
                        "One wavelength is the distance between adjacent points in the same phase."),
                    new("You time one complete oscillation at a fixed point. Which quantity fits?",
                        ["Frequency", "Wave speed", "Wavelength", "Period"], 3,
                        "The period is the duration of one complete oscillation."),
                    new("You count how many complete oscillations occur per second. Which quantity fits?",
                        ["Wave speed", "Wavelength", "Period", "Frequency"], 3,
                        "Dividing the number of cycles by elapsed time gives frequency."),
                    new("You combine cycle rate with distance travelled in each cycle. Which quantity fits?",
                        ["Wavelength", "Period", "Frequency", "Wave speed"], 3,
                        "A travelling wave moves one wavelength in one period."),
                    new("Why time ten cycles instead of one?",
                        ["The wave changes frequency", "The stopwatch changes units", "Timing errors become exactly zero", "Reaction delay is a smaller fraction of the total time"], 3,
                        "A similar reaction-time error is smaller relative to a longer timing interval."),
                    new("Which case note has units of length?",
                        ["Ten cycles in 4.0 s gives 2.5 Hz.", "2.5 Hz times 0.08 m gives 0.20 m/s.", "40 cm divided by five intervals gives 8 cm.", "4.0 seconds divided by ten cycles gives 0.40 s."], 2,
                        "One wavelength is the distance between adjacent points in the same phase. 40 cm divided by five intervals gives 8 cm."),
                    new("Which case note has units of time per cycle?",
                        ["2.5 Hz times 0.08 m gives 0.20 m/s.", "40 cm divided by five intervals gives 8 cm.", "4.0 seconds divided by ten cycles gives 0.40 s.", "Ten cycles in 4.0 s gives 2.5 Hz."], 2,
                        "The period is the duration of one complete oscillation. 4.0 seconds divided by ten cycles gives 0.40 s."),
                    new("Which case note counts cycles per unit time?",
                        ["40 cm divided by five intervals gives 8 cm.", "4.0 seconds divided by ten cycles gives 0.40 s.", "Ten cycles in 4.0 s gives 2.5 Hz.", "2.5 Hz times 0.08 m gives 0.20 m/s."], 2,
                        "Dividing the number of cycles by elapsed time gives frequency. Ten cycles in 4.0 s gives 2.5 Hz."),
                    new("Which case note describes propagation through the medium?",
                        ["4.0 seconds divided by ten cycles gives 0.40 s.", "Ten cycles in 4.0 s gives 2.5 Hz.", "2.5 Hz times 0.08 m gives 0.20 m/s.", "40 cm divided by five intervals gives 8 cm."], 2,
                        "A travelling wave moves one wavelength in one period. 2.5 Hz times 0.08 m gives 0.20 m/s."),
                    new("Eight crests are visible from first to last. How many complete spacings are between them?",
                        ["9", "16", "7", "8"], 2,
                        "Count the seven gaps between the eight crest positions.")
                ])
        ]);
}
