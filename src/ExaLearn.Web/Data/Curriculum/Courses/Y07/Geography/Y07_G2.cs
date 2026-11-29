namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_G2
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 7, Code: "Y7-G2",
        Title: "Investigating flood response", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Read lag time on a hydrograph",
                SpecRef: "ExaLearn · Year 7 Geography · Lag time",
                ConceptSummary: "A storm hydrograph compares rainfall with how river discharge changes over time. Peak rainfall and peak discharge often occur at different times because water travels across and through a catchment. Compare their time coordinates on the same scale. A short lag suggests a rapid response under the observed conditions. Subtract peak rainfall hour 6 from peak discharge hour 11 to obtain a lag of 5 hours.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Subtract peak rainfall hour 6 from peak discharge hour 11 to obtain a lag of 5 hours.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">lag time = peak discharge time − peak</text>
                    <text x="178" y="98" fill="#182845" font-size="13">rainfall time</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Subtract peak rainfall hour 6 from peak</text>
                    <text x="178" y="149" fill="#182845" font-size="13">discharge hour 11 to obtain a lag of 5</text>
                    <text x="178" y="166" fill="#182845" font-size="13">hours.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">5</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract peak rainfall hour 6 from peak discharge hour 11 to obtain a lag of 5 hours.",
                KeyRuleLabel: "Lag time",
                KeyRuleFormula: "lag time = peak discharge time − peak rainfall time",
                KeyRuleNote: "A short lag suggests a rapid response under the observed conditions.",
                ExamplePrompt: "Rainfall peaks at hour 6 of a storm and discharge peaks at hour 11. What is the lag time in hours?",
                Steps:
                [
                    new("Identify the quantities", "Rainfall peaks at hour 6 of a storm and discharge peaks at hour 11. What is the lag time in hours?"),
                    new("Choose a rule", "lag time = peak discharge time − peak rainfall time. A short lag suggests a rapid response under the observed conditions."),
                    new("Calculate and interpret", "Subtract peak rainfall hour 6 from peak discharge hour 11 to obtain a lag of 5 hours.")
                ],
                CommonPitfall: "Subtract times of peaks, rather than subtracting the heights of two different curves.",
                Questions:
                [
                    new("Which describes discharge?",
                        ["Volume of water passing a point per unit time", "Rain depth alone", "Height of the bank", "Length of the river"], 0,
                        "Discharge is a flow rate rather than a water depth."),
                    new("Rainfall peaks at hour 3 of a storm and discharge peaks at hour 9. What is the lag time in hours?",
                        ["12", "27", "9", "6"], 3,
                        "Subtract peak rainfall hour 3 from peak discharge hour 9 to obtain a lag of 6 hours."),
                    new("Rainfall peaks at hour 16 of a storm and discharge peaks at hour 21. What is the lag time in hours?",
                        ["336", "21", "5", "37"], 2,
                        "Subtract peak rainfall hour 16 from peak discharge hour 21 to obtain a lag of 5 hours."),
                    new("Which could shorten lag time in a built-up catchment?",
                        ["A longer underground path", "More rapid surface runoff", "Slower movement through deep soil", "More interception alone"], 1,
                        "Impermeable surfaces and drains can move water quickly to the channel."),
                    new("Rainfall peaks at hour 6. A peak discharge follows 2 hours later. At what hour does discharge peak?",
                        ["8", "4", "12", "6"], 0,
                        "Add the lag of 2 hours to peak rainfall hour 6 to get hour 8."),
                    new("Rainfall peaks at hour 15 of a storm and discharge peaks at hour 16. What is the lag time in hours?",
                        ["16", "15", "2", "1"], 3,
                        "Subtract peak rainfall hour 15 from peak discharge hour 16 to obtain a lag of 1 hours."),
                    new("What is the rising limb?",
                        ["The peak rainfall bar", "The total channel length", "The part where discharge increases", "The deepest riverbed"], 2,
                        "As storm water reaches the channel, discharge rises on the graph."),
                    new("Rainfall peaks at hour 9. A peak discharge follows 8 hours later. At what hour does discharge peak?",
                        ["8", "17", "72", "9"], 1,
                        "Add the lag of 8 hours to peak rainfall hour 9 to get hour 17."),
                    new("Rainfall peaks at hour 10 of a storm and discharge peaks at hour 19. What is the lag time in hours?",
                        ["9", "29", "190", "19"], 0,
                        "Subtract peak rainfall hour 10 from peak discharge hour 19 to obtain a lag of 9 hours."),
                    new("Rainfall peaks at hour 3. A peak discharge follows 6 hours later. At what hour does discharge peak?",
                        ["18", "3", "6", "9"], 3,
                        "Add the lag of 6 hours to peak rainfall hour 3 to get hour 9.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Explain why two catchments respond differently",
                SpecRef: "ExaLearn · Year 7 Geography · Evidence and reasoning",
                ConceptSummary: "Storm hydrographs record the effects of water moving by different routes. Two catchments receiving similar storms can produce different peaks. Trace where rain is temporarily stored, where it enters the soil and how quickly it reaches a channel. Compare a wooded hillside with a nearby paved estate. Hold storm depth and duration constant while explaining why water may arrive sooner in one stream.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Connect the surface condition to the route and speed of water.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Interception</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Leaves hold some rainfall before it</text>
                    <text x="178" y="98" fill="#182845" font-size="13">reaches the ground.</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Infiltration</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Water enters pores in the hillside soil.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Surface runoff</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Water streams over a sealed car park.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Channel flow</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The stream carries water past the gauge.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Connect the surface condition to the route and speed of water.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Connect the surface condition to the route and speed of water.",
                KeyRuleNote: "Compare a wooded hillside with a nearby paved estate. Hold storm depth and duration constant while explaining why water may arrive sooner in one stream.",
                ExamplePrompt: "Compare a wooded hillside with a nearby paved estate. Hold storm depth and duration constant while explaining why water may arrive sooner in one stream.",
                Steps:
                [
                    new("Interception", "Leaves hold some rainfall before it reaches the ground. Leaves and branches intercept rain before it reaches the soil."),
                    new("Infiltration", "Water enters pores in the hillside soil. Infiltration is the movement of water into the ground."),
                    new("Surface runoff", "Water streams over a sealed car park. Water that cannot enter the ground can flow over its surface."),
                    new("Channel flow", "The stream carries water past the gauge. Channel flow conveys water along the river itself.")
                ],
                CommonPitfall: "A difference between peaks cannot be assigned to land cover if the storms also differed substantially.",
                Questions:
                [
                    new("Raindrops remain on a tree canopy. Which process fits?",
                        ["Infiltration", "Surface runoff", "Channel flow", "Interception"], 3,
                        "Leaves and branches intercept rain before it reaches the soil."),
                    new("Rain soaks into a garden bed. Which process fits?",
                        ["Surface runoff", "Channel flow", "Interception", "Infiltration"], 3,
                        "Infiltration is the movement of water into the ground."),
                    new("Rain runs downhill across saturated ground. Which process fits?",
                        ["Channel flow", "Interception", "Infiltration", "Surface runoff"], 3,
                        "Water that cannot enter the ground can flow over its surface."),
                    new("Water already in the river moves downstream. Which process fits?",
                        ["Interception", "Infiltration", "Surface runoff", "Channel flow"], 3,
                        "Channel flow conveys water along the river itself."),
                    new("Why can storm drains shorten lag time?",
                        ["They lengthen every flow path", "They prevent all rain", "They increase interception", "They give runoff a rapid route to the channel"], 3,
                        "Fast connections from paved surfaces can concentrate runoff at the outlet."),
                    new("Which case note describes temporary storage above ground?",
                        ["Water streams over a sealed car park.", "The stream carries water past the gauge.", "Leaves hold some rainfall before it reaches the ground.", "Water enters pores in the hillside soil."], 2,
                        "Leaves and branches intercept rain before it reaches the soil. Leaves hold some rainfall before it reaches the ground."),
                    new("Which case note shows water crossing the soil surface?",
                        ["The stream carries water past the gauge.", "Leaves hold some rainfall before it reaches the ground.", "Water enters pores in the hillside soil.", "Water streams over a sealed car park."], 2,
                        "Infiltration is the movement of water into the ground. Water enters pores in the hillside soil."),
                    new("Which case note shows water travelling over the ground?",
                        ["Leaves hold some rainfall before it reaches the ground.", "Water enters pores in the hillside soil.", "Water streams over a sealed car park.", "The stream carries water past the gauge."], 2,
                        "Water that cannot enter the ground can flow over its surface. Water streams over a sealed car park."),
                    new("Which case note places water inside the stream?",
                        ["Water enters pores in the hillside soil.", "Water streams over a sealed car park.", "The stream carries water past the gauge.", "Leaves hold some rainfall before it reaches the ground."], 2,
                        "Channel flow conveys water along the river itself. The stream carries water past the gauge."),
                    new("Which comparison best isolates land cover?",
                        ["Only the highest peak ever", "A map without rainfall information", "Similar catchments under the same storm", "Different climates in different seasons"], 2,
                        "Comparable rainfall and basin features reduce alternative explanations.")
                ])
        ]);
}
