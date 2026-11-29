namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_M11
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 8, Code: "Y8-M11",
        Title: "Angles and polygons", DisplayOrder: 11,
        Lessons:
        [
            new LessonSpec(
                Code: "11.1",
                Title: "Find the interior angle sum",
                SpecRef: "ExaLearn · Year 8 Maths · Interior sum",
                ConceptSummary: "Draw diagonals from one vertex of a convex polygon. A quadrilateral splits into two triangles and a pentagon into three. Each triangle contributes 180 degrees, giving a rule that works without requiring equal sides. Subtract two first to count the triangles. The 5 sides form 5 minus two triangles, each contributing 180 degrees, for 540 degrees.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="The 5 sides form 5 minus two triangles, each contributing 180 degrees, for 540 degrees.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">angle sum = (sides − 2) × 180°</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The 5 sides form 5 minus two triangles,</text>
                    <text x="178" y="132" fill="#182845" font-size="13">each contributing 180 degrees, for 540</text>
                    <text x="178" y="149" fill="#182845" font-size="13">degrees.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">540</text>
                    </svg>
                    """,
                DiagramCaption: "The 5 sides form 5 minus two triangles, each contributing 180 degrees, for 540 degrees.",
                KeyRuleLabel: "Interior sum",
                KeyRuleFormula: "angle sum = (sides − 2) × 180°",
                KeyRuleNote: "Subtract two first to count the triangles.",
                ExamplePrompt: "A convex 5-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?",
                Steps:
                [
                    new("Identify the quantities", "A convex 5-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?"),
                    new("Choose a rule", "angle sum = (sides − 2) × 180°. Subtract two first to count the triangles."),
                    new("Calculate and interpret", "The 5 sides form 5 minus two triangles, each contributing 180 degrees, for 540 degrees.")
                ],
                CommonPitfall: "An interior sum belongs to the whole polygon rather than one corner.",
                Questions:
                [
                    new("What is the angle sum of a triangle?",
                        ["360°", "90°", "540°", "180°"], 3,
                        "The three interior angles of a plane triangle add to 180 degrees."),
                    new("A convex 6-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?",
                        ["6", "721", "720", "0"], 2,
                        "The 6 sides form 6 minus two triangles, each contributing 180 degrees, for 720 degrees."),
                    new("A convex 8-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?",
                        ["1081", "1080", "8", "0"], 1,
                        "The 8 sides form 8 minus two triangles, each contributing 180 degrees, for 1080 degrees."),
                    new("Why triangulate from one vertex?",
                        ["It partitions the polygon without overlap", "It makes every edge equal", "It measures its area directly", "It makes all corners right angles"], 0,
                        "Non-overlapping triangles account for every interior angle once."),
                    new("A polygon has interior sum 540 degrees. How many sides does it have?",
                        ["540", "0", "6", "5"], 3,
                        "Divide 540 by 180 to count triangles, then add two to obtain 5 sides."),
                    new("A convex 4-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?",
                        ["0", "361", "360", "4"], 2,
                        "The 4 sides form 4 minus two triangles, each contributing 180 degrees, for 360 degrees."),
                    new("Does the sum formula require a regular convex polygon?",
                        ["Only for prime numbers of sides", "No, it also works for irregular convex polygons", "Yes, all sides must match", "Only for squares"], 1,
                        "The partition counts triangles regardless of their side lengths."),
                    new("A polygon has interior sum 1260 degrees. How many sides does it have?",
                        ["9", "1260", "0", "10"], 0,
                        "Divide 1260 by 180 to count triangles, then add two to obtain 9 sides."),
                    new("A convex 10-sided polygon is triangulated from one vertex. What is its interior angle sum in degrees?",
                        ["0", "10", "1441", "1440"], 3,
                        "The 10 sides form 10 minus two triangles, each contributing 180 degrees, for 1440 degrees."),
                    new("A polygon has interior sum 1800 degrees. How many sides does it have?",
                        ["0", "13", "12", "1800"], 2,
                        "Divide 1800 by 180 to count triangles, then add two to obtain 12 sides.")
                ]),
            new LessonSpec(
                Code: "11.2",
                Title: "Use exterior turns",
                SpecRef: "ExaLearn · Year 8 Maths · Regular exterior angle",
                ConceptSummary: "Imagine walking around a convex polygon and turning at each vertex. After one circuit you face the original direction, a total turn of 360 degrees. In a regular polygon the exterior turns share that total equally. At each corner the interior angle and its adjacent exterior angle sum to 180 degrees. Share the full 360 degree turn equally among 6 corners. Each turn is 60 degrees.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Share the full 360 degree turn equally among 6 corners. Each turn is 60 degrees.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">exterior angle = 360° ÷ number of sides</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Share the full 360 degree turn equally</text>
                    <text x="178" y="132" fill="#182845" font-size="13">among 6 corners. Each turn is 60</text>
                    <text x="178" y="149" fill="#182845" font-size="13">degrees.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">60</text>
                    </svg>
                    """,
                DiagramCaption: "Share the full 360 degree turn equally among 6 corners. Each turn is 60 degrees.",
                KeyRuleLabel: "Regular exterior angle",
                KeyRuleFormula: "exterior angle = 360° ÷ number of sides",
                KeyRuleNote: "At each corner the interior angle and its adjacent exterior angle sum to 180 degrees.",
                ExamplePrompt: "A regular polygon has 6 sides. Find one exterior turn in degrees.",
                Steps:
                [
                    new("Identify the quantities", "A regular polygon has 6 sides. Find one exterior turn in degrees."),
                    new("Choose a rule", "exterior angle = 360° ÷ number of sides. At each corner the interior angle and its adjacent exterior angle sum to 180 degrees."),
                    new("Calculate and interpret", "Share the full 360 degree turn equally among 6 corners. Each turn is 60 degrees.")
                ],
                CommonPitfall: "Dividing 180 degrees by the number of sides confuses a straight line with a complete turn.",
                Questions:
                [
                    new("What is the total exterior turn around a convex polygon?",
                        ["90°", "720°", "360°", "180°"], 2,
                        "Walking around once changes direction through a full turn."),
                    new("A regular polygon has 8 sides. Find one exterior turn in degrees.",
                        ["46", "45", "8", "0"], 1,
                        "Share the full 360 degree turn equally among 8 corners. Each turn is 45 degrees."),
                    new("A regular polygon has 10 sides. Find one exterior turn in degrees.",
                        ["36", "0", "10", "37"], 0,
                        "Share the full 360 degree turn equally among 10 corners. Each turn is 36 degrees."),
                    new("One exterior angle is 40°. What is its adjacent interior angle?",
                        ["40°", "320°", "50°", "140°"], 3,
                        "Adjacent interior and exterior angles form a straight line of 180 degrees."),
                    new("One exterior turn of a regular polygon is 72 degrees. How many sides are there?",
                        ["0", "6", "5", "72"], 2,
                        "A full turn contains 5 equal turns of 72 degrees, one for each side."),
                    new("A regular polygon has 12 sides. Find one exterior turn in degrees.",
                        ["31", "30", "12", "0"], 1,
                        "Share the full 360 degree turn equally among 12 corners. Each turn is 30 degrees."),
                    new("Why specify regular when dividing 360 by the side count?",
                        ["All exterior angles are equal", "All angles are right angles", "All sides are horizontal", "All polygons have four sides"], 0,
                        "Equal sharing gives an individual turn only when the turns match."),
                    new("One exterior turn of a regular polygon is 24 degrees. How many sides are there?",
                        ["24", "0", "16", "15"], 3,
                        "A full turn contains 15 equal turns of 24 degrees, one for each side."),
                    new("A regular polygon has 5 sides. Find one exterior turn in degrees.",
                        ["0", "73", "72", "5"], 2,
                        "Share the full 360 degree turn equally among 5 corners. Each turn is 72 degrees."),
                    new("One exterior turn of a regular polygon is 18 degrees. How many sides are there?",
                        ["21", "20", "0", "18"], 1,
                        "A full turn contains 20 equal turns of 18 degrees, one for each side.")
                ])
        ]);
}
