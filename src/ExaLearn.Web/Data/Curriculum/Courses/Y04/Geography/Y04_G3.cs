namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_G3
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 4, Code: "Y4-G3",
        Title: "Map scale in the field", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Measure a route from a map",
                SpecRef: "ExaLearn · Year 4 Geography · Distance scale",
                ConceptSummary: "A map scale connects a measured distance on paper with a distance on the ground. On a winding route, measure several short sections along the route before applying the scale. A straight-line measurement answers a different question. Check the unit written on the scale bar before calculating. The route spans 3 map centimetres, each worth 100 metres. Its length is 300 m.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="The route spans 3 map centimetres, each worth 100 metres. Its length is 300 m.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">ground metres = map centimetres × metres</text>
                    <text x="178" y="98" fill="#182845" font-size="13">per centimetre</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The route spans 3 map centimetres, each</text>
                    <text x="178" y="149" fill="#182845" font-size="13">worth 100 metres. Its length is 300 m.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">300</text>
                    </svg>
                    """,
                DiagramCaption: "The route spans 3 map centimetres, each worth 100 metres. Its length is 300 m.",
                KeyRuleLabel: "Distance scale",
                KeyRuleFormula: "ground metres = map centimetres × metres per centimetre",
                KeyRuleNote: "Check the unit written on the scale bar before calculating.",
                ExamplePrompt: "A route measures 3 cm on a map. Each cm stands for 100 m. How many metres is the route?",
                Steps:
                [
                    new("Identify the quantities", "A route measures 3 cm on a map. Each cm stands for 100 m. How many metres is the route?"),
                    new("Choose a rule", "ground metres = map centimetres × metres per centimetre. Check the unit written on the scale bar before calculating."),
                    new("Calculate and interpret", "The route spans 3 map centimetres, each worth 100 metres. Its length is 300 m.")
                ],
                CommonPitfall: "Measuring directly between a route’s endpoints can underestimate a winding walk.",
                Questions:
                [
                    new("Why measure along the turns of a path?",
                        ["To determine compass north", "To find rainfall", "To remove the scale", "To estimate the distance actually walked"], 3,
                        "A winding path covers more ground than the straight line between its ends."),
                    new("A route measures 5 cm on a map. Each cm stands for 20 m. How many metres is the route?",
                        ["5", "20", "100", "25"], 2,
                        "The route spans 5 map centimetres, each worth 20 metres. Its length is 100 m."),
                    new("A route measures 2 cm on a map. Each cm stands for 250 m. How many metres is the route?",
                        ["2", "500", "248", "252"], 1,
                        "The route spans 2 map centimetres, each worth 250 metres. Its length is 500 m."),
                    new("Which map feature links paper distance and real distance?",
                        ["Scale bar", "Map title alone", "North arrow alone", "Colour key alone"], 0,
                        "The scale bar assigns a ground distance to a measured map length."),
                    new("A route is 300 m long. Each map centimetre represents 100 m. What length in cm should be drawn?",
                        ["200", "400", "30000", "3"], 3,
                        "Divide the ground distance of 300 metres by 100 metres per centimetre to obtain 3 cm."),
                    new("A route measures 4 cm on a map. Each cm stands for 50 m. How many metres is the route?",
                        ["50", "201", "200", "4"], 2,
                        "The route spans 4 map centimetres, each worth 50 metres. Its length is 200 m."),
                    new("Two maps show the same road at different sizes. What can stay the same?",
                        ["The number of printed pixels", "Its real length", "Its length in centimetres on both maps", "Both scale bars always look identical"], 1,
                        "Changing map scale changes the representation rather than the road."),
                    new("A route is 500 m long. Each map centimetre represents 50 m. What length in cm should be drawn?",
                        ["10", "25000", "500", "50"], 0,
                        "Divide the ground distance of 500 metres by 50 metres per centimetre to obtain 10 cm."),
                    new("A route measures 6 cm on a map. Each cm stands for 10 m. How many metres is the route?",
                        ["4", "16", "6", "60"], 3,
                        "The route spans 6 map centimetres, each worth 10 metres. Its length is 60 m."),
                    new("A route is 240 m long. Each map centimetre represents 20 m. What length in cm should be drawn?",
                        ["260", "4800", "12", "220"], 2,
                        "Divide the ground distance of 240 metres by 20 metres per centimetre to obtain 12 cm.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Follow a route using a compass rose",
                SpecRef: "ExaLearn · Year 4 Geography · Evidence and reasoning",
                ConceptSummary: "A route can be described as a sequence of directions between landmarks. Draw a north arrow first. Follow one leg at a time and use the opposite direction when retracing a leg. Turning the paper does not change where north lies on the ground. A playground map has north at the top. The gate is in the middle, the oak above it, the pond to the right, the bench below and the hut to the left.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Find north, then describe movement from the starting point.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">North</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Gate to oak.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">East</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Gate to pond.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">South</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Gate to bench.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">West</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Gate to hut.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Find north, then describe movement from the starting point.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Find north, then describe movement from the starting point.",
                KeyRuleNote: "A playground map has north at the top. The gate is in the middle, the oak above it, the pond to the right, the bench below and the hut to the left.",
                ExamplePrompt: "A playground map has north at the top. The gate is in the middle, the oak above it, the pond to the right, the bench below and the hut to the left.",
                Steps:
                [
                    new("North", "Gate to oak. Both routes lead towards the top of this north-up map."),
                    new("East", "Gate to pond. Both routes lead to the right on this north-up map."),
                    new("South", "Gate to bench. Both routes move towards the bottom of this map."),
                    new("West", "Gate to hut. Both routes lead towards the left-hand side of this map.")
                ],
                CommonPitfall: "Moving left is west only when the top of the map points north.",
                Questions:
                [
                    new("A walker goes from the bench to the gate. Which direction fits?",
                        ["South", "West", "North", "East"], 2,
                        "Both routes lead towards the top of this north-up map."),
                    new("A walker goes from the hut to the gate. Which direction fits?",
                        ["West", "North", "East", "South"], 2,
                        "Both routes lead to the right on this north-up map."),
                    new("A walker returns from the oak to the gate. Which direction fits?",
                        ["North", "East", "South", "West"], 2,
                        "Both routes move towards the bottom of this map."),
                    new("A walker returns from the pond to the gate. Which direction fits?",
                        ["East", "South", "West", "North"], 2,
                        "Both routes lead towards the left-hand side of this map."),
                    new("Travel east and then turn back along the same leg. Which way now?",
                        ["East", "South", "West", "North"], 2,
                        "West is opposite east on a compass rose."),
                    new("Which case note leads upward from the centre?",
                        ["Gate to hut.", "Gate to oak.", "Gate to pond.", "Gate to bench."], 1,
                        "Both routes lead towards the top of this north-up map. Gate to oak."),
                    new("Which case note leads right from the centre?",
                        ["Gate to oak.", "Gate to pond.", "Gate to bench.", "Gate to hut."], 1,
                        "Both routes lead to the right on this north-up map. Gate to pond."),
                    new("Which case note leads downward from the centre?",
                        ["Gate to pond.", "Gate to bench.", "Gate to hut.", "Gate to oak."], 1,
                        "Both routes move towards the bottom of this map. Gate to bench."),
                    new("Which case note leads left from the centre?",
                        ["Gate to bench.", "Gate to hut.", "Gate to oak.", "Gate to pond."], 1,
                        "Both routes lead towards the left-hand side of this map. Gate to hut."),
                    new("Starting at the oak, which two legs reach the pond via the gate?",
                        ["North then east", "South then east", "East then north", "South then west"], 1,
                        "The first leg reaches the centre and the second leads right to the pond.")
                ])
        ]);
}
