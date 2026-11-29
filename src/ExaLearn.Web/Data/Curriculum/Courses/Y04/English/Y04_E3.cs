namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 4, Code: "Y4-E3",
        Title: "Punctuating speech", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Separate a speaker’s words from the reporting clause",
                SpecRef: "ExaLearn · Year 4 English · Reading and writing choices",
                ConceptSummary: "In direct speech the inverted commas enclose the words a character actually says. A reporting clause tells us who spoke. A question mark or exclamation mark can belong inside the speech if it is part of what the character says. Read the school-play lines and locate the voice. Look for the spoken words first, then decide what the reporting clause contributes and which punctuation belongs inside the inverted commas.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Reading and writing choices. Quote the speech exactly and punctuate the reporting clause separately.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Statement</text>
                    <text x="178" y="81" fill="#182845" font-size="13">“It is ready,” said Noor.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Question</text>
                    <text x="178" y="115" fill="#182845" font-size="13">“Is it ready?” asked Noor.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Exclamation</text>
                    <text x="178" y="149" fill="#182845" font-size="13">“What a surprise!” cried Noor.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Indirect report</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Noor said that it was ready.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Quote the speech exactly and punctuate the reporting clause separately.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Quote the speech exactly and punctuate the reporting clause separately.",
                KeyRuleNote: "Read the school-play lines and locate the voice. Look for the spoken words first, then decide what the reporting clause contributes and which punctuation belongs inside the inverted commas.",
                ExamplePrompt: "Read the school-play lines and locate the voice. Look for the spoken words first, then decide what the reporting clause contributes and which punctuation belongs inside the inverted commas.",
                Steps:
                [
                    new("Statement", "“It is ready,” said Noor. The speaker gives information and the following clause names Noor."),
                    new("Question", "“Is it ready?” asked Noor. The question mark belongs to the spoken question."),
                    new("Exclamation", "“What a surprise!” cried Noor. The punctuation shows the force of the words Noor actually says."),
                    new("Indirect report", "Noor said that it was ready. Indirect speech reports the message in the narrator’s words.")
                ],
                CommonPitfall: "Putting the reporting clause inside inverted commas makes the character appear to say it.",
                Questions:
                [
                    new("Which form states that something is the case?",
                        ["Question", "Exclamation", "Indirect report", "Statement"], 3,
                        "The speaker gives information and the following clause names Noor."),
                    new("Which form asks for an answer?",
                        ["Exclamation", "Indirect report", "Statement", "Question"], 3,
                        "The question mark belongs to the spoken question."),
                    new("Which form conveys a sudden strong feeling?",
                        ["Indirect report", "Statement", "Question", "Exclamation"], 3,
                        "The punctuation shows the force of the words Noor actually says."),
                    new("Which form retells the message without quoting exact words?",
                        ["Statement", "Question", "Exclamation", "Indirect report"], 3,
                        "Indirect speech reports the message in the narrator’s words."),
                    new("What should begin when the speaker changes in a dialogue?",
                        ["A new chapter", "A new title", "A new tense every time", "A new paragraph"], 3,
                        "Starting a new paragraph helps readers follow the change of speaker."),
                    new("Which line gives information and then identifies its speaker?",
                        ["“What a surprise!” cried Noor.", "Noor said that it was ready.", "“It is ready,” said Noor.", "“Is it ready?” asked Noor."], 2,
                        "The speaker gives information and the following clause names Noor. “It is ready,” said Noor."),
                    new("Which line needs its question mark inside the closing inverted comma?",
                        ["Noor said that it was ready.", "“It is ready,” said Noor.", "“Is it ready?” asked Noor.", "“What a surprise!” cried Noor."], 2,
                        "The question mark belongs to the spoken question. “Is it ready?” asked Noor."),
                    new("Which line uses an exclamation mark to express surprise?",
                        ["“It is ready,” said Noor.", "“Is it ready?” asked Noor.", "“What a surprise!” cried Noor.", "Noor said that it was ready."], 2,
                        "The punctuation shows the force of the words Noor actually says. “What a surprise!” cried Noor."),
                    new("Which sentence can correctly appear without inverted commas?",
                        ["“Is it ready?” asked Noor.", "“What a surprise!” cried Noor.", "Noor said that it was ready.", "“It is ready,” said Noor."], 2,
                        "Indirect speech reports the message in the narrator’s words. Noor said that it was ready."),
                    new("Which words are a reporting clause?",
                        ["“When?”", "“At noon.”", "whispered the guard", "“Open the gate!”"], 2,
                        "The clause tells who spoke and how the words were delivered.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Make a dialogue easy to follow",
                SpecRef: "ExaLearn · Year 4 English · Evidence and reasoning",
                ConceptSummary: "A reader needs to know where a new speaker begins. Paragraph breaks, reporting clauses and nearby actions can identify speakers without labelling every line in exactly the same way. The choice depends on who is present and how easily the reader can follow the exchange. Edit a conversation between two actors backstage. Select the smallest change that resolves each difficulty.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Give each speaker a clear place in the exchange.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">New speaker</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Start a fresh paragraph when Tom</text>
                    <text x="178" y="98" fill="#182845" font-size="13">replies.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Unclear speaker</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Add “said Priya” when a third actor</text>
                    <text x="178" y="149" fill="#182845" font-size="13">interrupts.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Speaking quietly</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Use “whispered” when a secret is passed</text>
                    <text x="178" y="200" fill="#182845" font-size="13">backstage.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Action before</text>
                    <text x="14" y="251" fill="#182845" font-size="13">speech</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Tom lifted the curtain. “Look!”</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Give each speaker a clear place in the exchange.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Give each speaker a clear place in the exchange.",
                KeyRuleNote: "Edit a conversation between two actors backstage. Select the smallest change that resolves each difficulty.",
                ExamplePrompt: "Edit a conversation between two actors backstage. Select the smallest change that resolves each difficulty.",
                Steps:
                [
                    new("New speaker", "Start a fresh paragraph when Tom replies. A paragraph break visually signals the change of speaker."),
                    new("Unclear speaker", "Add “said Priya” when a third actor interrupts. A reporting clause directly identifies the source of the words."),
                    new("Speaking quietly", "Use “whispered” when a secret is passed backstage. The reporting verb gives information about the delivery."),
                    new("Action before speech", "Tom lifted the curtain. “Look!”. The action puts Tom in focus immediately before the utterance.")
                ],
                CommonPitfall: "A paragraph break can show a change of speaker but cannot always identify an unexpected third voice.",
                Questions:
                [
                    new("Which edit separates the voices in a long block of dialogue?",
                        ["Speaking quietly", "Action before speech", "New speaker", "Unclear speaker"], 2,
                        "A paragraph break visually signals the change of speaker."),
                    new("Which problem is solved by naming someone who has just entered?",
                        ["Action before speech", "New speaker", "Unclear speaker", "Speaking quietly"], 2,
                        "A reporting clause directly identifies the source of the words."),
                    new("Which choice clarifies how the words sound?",
                        ["New speaker", "Unclear speaker", "Speaking quietly", "Action before speech"], 2,
                        "The reporting verb gives information about the delivery."),
                    new("Which device suggests who speaks through a neighbouring action?",
                        ["Unclear speaker", "Speaking quietly", "Action before speech", "New speaker"], 2,
                        "The action puts Tom in focus immediately before the utterance."),
                    new("Which mark ends the spoken question “Where are you”?",
                        ["An apostrophe in Where", "No punctuation", "A question mark inside the inverted commas", "A comma after the final paragraph"], 2,
                        "The punctuation belongs to the question actually spoken."),
                    new("Which action marks a switch from Noor’s words to Tom’s words?",
                        ["Tom lifted the curtain. “Look!”", "Start a fresh paragraph when Tom replies.", "Add “said Priya” when a third actor interrupts.", "Use “whispered” when a secret is passed backstage."], 1,
                        "A paragraph break visually signals the change of speaker. Start a fresh paragraph when Tom replies."),
                    new("Which edit identifies an unexpected third voice?",
                        ["Start a fresh paragraph when Tom replies.", "Add “said Priya” when a third actor interrupts.", "Use “whispered” when a secret is passed backstage.", "Tom lifted the curtain. “Look!”"], 1,
                        "A reporting clause directly identifies the source of the words. Add “said Priya” when a third actor interrupts."),
                    new("Which edit conveys a low voice rather than loud speech?",
                        ["Add “said Priya” when a third actor interrupts.", "Use “whispered” when a secret is passed backstage.", "Tom lifted the curtain. “Look!”", "Start a fresh paragraph when Tom replies."], 1,
                        "The reporting verb gives information about the delivery. Use “whispered” when a secret is passed backstage."),
                    new("Which example links an action and an utterance in the same paragraph?",
                        ["Use “whispered” when a secret is passed backstage.", "Tom lifted the curtain. “Look!”", "Start a fresh paragraph when Tom replies.", "Add “said Priya” when a third actor interrupts."], 1,
                        "The action puts Tom in focus immediately before the utterance. Tom lifted the curtain. “Look!”."),
                    new("Why read dialogue aloud when editing?",
                        ["To change every statement to a question", "To check whose turn it is and how it sounds", "To guarantee spelling is correct", "To remove all reporting verbs"], 1,
                        "Reading the exchange aloud can reveal a confusing speaker change.")
                ])
        ]);
}
