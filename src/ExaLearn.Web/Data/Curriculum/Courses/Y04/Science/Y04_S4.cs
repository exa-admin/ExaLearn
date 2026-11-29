namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_S4
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 4, Code: "Y4-S4",
        Title: "Investigating temperature", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Track warming and cooling",
                SpecRef: "ExaLearn · Year 4 Science · Temperature drop",
                ConceptSummary: "A thermometer reading gives temperature at one moment. To compare warming and cooling, keep the time interval and the starting conditions in view. A fall of five degrees describes a change, while a reading of five degrees describes a temperature. A larger drop over the same duration means faster average cooling over that interval. Subtract the final 28 °C from the initial 35 °C. The drop is 7 degrees.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Subtract the final 28 °C from the initial 35 °C. The drop is 7 degrees.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">drop = starting temperature − final</text>
                    <text x="178" y="98" fill="#182845" font-size="13">temperature</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Subtract the final 28 °C from the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">initial 35 °C. The drop is 7 degrees.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">7</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract the final 28 °C from the initial 35 °C. The drop is 7 degrees.",
                KeyRuleLabel: "Temperature drop",
                KeyRuleFormula: "drop = starting temperature − final temperature",
                KeyRuleNote: "A larger drop over the same duration means faster average cooling over that interval.",
                ExamplePrompt: "Water cools from 35 °C to 28 °C. What is the size of the drop in degrees?",
                Steps:
                [
                    new("Identify the quantities", "Water cools from 35 °C to 28 °C. What is the size of the drop in degrees?"),
                    new("Choose a rule", "drop = starting temperature − final temperature. A larger drop over the same duration means faster average cooling over that interval."),
                    new("Calculate and interpret", "Subtract the final 28 °C from the initial 35 °C. The drop is 7 degrees.")
                ],
                CommonPitfall: "A cooler final object can have had a smaller drop if it also started cooler.",
                Questions:
                [
                    new("Which is a suitable instrument?",
                        ["Ruler", "Balance", "Stopwatch alone", "Thermometer"], 3,
                        "A thermometer measures temperature rather than length, mass or time."),
                    new("Water cools from 44 °C to 30 °C. What is the size of the drop in degrees?",
                        ["44", "30", "14", "1320"], 2,
                        "Subtract the final 30 °C from the initial 44 °C. The drop is 14 degrees."),
                    new("Water cools from 25 °C to 19 °C. What is the size of the drop in degrees?",
                        ["25", "6", "44", "475"], 1,
                        "Subtract the final 19 °C from the initial 25 °C. The drop is 6 degrees."),
                    new("What should be matched when comparing two insulating sleeves?",
                        ["Starting water temperature and volume", "Only the sleeve colour", "Only a label", "Nothing about the containers"], 0,
                        "Matching starting conditions helps isolate the effect of the sleeves."),
                    new("Water starts at 26 °C and cools by 7 degrees. What is its final temperature in °C?",
                        ["33", "182", "26", "19"], 3,
                        "A drop of 7 degrees from 26 °C leaves a final temperature of 19 °C."),
                    new("Water cools from 38 °C to 38 °C. What is the size of the drop in degrees?",
                        ["1444", "38", "0", "76"], 2,
                        "Subtract the final 38 °C from the initial 38 °C. The drop is 0 degrees."),
                    new("Which reading shows the biggest fall?",
                        ["19 °C to 18 °C", "30 °C to 20 °C", "26 °C to 21 °C", "20 °C to 20 °C"], 1,
                        "The first change is ten degrees, greater than the other drops."),
                    new("Water starts at 35 °C and cools by 12 degrees. What is its final temperature in °C?",
                        ["23", "35", "12", "24"], 0,
                        "A drop of 12 degrees from 35 °C leaves a final temperature of 23 °C."),
                    new("Water cools from 51 °C to 27 °C. What is the size of the drop in degrees?",
                        ["1377", "51", "27", "24"], 3,
                        "Subtract the final 27 °C from the initial 51 °C. The drop is 24 degrees."),
                    new("Water starts at 18 °C and cools by 4 degrees. What is its final temperature in °C?",
                        ["18", "4", "14", "72"], 2,
                        "A drop of 4 degrees from 18 °C leaves a final temperature of 14 °C.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Identify changes of state from observations",
                SpecRef: "ExaLearn · Year 4 Science · Evidence and reasoning",
                ConceptSummary: "Heating or cooling can change the state of a material. Identify both the starting and ending states before naming the change. A puddle can disappear without boiling because water evaporates from its surface at ordinary temperatures. Follow water between an ice tray, a drinking glass, a drying saucer and a cold lid. Use observations of the water itself to name each change.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Identify the starting state and ending state, then name the change.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Melting</text>
                    <text x="178" y="81" fill="#182845" font-size="13">An ice cube becomes a puddle.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Freezing</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Water in a tray turns to ice.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Evaporation</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A thin layer of water dries from a</text>
                    <text x="178" y="166" fill="#182845" font-size="13">saucer.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Condensation</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Droplets form on a cold lid above warm</text>
                    <text x="178" y="217" fill="#182845" font-size="13">water.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Identify the starting state and ending state, then name the change.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Identify the starting state and ending state, then name the change.",
                KeyRuleNote: "Follow water between an ice tray, a drinking glass, a drying saucer and a cold lid. Use observations of the water itself to name each change.",
                ExamplePrompt: "Follow water between an ice tray, a drinking glass, a drying saucer and a cold lid. Use observations of the water itself to name each change.",
                Steps:
                [
                    new("Melting", "An ice cube becomes a puddle. Melting changes a solid into a liquid."),
                    new("Freezing", "Water in a tray turns to ice. Freezing changes a liquid into a solid."),
                    new("Evaporation", "A thin layer of water dries from a saucer. Evaporation changes liquid to gas at the surface."),
                    new("Condensation", "Droplets form on a cold lid above warm water. Cooling water vapour can cause it to condense into droplets.")
                ],
                CommonPitfall: "Droplets on the outside of a cold glass come from water vapour in the surrounding air.",
                Questions:
                [
                    new("A solid piece of wax becomes liquid. Which change fits?",
                        ["Evaporation", "Condensation", "Melting", "Freezing"], 2,
                        "Melting changes a solid into a liquid."),
                    new("Liquid water hardens overnight in a freezer. Which change fits?",
                        ["Condensation", "Melting", "Freezing", "Evaporation"], 2,
                        "Freezing changes a liquid into a solid."),
                    new("A wet towel dries on a line without boiling. Which change fits?",
                        ["Melting", "Freezing", "Evaporation", "Condensation"], 2,
                        "Evaporation changes liquid to gas at the surface."),
                    new("Water beads appear on a cold mirror in a steamy room. Which change fits?",
                        ["Freezing", "Evaporation", "Condensation", "Melting"], 2,
                        "Cooling water vapour can cause it to condense into droplets."),
                    new("Which change can reverse melting for water?",
                        ["Condensation", "Mixing", "Freezing", "Evaporation"], 2,
                        "Removing enough heat allows liquid water to become ice again."),
                    new("Which case note starts with ice and ends with liquid water?",
                        ["Droplets form on a cold lid above warm water.", "An ice cube becomes a puddle.", "Water in a tray turns to ice.", "A thin layer of water dries from a saucer."], 1,
                        "Melting changes a solid into a liquid. An ice cube becomes a puddle."),
                    new("Which case note changes liquid water into a solid?",
                        ["An ice cube becomes a puddle.", "Water in a tray turns to ice.", "A thin layer of water dries from a saucer.", "Droplets form on a cold lid above warm water."], 1,
                        "Freezing changes a liquid into a solid. Water in a tray turns to ice."),
                    new("Which case note shows liquid water leaving a surface as vapour?",
                        ["Water in a tray turns to ice.", "A thin layer of water dries from a saucer.", "Droplets form on a cold lid above warm water.", "An ice cube becomes a puddle."], 1,
                        "Evaporation changes liquid to gas at the surface. A thin layer of water dries from a saucer."),
                    new("Which case note forms liquid from water vapour?",
                        ["A thin layer of water dries from a saucer.", "Droplets form on a cold lid above warm water.", "An ice cube becomes a puddle.", "Water in a tray turns to ice."], 1,
                        "Cooling water vapour can cause it to condense into droplets. Droplets form on a cold lid above warm water."),
                    new("Why do two open dishes need equal starting amounts for a drying comparison?",
                        ["To make water heavier", "So unequal starting amounts do not explain the result", "To stop evaporation", "To create ice"], 1,
                        "Equal amounts give the two dishes the same starting condition.")
                ])
        ]);
}
