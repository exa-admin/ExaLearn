namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_S6
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 5, Code: "Y5-S6",
        Title: "Forces in balance", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Find a resultant force",
                SpecRef: "ExaLearn · Year 5 Science · Opposing forces",
                ConceptSummary: "Forces act in directions. Two forces on the same line can reinforce one another or oppose one another. Choose a direction as positive and keep that convention throughout. A zero resultant means the motion does not change because of a net force. The sign indicates direction, and the magnitude has units of newtons. Subtract the leftward 5 N from the rightward 9 N to give a signed resultant of 4 N.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Subtract the leftward 5 N from the rightward 9 N to give a signed resultant of 4 N.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">resultant to the right = rightward force</text>
                    <text x="178" y="98" fill="#182845" font-size="13">− leftward force</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Subtract the leftward 5 N from the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">rightward 9 N to give a signed resultant</text>
                    <text x="178" y="166" fill="#182845" font-size="13">of 4 N.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">4</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract the leftward 5 N from the rightward 9 N to give a signed resultant of 4 N.",
                KeyRuleLabel: "Opposing forces",
                KeyRuleFormula: "resultant to the right = rightward force − leftward force",
                KeyRuleNote: "The sign indicates direction, and the magnitude has units of newtons.",
                ExamplePrompt: "A trolley is pulled right by 9 N and left by 5 N. Taking right as positive, what is the signed resultant in N?",
                Steps:
                [
                    new("Identify the quantities", "A trolley is pulled right by 9 N and left by 5 N. Taking right as positive, what is the signed resultant in N?"),
                    new("Choose a rule", "resultant to the right = rightward force − leftward force. The sign indicates direction, and the magnitude has units of newtons."),
                    new("Calculate and interpret", "Subtract the leftward 5 N from the rightward 9 N to give a signed resultant of 4 N.")
                ],
                CommonPitfall: "Balanced forces do not necessarily mean the object is stationary.",
                Questions:
                [
                    new("What does a negative signed answer mean when right is positive?",
                        ["The measurement failed", "Mass is negative", "The resultant points left", "There is no force"], 2,
                        "A negative sign denotes the direction opposite to the chosen positive direction."),
                    new("A trolley is pulled right by 4 N and left by 7 N. Taking right as positive, what is the signed resultant in N?",
                        ["-2", "-3", "4", "7"], 1,
                        "Subtract the leftward 7 N from the rightward 4 N to give a signed resultant of -3 N."),
                    new("A trolley is pulled right by 6 N and left by 6 N. Taking right as positive, what is the signed resultant in N?",
                        ["0", "12", "36", "6"], 0,
                        "Subtract the leftward 6 N from the rightward 6 N to give a signed resultant of 0 N."),
                    new("What is the SI unit of force?",
                        ["Metre", "Kilogram", "Second", "Newton"], 3,
                        "Force is measured in newtons, abbreviated N."),
                    new("Two forces of 3 N and 4 N both act to the right. What is their resultant in N?",
                        ["4", "8", "7", "3"], 2,
                        "Both point right, so the forces add: 3 N plus 4 N equals 7 N."),
                    new("A trolley is pulled right by 12 N and left by 2 N. Taking right as positive, what is the signed resultant in N?",
                        ["2", "10", "24", "12"], 1,
                        "Subtract the leftward 2 N from the rightward 12 N to give a signed resultant of 10 N."),
                    new("What can happen with zero resultant force?",
                        ["An object can continue at constant velocity", "It must immediately stop", "It must speed up", "It must turn left"], 0,
                        "With zero net force its velocity need not change."),
                    new("Two forces of 5 N and 9 N both act to the right. What is their resultant in N?",
                        ["45", "5", "9", "14"], 3,
                        "Both point right, so the forces add: 5 N plus 9 N equals 14 N."),
                    new("A trolley is pulled right by 3 N and left by 8 N. Taking right as positive, what is the signed resultant in N?",
                        ["8", "-4", "-5", "3"], 2,
                        "Subtract the leftward 8 N from the rightward 3 N to give a signed resultant of -5 N."),
                    new("Two forces of 2 N and 6 N both act to the right. What is their resultant in N?",
                        ["2", "8", "4", "12"], 1,
                        "Both point right, so the forces add: 2 N plus 6 N equals 8 N.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Identify forces acting on a moving object",
                SpecRef: "ExaLearn · Year 5 Science · Evidence and reasoning",
                ConceptSummary: "Forces have both size and direction. Identify which object exerts a force and what it acts on. A moving object can experience several forces at once, even when it travels at steady speed. Describe the particular interaction before deciding what happens to the motion. Follow a cyclist rolling along a track and then a ball dropped into water. Name the force described in each observation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Name the interaction, the object and the direction of the force.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Gravity</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Earth pulls a dropped ball downward.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Friction</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Brake pads rub against the wheel rim.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Air resistance</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Air exerts a backward force on a moving</text>
                    <text x="178" y="166" fill="#182845" font-size="13">cyclist.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Upthrust</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Water pushes upwards on a submerged</text>
                    <text x="178" y="217" fill="#182845" font-size="13">ball.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Name the interaction, the object and the direction of the force.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Name the interaction, the object and the direction of the force.",
                KeyRuleNote: "Follow a cyclist rolling along a track and then a ball dropped into water. Name the force described in each observation.",
                ExamplePrompt: "Follow a cyclist rolling along a track and then a ball dropped into water. Name the force described in each observation.",
                Steps:
                [
                    new("Gravity", "Earth pulls a dropped ball downward. Gravity acts between masses and pulls the ball towards Earth."),
                    new("Friction", "Brake pads rub against the wheel rim. Friction opposes relative sliding between surfaces."),
                    new("Air resistance", "Air exerts a backward force on a moving cyclist. Air resistance acts against motion relative to the air."),
                    new("Upthrust", "Water pushes upwards on a submerged ball. A fluid exerts an upward resultant force called upthrust.")
                ],
                CommonPitfall: "An object moving forwards can have a backward force acting on it.",
                Questions:
                [
                    new("A loose apple accelerates towards the ground. Which force fits?",
                        ["Upthrust", "Gravity", "Friction", "Air resistance"], 1,
                        "Gravity acts between masses and pulls the ball towards Earth."),
                    new("A sliding box slows as it rubs on a rough floor. Which force fits?",
                        ["Gravity", "Friction", "Air resistance", "Upthrust"], 1,
                        "Friction opposes relative sliding between surfaces."),
                    new("An open parachute slows a falling model. Which force fits?",
                        ["Friction", "Air resistance", "Upthrust", "Gravity"], 1,
                        "Air resistance acts against motion relative to the air."),
                    new("A cork held below the surface feels an upward force from water. Which force fits?",
                        ["Air resistance", "Upthrust", "Gravity", "Friction"], 1,
                        "A fluid exerts an upward resultant force called upthrust."),
                    new("A cyclist travels in a straight line at constant speed. What is the resultant force?",
                        ["Equal to speed", "Zero", "Always forward", "Always upward"], 1,
                        "Constant velocity means the forces balance overall."),
                    new("Which case note acts towards Earth without contact?",
                        ["Earth pulls a dropped ball downward.", "Brake pads rub against the wheel rim.", "Air exerts a backward force on a moving cyclist.", "Water pushes upwards on a submerged ball."], 0,
                        "Gravity acts between masses and pulls the ball towards Earth. Earth pulls a dropped ball downward."),
                    new("Which case note involves two solid surfaces rubbing?",
                        ["Brake pads rub against the wheel rim.", "Air exerts a backward force on a moving cyclist.", "Water pushes upwards on a submerged ball.", "Earth pulls a dropped ball downward."], 0,
                        "Friction opposes relative sliding between surfaces. Brake pads rub against the wheel rim."),
                    new("Which case note comes from movement through air?",
                        ["Air exerts a backward force on a moving cyclist.", "Water pushes upwards on a submerged ball.", "Earth pulls a dropped ball downward.", "Brake pads rub against the wheel rim."], 0,
                        "Air resistance acts against motion relative to the air. Air exerts a backward force on a moving cyclist."),
                    new("Which case note comes from the surrounding water acting upward?",
                        ["Water pushes upwards on a submerged ball.", "Earth pulls a dropped ball downward.", "Brake pads rub against the wheel rim.", "Air exerts a backward force on a moving cyclist."], 0,
                        "A fluid exerts an upward resultant force called upthrust. Water pushes upwards on a submerged ball."),
                    new("Which comparison best tests surface friction?",
                        ["Pull the same block over two surfaces", "Compare two different blocks at different slopes", "Drop a ball in air", "Measure the length of a ruler"], 0,
                        "Changing the contact surface while keeping the block similar tests the surface effect.")
                ])
        ]);
}
