namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 7, Code: "Y7-E3",
        Title: "Narrative viewpoint", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Identify who can know what in a story",
                SpecRef: "ExaLearn · Year 7 English · Reading and writing choices",
                ConceptSummary: "The narrator is the voice telling a story. First person can bring us close to one character’s experience. Third person can still restrict what readers know. Look for whose thoughts are directly given and which details have to be inferred. Four original readings of a delayed train show different viewpoints. Read what each narrator can see or know, and decide how that access changes a reader’s understanding of the scene.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Reading and writing choices. Separate what the narration states from what the reader infers.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">First person</text>
                    <text x="178" y="81" fill="#182845" font-size="13">I counted the seconds and hid my ticket.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Close third person</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Mara wondered whether the guard had</text>
                    <text x="178" y="132" fill="#182845" font-size="13">noticed her.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">External</text>
                    <text x="14" y="183" fill="#182845" font-size="13">observation</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Mara folded the ticket twice and looked</text>
                    <text x="178" y="183" fill="#182845" font-size="13">away.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Multiple minds</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Mara feared discovery, but the guard</text>
                    <text x="178" y="234" fill="#182845" font-size="13">hoped she would ask for help.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Separate what the narration states from what the reader infers.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Separate what the narration states from what the reader infers.",
                KeyRuleNote: "Four original readings of a delayed train show different viewpoints. Read what each narrator can see or know, and decide how that access changes a reader’s understanding of the scene.",
                ExamplePrompt: "Four original readings of a delayed train show different viewpoints. Read what each narrator can see or know, and decide how that access changes a reader’s understanding of the scene.",
                Steps:
                [
                    new("First person", "I counted the seconds and hid my ticket. The pronoun I identifies a narrator who is part of the scene."),
                    new("Close third person", "Mara wondered whether the guard had noticed her. The narrator has access to Mara’s private uncertainty."),
                    new("External observation", "Mara folded the ticket twice and looked away. Folding and looking away are observable, while motives remain inferred."),
                    new("Multiple minds", "Mara feared discovery, but the guard hoped she would ask for help. The narrator reports private feelings belonging to both characters.")
                ],
                CommonPitfall: "Third person alone does not establish that a narrator knows everyone’s thoughts.",
                Questions:
                [
                    new("Which viewpoint places the narrator inside the action using I?",
                        ["First person", "Close third person", "External observation", "Multiple minds"], 0,
                        "The pronoun I identifies a narrator who is part of the scene."),
                    new("Which viewpoint gives one named character’s unspoken question?",
                        ["Close third person", "External observation", "Multiple minds", "First person"], 0,
                        "The narrator has access to Mara’s private uncertainty."),
                    new("Which mode reports visible behaviour without explaining thoughts?",
                        ["External observation", "Multiple minds", "First person", "Close third person"], 0,
                        "Folding and looking away are observable, while motives remain inferred."),
                    new("Which viewpoint directly reveals the feelings of two people?",
                        ["Multiple minds", "First person", "Close third person", "External observation"], 0,
                        "The narrator reports private feelings belonging to both characters."),
                    new("Is the narrator necessarily the author?",
                        ["No, the voice can be a fictional construction", "Always", "Only in first person", "Only in third person"], 0,
                        "Authors can invent a voice whose beliefs differ from their own."),
                    new("Which line gives a participant’s own account of waiting?",
                        ["Mara wondered whether the guard had noticed her.", "Mara folded the ticket twice and looked away.", "Mara feared discovery, but the guard hoped she would ask for help.", "I counted the seconds and hid my ticket."], 3,
                        "The pronoun I identifies a narrator who is part of the scene. I counted the seconds and hid my ticket."),
                    new("Which line enters Mara’s mind while still calling her by name?",
                        ["Mara folded the ticket twice and looked away.", "Mara feared discovery, but the guard hoped she would ask for help.", "I counted the seconds and hid my ticket.", "Mara wondered whether the guard had noticed her."], 3,
                        "The narrator has access to Mara’s private uncertainty. Mara wondered whether the guard had noticed her."),
                    new("Which line could be recorded by a silent camera?",
                        ["Mara feared discovery, but the guard hoped she would ask for help.", "I counted the seconds and hid my ticket.", "Mara wondered whether the guard had noticed her.", "Mara folded the ticket twice and looked away."], 3,
                        "Folding and looking away are observable, while motives remain inferred. Mara folded the ticket twice and looked away."),
                    new("Which line gives readers knowledge neither character necessarily shares?",
                        ["I counted the seconds and hid my ticket.", "Mara wondered whether the guard had noticed her.", "Mara folded the ticket twice and looked away.", "Mara feared discovery, but the guard hoped she would ask for help."], 3,
                        "The narrator reports private feelings belonging to both characters. Mara feared discovery, but the guard hoped she would ask for help."),
                    new("Which claim is strongest about a character folding a ticket?",
                        ["It proves guilt", "It proves dishonesty", "It reveals the guard’s thoughts", "It may suggest nervousness in context"], 3,
                        "A physical detail can support a reading without proving a private motive.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Test a narrator’s reliability",
                SpecRef: "ExaLearn · Year 7 English · Evidence and reasoning",
                ConceptSummary: "A narrator can sincerely describe an experience and still misunderstand it. Distinguish a direct observation from an inference, identify contradictions and consider whether later details change what an earlier claim means. Explain how certain an interpretation can be. In an original mystery a pupil claims a stage light vanished. Read the four kinds of clue before deciding how much of the pupil’s explanation to trust.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Separate what the narrator saw from what they concluded.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Observed detail</text>
                    <text x="178" y="81" fill="#182845" font-size="13">I saw an empty hook above the stage.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Inference</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Someone must have stolen the light.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Contradiction</text>
                    <text x="178" y="149" fill="#182845" font-size="13">I said I never went backstage, then</text>
                    <text x="178" y="166" fill="#182845" font-size="13">described touching the hook.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Alternative</text>
                    <text x="14" y="217" fill="#182845" font-size="13">explanation</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The caretaker’s note says the light was</text>
                    <text x="178" y="217" fill="#182845" font-size="13">moved for repair.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Separate what the narrator saw from what they concluded.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Separate what the narrator saw from what they concluded.",
                KeyRuleNote: "In an original mystery a pupil claims a stage light vanished. Read the four kinds of clue before deciding how much of the pupil’s explanation to trust.",
                ExamplePrompt: "In an original mystery a pupil claims a stage light vanished. Read the four kinds of clue before deciding how much of the pupil’s explanation to trust.",
                Steps:
                [
                    new("Observed detail", "I saw an empty hook above the stage. The empty hook is an observable detail in the account."),
                    new("Inference", "Someone must have stolen the light. The cause of the absence has been inferred rather than witnessed."),
                    new("Contradiction", "I said I never went backstage, then described touching the hook. Touching the backstage hook conflicts with the claimed absence."),
                    new("Alternative explanation", "The caretaker’s note says the light was moved for repair. A move for repair could also explain why the hook was empty.")
                ],
                CommonPitfall: "A first-person voice is not automatically inaccurate.",
                Questions:
                [
                    new("Which kind of clue reports something directly visible?",
                        ["Inference", "Contradiction", "Alternative explanation", "Observed detail"], 3,
                        "The empty hook is an observable detail in the account."),
                    new("Which kind of statement jumps from absence to a proposed cause?",
                        ["Contradiction", "Alternative explanation", "Observed detail", "Inference"], 3,
                        "The cause of the absence has been inferred rather than witnessed."),
                    new("Which feature undermines confidence in two statements taken together?",
                        ["Alternative explanation", "Observed detail", "Inference", "Contradiction"], 3,
                        "Touching the backstage hook conflicts with the claimed absence."),
                    new("Which clue offers a different account of the missing item?",
                        ["Observed detail", "Inference", "Contradiction", "Alternative explanation"], 3,
                        "A move for repair could also explain why the hook was empty."),
                    new("Which wording recognises uncertainty?",
                        ["The narrator must be lying.", "All notes are always true.", "No detail matters.", "The missing light may have been moved."], 3,
                        "May marks an interpretation as possible rather than proven."),
                    new("Which line supplies a sight rather than an explanation?",
                        ["I said I never went backstage, then described touching the hook.", "The caretaker’s note says the light was moved for repair.", "I saw an empty hook above the stage.", "Someone must have stolen the light."], 2,
                        "The empty hook is an observable detail in the account. I saw an empty hook above the stage."),
                    new("Which line makes a claim beyond what the narrator saw?",
                        ["The caretaker’s note says the light was moved for repair.", "I saw an empty hook above the stage.", "Someone must have stolen the light.", "I said I never went backstage, then described touching the hook."], 2,
                        "The cause of the absence has been inferred rather than witnessed. Someone must have stolen the light."),
                    new("Which example gives incompatible accounts of the narrator’s access?",
                        ["I saw an empty hook above the stage.", "Someone must have stolen the light.", "I said I never went backstage, then described touching the hook.", "The caretaker’s note says the light was moved for repair."], 2,
                        "Touching the backstage hook conflicts with the claimed absence. I said I never went backstage, then described touching the hook."),
                    new("Which detail challenges the theft theory without denying the empty hook?",
                        ["Someone must have stolen the light.", "I said I never went backstage, then described touching the hook.", "The caretaker’s note says the light was moved for repair.", "I saw an empty hook above the stage."], 2,
                        "A move for repair could also explain why the hook was empty. The caretaker’s note says the light was moved for repair."),
                    new("What would best support the repair explanation?",
                        ["A different empty room", "The colour of the curtain", "A dated repair record for that light", "A louder rumour"], 2,
                        "An independent record can connect the item to the proposed repair.")
                ])
        ]);
}
