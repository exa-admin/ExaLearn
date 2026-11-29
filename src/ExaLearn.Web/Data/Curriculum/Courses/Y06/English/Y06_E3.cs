namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 6, Code: "Y6-E3",
        Title: "Editing for precision", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Distinguish possibility, certainty and obligation",
                SpecRef: "ExaLearn · Year 6 English · Reading and writing choices",
                ConceptSummary: "Modal verbs change how strongly a statement is made. A writer can discuss what might happen, advise what someone should do or specify what they must do. Replacing one small verb can change the effect of an entire notice. Read the imagined notices for a school trip. Decide whether each gives permission, predicts a possibility, offers advice or sets a requirement. Explain which word led you to that reading.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Reading and writing choices. Read the modal verb in its sentence and identify the strength of the claim.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Possibility</text>
                    <text x="178" y="81" fill="#182845" font-size="13">It might rain at the summit.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Advice</text>
                    <text x="178" y="115" fill="#182845" font-size="13">You should bring a spare layer.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Requirement</text>
                    <text x="178" y="149" fill="#182845" font-size="13">You must stay with the group.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Permission</text>
                    <text x="178" y="183" fill="#182845" font-size="13">You may use the picnic shelter.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Read the modal verb in its sentence and identify the strength of the claim.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Read the modal verb in its sentence and identify the strength of the claim.",
                KeyRuleNote: "Read the imagined notices for a school trip. Decide whether each gives permission, predicts a possibility, offers advice or sets a requirement. Explain which word led you to that reading.",
                ExamplePrompt: "Read the imagined notices for a school trip. Decide whether each gives permission, predicts a possibility, offers advice or sets a requirement. Explain which word led you to that reading.",
                Steps:
                [
                    new("Possibility", "It might rain at the summit. Might leaves open whether rain will actually arrive."),
                    new("Advice", "You should bring a spare layer. Should recommends an action without stating it as a rule here."),
                    new("Requirement", "You must stay with the group. Must expresses an obligation in this instruction."),
                    new("Permission", "You may use the picnic shelter. May gives permission to use the shelter in this context.")
                ],
                CommonPitfall: "A modal verb can have different meanings in different contexts.",
                Questions:
                [
                    new("Which meaning suits an uncertain forecast?",
                        ["Permission", "Possibility", "Advice", "Requirement"], 1,
                        "Might leaves open whether rain will actually arrive."),
                    new("Which meaning recommends a helpful choice?",
                        ["Possibility", "Advice", "Requirement", "Permission"], 1,
                        "Should recommends an action without stating it as a rule here."),
                    new("Which meaning establishes a rule pupils are obliged to follow?",
                        ["Advice", "Requirement", "Permission", "Possibility"], 1,
                        "Must expresses an obligation in this instruction."),
                    new("Which meaning grants the reader a choice?",
                        ["Requirement", "Permission", "Possibility", "Advice"], 1,
                        "May gives permission to use the shelter in this context."),
                    new("Which replacement weakens “It will snow”?",
                        ["Snow is frozen water.", "It might snow.", "It certainly will snow.", "It has snowed."], 1,
                        "Might presents snow as possible instead of a firm prediction."),
                    new("Which line predicts an event without committing to it?",
                        ["It might rain at the summit.", "You should bring a spare layer.", "You must stay with the group.", "You may use the picnic shelter."], 0,
                        "Might leaves open whether rain will actually arrive. It might rain at the summit."),
                    new("Which line suggests a sensible precaution?",
                        ["You should bring a spare layer.", "You must stay with the group.", "You may use the picnic shelter.", "It might rain at the summit."], 0,
                        "Should recommends an action without stating it as a rule here. You should bring a spare layer."),
                    new("Which line makes staying together compulsory?",
                        ["You must stay with the group.", "You may use the picnic shelter.", "It might rain at the summit.", "You should bring a spare layer."], 0,
                        "Must expresses an obligation in this instruction. You must stay with the group."),
                    new("Which notice allows an action rather than predicting the weather?",
                        ["You may use the picnic shelter.", "It might rain at the summit.", "You should bring a spare layer.", "You must stay with the group."], 0,
                        "May gives permission to use the shelter in this context. You may use the picnic shelter."),
                    new("Why read the whole sentence when interpreting may?",
                        ["It can signal either permission or possibility", "It is always a command", "It never describes weather", "It always names a month"], 0,
                        "The surrounding clause tells us which meaning is intended.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Edit a notice for its audience",
                SpecRef: "ExaLearn · Year 6 English · Evidence and reasoning",
                ConceptSummary: "A notice needs to communicate both its purpose and the degree of choice a reader has. An invitation, a warning, a recommendation and a firm instruction call for different wording. Decide what the reader should understand or do before choosing a sentence. A school is revising its visitor information. Match the wording to the job it needs to do, paying attention to politeness as well as strength.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Choose register and strength to fit the intended action.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Invitation</text>
                    <text x="178" y="81" fill="#182845" font-size="13">You are welcome to join the tour.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Warning</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The path may be slippery after rain.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Recommendation</text>
                    <text x="178" y="149" fill="#182845" font-size="13">We recommend carrying a water bottle.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Instruction</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Please sign in before entering.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Choose register and strength to fit the intended action.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Choose register and strength to fit the intended action.",
                KeyRuleNote: "A school is revising its visitor information. Match the wording to the job it needs to do, paying attention to politeness as well as strength.",
                ExamplePrompt: "A school is revising its visitor information. Match the wording to the job it needs to do, paying attention to politeness as well as strength.",
                Steps:
                [
                    new("Invitation", "You are welcome to join the tour. Welcome makes the opportunity open to the reader."),
                    new("Warning", "The path may be slippery after rain. The sentence identifies a condition that could affect safety."),
                    new("Recommendation", "We recommend carrying a water bottle. Recommend suggests a helpful action without making it compulsory."),
                    new("Instruction", "Please sign in before entering. Please gives a polite tone while the imperative directs action.")
                ],
                CommonPitfall: "A polite request can still communicate a necessary rule.",
                Questions:
                [
                    new("Which purpose encourages voluntary participation?",
                        ["Invitation", "Warning", "Recommendation", "Instruction"], 0,
                        "Welcome makes the opportunity open to the reader."),
                    new("Which purpose alerts readers to a possible hazard?",
                        ["Warning", "Recommendation", "Instruction", "Invitation"], 0,
                        "The sentence identifies a condition that could affect safety."),
                    new("Which purpose offers practical advice?",
                        ["Recommendation", "Instruction", "Invitation", "Warning"], 0,
                        "Recommend suggests a helpful action without making it compulsory."),
                    new("Which purpose tells visitors a required next step?",
                        ["Instruction", "Invitation", "Warning", "Recommendation"], 0,
                        "Please gives a polite tone while the imperative directs action."),
                    new("Which wording suits a formal notice?",
                        ["Visitors are asked to keep the gate clear.", "Oi, shift it!", "Gate stuff happens.", "Whatever, go in."], 0,
                        "The wording identifies the audience and states the request in an appropriate register."),
                    new("Which sentence offers an activity without requiring it?",
                        ["The path may be slippery after rain.", "We recommend carrying a water bottle.", "Please sign in before entering.", "You are welcome to join the tour."], 3,
                        "Welcome makes the opportunity open to the reader. You are welcome to join the tour."),
                    new("Which wording helps visitors anticipate a risk?",
                        ["We recommend carrying a water bottle.", "Please sign in before entering.", "You are welcome to join the tour.", "The path may be slippery after rain."], 3,
                        "The sentence identifies a condition that could affect safety. The path may be slippery after rain."),
                    new("Which sentence presents a sensible choice as advice?",
                        ["Please sign in before entering.", "You are welcome to join the tour.", "The path may be slippery after rain.", "We recommend carrying a water bottle."], 3,
                        "Recommend suggests a helpful action without making it compulsory. We recommend carrying a water bottle."),
                    new("Which wording states the entry procedure politely?",
                        ["You are welcome to join the tour.", "The path may be slippery after rain.", "We recommend carrying a water bottle.", "Please sign in before entering."], 3,
                        "Please gives a polite tone while the imperative directs action. Please sign in before entering."),
                    new("Why avoid “must” on an optional tour?",
                        ["It is never grammatical", "It means yesterday", "It makes every sentence informal", "It would imply a requirement"], 3,
                        "The strength of the modal should agree with the actual level of choice.")
                ])
        ]);
}
