namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_E4
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 3, Code: "Y3-E4",
        Title: "Writing a scene", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Choose a verb that shows how someone moves",
                SpecRef: "ExaLearn · Year 3 English · Reading and writing choices",
                ConceptSummary: "A precise verb can help a reader picture a movement before an adjective is needed. Compare someone walking into class with someone creeping into class. The second verb suggests how the person moves, although it cannot tell us their reason on its own. Imagine a field mouse crossing a kitchen. Read each action aloud and decide how quickly, quietly or heavily it happens. Use details in the words to justify your choice.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Reading and writing choices. Choose a verb whose movement matches the scene.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Creep</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Moss crept past the sleeping cat</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Dash</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Moss dashed through the open door</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Stumble</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Moss stumbled over the loose stone</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Trudge</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Moss trudged up the long hill</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Choose a verb whose movement matches the scene.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Choose a verb whose movement matches the scene.",
                KeyRuleNote: "Imagine a field mouse crossing a kitchen. Read each action aloud and decide how quickly, quietly or heavily it happens. Use details in the words to justify your choice.",
                ExamplePrompt: "Imagine a field mouse crossing a kitchen. Read each action aloud and decide how quickly, quietly or heavily it happens. Use details in the words to justify your choice.",
                Steps:
                [
                    new("Creep", "Moss crept past the sleeping cat. Crept suggests a slow, careful movement that could go unnoticed."),
                    new("Dash", "Moss dashed through the open door. Dashed suggests a quick burst rather than a gentle walk."),
                    new("Stumble", "Moss stumbled over the loose stone. Stumbled tells the reader that the movement became unsteady."),
                    new("Trudge", "Moss trudged up the long hill. Trudged makes the steps sound heavy and tiring.")
                ],
                CommonPitfall: "A stronger verb changes meaning. Dashing and creeping describe different actions.",
                Questions:
                [
                    new("Which verb suggests moving quietly to avoid notice?",
                        ["Creep", "Dash", "Stumble", "Trudge"], 0,
                        "Crept suggests a slow, careful movement that could go unnoticed."),
                    new("Which verb shows a sudden burst of speed?",
                        ["Dash", "Stumble", "Trudge", "Creep"], 0,
                        "Dashed suggests a quick burst rather than a gentle walk."),
                    new("Which verb suggests a foot catching on something?",
                        ["Stumble", "Trudge", "Creep", "Dash"], 0,
                        "Stumbled tells the reader that the movement became unsteady."),
                    new("Which verb suggests a slow, effortful journey?",
                        ["Trudge", "Creep", "Dash", "Stumble"], 0,
                        "Trudged makes the steps sound heavy and tiring."),
                    new("Which is a verb in “The small fox leapt”?",
                        ["leapt", "small", "the", "fox"], 0,
                        "Leapt names the action performed by the fox."),
                    new("Which sentence suits a mouse trying to avoid waking someone?",
                        ["Moss dashed through the open door", "Moss stumbled over the loose stone", "Moss trudged up the long hill", "Moss crept past the sleeping cat"], 3,
                        "Crept suggests a slow, careful movement that could go unnoticed. Moss crept past the sleeping cat."),
                    new("Which sentence gives the mouse the quickest escape?",
                        ["Moss stumbled over the loose stone", "Moss trudged up the long hill", "Moss crept past the sleeping cat", "Moss dashed through the open door"], 3,
                        "Dashed suggests a quick burst rather than a gentle walk. Moss dashed through the open door."),
                    new("Which sentence shows the mouse almost losing its balance?",
                        ["Moss trudged up the long hill", "Moss crept past the sleeping cat", "Moss dashed through the open door", "Moss stumbled over the loose stone"], 3,
                        "Stumbled tells the reader that the movement became unsteady. Moss stumbled over the loose stone."),
                    new("Which sentence best conveys the effort of a tiring climb?",
                        ["Moss crept past the sleeping cat", "Moss dashed through the open door", "Moss stumbled over the loose stone", "Moss trudged up the long hill"], 3,
                        "Trudged makes the steps sound heavy and tiring. Moss trudged up the long hill."),
                    new("How can you check a replacement verb?",
                        ["Always pick the longest word", "Remove the subject", "Use a verb that rhymes", "Read the whole sentence and picture the action"], 3,
                        "The new verb should fit the event and the meaning of the sentence.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Place the reader inside a scene",
                SpecRef: "ExaLearn · Year 3 English · Evidence and reasoning",
                ConceptSummary: "A setting becomes clearer when the reader can place objects in relation to one another. A small word such as under or through can change the picture. Read each phrase and try making a sketch that would fit it. The mouse has reached a shed. Describe where it waits and how it moves using clues about position and direction.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Check the relationship between the two things you describe.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Under</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The mouse rested beneath a shelf.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Inside</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The mouse curled up in a bucket.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Beside</text>
                    <text x="178" y="149" fill="#182845" font-size="13">The mouse slept next to a boot.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Through</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The mouse ran from one side of a pipe to</text>
                    <text x="178" y="200" fill="#182845" font-size="13">the other.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Check the relationship between the two things you describe.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Check the relationship between the two things you describe.",
                KeyRuleNote: "The mouse has reached a shed. Describe where it waits and how it moves using clues about position and direction.",
                ExamplePrompt: "The mouse has reached a shed. Describe where it waits and how it moves using clues about position and direction.",
                Steps:
                [
                    new("Under", "The mouse rested beneath a shelf. Beneath locates the animal below the shelf."),
                    new("Inside", "The mouse curled up in a bucket. In locates the mouse within the bucket."),
                    new("Beside", "The mouse slept next to a boot. Next to expresses a position alongside the boot."),
                    new("Through", "The mouse ran from one side of a pipe to the other. Travelling through connects an entrance with a route and exit.")
                ],
                CommonPitfall: "Beside and inside describe quite different positions.",
                Questions:
                [
                    new("Which relation places one thing lower than another and directly below it?",
                        ["Inside", "Beside", "Through", "Under"], 3,
                        "Beneath locates the animal below the shelf."),
                    new("Which relation places the mouse within a container?",
                        ["Beside", "Through", "Under", "Inside"], 3,
                        "In locates the mouse within the bucket."),
                    new("Which relation means one thing is next to another?",
                        ["Through", "Under", "Inside", "Beside"], 3,
                        "Next to expresses a position alongside the boot."),
                    new("Which relation describes movement along an opening and out again?",
                        ["Under", "Inside", "Beside", "Through"], 3,
                        "Travelling through connects an entrance with a route and exit."),
                    new("Which word adds a location to “The kite landed ___ the wall”?",
                        ["quickly", "yesterday", "softly", "behind"], 3,
                        "Behind describes the kite’s position relative to the wall."),
                    new("Which sentence places a shelf above the mouse?",
                        ["The mouse slept next to a boot.", "The mouse ran from one side of a pipe to the other.", "The mouse rested beneath a shelf.", "The mouse curled up in a bucket."], 2,
                        "Beneath locates the animal below the shelf. The mouse rested beneath a shelf."),
                    new("Which scene surrounds the mouse with the sides of a container?",
                        ["The mouse ran from one side of a pipe to the other.", "The mouse rested beneath a shelf.", "The mouse curled up in a bucket.", "The mouse slept next to a boot."], 2,
                        "In locates the mouse within the bucket. The mouse curled up in a bucket."),
                    new("Which sentence puts the boot at the animal’s side?",
                        ["The mouse rested beneath a shelf.", "The mouse curled up in a bucket.", "The mouse slept next to a boot.", "The mouse ran from one side of a pipe to the other."], 2,
                        "Next to expresses a position alongside the boot. The mouse slept next to a boot."),
                    new("Which example describes a route rather than a resting place?",
                        ["The mouse curled up in a bucket.", "The mouse slept next to a boot.", "The mouse ran from one side of a pipe to the other.", "The mouse rested beneath a shelf."], 2,
                        "Travelling through connects an entrance with a route and exit. The mouse ran from one side of a pipe to the other."),
                    new("What should a reader be able to do with a clear position phrase?",
                        ["Predict their price", "Name their maker", "Sketch where the objects are", "Know their exact weight"], 2,
                        "A clear relation tells the reader how objects are arranged.")
                ])
        ]);
}
