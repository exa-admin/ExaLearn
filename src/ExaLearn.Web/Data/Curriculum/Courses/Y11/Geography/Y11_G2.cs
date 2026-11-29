namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_G2
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 11, Code: "Y11-G2",
        Title: "Evaluating resource inequality", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Compare water use per person",
                SpecRef: "ExaLearn · Year 11 Geography · Per-person use",
                ConceptSummary: "Absolute demand and per-person use answer different questions. Divide total household use by residents to compare households of different sizes. Differences may reflect access, household needs or leaks, so a numerical ranking alone cannot identify the cause. Use totals recorded over the same period and distinguish use from supply. Sharing 360 litres across 4 residents gives the mean of 90 litres per person per day.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Sharing 360 litres across 4 residents gives the mean of 90 litres per person per day.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">litres per person per day = daily litres</text>
                    <text x="178" y="98" fill="#182845" font-size="13">÷ residents</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Sharing 360 litres across 4 residents</text>
                    <text x="178" y="149" fill="#182845" font-size="13">gives the mean of 90 litres per person</text>
                    <text x="178" y="166" fill="#182845" font-size="13">per day.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">90</text>
                    </svg>
                    """,
                DiagramCaption: "Sharing 360 litres across 4 residents gives the mean of 90 litres per person per day.",
                KeyRuleLabel: "Per-person use",
                KeyRuleFormula: "litres per person per day = daily litres ÷ residents",
                KeyRuleNote: "Use totals recorded over the same period and distinguish use from supply.",
                ExamplePrompt: "A household of 4 uses 360 litres in one day. How many litres per person per day is this?",
                Steps:
                [
                    new("Identify the quantities", "A household of 4 uses 360 litres in one day. How many litres per person per day is this?"),
                    new("Choose a rule", "litres per person per day = daily litres ÷ residents. Use totals recorded over the same period and distinguish use from supply."),
                    new("Calculate and interpret", "Sharing 360 litres across 4 residents gives the mean of 90 litres per person per day.")
                ],
                CommonPitfall: "A household with a higher total may have lower use per person.",
                Questions:
                [
                    new("What would best test a suggested seasonal pattern?",
                        ["Repeated comparable readings across seasons", "One hot-day reading", "One photograph", "An undated bill"], 0,
                        "A seasonal pattern requires evidence across several periods."),
                    new("A household of 5 uses 450 litres in one day. How many litres per person per day is this?",
                        ["450", "5", "91", "90"], 3,
                        "Sharing 450 litres across 5 residents gives the mean of 90 litres per person per day."),
                    new("A household of 3 uses 240 litres in one day. How many litres per person per day is this?",
                        ["3", "81", "80", "240"], 2,
                        "Sharing 240 litres across 3 residents gives the mean of 80 litres per person per day."),
                    new("Which distinction matters when interpreting low use?",
                        ["Labels versus titles only", "Limited access versus conservation choices", "Litres versus litres", "North versus upwards"], 1,
                        "Low consumption can have different social and environmental explanations."),
                    new("A household averages 85 litres per person per day and has 4 residents. What is its daily total in litres?",
                        ["340", "89", "85", "4"], 0,
                        "Multiply the per-person use 85 by 4 residents to obtain 340 litres in one day."),
                    new("A household of 4 uses 500 litres in one day. How many litres per person per day is this?",
                        ["496", "504", "2000", "125"], 3,
                        "Sharing 500 litres across 4 residents gives the mean of 125 litres per person per day."),
                    new("Why report sample size?",
                        ["To eliminate all uncertainty", "To make all measures equal", "To judge the breadth of the evidence", "To guarantee no bias"], 2,
                        "A small or unrepresentative sample limits generalisation."),
                    new("A household averages 110 litres per person per day and has 3 residents. What is its daily total in litres?",
                        ["3", "330", "113", "110"], 1,
                        "Multiply the per-person use 110 by 3 residents to obtain 330 litres in one day."),
                    new("A household of 6 uses 660 litres in one day. How many litres per person per day is this?",
                        ["110", "3960", "660", "6"], 0,
                        "Sharing 660 litres across 6 residents gives the mean of 110 litres per person per day."),
                    new("A household averages 95 litres per person per day and has 5 residents. What is its daily total in litres?",
                        ["90", "100", "95", "475"], 3,
                        "Multiply the per-person use 95 by 5 residents to obtain 475 litres in one day.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Evaluate strategies for water insecurity",
                SpecRef: "ExaLearn · Year 11 Geography · Evidence and reasoning",
                ConceptSummary: "A water strategy can increase supply, reduce demand or improve reliability. Evaluation needs a named beneficiary, a timescale and a cost or trade-off. A larger national total need not improve access for households that lack a connection. A fictional dry region compares four proposals. Match each mechanism to the limiting factor, then decide which indicators would show whether households benefit.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Judge a proposal against the specific cause of insecurity and the distribution of benefits.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Leak reduction</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Repair distribution pipes losing treated</text>
                    <text x="178" y="98" fill="#182845" font-size="13">water.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Demand management</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Fit efficient irrigation nozzles and</text>
                    <text x="178" y="149" fill="#182845" font-size="13">schedule watering.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Desalination</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Remove dissolved salt from seawater at a</text>
                    <text x="178" y="200" fill="#182845" font-size="13">coastal plant.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Water transfer</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Move water by pipeline from another</text>
                    <text x="178" y="251" fill="#182845" font-size="13">catchment.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Judge a proposal against the specific cause of insecurity and the distribution of benefits.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Judge a proposal against the specific cause of insecurity and the distribution of benefits.",
                KeyRuleNote: "A fictional dry region compares four proposals. Match each mechanism to the limiting factor, then decide which indicators would show whether households benefit.",
                ExamplePrompt: "A fictional dry region compares four proposals. Match each mechanism to the limiting factor, then decide which indicators would show whether households benefit.",
                Steps:
                [
                    new("Leak reduction", "Repair distribution pipes losing treated water. Reducing distribution losses increases usable supply without new abstraction."),
                    new("Demand management", "Fit efficient irrigation nozzles and schedule watering. Efficiency measures can reduce withdrawal for the same service."),
                    new("Desalination", "Remove dissolved salt from seawater at a coastal plant. Desalination gains supply but requires energy and brine management."),
                    new("Water transfer", "Move water by pipeline from another catchment. Transfers redistribute available water between places.")
                ],
                CommonPitfall: "Engineering capacity alone does not measure affordability or reliable household access.",
                Questions:
                [
                    new("A town replaces leaking joints to deliver more of its existing supply. Which strategy fits?",
                        ["Demand management", "Desalination", "Water transfer", "Leak reduction"], 3,
                        "Reducing distribution losses increases usable supply without new abstraction."),
                    new("A farm cuts evaporation while delivering water to roots. Which strategy fits?",
                        ["Desalination", "Water transfer", "Leak reduction", "Demand management"], 3,
                        "Efficiency measures can reduce withdrawal for the same service."),
                    new("A coastal city treats seawater using energy-intensive membranes. Which strategy fits?",
                        ["Water transfer", "Leak reduction", "Demand management", "Desalination"], 3,
                        "Desalination gains supply but requires energy and brine management."),
                    new("A canal carries water from a wetter basin into a dry one. Which strategy fits?",
                        ["Leak reduction", "Demand management", "Desalination", "Water transfer"], 3,
                        "Transfers redistribute available water between places."),
                    new("Which indicator best measures service reliability?",
                        ["Dam height alone", "Pipeline colour", "Total coastline length", "Days per month that households receive safe water"], 3,
                        "Frequency of usable service reflects outcomes experienced by households."),
                    new("Which case note recovers water already collected?",
                        ["Remove dissolved salt from seawater at a coastal plant.", "Move water by pipeline from another catchment.", "Repair distribution pipes losing treated water.", "Fit efficient irrigation nozzles and schedule watering."], 2,
                        "Reducing distribution losses increases usable supply without new abstraction. Repair distribution pipes losing treated water."),
                    new("Which case note targets the amount water users require?",
                        ["Move water by pipeline from another catchment.", "Repair distribution pipes losing treated water.", "Fit efficient irrigation nozzles and schedule watering.", "Remove dissolved salt from seawater at a coastal plant."], 2,
                        "Efficiency measures can reduce withdrawal for the same service. Fit efficient irrigation nozzles and schedule watering."),
                    new("Which case note creates freshwater from saline water?",
                        ["Repair distribution pipes losing treated water.", "Fit efficient irrigation nozzles and schedule watering.", "Remove dissolved salt from seawater at a coastal plant.", "Move water by pipeline from another catchment."], 2,
                        "Desalination gains supply but requires energy and brine management. Remove dissolved salt from seawater at a coastal plant."),
                    new("Which case note needs evaluation of effects in a donor basin?",
                        ["Fit efficient irrigation nozzles and schedule watering.", "Remove dissolved salt from seawater at a coastal plant.", "Move water by pipeline from another catchment.", "Repair distribution pipes losing treated water."], 2,
                        "Transfers redistribute available water between places. Move water by pipeline from another catchment."),
                    new("Which question tests distributional fairness?",
                        ["Is the reservoir visible from space?", "How many brochures were printed?", "Do low-income areas gain affordable connections?", "What colour is the project logo?"], 2,
                        "Access and affordability by group reveal who receives the benefits.")
                ])
        ]);
}
