namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 10, Code: "Y10-E3",
        Title: "Evaluating nonfiction", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Test the strength of a writer’s evidence",
                SpecRef: "ExaLearn · Year 10 English · Reading and writing choices",
                ConceptSummary: "A nonfiction argument may mix experience, numerical evidence, expert judgement and speculation. Ask what each piece can actually support. A single vivid case can illustrate an experience while still leaving its frequency uncertain. Consider four invented pieces of evidence in a report on later school starts. Compare their reach, source and limits before deciding what claim would be justified.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Reading and writing choices. Match the strength of a conclusion to the scope of its evidence.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Anecdote</text>
                    <text x="178" y="81" fill="#182845" font-size="13">One pupil said she felt more alert.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Survey count</text>
                    <text x="178" y="115" fill="#182845" font-size="13">In one class, 18 of 25 pupils preferred</text>
                    <text x="178" y="132" fill="#182845" font-size="13">a later start.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Expert judgement</text>
                    <text x="178" y="166" fill="#182845" font-size="13">A sleep researcher explains how daily</text>
                    <text x="178" y="183" fill="#182845" font-size="13">rhythms affect alertness.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Prediction</text>
                    <text x="178" y="217" fill="#182845" font-size="13">The writer expects attendance to rise</text>
                    <text x="178" y="234" fill="#182845" font-size="13">next year.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Match the strength of a conclusion to the scope of its evidence.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Match the strength of a conclusion to the scope of its evidence.",
                KeyRuleNote: "Consider four invented pieces of evidence in a report on later school starts. Compare their reach, source and limits before deciding what claim would be justified.",
                ExamplePrompt: "Consider four invented pieces of evidence in a report on later school starts. Compare their reach, source and limits before deciding what claim would be justified.",
                Steps:
                [
                    new("Anecdote", "One pupil said she felt more alert. One testimony is detailed but may not represent other pupils."),
                    new("Survey count", "In one class, 18 of 25 pupils preferred a later start. The numerator and denominator specify the group and its responses."),
                    new("Expert judgement", "A sleep researcher explains how daily rhythms affect alertness. Relevant expertise can explain a mechanism without measuring this school’s results."),
                    new("Prediction", "The writer expects attendance to rise next year. A forecast can be checked against subsequent observations.")
                ],
                CommonPitfall: "A percentage can look authoritative while its sample remains narrow.",
                Questions:
                [
                    new("Which type of evidence reports one individual experience?",
                        ["Prediction", "Anecdote", "Survey count", "Expert judgement"], 1,
                        "One testimony is detailed but may not represent other pupils."),
                    new("Which evidence counts responses from a defined group?",
                        ["Anecdote", "Survey count", "Expert judgement", "Prediction"], 1,
                        "The numerator and denominator specify the group and its responses."),
                    new("Which evidence uses specialist interpretation?",
                        ["Survey count", "Expert judgement", "Prediction", "Anecdote"], 1,
                        "Relevant expertise can explain a mechanism without measuring this school’s results."),
                    new("Which evidence describes an outcome that has yet to be observed?",
                        ["Expert judgement", "Prediction", "Anecdote", "Survey count"], 1,
                        "A forecast can be checked against subsequent observations."),
                    new("What is a limitation of one class survey?",
                        ["All responses must be false", "It may not represent the whole school", "It cannot count any pupils", "Numbers have no use"], 1,
                        "Representativeness depends on how participants were selected."),
                    new("Which evidence can illustrate a pupil’s experience but cannot establish prevalence?",
                        ["One pupil said she felt more alert.", "In one class, 18 of 25 pupils preferred a later start.", "A sleep researcher explains how daily rhythms affect alertness.", "The writer expects attendance to rise next year."], 0,
                        "One testimony is detailed but may not represent other pupils. One pupil said she felt more alert."),
                    new("Which line gives a checkable proportion about that class?",
                        ["In one class, 18 of 25 pupils preferred a later start.", "A sleep researcher explains how daily rhythms affect alertness.", "The writer expects attendance to rise next year.", "One pupil said she felt more alert."], 0,
                        "The numerator and denominator specify the group and its responses. In one class, 18 of 25 pupils preferred a later start."),
                    new("Which line supplies an expert explanation of a possible mechanism?",
                        ["A sleep researcher explains how daily rhythms affect alertness.", "The writer expects attendance to rise next year.", "One pupil said she felt more alert.", "In one class, 18 of 25 pupils preferred a later start."], 0,
                        "Relevant expertise can explain a mechanism without measuring this school’s results. A sleep researcher explains how daily rhythms affect alertness."),
                    new("Which line needs later records before its prediction can be tested?",
                        ["The writer expects attendance to rise next year.", "One pupil said she felt more alert.", "In one class, 18 of 25 pupils preferred a later start.", "A sleep researcher explains how daily rhythms affect alertness."], 0,
                        "A forecast can be checked against subsequent observations. The writer expects attendance to rise next year."),
                    new("Which revision states the survey result most accurately?",
                        ["Most respondents in this class favoured it", "All teenagers favour it", "Later starts cause better grades", "No pupils opposed it"], 0,
                        "The revision keeps the conclusion within the surveyed group.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Compare how two reports frame a figure",
                SpecRef: "ExaLearn · Year 10 English · Evidence and reasoning",
                ConceptSummary: "The same data can be presented through different headlines, comparison groups and time windows. Evaluate the wording by checking the denominator and what has been left out. A framing decision may influence emphasis without making the underlying figure false. A fictional trial had 20 respondents, 12 in favour, 5 against and 3 unsure. Compare ways a report could represent the responses.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Recover the denominator and the omitted context before evaluating a headline.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Full breakdown</text>
                    <text x="178" y="81" fill="#182845" font-size="13">12 favoured, 5 opposed and 3 were</text>
                    <text x="178" y="98" fill="#182845" font-size="13">unsure.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Percentage</text>
                    <text x="178" y="132" fill="#182845" font-size="13">60 per cent of respondents favoured the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">trial.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Selective emphasis</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Five respondents voiced opposition.</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Overgeneralisation</text>
                    <text x="178" y="217" fill="#182845" font-size="13">The whole town wants the trial.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Recover the denominator and the omitted context before evaluating a headline.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Recover the denominator and the omitted context before evaluating a headline.",
                KeyRuleNote: "A fictional trial had 20 respondents, 12 in favour, 5 against and 3 unsure. Compare ways a report could represent the responses.",
                ExamplePrompt: "A fictional trial had 20 respondents, 12 in favour, 5 against and 3 unsure. Compare ways a report could represent the responses.",
                Steps:
                [
                    new("Full breakdown", "12 favoured, 5 opposed and 3 were unsure. The complete breakdown preserves uncertainty as a separate category."),
                    new("Percentage", "60 per cent of respondents favoured the trial. Dividing twelve by twenty gives sixty per cent."),
                    new("Selective emphasis", "Five respondents voiced opposition. The count of five is correct but says nothing about the remaining fifteen."),
                    new("Overgeneralisation", "The whole town wants the trial. Twenty responses do not establish unanimity across a town.")
                ],
                CommonPitfall: "Treating unsure as against changes the recorded categories.",
                Questions:
                [
                    new("Which presentation retains all three response groups?",
                        ["Full breakdown", "Percentage", "Selective emphasis", "Overgeneralisation"], 0,
                        "The complete breakdown preserves uncertainty as a separate category."),
                    new("Which presentation expresses support as a proportion of everyone surveyed?",
                        ["Percentage", "Selective emphasis", "Overgeneralisation", "Full breakdown"], 0,
                        "Dividing twelve by twenty gives sixty per cent."),
                    new("Which presentation foregrounds opposition while omitting other responses?",
                        ["Selective emphasis", "Overgeneralisation", "Full breakdown", "Percentage"], 0,
                        "The count of five is correct but says nothing about the remaining fifteen."),
                    new("Which claim extends beyond the sample?",
                        ["Overgeneralisation", "Full breakdown", "Percentage", "Selective emphasis"], 0,
                        "Twenty responses do not establish unanimity across a town."),
                    new("Which group supplies the denominator for 60 per cent?",
                        ["All 20 respondents", "Only 12 supporters", "Only five opponents", "Three unsure respondents"], 0,
                        "Support was divided by the full sample size."),
                    new("Which account lets a reader reconstruct the full set of 20 responses?",
                        ["60 per cent of respondents favoured the trial.", "Five respondents voiced opposition.", "The whole town wants the trial.", "12 favoured, 5 opposed and 3 were unsure."], 3,
                        "The complete breakdown preserves uncertainty as a separate category. 12 favoured, 5 opposed and 3 were unsure."),
                    new("Which statement follows from 12 out of 20 responses?",
                        ["Five respondents voiced opposition.", "The whole town wants the trial.", "12 favoured, 5 opposed and 3 were unsure.", "60 per cent of respondents favoured the trial."], 3,
                        "Dividing twelve by twenty gives sixty per cent. 60 per cent of respondents favoured the trial."),
                    new("Which statement is accurate but does not describe the whole distribution?",
                        ["The whole town wants the trial.", "12 favoured, 5 opposed and 3 were unsure.", "60 per cent of respondents favoured the trial.", "Five respondents voiced opposition."], 3,
                        "The count of five is correct but says nothing about the remaining fifteen. Five respondents voiced opposition."),
                    new("Which headline would require evidence from a wider population?",
                        ["12 favoured, 5 opposed and 3 were unsure.", "60 per cent of respondents favoured the trial.", "Five respondents voiced opposition.", "The whole town wants the trial."], 3,
                        "Twenty responses do not establish unanimity across a town. The whole town wants the trial."),
                    new("Which extra fact would help judge representativeness?",
                        ["The title font", "The price of ink", "The number of commas", "How respondents were recruited"], 3,
                        "Selection can influence which views appear in the sample.")
                ])
        ]);
}
