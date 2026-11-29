namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y08_S3
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 8, Code: "Y8-S3",
        Title: "Energy transfers", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Calculate power from energy and time",
                SpecRef: "ExaLearn · Year 8 Science · Power",
                ConceptSummary: "Power measures the rate of energy transfer. Two devices can transfer the same total energy while operating at different powers if they take different times. Treat the energy as a quantity and power as a rate to keep the units clear. One watt corresponds to one joule transferred per second. Divide the 240 joules transferred by the 12 seconds taken to get 20 watts.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Divide the 240 joules transferred by the 12 seconds taken to get 20 watts.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">power in watts = energy in joules ÷ time</text>
                    <text x="178" y="98" fill="#182845" font-size="13">in seconds</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Divide the 240 joules transferred by the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">12 seconds taken to get 20 watts.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">20</text>
                    </svg>
                    """,
                DiagramCaption: "Divide the 240 joules transferred by the 12 seconds taken to get 20 watts.",
                KeyRuleLabel: "Power",
                KeyRuleFormula: "power in watts = energy in joules ÷ time in seconds",
                KeyRuleNote: "One watt corresponds to one joule transferred per second.",
                ExamplePrompt: "A motor transfers 240 J in 12 s. What is its average power in watts?",
                Steps:
                [
                    new("Identify the quantities", "A motor transfers 240 J in 12 s. What is its average power in watts?"),
                    new("Choose a rule", "power in watts = energy in joules ÷ time in seconds. One watt corresponds to one joule transferred per second."),
                    new("Calculate and interpret", "Divide the 240 joules transferred by the 12 seconds taken to get 20 watts.")
                ],
                CommonPitfall: "A device with greater power does not always use more total energy if it runs for less time.",
                Questions:
                [
                    new("Which describes one watt?",
                        ["One second per joule", "One metre per second", "One joule squared", "One joule per second"], 3,
                        "Power is the amount transferred per unit time."),
                    new("A motor transfers 450 J in 9 s. What is its average power in watts?",
                        ["9", "51", "50", "450"], 2,
                        "Divide the 450 joules transferred by the 9 seconds taken to get 50 watts."),
                    new("A motor transfers 720 J in 8 s. What is its average power in watts?",
                        ["5760", "90", "712", "728"], 1,
                        "Divide the 720 joules transferred by the 8 seconds taken to get 90 watts."),
                    new("Same energy in half the time means what power?",
                        ["Twice the power", "Half the power", "Same power", "Zero power"], 0,
                        "With fixed energy, dividing by half the time doubles the rate."),
                    new("A device transfers energy at 25 W for 8 s. How many joules are transferred?",
                        ["33", "25", "8", "200"], 3,
                        "Each second transfers 25 joules. Multiplying by 8 seconds gives 200 joules."),
                    new("A motor transfers 360 J in 6 s. What is its average power in watts?",
                        ["360", "6", "60", "2160"], 2,
                        "Divide the 360 joules transferred by the 6 seconds taken to get 60 watts."),
                    new("What must you do with a time in minutes before using joules and watts?",
                        ["Ignore it", "Convert it to seconds", "Convert joules to metres", "Double the energy"], 1,
                        "The watt is defined using seconds as the time unit."),
                    new("A device transfers energy at 12 W for 30 s. How many joules are transferred?",
                        ["360", "12", "30", "361"], 0,
                        "Each second transfers 12 joules. Multiplying by 30 seconds gives 360 joules."),
                    new("A motor transfers 840 J in 21 s. What is its average power in watts?",
                        ["861", "17640", "840", "40"], 3,
                        "Divide the 840 joules transferred by the 21 seconds taken to get 40 watts."),
                    new("A device transfers energy at 80 W for 5 s. How many joules are transferred?",
                        ["80", "5", "400", "85"], 2,
                        "Each second transfers 80 joules. Multiplying by 5 seconds gives 400 joules.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Trace transfers between energy stores",
                SpecRef: "ExaLearn · Year 8 Science · Evidence and reasoning",
                ConceptSummary: "A useful energy account names the system, its changing stores and the way energy is transferred. An energy store belongs to an object or system. Heating and mechanical work describe transfers. Use the chosen boundary consistently when explaining a change. Track a wound spring launching a trolley uphill. Friction eventually warms the trolley and track. Compare the important store at each stage.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Identify the starting and ending stores and describe the transfer between them.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Elastic</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The compressed spring stores energy</text>
                    <text x="178" y="98" fill="#182845" font-size="13">before release.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Kinetic</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The moving trolley has energy associated</text>
                    <text x="178" y="149" fill="#182845" font-size="13">with its speed.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Gravitational</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The trolley–Earth system gains energy as</text>
                    <text x="178" y="200" fill="#182845" font-size="13">the trolley rises.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Thermal</text>
                    <text x="178" y="234" fill="#182845" font-size="13">The track and wheels warm slightly as</text>
                    <text x="178" y="251" fill="#182845" font-size="13">the trolley slows.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Identify the starting and ending stores and describe the transfer between them.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Identify the starting and ending stores and describe the transfer between them.",
                KeyRuleNote: "Track a wound spring launching a trolley uphill. Friction eventually warms the trolley and track. Compare the important store at each stage.",
                ExamplePrompt: "Track a wound spring launching a trolley uphill. Friction eventually warms the trolley and track. Compare the important store at each stage.",
                Steps:
                [
                    new("Elastic", "The compressed spring stores energy before release. An elastically deformed object has an elastic energy store."),
                    new("Kinetic", "The moving trolley has energy associated with its speed. Faster motion increases kinetic energy for the same mass."),
                    new("Gravitational", "The trolley–Earth system gains energy as the trolley rises. Raising an object increases the gravitational energy of the object–Earth system."),
                    new("Thermal", "The track and wheels warm slightly as the trolley slows. Heating increases thermal energy in the objects and surroundings.")
                ],
                CommonPitfall: "Energy spreading into warmer surroundings is still conserved.",
                Questions:
                [
                    new("A stretched band is held stationary. Which store fits?",
                        ["Gravitational", "Thermal", "Elastic", "Kinetic"], 2,
                        "An elastically deformed object has an elastic energy store."),
                    new("A cart speeds up on a level track. Which store fits?",
                        ["Thermal", "Elastic", "Kinetic", "Gravitational"], 2,
                        "Faster motion increases kinetic energy for the same mass."),
                    new("A lift raises a box to a higher shelf. Which store fits?",
                        ["Elastic", "Kinetic", "Gravitational", "Thermal"], 2,
                        "Raising an object increases the gravitational energy of the object–Earth system."),
                    new("Friction increases the temperatures of contacting surfaces. Which store fits?",
                        ["Kinetic", "Gravitational", "Thermal", "Elastic"], 2,
                        "Heating increases thermal energy in the objects and surroundings."),
                    new("What is the transfer mechanism when a spring pushes a trolley?",
                        ["A temperature unit", "A mass measurement", "Mechanical work", "Kinetic store"], 2,
                        "A force doing work transfers energy as the trolley moves."),
                    new("Which case note belongs to the deformed spring?",
                        ["The track and wheels warm slightly as the trolley slows.", "The compressed spring stores energy before release.", "The moving trolley has energy associated with its speed.", "The trolley–Earth system gains energy as the trolley rises."], 1,
                        "An elastically deformed object has an elastic energy store. The compressed spring stores energy before release."),
                    new("Which case note increases as the trolley accelerates?",
                        ["The compressed spring stores energy before release.", "The moving trolley has energy associated with its speed.", "The trolley–Earth system gains energy as the trolley rises.", "The track and wheels warm slightly as the trolley slows."], 1,
                        "Faster motion increases kinetic energy for the same mass. The moving trolley has energy associated with its speed."),
                    new("Which case note depends on a change in height?",
                        ["The moving trolley has energy associated with its speed.", "The trolley–Earth system gains energy as the trolley rises.", "The track and wheels warm slightly as the trolley slows.", "The compressed spring stores energy before release."], 1,
                        "Raising an object increases the gravitational energy of the object–Earth system. The trolley–Earth system gains energy as the trolley rises."),
                    new("Which case note accounts for energy dispersed to the track?",
                        ["The trolley–Earth system gains energy as the trolley rises.", "The track and wheels warm slightly as the trolley slows.", "The compressed spring stores energy before release.", "The moving trolley has energy associated with its speed."], 1,
                        "Heating increases thermal energy in the objects and surroundings. The track and wheels warm slightly as the trolley slows."),
                    new("Why may less kinetic energy be recovered on return?",
                        ["Mass has become time", "Some energy has spread to thermal stores", "Energy has vanished", "Gravity switches off"], 1,
                        "Dissipated energy remains conserved but is less readily available for motion.")
                ])
        ]);
}
