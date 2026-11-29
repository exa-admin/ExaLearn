namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 6, Code: "Y6-H2",
        Title: "Civilian Britain in wartime", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Compare accounts of evacuation",
                SpecRef: "ExaLearn · Year 6 History · Historical enquiry",
                ConceptSummary: "Evacuation moved many children from places considered at risk to other areas during the Second World War. Experiences differed. A historian can investigate both government intentions and personal experiences by asking who produced each source and why. A museum gathers four types of evidence about evacuation. These classroom descriptions illustrate source types. Decide which question each can answer most directly.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Connect provenance and purpose to the claim being made.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Government</text>
                    <text x="14" y="98" fill="#182845" font-size="13">guidance</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A leaflet instructs families how to</text>
                    <text x="178" y="98" fill="#182845" font-size="13">prepare a child’s luggage.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Personal letter</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A child writes home that the first night</text>
                    <text x="178" y="149" fill="#182845" font-size="13">felt lonely.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Official list</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A local register lists arrivals and</text>
                    <text x="178" y="200" fill="#182845" font-size="13">their assigned addresses.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Later memory</text>
                    <text x="178" y="234" fill="#182845" font-size="13">An adult recalls evacuation many decades</text>
                    <text x="178" y="251" fill="#182845" font-size="13">afterwards.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Connect provenance and purpose to the claim being made.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Connect provenance and purpose to the claim being made.",
                KeyRuleNote: "A museum gathers four types of evidence about evacuation. These classroom descriptions illustrate source types. Decide which question each can answer most directly.",
                ExamplePrompt: "A museum gathers four types of evidence about evacuation. These classroom descriptions illustrate source types. Decide which question each can answer most directly.",
                Steps:
                [
                    new("Government guidance", "A leaflet instructs families how to prepare a child’s luggage. Instructions show intended behaviour even if practice varied."),
                    new("Personal letter", "A child writes home that the first night felt lonely. A private letter can capture an individual response at the time of writing."),
                    new("Official list", "A local register lists arrivals and their assigned addresses. A register was designed to record administrative details of arrivals."),
                    new("Later memory", "An adult recalls evacuation many decades afterwards. Retrospective testimony can add reflection while memory may change.")
                ],
                CommonPitfall: "Official instructions tell us what was requested, not automatically what occurred.",
                Questions:
                [
                    new("Which source type explains what officials wanted families to do?",
                        ["Later memory", "Government guidance", "Personal letter", "Official list"], 1,
                        "Instructions show intended behaviour even if practice varied."),
                    new("Which source records a child’s feelings close to the event?",
                        ["Government guidance", "Personal letter", "Official list", "Later memory"], 1,
                        "A private letter can capture an individual response at the time of writing."),
                    new("Which source could help count arrivals in a particular place?",
                        ["Personal letter", "Official list", "Later memory", "Government guidance"], 1,
                        "A register was designed to record administrative details of arrivals."),
                    new("Which source was produced long after the childhood experience?",
                        ["Official list", "Later memory", "Government guidance", "Personal letter"], 1,
                        "Retrospective testimony can add reflection while memory may change."),
                    new("Can one unhappy letter show every evacuee was unhappy?",
                        ["Only if it is short", "No, it describes one experience", "Yes, letters always represent everyone", "Yes, if it is old"], 1,
                        "Experiences varied and a wider collection is needed for broader claims."),
                    new("Which item best supports a claim about official instructions?",
                        ["A leaflet instructs families how to prepare a child’s luggage.", "A child writes home that the first night felt lonely.", "A local register lists arrivals and their assigned addresses.", "An adult recalls evacuation many decades afterwards."], 0,
                        "Instructions show intended behaviour even if practice varied. A leaflet instructs families how to prepare a child’s luggage."),
                    new("Which item can support a claim about one particular child’s feelings?",
                        ["A child writes home that the first night felt lonely.", "A local register lists arrivals and their assigned addresses.", "An adult recalls evacuation many decades afterwards.", "A leaflet instructs families how to prepare a child’s luggage."], 0,
                        "A private letter can capture an individual response at the time of writing. A child writes home that the first night felt lonely."),
                    new("Which item can link a named arrival to an address?",
                        ["A local register lists arrivals and their assigned addresses.", "An adult recalls evacuation many decades afterwards.", "A leaflet instructs families how to prepare a child’s luggage.", "A child writes home that the first night felt lonely."], 0,
                        "A register was designed to record administrative details of arrivals. A local register lists arrivals and their assigned addresses."),
                    new("Which item can reveal how an evacuee later interpreted the event?",
                        ["An adult recalls evacuation many decades afterwards.", "A leaflet instructs families how to prepare a child’s luggage.", "A child writes home that the first night felt lonely.", "A local register lists arrivals and their assigned addresses."], 0,
                        "Retrospective testimony can add reflection while memory may change. An adult recalls evacuation many decades afterwards."),
                    new("Why compare the leaflet with letters?",
                        ["To compare intended arrangements with lived experience", "To make the leaflet personal", "To remove all disagreement", "To find identical handwriting"], 0,
                        "A difference between plans and experience can be historically informative.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Build a local evacuation enquiry",
                SpecRef: "ExaLearn · Year 6 History · Evidence and reasoning",
                ConceptSummary: "A historian can combine different records to investigate one local question. Start with a question small enough to answer, choose records that fit it and consider which people might be missing. Distinguish official arrangements from what individuals experienced. A fictional town archive holds a departure register, a public notice, a child’s letter and an interview recorded decades later. Match each source to a question it can help answer.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Choose a source that can actually address the question you ask.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Register</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A dated list records names on one</text>
                    <text x="178" y="98" fill="#182845" font-size="13">departing train.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Public notice</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A poster tells families which belongings</text>
                    <text x="178" y="149" fill="#182845" font-size="13">to pack.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Personal letter</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A child describes the first night in a</text>
                    <text x="178" y="200" fill="#182845" font-size="13">host household.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Later interview</text>
                    <text x="178" y="234" fill="#182845" font-size="13">An adult recalls being evacuated as a</text>
                    <text x="178" y="251" fill="#182845" font-size="13">child.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Choose a source that can actually address the question you ask.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Choose a source that can actually address the question you ask.",
                KeyRuleNote: "A fictional town archive holds a departure register, a public notice, a child’s letter and an interview recorded decades later. Match each source to a question it can help answer.",
                ExamplePrompt: "A fictional town archive holds a departure register, a public notice, a child’s letter and an interview recorded decades later. Match each source to a question it can help answer.",
                Steps:
                [
                    new("Register", "A dated list records names on one departing train. The register identifies people recorded on a particular journey."),
                    new("Public notice", "A poster tells families which belongings to pack. Public notices communicate instructions to their intended audience."),
                    new("Personal letter", "A child describes the first night in a host household. A letter can preserve a particular writer’s experience and feelings."),
                    new("Later interview", "An adult recalls being evacuated as a child. An interview can offer reflection shaped by the passage of time.")
                ],
                CommonPitfall: "A public instruction shows what organisers wanted people to do but cannot prove everyone followed it.",
                Questions:
                [
                    new("You need to check whether a named child was on that list. Which source fits?",
                        ["Register", "Public notice", "Personal letter", "Later interview"], 0,
                        "The register identifies people recorded on a particular journey."),
                    new("You want to reconstruct official instructions. Which source fits?",
                        ["Public notice", "Personal letter", "Later interview", "Register"], 0,
                        "Public notices communicate instructions to their intended audience."),
                    new("You want an account written close to one child’s arrival. Which source fits?",
                        ["Personal letter", "Later interview", "Register", "Public notice"], 0,
                        "A letter can preserve a particular writer’s experience and feelings."),
                    new("You want to study how an experience was remembered later. Which source fits?",
                        ["Later interview", "Register", "Public notice", "Personal letter"], 0,
                        "An interview can offer reflection shaped by the passage of time."),
                    new("Which question can the fictional register answer most directly?",
                        ["Who was recorded on that departure?", "How did every child feel?", "Did all parents agree?", "Which meals were served later?"], 0,
                        "A list of names supports a claim about recorded passengers."),
                    new("Which case note could establish a recorded departure?",
                        ["A poster tells families which belongings to pack.", "A child describes the first night in a host household.", "An adult recalls being evacuated as a child.", "A dated list records names on one departing train."], 3,
                        "The register identifies people recorded on a particular journey. A dated list records names on one departing train."),
                    new("Which case note records what organisers asked families to bring?",
                        ["A child describes the first night in a host household.", "An adult recalls being evacuated as a child.", "A dated list records names on one departing train.", "A poster tells families which belongings to pack."], 3,
                        "Public notices communicate instructions to their intended audience. A poster tells families which belongings to pack."),
                    new("Which case note offers a contemporary individual viewpoint?",
                        ["An adult recalls being evacuated as a child.", "A dated list records names on one departing train.", "A poster tells families which belongings to pack.", "A child describes the first night in a host household."], 3,
                        "A letter can preserve a particular writer’s experience and feelings. A child describes the first night in a host household."),
                    new("Which case note adds a retrospective account?",
                        ["A dated list records names on one departing train.", "A poster tells families which belongings to pack.", "A child describes the first night in a host household.", "An adult recalls being evacuated as a child."], 3,
                        "An interview can offer reflection shaped by the passage of time. An adult recalls being evacuated as a child."),
                    new("What would strengthen a claim about varied experiences?",
                        ["One notice repeated twice", "A single train time", "One imagined quotation", "Accounts from several children in different placements"], 3,
                        "Several independent experiences allow comparison and reveal variation.")
                ])
        ]);
}
