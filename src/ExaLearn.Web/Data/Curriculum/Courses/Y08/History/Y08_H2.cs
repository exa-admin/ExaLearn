namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 8, Code: "Y8-H2",
        Title: "Industrial towns and working lives", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Investigate the effects of factory growth",
                SpecRef: "ExaLearn · Year 8 History · Historical enquiry",
                ConceptSummary: "Factory growth affected time, place and bargaining power as well as production. A town could gain new jobs while some workers faced long hours or crowded housing. Historians compare sources because no single measure captures every consequence. Investigate an imagined nineteenth-century industrial town using four source descriptions. Match each claim to the evidence most suited to it and notice where further comparison would be needed.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Choose evidence that measures the particular effect under investigation.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Working time</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A factory rulebook gives start and</text>
                    <text x="178" y="98" fill="#182845" font-size="13">finishing times.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Urban growth</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Two dated street maps show new housing</text>
                    <text x="178" y="149" fill="#182845" font-size="13">around the mill.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Earnings</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A wage ledger records weekly pay for</text>
                    <text x="178" y="200" fill="#182845" font-size="13">named jobs.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Worker testimony</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A worker describes the noise and</text>
                    <text x="178" y="251" fill="#182845" font-size="13">exhaustion of a shift.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Choose evidence that measures the particular effect under investigation.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Choose evidence that measures the particular effect under investigation.",
                KeyRuleNote: "Investigate an imagined nineteenth-century industrial town using four source descriptions. Match each claim to the evidence most suited to it and notice where further comparison would be needed.",
                ExamplePrompt: "Investigate an imagined nineteenth-century industrial town using four source descriptions. Match each claim to the evidence most suited to it and notice where further comparison would be needed.",
                Steps:
                [
                    new("Working time", "A factory rulebook gives start and finishing times. Rules specify expected hours, although actual practice may differ."),
                    new("Urban growth", "Two dated street maps show new housing around the mill. Maps from different dates allow spatial change to be compared."),
                    new("Earnings", "A wage ledger records weekly pay for named jobs. A ledger links jobs and dates to recorded sums of money."),
                    new("Worker testimony", "A worker describes the noise and exhaustion of a shift. Testimony gives a worker’s perspective that production figures cannot supply.")
                ],
                CommonPitfall: "Higher production does not by itself establish better living conditions.",
                Questions:
                [
                    new("Which evidence best reveals the timetable the owner intended?",
                        ["Urban growth", "Earnings", "Worker testimony", "Working time"], 3,
                        "Rules specify expected hours, although actual practice may differ."),
                    new("Which evidence can show a change in the town’s physical extent?",
                        ["Earnings", "Worker testimony", "Working time", "Urban growth"], 3,
                        "Maps from different dates allow spatial change to be compared."),
                    new("Which evidence could reveal recorded differences in pay?",
                        ["Worker testimony", "Working time", "Urban growth", "Earnings"], 3,
                        "A ledger links jobs and dates to recorded sums of money."),
                    new("Which evidence most directly conveys an individual’s experience?",
                        ["Working time", "Urban growth", "Earnings", "Worker testimony"], 3,
                        "Testimony gives a worker’s perspective that production figures cannot supply."),
                    new("What else is needed to judge changes in living standards from wages?",
                        ["Only the mill’s name", "The colour of the ledger", "One factory bell", "Prices of goods workers bought"], 3,
                        "The purchasing power of pay depends on the cost of essentials."),
                    new("Which source would help investigate the discipline of the working day?",
                        ["A wage ledger records weekly pay for named jobs.", "A worker describes the noise and exhaustion of a shift.", "A factory rulebook gives start and finishing times.", "Two dated street maps show new housing around the mill."], 2,
                        "Rules specify expected hours, although actual practice may differ. A factory rulebook gives start and finishing times."),
                    new("Which pair would best show the spread of streets around the factory?",
                        ["A worker describes the noise and exhaustion of a shift.", "A factory rulebook gives start and finishing times.", "Two dated street maps show new housing around the mill.", "A wage ledger records weekly pay for named jobs."], 2,
                        "Maps from different dates allow spatial change to be compared. Two dated street maps show new housing around the mill."),
                    new("Which item helps compare the money paid for two jobs?",
                        ["A factory rulebook gives start and finishing times.", "Two dated street maps show new housing around the mill.", "A wage ledger records weekly pay for named jobs.", "A worker describes the noise and exhaustion of a shift."], 2,
                        "A ledger links jobs and dates to recorded sums of money. A wage ledger records weekly pay for named jobs."),
                    new("Which source would give a personal account of conditions inside?",
                        ["Two dated street maps show new housing around the mill.", "A wage ledger records weekly pay for named jobs.", "A worker describes the noise and exhaustion of a shift.", "A factory rulebook gives start and finishing times."], 2,
                        "Testimony gives a worker’s perspective that production figures cannot supply. A worker describes the noise and exhaustion of a shift."),
                    new("Why compare several workers’ accounts?",
                        ["Spoken sources are useless", "It guarantees certainty", "Conditions and perspectives could differ", "Every account must match"], 2,
                        "Comparing experiences helps identify patterns and exceptions.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Explain why factory experiences could differ",
                SpecRef: "ExaLearn · Year 8 History · Evidence and reasoning",
                ConceptSummary: "Factory work was experienced differently across places, trades and periods. A historical explanation should connect a claim to an identified group and date. When people give conflicting accounts, ask whether they describe the same tasks, conditions and interests. Use constructed examples from a textile town. Compare a weekly pay book, a worker’s statement, a printed rule and a visitor’s report before drawing a conclusion about working lives.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Define the workforce and period before generalising from a source.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Pay comparison</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A pay book lists different weekly</text>
                    <text x="178" y="98" fill="#182845" font-size="13">payments by task.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Personal</text>
                    <text x="14" y="149" fill="#182845" font-size="13">experience</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A spinner describes fatigue at the end</text>
                    <text x="178" y="149" fill="#182845" font-size="13">of a shift.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Employer</text>
                    <text x="14" y="200" fill="#182845" font-size="13">expectation</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A printed rule sets a time for arrival.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Visitor</text>
                    <text x="14" y="251" fill="#182845" font-size="13">observation</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A visitor reports what was seen on a</text>
                    <text x="178" y="251" fill="#182845" font-size="13">single morning.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Define the workforce and period before generalising from a source.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Define the workforce and period before generalising from a source.",
                KeyRuleNote: "Use constructed examples from a textile town. Compare a weekly pay book, a worker’s statement, a printed rule and a visitor’s report before drawing a conclusion about working lives.",
                ExamplePrompt: "Use constructed examples from a textile town. Compare a weekly pay book, a worker’s statement, a printed rule and a visitor’s report before drawing a conclusion about working lives.",
                Steps:
                [
                    new("Pay comparison", "A pay book lists different weekly payments by task. A pay book documents amounts but may need hours or deductions for interpretation."),
                    new("Personal experience", "A spinner describes fatigue at the end of a shift. Testimony can supply experiences missing from numerical records."),
                    new("Employer expectation", "A printed rule sets a time for arrival. A rule indicates expectations but not automatic compliance."),
                    new("Visitor observation", "A visitor reports what was seen on a single morning. A short visit samples one time and may miss other conditions.")
                ],
                CommonPitfall: "One worker’s testimony may be valuable even when it cannot represent the entire workforce.",
                Questions:
                [
                    new("You need evidence of variation in recorded earnings. Which source use fits?",
                        ["Employer expectation", "Visitor observation", "Pay comparison", "Personal experience"], 2,
                        "A pay book documents amounts but may need hours or deductions for interpretation."),
                    new("You want one worker’s account of how a shift felt. Which source use fits?",
                        ["Visitor observation", "Pay comparison", "Personal experience", "Employer expectation"], 2,
                        "Testimony can supply experiences missing from numerical records."),
                    new("You want evidence of the behaviour managers demanded. Which source use fits?",
                        ["Pay comparison", "Personal experience", "Employer expectation", "Visitor observation"], 2,
                        "A rule indicates expectations but not automatic compliance."),
                    new("You need an outsider’s account of a particular visit. Which source use fits?",
                        ["Personal experience", "Employer expectation", "Visitor observation", "Pay comparison"], 2,
                        "A short visit samples one time and may miss other conditions."),
                    new("What else is needed to compare pay per hour?",
                        ["The colour of the ledger", "A visitor’s name", "Hours worked for each payment", "The number of windows"], 2,
                        "Weekly totals can hide differences in working hours."),
                    new("Which case note supports comparison of recorded payments?",
                        ["A visitor reports what was seen on a single morning.", "A pay book lists different weekly payments by task.", "A spinner describes fatigue at the end of a shift.", "A printed rule sets a time for arrival."], 1,
                        "A pay book documents amounts but may need hours or deductions for interpretation. A pay book lists different weekly payments by task."),
                    new("Which case note records the impact as experienced by an individual?",
                        ["A pay book lists different weekly payments by task.", "A spinner describes fatigue at the end of a shift.", "A printed rule sets a time for arrival.", "A visitor reports what was seen on a single morning."], 1,
                        "Testimony can supply experiences missing from numerical records. A spinner describes fatigue at the end of a shift."),
                    new("Which case note sets out a rule rather than a measured outcome?",
                        ["A spinner describes fatigue at the end of a shift.", "A printed rule sets a time for arrival.", "A visitor reports what was seen on a single morning.", "A pay book lists different weekly payments by task."], 1,
                        "A rule indicates expectations but not automatic compliance. A printed rule sets a time for arrival."),
                    new("Which case note has a limited observation window?",
                        ["A printed rule sets a time for arrival.", "A visitor reports what was seen on a single morning.", "A pay book lists different weekly payments by task.", "A spinner describes fatigue at the end of a shift."], 1,
                        "A short visit samples one time and may miss other conditions. A visitor reports what was seen on a single morning."),
                    new("Two workers describe different conditions. What should you check first?",
                        ["Which signature is larger", "Their roles, workplaces and dates", "Which text is longer", "Whether one uses longer words"], 1,
                        "Differences in circumstances may explain the apparent disagreement.")
                ])
        ]);
}
