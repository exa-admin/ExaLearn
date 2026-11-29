namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 11, Code: "Y11-E3",
        Title: "Comparative interpretation", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Build a comparative paragraph",
                SpecRef: "ExaLearn · Year 11 English · Reading and writing choices",
                ConceptSummary: "A comparison develops one line of thought about two texts. Set a precise focus, integrate short evidence from each and explain why a difference matters. A final judgement can qualify the comparison if one text leaves its meaning less settled. Two invented speakers describe leaving home. A says “I folded the map into a door.” B says “The station clock locked its teeth.” Track agency and constraint in a single comparative paragraph.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Reading and writing choices. Compare both texts through the same precise question.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Shared focus</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Both speakers turn departure into a</text>
                    <text x="178" y="98" fill="#182845" font-size="13">physical image.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Text A analysis</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The folding hand gives A an active role</text>
                    <text x="178" y="149" fill="#182845" font-size="13">in making a way forward.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Text B analysis</text>
                    <text x="178" y="183" fill="#182845" font-size="13">B gives the clock teeth, making time</text>
                    <text x="178" y="200" fill="#182845" font-size="13">seem to restrain the traveller.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Comparative</text>
                    <text x="14" y="251" fill="#182845" font-size="13">judgement</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A imagines a possible opening while B</text>
                    <text x="178" y="251" fill="#182845" font-size="13">experiences a closing pressure.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Compare both texts through the same precise question.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Compare both texts through the same precise question.",
                KeyRuleNote: "Two invented speakers describe leaving home. A says “I folded the map into a door.” B says “The station clock locked its teeth.” Track agency and constraint in a single comparative paragraph.",
                ExamplePrompt: "Two invented speakers describe leaving home. A says “I folded the map into a door.” B says “The station clock locked its teeth.” Track agency and constraint in a single comparative paragraph.",
                Steps:
                [
                    new("Shared focus", "Both speakers turn departure into a physical image. Both images give an abstract experience a concrete physical form."),
                    new("Text A analysis", "The folding hand gives A an active role in making a way forward. A performs the action and the map becomes a possible opening."),
                    new("Text B analysis", "B gives the clock teeth, making time seem to restrain the traveller. The clock acts as if it could bite or fasten around the traveller."),
                    new("Comparative judgement", "A imagines a possible opening while B experiences a closing pressure. The judgement connects contrasting images through a shared issue of freedom.")
                ],
                CommonPitfall: "Two separate mini-essays can leave the relationship between the texts unexplained.",
                Questions:
                [
                    new("Which move creates a common basis for comparison?",
                        ["Shared focus", "Text A analysis", "Text B analysis", "Comparative judgement"], 0,
                        "Both images give an abstract experience a concrete physical form."),
                    new("Which move examines agency in the map image?",
                        ["Text A analysis", "Text B analysis", "Comparative judgement", "Shared focus"], 0,
                        "A performs the action and the map becomes a possible opening."),
                    new("Which move interprets the clock image?",
                        ["Text B analysis", "Comparative judgement", "Shared focus", "Text A analysis"], 0,
                        "The clock acts as if it could bite or fasten around the traveller."),
                    new("Which move synthesises the difference between the speakers?",
                        ["Comparative judgement", "Shared focus", "Text A analysis", "Text B analysis"], 0,
                        "The judgement connects contrasting images through a shared issue of freedom."),
                    new("Which quotation best supports control in A?",
                        ["“I folded”", "“station clock”", "“its teeth”", "“locked”"], 0,
                        "The subject and active verb place the act of shaping in the speaker’s hands."),
                    new("Which sentence identifies a feature that both quotations share?",
                        ["The folding hand gives A an active role in making a way forward.", "B gives the clock teeth, making time seem to restrain the traveller.", "A imagines a possible opening while B experiences a closing pressure.", "Both speakers turn departure into a physical image."], 3,
                        "Both images give an abstract experience a concrete physical form. Both speakers turn departure into a physical image."),
                    new("Which sentence links A’s verb to the speaker’s control?",
                        ["B gives the clock teeth, making time seem to restrain the traveller.", "A imagines a possible opening while B experiences a closing pressure.", "Both speakers turn departure into a physical image.", "The folding hand gives A an active role in making a way forward."], 3,
                        "A performs the action and the map becomes a possible opening. The folding hand gives A an active role in making a way forward."),
                    new("Which sentence links personification to a sense of constraint?",
                        ["A imagines a possible opening while B experiences a closing pressure.", "Both speakers turn departure into a physical image.", "The folding hand gives A an active role in making a way forward.", "B gives the clock teeth, making time seem to restrain the traveller."], 3,
                        "The clock acts as if it could bite or fasten around the traveller. B gives the clock teeth, making time seem to restrain the traveller."),
                    new("Which line makes a judgement about both quotations together?",
                        ["Both speakers turn departure into a physical image.", "The folding hand gives A an active role in making a way forward.", "B gives the clock teeth, making time seem to restrain the traveller.", "A imagines a possible opening while B experiences a closing pressure."], 3,
                        "The judgement connects contrasting images through a shared issue of freedom. A imagines a possible opening while B experiences a closing pressure."),
                    new("Which reading acknowledges ambiguity?",
                        ["A door always proves happiness", "B definitely misses the train", "Both speakers feel exactly the same", "A door may offer escape without guaranteeing it"], 3,
                        "The possibility of an opening does not specify what ultimately happens.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Embed and qualify textual evidence",
                SpecRef: "ExaLearn · Year 11 English · Evidence and reasoning",
                ConceptSummary: "A quotation should fit the grammar of the sentence and support a specific interpretation. Analyse a particular word or image and distinguish what it implies from what it proves. Qualifying an interpretation can strengthen its precision. Use the two invented images of the map becoming a door and the clock locking its teeth. Consider how a paragraph moves from quotation to inference and qualification.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Integrate a short quotation, interpret its detail and test the strength of the claim.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Embedded evidence</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The speaker “folded the map” as if</text>
                    <text x="178" y="98" fill="#182845" font-size="13">shaping a route.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Word analysis</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The verb “locked” suggests a barrier</text>
                    <text x="178" y="149" fill="#182845" font-size="13">closing.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Qualification</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The door offers a possibility, although</text>
                    <text x="178" y="200" fill="#182845" font-size="13">no escape is shown.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Comparative link</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Where A shapes a way ahead, B feels time</text>
                    <text x="178" y="251" fill="#182845" font-size="13">closing in.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Integrate a short quotation, interpret its detail and test the strength of the claim.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Integrate a short quotation, interpret its detail and test the strength of the claim.",
                KeyRuleNote: "Use the two invented images of the map becoming a door and the clock locking its teeth. Consider how a paragraph moves from quotation to inference and qualification.",
                ExamplePrompt: "Use the two invented images of the map becoming a door and the clock locking its teeth. Consider how a paragraph moves from quotation to inference and qualification.",
                Steps:
                [
                    new("Embedded evidence", "The speaker “folded the map” as if shaping a route. The quoted phrase sits within the analytical sentence."),
                    new("Word analysis", "The verb “locked” suggests a barrier closing. The verb’s meaning supports an interpretation of constraint."),
                    new("Qualification", "The door offers a possibility, although no escape is shown. The qualification separates possible escape from an event actually described."),
                    new("Comparative link", "Where A shapes a way ahead, B feels time closing in. The link relates the two speakers through contrasting degrees of agency.")
                ],
                CommonPitfall: "A long quotation without commentary leaves the reasoning to the reader.",
                Questions:
                [
                    new("Which move incorporates exact words into the writer’s own sentence?",
                        ["Word analysis", "Qualification", "Comparative link", "Embedded evidence"], 3,
                        "The quoted phrase sits within the analytical sentence."),
                    new("Which move isolates a specific lexical choice?",
                        ["Qualification", "Comparative link", "Embedded evidence", "Word analysis"], 3,
                        "The verb’s meaning supports an interpretation of constraint."),
                    new("Which move limits the certainty of an interpretation?",
                        ["Comparative link", "Embedded evidence", "Word analysis", "Qualification"], 3,
                        "The qualification separates possible escape from an event actually described."),
                    new("Which move brings both interpretations into a single contrast?",
                        ["Embedded evidence", "Word analysis", "Qualification", "Comparative link"], 3,
                        "The link relates the two speakers through contrasting degrees of agency."),
                    new("Which word most closely supports restriction in B?",
                        ["map", "folded", "door", "locked"], 3,
                        "Locked belongs to the image of time closing around the traveller."),
                    new("Which line makes the quotation part of a grammatical claim?",
                        ["The door offers a possibility, although no escape is shown.", "Where A shapes a way ahead, B feels time closing in.", "The speaker “folded the map” as if shaping a route.", "The verb “locked” suggests a barrier closing."], 2,
                        "The quoted phrase sits within the analytical sentence. The speaker “folded the map” as if shaping a route."),
                    new("Which sentence explains what one verb contributes?",
                        ["Where A shapes a way ahead, B feels time closing in.", "The speaker “folded the map” as if shaping a route.", "The verb “locked” suggests a barrier closing.", "The door offers a possibility, although no escape is shown."], 2,
                        "The verb’s meaning supports an interpretation of constraint. The verb “locked” suggests a barrier closing."),
                    new("Which sentence acknowledges what the text leaves unresolved?",
                        ["The speaker “folded the map” as if shaping a route.", "The verb “locked” suggests a barrier closing.", "The door offers a possibility, although no escape is shown.", "Where A shapes a way ahead, B feels time closing in."], 2,
                        "The qualification separates possible escape from an event actually described. The door offers a possibility, although no escape is shown."),
                    new("Which line returns the paragraph to its shared comparative focus?",
                        ["The verb “locked” suggests a barrier closing.", "The door offers a possibility, although no escape is shown.", "Where A shapes a way ahead, B feels time closing in.", "The speaker “folded the map” as if shaping a route."], 2,
                        "The link relates the two speakers through contrasting degrees of agency. Where A shapes a way ahead, B feels time closing in."),
                    new("Which sentence is the most defensible conclusion?",
                        ["Neither speaker notices time.", "All travel poems share one meaning.", "The images suggest different relationships to departure.", "Both travellers definitely escape."], 2,
                        "The conclusion follows the textual comparison without inventing events.")
                ])
        ]);
}
