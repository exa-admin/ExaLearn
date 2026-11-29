namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_S6
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 3, Code: "Y3-S6",
        Title: "Watching plants change", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Measure shoot growth",
                SpecRef: "ExaLearn · Year 3 Science · Change in height",
                ConceptSummary: "A plant’s height is its current size. Its growth over an interval is the difference between two measurements of the same shoot. Measure from the same fixed starting point, use the same unit each time and record the date. A taller plant did not necessarily grow more during the period. Take the starting height 20 mm away from the later height 29 mm to get 9 mm growth.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Take the starting height 20 mm away from the later height 29 mm to get 9 mm growth.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">growth = later height − earlier height</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Take the starting height 20 mm away from</text>
                    <text x="178" y="132" fill="#182845" font-size="13">the later height 29 mm to get 9 mm</text>
                    <text x="178" y="149" fill="#182845" font-size="13">growth.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">9</text>
                    </svg>
                    """,
                DiagramCaption: "Take the starting height 20 mm away from the later height 29 mm to get 9 mm growth.",
                KeyRuleLabel: "Change in height",
                KeyRuleFormula: "growth = later height − earlier height",
                KeyRuleNote: "A taller plant did not necessarily grow more during the period.",
                ExamplePrompt: "One shoot grows from 20 mm to 29 mm. What is its increase in mm?",
                Steps:
                [
                    new("Identify the quantities", "One shoot grows from 20 mm to 29 mm. What is its increase in mm?"),
                    new("Choose a rule", "growth = later height − earlier height. A taller plant did not necessarily grow more during the period."),
                    new("Calculate and interpret", "Take the starting height 20 mm away from the later height 29 mm to get 9 mm growth.")
                ],
                CommonPitfall: "Comparing the final heights of two different plants does not directly measure growth.",
                Questions:
                [
                    new("Where should repeated height measurements start?",
                        ["The same marked reference level", "A different leaf each day", "The longest nearby plant", "The top of the ruler"], 0,
                        "A fixed reference makes the measurements comparable."),
                    new("One shoot grows from 30 mm to 36 mm. What is its increase in mm?",
                        ["1080", "36", "30", "6"], 3,
                        "Take the starting height 30 mm away from the later height 36 mm to get 6 mm growth."),
                    new("One shoot grows from 32 mm to 50 mm. What is its increase in mm?",
                        ["50", "32", "18", "1600"], 2,
                        "Take the starting height 32 mm away from the later height 50 mm to get 18 mm growth."),
                    new("Which measurement shows growth directly?",
                        ["The number on a label", "Change in the same shoot over time", "Leaf colour at noon", "Pot width"], 1,
                        "Growth measures a change in size during an interval."),
                    new("A shoot starts at 12 mm and grows 6 mm. How tall is it now in mm?",
                        ["18", "72", "12", "6"], 0,
                        "Add 6 mm of new growth to the starting 12 mm, giving 18 mm."),
                    new("One shoot grows from 18 mm to 18 mm. What is its increase in mm?",
                        ["36", "324", "18", "0"], 3,
                        "Take the starting height 18 mm away from the later height 18 mm to get 0 mm growth."),
                    new("Why repeat observations over several days?",
                        ["To guarantee steady growth", "To measure rainfall only", "To see how the pattern changes", "To make all plants identical"], 2,
                        "A sequence of observations can reveal changes that two readings miss."),
                    new("A shoot starts at 35 mm and grows 8 mm. How tall is it now in mm?",
                        ["44", "43", "35", "8"], 1,
                        "Add 8 mm of new growth to the starting 35 mm, giving 43 mm."),
                    new("One shoot grows from 15 mm to 42 mm. What is its increase in mm?",
                        ["27", "57", "630", "42"], 0,
                        "Take the starting height 15 mm away from the later height 42 mm to get 27 mm growth."),
                    new("A shoot starts at 20 mm and grows 0 mm. How tall is it now in mm?",
                        ["0", "21", "22", "20"], 3,
                        "Add 0 mm of new growth to the starting 20 mm, giving 20 mm.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Plan a fair investigation into plant growth",
                SpecRef: "ExaLearn · Year 3 Science · Evidence and reasoning",
                ConceptSummary: "Gardeners can investigate a question by changing one thing and watching what happens. Decide what to change, what to measure and what to keep similar. More than one plant in each group helps show how individual plants can vary. A class asks whether the amount of light affects the height of bean plants. Both groups use the same variety, pots, soil and measured water. Compare their heights after two weeks.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Change the thing in the question and measure the same outcome in every group.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Change light</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Put one group in brighter light than the</text>
                    <text x="178" y="98" fill="#182845" font-size="13">other.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Measure height</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Measure from the soil surface to the top</text>
                    <text x="178" y="149" fill="#182845" font-size="13">of each stem.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Keep water similar</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Give each pot the same measured amount</text>
                    <text x="178" y="200" fill="#182845" font-size="13">of water.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Repeat with</text>
                    <text x="14" y="251" fill="#182845" font-size="13">several plants</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Measure five plants in each group.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Change the thing in the question and measure the same outcome in every group.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Change the thing in the question and measure the same outcome in every group.",
                KeyRuleNote: "A class asks whether the amount of light affects the height of bean plants. Both groups use the same variety, pots, soil and measured water. Compare their heights after two weeks.",
                ExamplePrompt: "A class asks whether the amount of light affects the height of bean plants. Both groups use the same variety, pots, soil and measured water. Compare their heights after two weeks.",
                Steps:
                [
                    new("Change light", "Put one group in brighter light than the other. The groups need different light levels to answer the question."),
                    new("Measure height", "Measure from the soil surface to the top of each stem. A consistent starting point makes the heights comparable."),
                    new("Keep water similar", "Give each pot the same measured amount of water. Holding water similar reduces an alternative explanation."),
                    new("Repeat with several plants", "Measure five plants in each group. Multiple plants show how much individuals can vary.")
                ],
                CommonPitfall: "Measuring one group from the top of the pot and the other from the table gives an unfair comparison.",
                Questions:
                [
                    new("The question asks about brighter and dimmer conditions. Which investigation choice fits?",
                        ["Measure height", "Keep water similar", "Repeat with several plants", "Change light"], 3,
                        "The groups need different light levels to answer the question."),
                    new("You need a number to compare growth between groups. Which investigation choice fits?",
                        ["Keep water similar", "Repeat with several plants", "Change light", "Measure height"], 3,
                        "A consistent starting point makes the heights comparable."),
                    new("Different watering could explain a difference in height. Which investigation choice fits?",
                        ["Repeat with several plants", "Change light", "Measure height", "Keep water similar"], 3,
                        "Holding water similar reduces an alternative explanation."),
                    new("One plant grows unusually slowly compared with its neighbours. Which investigation choice fits?",
                        ["Change light", "Measure height", "Keep water similar", "Repeat with several plants"], 3,
                        "Multiple plants show how much individuals can vary."),
                    new("Why record the starting heights?",
                        ["To choose the tallest plant as the winner", "To avoid measuring again", "To change the light", "To compare the change during the investigation"], 3,
                        "Starting and ending heights show how much each plant grew."),
                    new("Which case note sets up the difference being tested?",
                        ["Give each pot the same measured amount of water.", "Measure five plants in each group.", "Put one group in brighter light than the other.", "Measure from the soil surface to the top of each stem."], 2,
                        "The groups need different light levels to answer the question. Put one group in brighter light than the other."),
                    new("Which case note defines an observation that can be repeated?",
                        ["Measure five plants in each group.", "Put one group in brighter light than the other.", "Measure from the soil surface to the top of each stem.", "Give each pot the same measured amount of water."], 2,
                        "A consistent starting point makes the heights comparable. Measure from the soil surface to the top of each stem."),
                    new("Which case note keeps another growing condition similar?",
                        ["Put one group in brighter light than the other.", "Measure from the soil surface to the top of each stem.", "Give each pot the same measured amount of water.", "Measure five plants in each group."], 2,
                        "Holding water similar reduces an alternative explanation. Give each pot the same measured amount of water."),
                    new("Which case note reduces dependence on a single unusual plant?",
                        ["Measure from the soil surface to the top of each stem.", "Give each pot the same measured amount of water.", "Measure five plants in each group.", "Put one group in brighter light than the other."], 2,
                        "Multiple plants show how much individuals can vary. Measure five plants in each group."),
                    new("Two things change together. What becomes difficult?",
                        ["Writing the date", "Seeing the plants", "Knowing which change affected the result", "Counting the pots"], 2,
                        "Changing two conditions together leaves more than one possible explanation.")
                ])
        ]);
}
