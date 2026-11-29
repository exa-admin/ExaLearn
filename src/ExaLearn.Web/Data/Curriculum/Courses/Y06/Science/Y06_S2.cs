namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_S2
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 6, Code: "Y6-S2",
        Title: "Light and shadows", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Compare measurements in a shadow investigation",
                SpecRef: "ExaLearn · Year 6 Science · Comparing shadows",
                ConceptSummary: "A shadow forms when an object blocks light from reaching a surface. In an investigation, changing just one distance at a time makes the results easier to interpret. Measure shadow height in the same direction on the screen each time. Keep the object and screen positions fixed when testing different lamp positions. Subtract the original shadow height of 12 cm from 18 cm to find the 6 cm increase.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Subtract the original shadow height of 12 cm from 18 cm to find the 6 cm increase.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">increase = second shadow height − first</text>
                    <text x="178" y="98" fill="#182845" font-size="13">shadow height</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Subtract the original shadow height of</text>
                    <text x="178" y="149" fill="#182845" font-size="13">12 cm from 18 cm to find the 6 cm</text>
                    <text x="178" y="166" fill="#182845" font-size="13">increase.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">6</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract the original shadow height of 12 cm from 18 cm to find the 6 cm increase.",
                KeyRuleLabel: "Comparing shadows",
                KeyRuleFormula: "increase = second shadow height − first shadow height",
                KeyRuleNote: "Keep the object and screen positions fixed when testing different lamp positions.",
                ExamplePrompt: "A shadow changes from 12 cm to 18 cm after the lamp is moved. How much taller is it in cm?",
                Steps:
                [
                    new("Identify the quantities", "A shadow changes from 12 cm to 18 cm after the lamp is moved. How much taller is it in cm?"),
                    new("Choose a rule", "increase = second shadow height − first shadow height. Keep the object and screen positions fixed when testing different lamp positions."),
                    new("Calculate and interpret", "Subtract the original shadow height of 12 cm from 18 cm to find the 6 cm increase.")
                ],
                CommonPitfall: "A bigger shadow does not mean the object itself has become larger.",
                Questions:
                [
                    new("What produces the shadow?",
                        ["The ruler absorbs time", "Light is blocked on its path to the screen", "The screen emits darkness", "The object makes black light"], 1,
                        "An opaque object prevents some light from reaching the surface behind it."),
                    new("A shadow changes from 9 cm to 15 cm after the lamp is moved. How much taller is it in cm?",
                        ["6", "24", "135", "15"], 0,
                        "Subtract the original shadow height of 9 cm from 15 cm to find the 6 cm increase."),
                    new("A shadow changes from 14 cm to 26 cm after the lamp is moved. How much taller is it in cm?",
                        ["40", "364", "26", "12"], 3,
                        "Subtract the original shadow height of 14 cm from 26 cm to find the 12 cm increase."),
                    new("Which variable is deliberately changed in the described test?",
                        ["Screen colour", "Ruler units", "Lamp position", "Object material"], 2,
                        "Only the named independent variable should be deliberately varied."),
                    new("A shadow is 8 cm high and grows by 6 cm. What is its new height in cm?",
                        ["6", "14", "48", "8"], 1,
                        "The new shadow height is its previous 8 cm plus a 6 cm increase, giving 14 cm."),
                    new("A shadow changes from 25 cm to 30 cm after the lamp is moved. How much taller is it in cm?",
                        ["5", "30", "25", "6"], 0,
                        "Subtract the original shadow height of 25 cm from 30 cm to find the 5 cm increase."),
                    new("Which observation is most precise?",
                        ["The shadow was nicer", "It looked bigger somehow", "The lamp was good", "Shadow height increased from 12 cm to 16 cm"], 3,
                        "Two measurements with units support a quantitative comparison."),
                    new("A shadow is 17 cm high and grows by 3 cm. What is its new height in cm?",
                        ["51", "17", "20", "14"], 2,
                        "The new shadow height is its previous 17 cm plus a 3 cm increase, giving 20 cm."),
                    new("A shadow changes from 14 cm to 14 cm after the lamp is moved. How much taller is it in cm?",
                        ["14", "0", "28", "196"], 1,
                        "Subtract the original shadow height of 14 cm from 14 cm to find the 0 cm increase."),
                    new("A shadow is 21 cm high and grows by 9 cm. What is its new height in cm?",
                        ["30", "189", "21", "9"], 0,
                        "The new shadow height is its previous 21 cm plus a 9 cm increase, giving 30 cm.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Trace light from a source to an eye",
                SpecRef: "ExaLearn · Year 6 Science · Evidence and reasoning",
                ConceptSummary: "We see an object when light reaches our eyes. A non-luminous object is visible because light from a source reaches it and some of that light is reflected towards the observer. Draw arrows in the direction the light travels. A torch shines onto a book in a dark room. A screen can block some paths and a mirror can redirect a beam. Use the path to explain each observation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Trace the complete path from source to object to eye.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Source</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A switched-on torch emits light.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Reflector</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Light bounces from the book cover.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Opaque barrier</text>
                    <text x="178" y="149" fill="#182845" font-size="13">A card blocks light and makes a shadow.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Detector</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The observer’s eye receives reflected</text>
                    <text x="178" y="200" fill="#182845" font-size="13">light.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Trace the complete path from source to object to eye.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Trace the complete path from source to object to eye.",
                KeyRuleNote: "A torch shines onto a book in a dark room. A screen can block some paths and a mirror can redirect a beam. Use the path to explain each observation.",
                ExamplePrompt: "A torch shines onto a book in a dark room. A screen can block some paths and a mirror can redirect a beam. Use the path to explain each observation.",
                Steps:
                [
                    new("Source", "A switched-on torch emits light. A luminous source produces the light travelling through the scene."),
                    new("Reflector", "Light bounces from the book cover. A reflecting surface sends incident light in a new direction."),
                    new("Opaque barrier", "A card blocks light and makes a shadow. An opaque object prevents light passing through along that path."),
                    new("Detector", "The observer’s eye receives reflected light. An eye or sensor detects light reaching it.")
                ],
                CommonPitfall: "Eyes detect incoming light. Drawing an arrow out of the eye reverses the light path.",
                Questions:
                [
                    new("A lamp filament gives out visible light. Which role fits?",
                        ["Source", "Reflector", "Opaque barrier", "Detector"], 0,
                        "A luminous source produces the light travelling through the scene."),
                    new("A mirror redirects a ray towards the wall. Which role fits?",
                        ["Reflector", "Opaque barrier", "Detector", "Source"], 0,
                        "A reflecting surface sends incident light in a new direction."),
                    new("A thick book prevents a beam reaching the screen. Which role fits?",
                        ["Opaque barrier", "Detector", "Source", "Reflector"], 0,
                        "An opaque object prevents light passing through along that path."),
                    new("A light sensor records a beam arriving. Which role fits?",
                        ["Detector", "Source", "Reflector", "Opaque barrier"], 0,
                        "An eye or sensor detects light reaching it."),
                    new("Which sequence explains seeing a page?",
                        ["Torch → page → eye", "Eye → page → torch", "Page → eye → torch", "Eye → torch → page"], 0,
                        "Light leaves the torch, reflects off the page and enters the eye."),
                    new("Which case note starts the path by producing light?",
                        ["Light bounces from the book cover.", "A card blocks light and makes a shadow.", "The observer’s eye receives reflected light.", "A switched-on torch emits light."], 3,
                        "A luminous source produces the light travelling through the scene. A switched-on torch emits light."),
                    new("Which case note changes the direction of incoming light?",
                        ["A card blocks light and makes a shadow.", "The observer’s eye receives reflected light.", "A switched-on torch emits light.", "Light bounces from the book cover."], 3,
                        "A reflecting surface sends incident light in a new direction. Light bounces from the book cover."),
                    new("Which case note interrupts a light path?",
                        ["The observer’s eye receives reflected light.", "A switched-on torch emits light.", "Light bounces from the book cover.", "A card blocks light and makes a shadow."], 3,
                        "An opaque object prevents light passing through along that path. A card blocks light and makes a shadow."),
                    new("Which case note registers light after it travels?",
                        ["A switched-on torch emits light.", "Light bounces from the book cover.", "A card blocks light and makes a shadow.", "The observer’s eye receives reflected light."], 3,
                        "An eye or sensor detects light reaching it. The observer’s eye receives reflected light."),
                    new("Why might a book vanish when the torch switches off?",
                        ["The book stops existing", "Eyes emit darkness", "Its mass changes", "Too little light from the book reaches the eye"], 3,
                        "With no other light source the page has little incident light to reflect.")
                ])
        ]);
}
