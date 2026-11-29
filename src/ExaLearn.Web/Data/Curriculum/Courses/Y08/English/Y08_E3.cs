namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 8, Code: "Y8-E3",
        Title: "Persuasion and audience", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Match rhetorical choices to their effects",
                SpecRef: "ExaLearn · Year 8 English · Reading and writing choices",
                ConceptSummary: "Rhetorical devices shape how an audience responds to an argument. Naming a technique is a starting point. Explain what the wording asks this particular audience to picture, feel or consider in relation to the speaker’s purpose. Read four lines from an original speech proposing a school garden. Connect each line to its effect on pupils deciding whether to volunteer their lunch break.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Reading and writing choices. Link wording to its effect on this audience and its decision.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Direct address</text>
                    <text x="178" y="81" fill="#182845" font-size="13">You could plant the first seed.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Repetition</text>
                    <text x="178" y="115" fill="#182845" font-size="13">We need space. We need shade. We need</text>
                    <text x="178" y="132" fill="#182845" font-size="13">soil.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Rhetorical</text>
                    <text x="14" y="183" fill="#182845" font-size="13">question</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Who wants another summer of bare</text>
                    <text x="178" y="183" fill="#182845" font-size="13">concrete?</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Concrete image</text>
                    <text x="178" y="217" fill="#182845" font-size="13">A bee balances on the first yellow</text>
                    <text x="178" y="234" fill="#182845" font-size="13">flower.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Link wording to its effect on this audience and its decision.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Link wording to its effect on this audience and its decision.",
                KeyRuleNote: "Read four lines from an original speech proposing a school garden. Connect each line to its effect on pupils deciding whether to volunteer their lunch break.",
                ExamplePrompt: "Read four lines from an original speech proposing a school garden. Connect each line to its effect on pupils deciding whether to volunteer their lunch break.",
                Steps:
                [
                    new("Direct address", "You could plant the first seed. The pronoun you places the audience in the proposed garden."),
                    new("Repetition", "We need space. We need shade. We need soil. The repeated opening ties three different needs into one demand."),
                    new("Rhetorical question", "Who wants another summer of bare concrete?. The question encourages listeners to form the intended answer themselves."),
                    new("Concrete image", "A bee balances on the first yellow flower. The particular bee and flower make the proposal visible and memorable.")
                ],
                CommonPitfall: "A device does not produce exactly the same reaction in every audience.",
                Questions:
                [
                    new("Which choice speaks to the listener individually?",
                        ["Repetition", "Rhetorical question", "Concrete image", "Direct address"], 3,
                        "The pronoun you places the audience in the proposed garden."),
                    new("Which choice repeats a grammatical opening for emphasis?",
                        ["Rhetorical question", "Concrete image", "Direct address", "Repetition"], 3,
                        "The repeated opening ties three different needs into one demand."),
                    new("Which choice invites an implied answer from the audience?",
                        ["Concrete image", "Direct address", "Repetition", "Rhetorical question"], 3,
                        "The question encourages listeners to form the intended answer themselves."),
                    new("Which choice gives the audience a specific scene to imagine?",
                        ["Direct address", "Repetition", "Rhetorical question", "Concrete image"], 3,
                        "The particular bee and flower make the proposal visible and memorable."),
                    new("Which explanation moves beyond naming repetition?",
                        ["The writer uses repetition", "There are words", "It is persuasive because it persuades", "The repeated “we” presents the task as shared"], 3,
                        "The explanation links a precise language choice to the audience’s role."),
                    new("Which line makes the listener personally responsible for a possible action?",
                        ["Who wants another summer of bare concrete?", "A bee balances on the first yellow flower.", "You could plant the first seed.", "We need space. We need shade. We need soil."], 2,
                        "The pronoun you places the audience in the proposed garden. You could plant the first seed."),
                    new("Which line builds momentum by returning to the same opening words?",
                        ["A bee balances on the first yellow flower.", "You could plant the first seed.", "We need space. We need shade. We need soil.", "Who wants another summer of bare concrete?"], 2,
                        "The repeated opening ties three different needs into one demand. We need space. We need shade. We need soil."),
                    new("Which line prompts listeners to supply an objection to the current playground?",
                        ["You could plant the first seed.", "We need space. We need shade. We need soil.", "Who wants another summer of bare concrete?", "A bee balances on the first yellow flower."], 2,
                        "The question encourages listeners to form the intended answer themselves. Who wants another summer of bare concrete?."),
                    new("Which line appeals most directly to sight?",
                        ["We need space. We need shade. We need soil.", "Who wants another summer of bare concrete?", "A bee balances on the first yellow flower.", "You could plant the first seed."], 2,
                        "The particular bee and flower make the proposal visible and memorable. A bee balances on the first yellow flower."),
                    new("Which evidence would best support a claim about cost?",
                        ["An extra adjective", "A louder voice", "A dated itemised estimate", "Another rhetorical question"], 2,
                        "An estimate can be checked against the resources the garden would require.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Build and challenge an argument",
                SpecRef: "ExaLearn · Year 8 English · Evidence and reasoning",
                ConceptSummary: "A persuasive speech needs more than memorable phrases. A claim states what the speaker wants accepted, evidence supports it, reasoning connects the evidence to the claim and a counterargument considers a challenge. Check whether each sentence performs its intended job. A pupil proposes a garden. Follow the argument from its proposal to supporting information and a possible objection about maintenance.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Test the link between evidence and the claim it is meant to support.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Claim</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The school should create a garden.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Evidence</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Forty pupils signed a volunteer sheet.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Reasoning</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A volunteer rota could spread the weekly</text>
                    <text x="178" y="166" fill="#182845" font-size="13">work.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Counterargument</text>
                    <text x="178" y="200" fill="#182845" font-size="13">During holidays the garden might lack</text>
                    <text x="178" y="217" fill="#182845" font-size="13">regular care.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Test the link between evidence and the claim it is meant to support.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Test the link between evidence and the claim it is meant to support.",
                KeyRuleNote: "A pupil proposes a garden. Follow the argument from its proposal to supporting information and a possible objection about maintenance.",
                ExamplePrompt: "A pupil proposes a garden. Follow the argument from its proposal to supporting information and a possible objection about maintenance.",
                Steps:
                [
                    new("Claim", "The school should create a garden. A claim gives the audience a proposition to consider."),
                    new("Evidence", "Forty pupils signed a volunteer sheet. A sign-up total gives evidence of expressed willingness."),
                    new("Reasoning", "A volunteer rota could spread the weekly work. The rota explains a mechanism connecting interest with practical maintenance."),
                    new("Counterargument", "During holidays the garden might lack regular care. The objection identifies a period when the proposed rota might fail.")
                ],
                CommonPitfall: "Evidence of interest does not by itself settle cost or long-term maintenance.",
                Questions:
                [
                    new("Which part states the proposal to be accepted?",
                        ["Reasoning", "Counterargument", "Claim", "Evidence"], 2,
                        "A claim gives the audience a proposition to consider."),
                    new("Which part reports a checkable count?",
                        ["Counterargument", "Claim", "Evidence", "Reasoning"], 2,
                        "A sign-up total gives evidence of expressed willingness."),
                    new("Which part explains how helpers could make maintenance practical?",
                        ["Claim", "Evidence", "Reasoning", "Counterargument"], 2,
                        "The rota explains a mechanism connecting interest with practical maintenance."),
                    new("Which part raises a serious objection to the proposal?",
                        ["Evidence", "Reasoning", "Counterargument", "Claim"], 2,
                        "The objection identifies a period when the proposed rota might fail."),
                    new("Which evidence best answers a question about holiday cover?",
                        ["A larger headline", "A list of colours", "A confirmed holiday rota", "A drawing of a flower"], 2,
                        "A confirmed rota addresses the specific gap in the proposal."),
                    new("Which sentence sets out the speaker’s position?",
                        ["During holidays the garden might lack regular care.", "The school should create a garden.", "Forty pupils signed a volunteer sheet.", "A volunteer rota could spread the weekly work."], 1,
                        "A claim gives the audience a proposition to consider. The school should create a garden."),
                    new("Which sentence offers a concrete indication of initial interest?",
                        ["The school should create a garden.", "Forty pupils signed a volunteer sheet.", "A volunteer rota could spread the weekly work.", "During holidays the garden might lack regular care."], 1,
                        "A sign-up total gives evidence of expressed willingness. Forty pupils signed a volunteer sheet."),
                    new("Which sentence links the volunteers to the question of upkeep?",
                        ["Forty pupils signed a volunteer sheet.", "A volunteer rota could spread the weekly work.", "During holidays the garden might lack regular care.", "The school should create a garden."], 1,
                        "The rota explains a mechanism connecting interest with practical maintenance. A volunteer rota could spread the weekly work."),
                    new("Which sentence should the speaker address to strengthen the plan?",
                        ["A volunteer rota could spread the weekly work.", "During holidays the garden might lack regular care.", "The school should create a garden.", "Forty pupils signed a volunteer sheet."], 1,
                        "The objection identifies a period when the proposed rota might fail. During holidays the garden might lack regular care."),
                    new("What makes dismissal of an objection weak?",
                        ["It names the audience", "It leaves the underlying concern unanswered", "It always uses a number", "It adds a paragraph"], 1,
                        "A persuasive response considers the substance of the objection.")
                ])
        ]);
}
