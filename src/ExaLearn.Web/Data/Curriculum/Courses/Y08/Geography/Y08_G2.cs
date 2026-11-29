namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_G2
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 8, Code: "Y8-G2",
        Title: "Monitoring coastal change", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Calculate a coastline retreat rate",
                SpecRef: "ExaLearn · Year 8 Geography · Average retreat",
                ConceptSummary: "Repeated surveys of a coastline can show how cliff position changes over a known period. An average retreat rate summarises that interval. A single storm or landslide can cause much of the change, so equal annual retreat should not be assumed. Compare the same section of coast using a common reference line. Across 6 years the total retreat was 24 m. Dividing gives a mean of 4 m per year.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Across 6 years the total retreat was 24 m. Dividing gives a mean of 4 m per year.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">mean annual retreat = distance retreated</text>
                    <text x="178" y="98" fill="#182845" font-size="13">÷ years</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Across 6 years the total retreat was 24</text>
                    <text x="178" y="149" fill="#182845" font-size="13">m. Dividing gives a mean of 4 m per</text>
                    <text x="178" y="166" fill="#182845" font-size="13">year.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">4</text>
                    </svg>
                    """,
                DiagramCaption: "Across 6 years the total retreat was 24 m. Dividing gives a mean of 4 m per year.",
                KeyRuleLabel: "Average retreat",
                KeyRuleFormula: "mean annual retreat = distance retreated ÷ years",
                KeyRuleNote: "Compare the same section of coast using a common reference line.",
                ExamplePrompt: "A cliff edge retreats 24 m in 6 years. What is its average retreat in metres per year?",
                Steps:
                [
                    new("Identify the quantities", "A cliff edge retreats 24 m in 6 years. What is its average retreat in metres per year?"),
                    new("Choose a rule", "mean annual retreat = distance retreated ÷ years. Compare the same section of coast using a common reference line."),
                    new("Calculate and interpret", "Across 6 years the total retreat was 24 m. Dividing gives a mean of 4 m per year.")
                ],
                CommonPitfall: "An average rate over ten years does not say the cliff moved the same distance every year.",
                Questions:
                [
                    new("Why label the projection as conditional?",
                        ["Arithmetic has no units", "All coasts grow forever", "Time never matters", "Rates can change in future"], 3,
                        "Storms, rock type and management can alter the future rate."),
                    new("A cliff edge retreats 45 m in 9 years. What is its average retreat in metres per year?",
                        ["45", "9", "5", "405"], 2,
                        "Across 9 years the total retreat was 45 m. Dividing gives a mean of 5 m per year."),
                    new("A cliff edge retreats 8 m in 4 years. What is its average retreat in metres per year?",
                        ["32", "2", "4", "12"], 1,
                        "Across 4 years the total retreat was 8 m. Dividing gives a mean of 2 m per year."),
                    new("What does a fixed survey baseline help with?",
                        ["Comparing positions consistently", "Preventing erosion", "Changing the tides", "Making cliffs vertical"], 0,
                        "The same reference lets surveyors distinguish movement from measurement changes."),
                    new("If a mean rate of 2 m per year were sustained for 8 years, what retreat would the model predict in metres?",
                        ["2", "8", "17", "16"], 3,
                        "The model multiplies 2 metres per year by 8 years and predicts 16 metres."),
                    new("A cliff edge retreats 60 m in 12 years. What is its average retreat in metres per year?",
                        ["72", "720", "5", "48"], 2,
                        "Across 12 years the total retreat was 60 m. Dividing gives a mean of 5 m per year."),
                    new("Which evidence could show episodic retreat?",
                        ["A map with no scale", "Long stable periods interrupted by major falls", "A single undated photograph", "One rock specimen alone"], 1,
                        "Repeated observations can reveal when the retreat actually occurred."),
                    new("If a mean rate of 3 m per year were sustained for 15 years, what retreat would the model predict in metres?",
                        ["45", "3", "15", "46"], 0,
                        "The model multiplies 3 metres per year by 15 years and predicts 45 metres."),
                    new("A cliff edge retreats 21 m in 7 years. What is its average retreat in metres per year?",
                        ["14", "28", "147", "3"], 3,
                        "Across 7 years the total retreat was 21 m. Dividing gives a mean of 3 m per year."),
                    new("If a mean rate of 5 m per year were sustained for 6 years, what retreat would the model predict in metres?",
                        ["6", "31", "30", "5"], 2,
                        "The model multiplies 5 metres per year by 6 years and predicts 30 metres.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Evaluate coastal management choices",
                SpecRef: "ExaLearn · Year 8 Geography · Evidence and reasoning",
                ConceptSummary: "A coastal strategy can reduce risk at one location and affect sediment supply elsewhere. Specify whether the main objective is to absorb wave energy, retain a beach, resist direct attack or allow a planned change in shoreline position. A council considers a seafront wall, timber barriers across a beach, adding sand and moving a defence inland to create salt marsh. Identify how each option works.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Explain the mechanism before evaluating cost, habitat and neighbouring coasts.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Sea wall</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A concrete barrier protects the</text>
                    <text x="178" y="98" fill="#182845" font-size="13">promenade.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Groynes</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Timber barriers interrupt sediment</text>
                    <text x="178" y="149" fill="#182845" font-size="13">moving alongshore.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Beach nourishment</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Sand is brought in to widen the beach.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Managed</text>
                    <text x="14" y="234" fill="#182845" font-size="13">realignment</text>
                    <text x="178" y="217" fill="#182845" font-size="13">A new bank inland allows tidal flooding</text>
                    <text x="178" y="234" fill="#182845" font-size="13">of low fields.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Explain the mechanism before evaluating cost, habitat and neighbouring coasts.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Explain the mechanism before evaluating cost, habitat and neighbouring coasts.",
                KeyRuleNote: "A council considers a seafront wall, timber barriers across a beach, adding sand and moving a defence inland to create salt marsh. Identify how each option works.",
                ExamplePrompt: "A council considers a seafront wall, timber barriers across a beach, adding sand and moving a defence inland to create salt marsh. Identify how each option works.",
                Steps:
                [
                    new("Sea wall", "A concrete barrier protects the promenade. A sea wall forms a fixed line of defence against wave attack."),
                    new("Groynes", "Timber barriers interrupt sediment moving alongshore. Groynes interrupt longshore transport and can trap beach material."),
                    new("Beach nourishment", "Sand is brought in to widen the beach. Nourishment adds beach material that can absorb wave energy."),
                    new("Managed realignment", "A new bank inland allows tidal flooding of low fields. Realignment allows a planned change in the position of the protected line.")
                ],
                CommonPitfall: "A wider beach after construction does not by itself show that downdrift beaches benefit.",
                Questions:
                [
                    new("A town builds a hard barrier along its seafront. Which strategy fits?",
                        ["Beach nourishment", "Managed realignment", "Sea wall", "Groynes"], 2,
                        "A sea wall forms a fixed line of defence against wave attack."),
                    new("Posts across a beach trap shingle moving with longshore drift. Which strategy fits?",
                        ["Managed realignment", "Sea wall", "Groynes", "Beach nourishment"], 2,
                        "Groynes interrupt longshore transport and can trap beach material."),
                    new("Trucks replace sediment lost during winter storms. Which strategy fits?",
                        ["Sea wall", "Groynes", "Beach nourishment", "Managed realignment"], 2,
                        "Nourishment adds beach material that can absorb wave energy."),
                    new("A defence is deliberately moved landward. Which strategy fits?",
                        ["Groynes", "Beach nourishment", "Managed realignment", "Sea wall"], 2,
                        "Realignment allows a planned change in the position of the protected line."),
                    new("Why monitor a beach downdrift of groynes?",
                        ["Its waves stop entirely", "Tides disappear", "Its supply of sediment may fall", "It cannot change"], 2,
                        "Trapping material updrift can leave less available to the neighbouring shore."),
                    new("Which case note resists waves along the landward edge?",
                        ["A new bank inland allows tidal flooding of low fields.", "A concrete barrier protects the promenade.", "Timber barriers interrupt sediment moving alongshore.", "Sand is brought in to widen the beach."], 1,
                        "A sea wall forms a fixed line of defence against wave attack. A concrete barrier protects the promenade."),
                    new("Which case note intercepts lateral sediment movement?",
                        ["A concrete barrier protects the promenade.", "Timber barriers interrupt sediment moving alongshore.", "Sand is brought in to widen the beach.", "A new bank inland allows tidal flooding of low fields."], 1,
                        "Groynes interrupt longshore transport and can trap beach material. Timber barriers interrupt sediment moving alongshore."),
                    new("Which case note adds imported sediment?",
                        ["Timber barriers interrupt sediment moving alongshore.", "Sand is brought in to widen the beach.", "A new bank inland allows tidal flooding of low fields.", "A concrete barrier protects the promenade."], 1,
                        "Nourishment adds beach material that can absorb wave energy. Sand is brought in to widen the beach."),
                    new("Which case note creates space for a tidal habitat?",
                        ["Sand is brought in to widen the beach.", "A new bank inland allows tidal flooding of low fields.", "A concrete barrier protects the promenade.", "Timber barriers interrupt sediment moving alongshore."], 1,
                        "Realignment allows a planned change in the position of the protected line. A new bank inland allows tidal flooding of low fields."),
                    new("Which evidence addresses long-term affordability?",
                        ["One photograph at noon", "Maintenance costs over the scheme’s life", "Only opening-day attendance", "The wall colour"], 1,
                        "Maintenance and replacement affect costs throughout the life of a scheme.")
                ])
        ]);
}
