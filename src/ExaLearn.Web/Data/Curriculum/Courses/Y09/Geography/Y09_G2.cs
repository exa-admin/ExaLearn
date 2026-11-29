namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_G2
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 9, Code: "Y9-G2",
        Title: "Comparing population patterns", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Measure population density",
                SpecRef: "ExaLearn · Year 9 Geography · Population density",
                ConceptSummary: "Density compares the number of people with the land area over which they are counted. A national average can disguise dense towns beside sparsely populated areas. Always record the boundaries and units used in a comparison. The unit here is people per square kilometre. Divide 600 residents by 12 square kilometres, giving 50 residents per km².",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Divide 600 residents by 12 square kilometres, giving 50 residents per km².">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">density = population ÷ area</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Divide 600 residents by 12 square</text>
                    <text x="178" y="132" fill="#182845" font-size="13">kilometres, giving 50 residents per km².</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">50</text>
                    </svg>
                    """,
                DiagramCaption: "Divide 600 residents by 12 square kilometres, giving 50 residents per km².",
                KeyRuleLabel: "Population density",
                KeyRuleFormula: "density = population ÷ area",
                KeyRuleNote: "The unit here is people per square kilometre.",
                ExamplePrompt: "An area of 12 km² has 600 residents. What is the mean density in people per km²?",
                Steps:
                [
                    new("Identify the quantities", "An area of 12 km² has 600 residents. What is the mean density in people per km²?"),
                    new("Choose a rule", "density = population ÷ area. The unit here is people per square kilometre."),
                    new("Calculate and interpret", "Divide 600 residents by 12 square kilometres, giving 50 residents per km².")
                ],
                CommonPitfall: "A larger population need not mean greater density when the region is also larger.",
                Questions:
                [
                    new("What can a regional average hide?",
                        ["All map symbols", "The existence of units", "Variation within the region", "The definition of a person"], 2,
                        "Settlements may cluster unevenly inside the chosen boundary."),
                    new("An area of 20 km² has 1800 residents. What is the mean density in people per km²?",
                        ["36000", "90", "1780", "1820"], 1,
                        "Divide 1800 residents by 20 square kilometres, giving 90 residents per km²."),
                    new("An area of 8 km² has 720 residents. What is the mean density in people per km²?",
                        ["90", "712", "728", "5760"], 0,
                        "Divide 720 residents by 8 square kilometres, giving 90 residents per km²."),
                    new("Which region is denser?",
                        ["900 people in 9 km²", "600 people in 6 km²", "100 people in 2 km²", "800 people in 4 km²"], 3,
                        "The first region has 200 people per km², higher than the alternatives."),
                    new("A region averages 25 people per km² across 8 km². What population does that represent?",
                        ["25", "8", "200", "33"], 2,
                        "Multiply density 25 by area 8 square kilometres to obtain 200 people."),
                    new("An area of 14 km² has 420 residents. What is the mean density in people per km²?",
                        ["14", "30", "5880", "420"], 1,
                        "Divide 420 residents by 14 square kilometres, giving 30 residents per km²."),
                    new("Why compare the same dates?",
                        ["Populations change over time", "Area is measured in years", "Older maps have no value", "Census counts always match"], 0,
                        "A date mismatch can confuse spatial differences with population change."),
                    new("A region averages 60 people per km² across 15 km². What population does that represent?",
                        ["60", "15", "901", "900"], 3,
                        "Multiply density 60 by area 15 square kilometres to obtain 900 people."),
                    new("An area of 10 km² has 950 residents. What is the mean density in people per km²?",
                        ["960", "9500", "95", "940"], 2,
                        "Divide 950 residents by 10 square kilometres, giving 95 residents per km²."),
                    new("A region averages 120 people per km² across 5 km². What population does that represent?",
                        ["5", "600", "125", "120"], 1,
                        "Multiply density 120 by area 5 square kilometres to obtain 600 people.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Read a choropleth map critically",
                SpecRef: "ExaLearn · Year 9 Geography · Evidence and reasoning",
                ConceptSummary: "A choropleth shades each area according to the class containing its value. The impression can change when class boundaries, area size or underlying units change. Read the key and ask what variation has disappeared within each boundary. A map shades districts by inhabitants per square kilometre. Test the decisions behind the map before comparing a small city district with a large rural district.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Use the legend, the denominator and the geographic unit together.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Denominator</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Population is divided by land area.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Class boundaries</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A value of 99 and one of 100 receive</text>
                    <text x="178" y="132" fill="#182845" font-size="13">different shades.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Within-area</text>
                    <text x="14" y="183" fill="#182845" font-size="13">variation</text>
                    <text x="178" y="166" fill="#182845" font-size="13">One rural district contains a densely</text>
                    <text x="178" y="183" fill="#182845" font-size="13">populated town.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Missing data</text>
                    <text x="178" y="217" fill="#182845" font-size="13">A hatched district has no valid</text>
                    <text x="178" y="234" fill="#182845" font-size="13">observation.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Use the legend, the denominator and the geographic unit together.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Use the legend, the denominator and the geographic unit together.",
                KeyRuleNote: "A map shades districts by inhabitants per square kilometre. Test the decisions behind the map before comparing a small city district with a large rural district.",
                ExamplePrompt: "A map shades districts by inhabitants per square kilometre. Test the decisions behind the map before comparing a small city district with a large rural district.",
                Steps:
                [
                    new("Denominator", "Population is divided by land area. Density relates a population count to the area it occupies."),
                    new("Class boundaries", "A value of 99 and one of 100 receive different shades. Classes turn continuous values into categories with boundaries."),
                    new("Within-area variation", "One rural district contains a densely populated town. Aggregating data hides variation within the unit."),
                    new("Missing data", "A hatched district has no valid observation. An unobserved value cannot be assumed to equal zero.")
                ],
                CommonPitfall: "A single district colour does not mean people are evenly spread inside it.",
                Questions:
                [
                    new("A mapmaker uses residents per square kilometre. Which map issue fits?",
                        ["Missing data", "Denominator", "Class boundaries", "Within-area variation"], 1,
                        "Density relates a population count to the area it occupies."),
                    new("Slightly different values fall in adjacent colour bands. Which map issue fits?",
                        ["Denominator", "Class boundaries", "Within-area variation", "Missing data"], 1,
                        "Classes turn continuous values into categories with boundaries."),
                    new("A shaded district hides a cluster around a railway station. Which map issue fits?",
                        ["Class boundaries", "Within-area variation", "Missing data", "Denominator"], 1,
                        "Aggregating data hides variation within the unit."),
                    new("One district did not return its population count. Which map issue fits?",
                        ["Within-area variation", "Missing data", "Denominator", "Class boundaries"], 1,
                        "An unobserved value cannot be assumed to equal zero."),
                    new("Which would expose variation inside a district?",
                        ["A darker outline only", "A map using smaller comparable areas", "A bigger title", "One national mean"], 1,
                        "Finer spatial units can show patterns concealed by a district average."),
                    new("Which case note allows districts of different size to be compared?",
                        ["Population is divided by land area.", "A value of 99 and one of 100 receive different shades.", "One rural district contains a densely populated town.", "A hatched district has no valid observation."], 0,
                        "Density relates a population count to the area it occupies. Population is divided by land area."),
                    new("Which case note explains an abrupt change of shade?",
                        ["A value of 99 and one of 100 receive different shades.", "One rural district contains a densely populated town.", "A hatched district has no valid observation.", "Population is divided by land area."], 0,
                        "Classes turn continuous values into categories with boundaries. A value of 99 and one of 100 receive different shades."),
                    new("Which case note warns against assigning the average to every street?",
                        ["One rural district contains a densely populated town.", "A hatched district has no valid observation.", "Population is divided by land area.", "A value of 99 and one of 100 receive different shades."], 0,
                        "Aggregating data hides variation within the unit. One rural district contains a densely populated town."),
                    new("Which case note must be given a separate legend entry from zero?",
                        ["A hatched district has no valid observation.", "Population is divided by land area.", "A value of 99 and one of 100 receive different shades.", "One rural district contains a densely populated town."], 0,
                        "An unobserved value cannot be assumed to equal zero. A hatched district has no valid observation."),
                    new("Why keep class limits fixed across two dates?",
                        ["So equal shades retain the same meaning", "To prevent real change", "To hide variation", "To equalise all densities"], 0,
                        "Consistent classes support comparison of change through time.")
                ])
        ]);
}
