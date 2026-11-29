namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_G3
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 5, Code: "Y5-G3",
        Title: "Understanding a river catchment", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Compare heights along a river",
                SpecRef: "ExaLearn · Year 5 Geography · Vertical fall",
                ConceptSummary: "A river’s longitudinal profile shows elevation along its course. Compare heights measured from the same reference level to find the vertical fall between two points. Vertical fall alone does not describe gradient unless the horizontal distance is also known. Keep elevations in metres above the same reference level. Subtract downstream elevation 180 m from upstream elevation 240 m to obtain 60 m of fall.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Subtract downstream elevation 180 m from upstream elevation 240 m to obtain 60 m of fall.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">fall = upstream elevation − downstream</text>
                    <text x="178" y="98" fill="#182845" font-size="13">elevation</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Subtract downstream elevation 180 m from</text>
                    <text x="178" y="149" fill="#182845" font-size="13">upstream elevation 240 m to obtain 60 m</text>
                    <text x="178" y="166" fill="#182845" font-size="13">of fall.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">60</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract downstream elevation 180 m from upstream elevation 240 m to obtain 60 m of fall.",
                KeyRuleLabel: "Vertical fall",
                KeyRuleFormula: "fall = upstream elevation − downstream elevation",
                KeyRuleNote: "Keep elevations in metres above the same reference level.",
                ExamplePrompt: "A river flows from 240 m to 180 m above sea level. What is its fall in metres?",
                Steps:
                [
                    new("Identify the quantities", "A river flows from 240 m to 180 m above sea level. What is its fall in metres?"),
                    new("Choose a rule", "fall = upstream elevation − downstream elevation. Keep elevations in metres above the same reference level."),
                    new("Calculate and interpret", "Subtract downstream elevation 180 m from upstream elevation 240 m to obtain 60 m of fall.")
                ],
                CommonPitfall: "Adding the two elevations does not measure the drop between them.",
                Questions:
                [
                    new("Which direction is downstream?",
                        ["Always north", "Always towards mountains", "Towards the mouth", "Towards the source"], 2,
                        "Downstream follows water towards the river mouth."),
                    new("A river flows from 95 m to 65 m above sea level. What is its fall in metres?",
                        ["95", "30", "160", "6175"], 1,
                        "Subtract downstream elevation 65 m from upstream elevation 95 m to obtain 30 m of fall."),
                    new("A river flows from 410 m to 210 m above sea level. What is its fall in metres?",
                        ["200", "620", "86100", "410"], 0,
                        "Subtract downstream elevation 210 m from upstream elevation 410 m to obtain 200 m of fall."),
                    new("What extra measurement is needed to compare steepness?",
                        ["Water colour", "Number of bridges alone", "Day of the week", "Horizontal distance"], 3,
                        "Gradient relates vertical fall to horizontal distance."),
                    new("A reach ends at 25 m elevation after falling 35 m. What was its starting elevation in metres?",
                        ["875", "25", "60", "10"], 2,
                        "Add the 35 m fall back to the ending elevation 25 m to recover 60 m."),
                    new("A river flows from 36 m to 12 m above sea level. What is its fall in metres?",
                        ["36", "24", "48", "432"], 1,
                        "Subtract downstream elevation 12 m from upstream elevation 36 m to obtain 24 m of fall."),
                    new("What does a tributary do?",
                        ["Joins another river", "Always ends in a lake", "Carries only salt water", "Creates high tide"], 0,
                        "A tributary contributes flow to another stream or river."),
                    new("A reach ends at 180 m elevation after falling 20 m. What was its starting elevation in metres?",
                        ["160", "3600", "180", "200"], 3,
                        "Add the 20 m fall back to the ending elevation 180 m to recover 200 m."),
                    new("A river flows from 500 m to 480 m above sea level. What is its fall in metres?",
                        ["240000", "500", "20", "980"], 2,
                        "Subtract downstream elevation 480 m from upstream elevation 500 m to obtain 20 m of fall."),
                    new("A reach ends at 4 m elevation after falling 11 m. What was its starting elevation in metres?",
                        ["16", "15", "4", "11"], 1,
                        "Add the 11 m fall back to the ending elevation 4 m to recover 15 m.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Trace water through a drainage basin",
                SpecRef: "ExaLearn · Year 5 Geography · Evidence and reasoning",
                ConceptSummary: "Rain falling on a hillside can take several routes towards a river. On a map, identify where a channel starts, where smaller channels join and where the river leaves the land. A ridge may separate water flowing to different river systems. Trace an imaginary river from a spring above a village, past a joining stream and between high ridges towards an estuary.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Use the direction of flow and the shape of the land to identify each feature.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Source</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Water first emerges at the high spring.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Confluence</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Two streams meet below the footbridge.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Watershed</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Rain on opposite sides of a ridge drains</text>
                    <text x="178" y="166" fill="#182845" font-size="13">to different rivers.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Mouth</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The main river reaches the sea at the</text>
                    <text x="178" y="217" fill="#182845" font-size="13">estuary.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Use the direction of flow and the shape of the land to identify each feature.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Use the direction of flow and the shape of the land to identify each feature.",
                KeyRuleNote: "Trace an imaginary river from a spring above a village, past a joining stream and between high ridges towards an estuary.",
                ExamplePrompt: "Trace an imaginary river from a spring above a village, past a joining stream and between high ridges towards an estuary.",
                Steps:
                [
                    new("Source", "Water first emerges at the high spring. The source marks the beginning of the river."),
                    new("Confluence", "Two streams meet below the footbridge. The point where channels join is a confluence."),
                    new("Watershed", "Rain on opposite sides of a ridge drains to different rivers. A watershed separates neighbouring drainage basins."),
                    new("Mouth", "The main river reaches the sea at the estuary. The mouth is where the river enters the sea or another receiving water body.")
                ],
                CommonPitfall: "A tributary is a whole stream. A confluence is the place where streams meet.",
                Questions:
                [
                    new("You find the start of a river. Which feature fits?",
                        ["Mouth", "Source", "Confluence", "Watershed"], 1,
                        "The source marks the beginning of the river."),
                    new("A brook joins the main river by a farm. Which feature fits?",
                        ["Source", "Confluence", "Watershed", "Mouth"], 1,
                        "The point where channels join is a confluence."),
                    new("A high divide separates two basins. Which feature fits?",
                        ["Confluence", "Watershed", "Mouth", "Source"], 1,
                        "A watershed separates neighbouring drainage basins."),
                    new("A channel ends at the coast. Which feature fits?",
                        ["Watershed", "Mouth", "Source", "Confluence"], 1,
                        "The mouth is where the river enters the sea or another receiving water body."),
                    new("Which is a tributary?",
                        ["The sea breeze", "A stream feeding another river", "A ridge between valleys", "A rain gauge"], 1,
                        "A tributary contributes water to a larger channel."),
                    new("Which case note locates the channel’s beginning?",
                        ["Water first emerges at the high spring.", "Two streams meet below the footbridge.", "Rain on opposite sides of a ridge drains to different rivers.", "The main river reaches the sea at the estuary."], 0,
                        "The source marks the beginning of the river. Water first emerges at the high spring."),
                    new("Which case note marks a meeting point?",
                        ["Two streams meet below the footbridge.", "Rain on opposite sides of a ridge drains to different rivers.", "The main river reaches the sea at the estuary.", "Water first emerges at the high spring."], 0,
                        "The point where channels join is a confluence. Two streams meet below the footbridge."),
                    new("Which case note describes the basin boundary?",
                        ["Rain on opposite sides of a ridge drains to different rivers.", "The main river reaches the sea at the estuary.", "Water first emerges at the high spring.", "Two streams meet below the footbridge."], 0,
                        "A watershed separates neighbouring drainage basins. Rain on opposite sides of a ridge drains to different rivers."),
                    new("Which case note marks the downstream end?",
                        ["The main river reaches the sea at the estuary.", "Water first emerges at the high spring.", "Two streams meet below the footbridge.", "Rain on opposite sides of a ridge drains to different rivers."], 0,
                        "The mouth is where the river enters the sea or another receiving water body. The main river reaches the sea at the estuary."),
                    new("Why can two nearby drops reach different rivers?",
                        ["They fall on opposite sides of a divide", "All rain flows uphill", "One has no mass", "Rivers repel water"], 0,
                        "The land slopes away on different sides of the watershed.")
                ])
        ]);
}
