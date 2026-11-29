namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 4, Code: "Y4-H2",
        Title: "Early medieval settlements", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Compare sources about an Anglo-Saxon village",
                SpecRef: "ExaLearn · Year 4 History · Historical enquiry",
                ConceptSummary: "People leave different sorts of evidence. Buildings, tools and texts answer different questions. A reconstruction is a present-day interpretation that brings clues together. Its details can change when new evidence appears. A museum wants to describe an early medieval settlement. Choose the most suitable kind of evidence for each question and distinguish evidence surviving from the period from a modern interpretation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Historical enquiry. Select evidence appropriate to the question being asked.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Building remains</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Lines of postholes in the soil</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Craft evidence</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A loom weight found near a hearth</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Written account</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A dated account describing a gift of</text>
                    <text x="178" y="166" fill="#182845" font-size="13">land</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Reconstruction</text>
                    <text x="178" y="200" fill="#182845" font-size="13">An artist’s modern view of the village</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Select evidence appropriate to the question being asked.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Select evidence appropriate to the question being asked.",
                KeyRuleNote: "A museum wants to describe an early medieval settlement. Choose the most suitable kind of evidence for each question and distinguish evidence surviving from the period from a modern interpretation.",
                ExamplePrompt: "A museum wants to describe an early medieval settlement. Choose the most suitable kind of evidence for each question and distinguish evidence surviving from the period from a modern interpretation.",
                Steps:
                [
                    new("Building remains", "Lines of postholes in the soil. The layout of posts gives physical evidence of the building footprint."),
                    new("Craft evidence", "A loom weight found near a hearth. Loom weights helped hold threads taut during weaving."),
                    new("Written account", "A dated account describing a gift of land. A written account records language and claims with a particular purpose."),
                    new("Reconstruction", "An artist’s modern view of the village. An artist chooses how to fill gaps that the surviving finds leave open.")
                ],
                CommonPitfall: "An attractive reconstruction can include details that have only limited evidence.",
                Questions:
                [
                    new("Which evidence can indicate the ground plan of a timber hall?",
                        ["Craft evidence", "Written account", "Reconstruction", "Building remains"], 3,
                        "The layout of posts gives physical evidence of the building footprint."),
                    new("Which evidence points towards cloth-making?",
                        ["Written account", "Reconstruction", "Building remains", "Craft evidence"], 3,
                        "Loom weights helped hold threads taut during weaving."),
                    new("Which source could record a grant of land in words?",
                        ["Reconstruction", "Building remains", "Craft evidence", "Written account"], 3,
                        "A written account records language and claims with a particular purpose."),
                    new("Which item combines several clues into a modern scene?",
                        ["Building remains", "Craft evidence", "Written account", "Reconstruction"], 3,
                        "An artist chooses how to fill gaps that the surviving finds leave open."),
                    new("What would strengthen a claim about weaving?",
                        ["A brighter illustration", "A longer caption", "An unsupported guess", "Several related tools from the same setting"], 3,
                        "A consistent set of finds gives more support than an isolated object."),
                    new("Which source most directly supports a claim about the hall’s outline?",
                        ["A dated account describing a gift of land", "An artist’s modern view of the village", "Lines of postholes in the soil", "A loom weight found near a hearth"], 2,
                        "The layout of posts gives physical evidence of the building footprint. Lines of postholes in the soil."),
                    new("Which find would help a museum explain weaving?",
                        ["An artist’s modern view of the village", "Lines of postholes in the soil", "A loom weight found near a hearth", "A dated account describing a gift of land"], 2,
                        "Loom weights helped hold threads taut during weaving. A loom weight found near a hearth."),
                    new("Which item is most useful for investigating what its writer claimed?",
                        ["Lines of postholes in the soil", "A loom weight found near a hearth", "A dated account describing a gift of land", "An artist’s modern view of the village"], 2,
                        "A written account records language and claims with a particular purpose. A dated account describing a gift of land."),
                    new("Which image would need checking against excavated evidence?",
                        ["A loom weight found near a hearth", "A dated account describing a gift of land", "An artist’s modern view of the village", "Lines of postholes in the soil"], 2,
                        "An artist chooses how to fill gaps that the surviving finds leave open. An artist’s modern view of the village."),
                    new("What can missing wooden walls mean?",
                        ["All houses were stone", "The village had no roofs", "Wood may have decayed", "Nobody built houses"], 2,
                        "Materials survive unevenly and timber can decay over time.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Reconstruct a village and mark uncertainty",
                SpecRef: "ExaLearn · Year 4 History · Evidence and reasoning",
                ConceptSummary: "A reconstruction is an explanation built from surviving clues. Separate traces that can be observed directly from decisions made by the illustrator. Ask what is buried, what may have decayed and what could be checked elsewhere. An imagined excavation finds rows of postholes, charred grain and an iron blade. An artist uses the finds to draw a village. Decide how far each part of the picture can be supported.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Link every proposed detail to a find and qualify uncertain details.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Direct observation</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Excavators recorded two parallel lines</text>
                    <text x="178" y="98" fill="#182845" font-size="13">of postholes.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Supported</text>
                    <text x="14" y="149" fill="#182845" font-size="13">inference</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The pattern suggests a timber building.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Uncertain detail</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The drawing gives the door a blue</text>
                    <text x="178" y="200" fill="#182845" font-size="13">painted frame.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Further check</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Compare the plan with other excavated</text>
                    <text x="178" y="251" fill="#182845" font-size="13">buildings.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Link every proposed detail to a find and qualify uncertain details.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Link every proposed detail to a find and qualify uncertain details.",
                KeyRuleNote: "An imagined excavation finds rows of postholes, charred grain and an iron blade. An artist uses the finds to draw a village. Decide how far each part of the picture can be supported.",
                ExamplePrompt: "An imagined excavation finds rows of postholes, charred grain and an iron blade. An artist uses the finds to draw a village. Decide how far each part of the picture can be supported.",
                Steps:
                [
                    new("Direct observation", "Excavators recorded two parallel lines of postholes. The recorded positions are evidence from the excavation."),
                    new("Supported inference", "The pattern suggests a timber building. A pattern can support an interpretation without establishing every detail."),
                    new("Uncertain detail", "The drawing gives the door a blue painted frame. A choice made for a drawing needs separate evidence to count as a finding."),
                    new("Further check", "Compare the plan with other excavated buildings. Comparable evidence may support or challenge the proposed interpretation.")
                ],
                CommonPitfall: "Wood or cloth can decay, so missing objects do not prove that villagers never used them.",
                Questions:
                [
                    new("A site plan marks the positions where holes were found. Which judgement fits?",
                        ["Uncertain detail", "Further check", "Direct observation", "Supported inference"], 2,
                        "The recorded positions are evidence from the excavation."),
                    new("A regular rectangle of deep postholes suggests supports. Which judgement fits?",
                        ["Further check", "Direct observation", "Supported inference", "Uncertain detail"], 2,
                        "A pattern can support an interpretation without establishing every detail."),
                    new("An artist chooses a roof colour without surviving pigment. Which judgement fits?",
                        ["Direct observation", "Supported inference", "Uncertain detail", "Further check"], 2,
                        "A choice made for a drawing needs separate evidence to count as a finding."),
                    new("A historian asks whether similar sites show wall positions. Which judgement fits?",
                        ["Supported inference", "Uncertain detail", "Further check", "Direct observation"], 2,
                        "Comparable evidence may support or challenge the proposed interpretation."),
                    new("What does charred grain support most directly?",
                        ["Everyone ate identical meals", "The colour of the fields", "Grain was present at the site", "The name of every farmer"], 2,
                        "The physical remains establish presence but cannot answer all questions about diet."),
                    new("Which case note records a feature actually observed?",
                        ["Compare the plan with other excavated buildings.", "Excavators recorded two parallel lines of postholes.", "The pattern suggests a timber building.", "The drawing gives the door a blue painted frame."], 1,
                        "The recorded positions are evidence from the excavation. Excavators recorded two parallel lines of postholes."),
                    new("Which case note proposes a use for the observed pattern?",
                        ["Excavators recorded two parallel lines of postholes.", "The pattern suggests a timber building.", "The drawing gives the door a blue painted frame.", "Compare the plan with other excavated buildings."], 1,
                        "A pattern can support an interpretation without establishing every detail. The pattern suggests a timber building."),
                    new("Which case note adds a detail the finds cannot establish?",
                        ["The pattern suggests a timber building.", "The drawing gives the door a blue painted frame.", "Compare the plan with other excavated buildings.", "Excavators recorded two parallel lines of postholes."], 1,
                        "A choice made for a drawing needs separate evidence to count as a finding. The drawing gives the door a blue painted frame."),
                    new("Which case note seeks another way to test the reconstruction?",
                        ["The drawing gives the door a blue painted frame.", "Compare the plan with other excavated buildings.", "Excavators recorded two parallel lines of postholes.", "The pattern suggests a timber building."], 1,
                        "Comparable evidence may support or challenge the proposed interpretation. Compare the plan with other excavated buildings."),
                    new("How should a museum label a guessed wall colour?",
                        ["Remove all other evidence", "Say that the colour is uncertain", "Give it an invented date", "Call it a proven fact"], 1,
                        "A qualified label helps viewers distinguish evidence from an artistic choice.")
                ])
        ]);
}
