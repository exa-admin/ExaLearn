namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 3, Code: "Y3-H2",
        Title: "Clues from an ancient settlement", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Read the clues left by everyday life",
                SpecRef: "ExaLearn · Year 3 History · Historical enquiry",
                ConceptSummary: "Archaeologists study objects and the places where they are found. A find gives direct evidence of its material and shape. Its use often has to be inferred. Several finds together can strengthen an explanation of life at a settlement. Imagine excavating an early farming settlement. Match four classroom finds to the activities they support, then decide how confident you can be about each interpretation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Historical enquiry. Describe the find, suggest a use and give a reason.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Grinding grain</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A worn stone with grain residue</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Making clothes</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A bone needle with an eye</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Preparing food</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A pot with soot outside and food residue</text>
                    <text x="178" y="166" fill="#182845" font-size="13">inside</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Building shelter</text>
                    <text x="178" y="200" fill="#182845" font-size="13">A ring of deep postholes</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Describe the find, suggest a use and give a reason.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Describe the find, suggest a use and give a reason.",
                KeyRuleNote: "Imagine excavating an early farming settlement. Match four classroom finds to the activities they support, then decide how confident you can be about each interpretation.",
                ExamplePrompt: "Imagine excavating an early farming settlement. Match four classroom finds to the activities they support, then decide how confident you can be about each interpretation.",
                Steps:
                [
                    new("Grinding grain", "A worn stone with grain residue. The residue links the worn grinding surface to grain preparation."),
                    new("Making clothes", "A bone needle with an eye. An eye allows thread to be drawn through a small hole."),
                    new("Preparing food", "A pot with soot outside and food residue inside. A cooking vessel can accumulate soot outside and food traces within."),
                    new("Building shelter", "A ring of deep postholes. Timber can rot away while the holes left by posts survive.")
                ],
                CommonPitfall: "One object rarely tells us the name or feelings of its owner.",
                Questions:
                [
                    new("Which activity is best supported by cereal traces on a grinding stone?",
                        ["Grinding grain", "Making clothes", "Preparing food", "Building shelter"], 0,
                        "The residue links the worn grinding surface to grain preparation."),
                    new("Which activity would require passing a thread through material?",
                        ["Making clothes", "Preparing food", "Building shelter", "Grinding grain"], 0,
                        "An eye allows thread to be drawn through a small hole."),
                    new("Which activity is suggested by food traces and heat marks together?",
                        ["Preparing food", "Building shelter", "Grinding grain", "Making clothes"], 0,
                        "A cooking vessel can accumulate soot outside and food traces within."),
                    new("Which activity could leave a ring of timber supports?",
                        ["Building shelter", "Grinding grain", "Making clothes", "Preparing food"], 0,
                        "Timber can rot away while the holes left by posts survive."),
                    new("Which statement is an observation?",
                        ["There is a hole through this needle", "Its owner loved sewing", "Everyone dressed alike", "Its maker was famous"], 0,
                        "A hole can be seen directly while the other claims require further evidence."),
                    new("Which find would help explain how people prepared flour?",
                        ["A bone needle with an eye", "A pot with soot outside and food residue inside", "A ring of deep postholes", "A worn stone with grain residue"], 3,
                        "The residue links the worn grinding surface to grain preparation. A worn stone with grain residue."),
                    new("Which find best supports sewing pieces of hide or cloth?",
                        ["A pot with soot outside and food residue inside", "A ring of deep postholes", "A worn stone with grain residue", "A bone needle with an eye"], 3,
                        "An eye allows thread to be drawn through a small hole. A bone needle with an eye."),
                    new("Which find best supports cooking over a fire?",
                        ["A ring of deep postholes", "A worn stone with grain residue", "A bone needle with an eye", "A pot with soot outside and food residue inside"], 3,
                        "A cooking vessel can accumulate soot outside and food traces within. A pot with soot outside and food residue inside."),
                    new("Which clue would help reconstruct the outline of a round building?",
                        ["A worn stone with grain residue", "A bone needle with an eye", "A pot with soot outside and food residue inside", "A ring of deep postholes"], 3,
                        "Timber can rot away while the holes left by posts survive. A ring of deep postholes."),
                    new("Why record the position of a find?",
                        ["It makes the object newer", "It tells its exact owner", "It makes all guesses correct", "Nearby objects can help explain its use"], 3,
                        "Objects found together may reveal a pattern that one object cannot.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Put the layers of a settlement in order",
                SpecRef: "ExaLearn · Year 3 History · Evidence and reasoning",
                ConceptSummary: "When soil layers form one above another and are undisturbed, the lower layers were laid down first. A later pit can cut through earlier layers. Record where objects were found before using them to tell a story about the settlement. In an invented trench, a clay floor lies below ash. Soil covers the ash. A later pit cuts into all three. Use these clues to arrange events and decide what still needs evidence.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Use positions and cuts to work out relative order.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Earlier layer</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The clay floor lies beneath the ash.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Later layer</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Soil covers the ash.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Later cut</text>
                    <text x="178" y="149" fill="#182845" font-size="13">The edge of a pit slices through the</text>
                    <text x="178" y="166" fill="#182845" font-size="13">clay and ash.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Uncertain date</text>
                    <text x="178" y="200" fill="#182845" font-size="13">No object carries a date or has been</text>
                    <text x="178" y="217" fill="#182845" font-size="13">independently dated.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Use positions and cuts to work out relative order.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Use positions and cuts to work out relative order.",
                KeyRuleNote: "In an invented trench, a clay floor lies below ash. Soil covers the ash. A later pit cuts into all three. Use these clues to arrange events and decide what still needs evidence.",
                ExamplePrompt: "In an invented trench, a clay floor lies below ash. Soil covers the ash. A later pit cuts into all three. Use these clues to arrange events and decide what still needs evidence.",
                Steps:
                [
                    new("Earlier layer", "The clay floor lies beneath the ash. A lower undisturbed surface formed before the layer covering it."),
                    new("Later layer", "Soil covers the ash. Material covering an intact deposit formed later."),
                    new("Later cut", "The edge of a pit slices through the clay and ash. A cut can only be made after the material it cuts exists."),
                    new("Uncertain date", "No object carries a date or has been independently dated. Relative order alone does not supply exact calendar dates.")
                ],
                CommonPitfall: "Knowing that one event came first does not tell you the calendar year it happened.",
                Questions:
                [
                    new("An undisturbed floor lies under a new floor. Which clue fits?",
                        ["Later layer", "Later cut", "Uncertain date", "Earlier layer"], 3,
                        "A lower undisturbed surface formed before the layer covering it."),
                    new("A blanket of soil lies over an old path. Which clue fits?",
                        ["Later cut", "Uncertain date", "Earlier layer", "Later layer"], 3,
                        "Material covering an intact deposit formed later."),
                    new("A ditch crosses and breaks an older wall. Which clue fits?",
                        ["Uncertain date", "Earlier layer", "Later layer", "Later cut"], 3,
                        "A cut can only be made after the material it cuts exists."),
                    new("You know which floor came first but have no year for either. Which clue fits?",
                        ["Earlier layer", "Later layer", "Later cut", "Uncertain date"], 3,
                        "Relative order alone does not supply exact calendar dates."),
                    new("Which is the best order from earliest to latest in the example?",
                        ["Pit, soil, ash, floor", "Ash, pit, floor, soil", "Soil, floor, pit, ash", "Clay floor, ash, covering soil, pit"], 3,
                        "The layers build upwards and the pit cuts all three."),
                    new("Which case note shows a surface existed before the burning?",
                        ["The edge of a pit slices through the clay and ash.", "No object carries a date or has been independently dated.", "The clay floor lies beneath the ash.", "Soil covers the ash."], 2,
                        "A lower undisturbed surface formed before the layer covering it. The clay floor lies beneath the ash."),
                    new("Which case note shows something accumulated after the burning?",
                        ["No object carries a date or has been independently dated.", "The clay floor lies beneath the ash.", "Soil covers the ash.", "The edge of a pit slices through the clay and ash."], 2,
                        "Material covering an intact deposit formed later. Soil covers the ash."),
                    new("Which case note shows the pit was dug after the layers it cuts?",
                        ["The clay floor lies beneath the ash.", "Soil covers the ash.", "The edge of a pit slices through the clay and ash.", "No object carries a date or has been independently dated."], 2,
                        "A cut can only be made after the material it cuts exists. The edge of a pit slices through the clay and ash."),
                    new("Which case note identifies a limit on calendar dating?",
                        ["Soil covers the ash.", "The edge of a pit slices through the clay and ash.", "No object carries a date or has been independently dated.", "The clay floor lies beneath the ash."], 2,
                        "Relative order alone does not supply exact calendar dates. No object carries a date or has been independently dated."),
                    new("Why draw the layers before removing them?",
                        ["To change their order", "To make every find the same age", "To keep a record of their positions", "To give every object a price"], 2,
                        "Once layers are removed their original relationships cannot be seen directly.")
                ])
        ]);
}
