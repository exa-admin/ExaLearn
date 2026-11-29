namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 7, Code: "Y7-H2",
        Title: "Power after the Norman Conquest", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Explain how conquest became control",
                SpecRef: "ExaLearn · Year 7 History · Historical enquiry",
                ConceptSummary: "Winning a battle and governing a kingdom are different problems. A ruler needed to hold territory, reward supporters, gather resources and present rule as legitimate. Different forms of evidence reveal how those tasks were attempted after 1066. Classify four ways Norman rulers exercised power in England. For each, identify the political problem being addressed and the evidence that could support that explanation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Connect each measure to the problem of governing a conquered kingdom.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Military presence</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A garrison occupies a castle overlooking</text>
                    <text x="178" y="98" fill="#182845" font-size="13">a crossing.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Land</text>
                    <text x="14" y="149" fill="#182845" font-size="13">redistribution</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A supporter is granted an estate</text>
                    <text x="178" y="149" fill="#182845" font-size="13">previously held by someone else.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Information</text>
                    <text x="14" y="200" fill="#182845" font-size="13">gathering</text>
                    <text x="178" y="183" fill="#182845" font-size="13">An enquiry records who holds land and</text>
                    <text x="178" y="200" fill="#182845" font-size="13">what it is worth.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Legitimation</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A ceremony publicly presents the ruler</text>
                    <text x="178" y="251" fill="#182845" font-size="13">as a rightful king.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Connect each measure to the problem of governing a conquered kingdom.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Connect each measure to the problem of governing a conquered kingdom.",
                KeyRuleNote: "Classify four ways Norman rulers exercised power in England. For each, identify the political problem being addressed and the evidence that could support that explanation.",
                ExamplePrompt: "Classify four ways Norman rulers exercised power in England. For each, identify the political problem being addressed and the evidence that could support that explanation.",
                Steps:
                [
                    new("Military presence", "A garrison occupies a castle overlooking a crossing. A defended garrison could watch movement and project military power."),
                    new("Land redistribution", "A supporter is granted an estate previously held by someone else. A grant shifted control of land and could bind a beneficiary to the ruler."),
                    new("Information gathering", "An enquiry records who holds land and what it is worth. Recorded holdings gave rulers information useful for government and revenue."),
                    new("Legitimation", "A ceremony publicly presents the ruler as a rightful king. A public ceremony could communicate authority beyond the use of armed force.")
                ],
                CommonPitfall: "A list of policies needs an explanation of how each could increase control.",
                Questions:
                [
                    new("Which mechanism gave armed forces a local strongpoint?",
                        ["Military presence", "Land redistribution", "Information gathering", "Legitimation"], 0,
                        "A defended garrison could watch movement and project military power."),
                    new("Which mechanism rewarded followers with control of resources?",
                        ["Land redistribution", "Information gathering", "Legitimation", "Military presence"], 0,
                        "A grant shifted control of land and could bind a beneficiary to the ruler."),
                    new("Which mechanism helped a ruler assess resources?",
                        ["Information gathering", "Legitimation", "Military presence", "Land redistribution"], 0,
                        "Recorded holdings gave rulers information useful for government and revenue."),
                    new("Which mechanism concerns acceptance of a claim to rule?",
                        ["Legitimation", "Military presence", "Land redistribution", "Information gathering"], 0,
                        "A public ceremony could communicate authority beyond the use of armed force."),
                    new("Which explanation connects cause to effect?",
                        ["A castle let a garrison hold a strategic crossing", "Castles were castles", "Land was important", "Kings wore crowns"], 0,
                        "The explanation shows how a particular action increased control."),
                    new("Which example would best support an explanation about controlling a route?",
                        ["A supporter is granted an estate previously held by someone else.", "An enquiry records who holds land and what it is worth.", "A ceremony publicly presents the ruler as a rightful king.", "A garrison occupies a castle overlooking a crossing."], 3,
                        "A defended garrison could watch movement and project military power. A garrison occupies a castle overlooking a crossing."),
                    new("Which example would help explain a change in landholding?",
                        ["An enquiry records who holds land and what it is worth.", "A ceremony publicly presents the ruler as a rightful king.", "A garrison occupies a castle overlooking a crossing.", "A supporter is granted an estate previously held by someone else."], 3,
                        "A grant shifted control of land and could bind a beneficiary to the ruler. A supporter is granted an estate previously held by someone else."),
                    new("Which example most closely resembles the purpose of a land survey?",
                        ["A ceremony publicly presents the ruler as a rightful king.", "A garrison occupies a castle overlooking a crossing.", "A supporter is granted an estate previously held by someone else.", "An enquiry records who holds land and what it is worth."], 3,
                        "Recorded holdings gave rulers information useful for government and revenue. An enquiry records who holds land and what it is worth."),
                    new("Which example explains how kingship was presented to observers?",
                        ["A garrison occupies a castle overlooking a crossing.", "A supporter is granted an estate previously held by someone else.", "An enquiry records who holds land and what it is worth.", "A ceremony publicly presents the ruler as a rightful king."], 3,
                        "A public ceremony could communicate authority beyond the use of armed force. A ceremony publicly presents the ruler as a rightful king."),
                    new("What limits a claim based on a single castle?",
                        ["Stone never survives", "No one used castles", "Its location is irrelevant", "Its setting may differ from other regions"], 3,
                        "One site can illustrate a mechanism without establishing its national impact.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Distinguish evidence of control from claims to legitimacy",
                SpecRef: "ExaLearn · Year 7 History · Evidence and reasoning",
                ConceptSummary: "A ruler can control resources and also seek acceptance of the right to rule. These are related but different historical questions. Ask what a particular record actually shows, who produced it and what evidence could test how a claim was received. Consider constructed descriptions of a royal grant, a castle site, a coronation account and a report of local resistance after the Norman Conquest. Assess their different implications.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Distinguish the act, the intended message and evidence of its reception.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Landholding</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A grant names the lord receiving an</text>
                    <text x="178" y="98" fill="#182845" font-size="13">estate.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Physical control</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A castle overlooks a crossing on an</text>
                    <text x="178" y="149" fill="#182845" font-size="13">important route.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Legitimacy claim</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A coronation account presents the ruler</text>
                    <text x="178" y="200" fill="#182845" font-size="13">as rightful.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Contested</text>
                    <text x="14" y="251" fill="#182845" font-size="13">authority</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A report describes a community resisting</text>
                    <text x="178" y="251" fill="#182845" font-size="13">an order.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Distinguish the act, the intended message and evidence of its reception.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Distinguish the act, the intended message and evidence of its reception.",
                KeyRuleNote: "Consider constructed descriptions of a royal grant, a castle site, a coronation account and a report of local resistance after the Norman Conquest. Assess their different implications.",
                ExamplePrompt: "Consider constructed descriptions of a royal grant, a castle site, a coronation account and a report of local resistance after the Norman Conquest. Assess their different implications.",
                Steps:
                [
                    new("Landholding", "A grant names the lord receiving an estate. Grants provide evidence of formal changes in landholding."),
                    new("Physical control", "A castle overlooks a crossing on an important route. A strongpoint at a route can support the exercise of power."),
                    new("Legitimacy claim", "A coronation account presents the ruler as rightful. Ceremonies and their accounts can advance claims to rightful rule."),
                    new("Contested authority", "A report describes a community resisting an order. Recorded resistance can challenge a claim of universal acceptance.")
                ],
                CommonPitfall: "A ceremony asserting authority does not establish that everyone accepted it.",
                Questions:
                [
                    new("A written grant transfers a manor to a supporter. Which interpretation fits?",
                        ["Physical control", "Legitimacy claim", "Contested authority", "Landholding"], 3,
                        "Grants provide evidence of formal changes in landholding."),
                    new("A fortified site commands a river crossing. Which interpretation fits?",
                        ["Legitimacy claim", "Contested authority", "Landholding", "Physical control"], 3,
                        "A strongpoint at a route can support the exercise of power."),
                    new("A ceremonial narrative emphasises lawful succession. Which interpretation fits?",
                        ["Contested authority", "Landholding", "Physical control", "Legitimacy claim"], 3,
                        "Ceremonies and their accounts can advance claims to rightful rule."),
                    new("A local account records opposition to a new obligation. Which interpretation fits?",
                        ["Landholding", "Physical control", "Legitimacy claim", "Contested authority"], 3,
                        "Recorded resistance can challenge a claim of universal acceptance."),
                    new("Which comparison tests whether a grant was put into practice?",
                        ["Count the letters in the ruler’s name", "Use a modern film alone", "Assume intent proves outcome", "Compare the grant with later local landholding records"], 3,
                        "Later local evidence can test whether formal allocation became actual possession."),
                    new("Which case note identifies the allocation of a resource?",
                        ["A coronation account presents the ruler as rightful.", "A report describes a community resisting an order.", "A grant names the lord receiving an estate.", "A castle overlooks a crossing on an important route."], 2,
                        "Grants provide evidence of formal changes in landholding. A grant names the lord receiving an estate."),
                    new("Which case note identifies a means of supervising movement?",
                        ["A report describes a community resisting an order.", "A grant names the lord receiving an estate.", "A castle overlooks a crossing on an important route.", "A coronation account presents the ruler as rightful."], 2,
                        "A strongpoint at a route can support the exercise of power. A castle overlooks a crossing on an important route."),
                    new("Which case note describes how authority was publicly justified?",
                        ["A grant names the lord receiving an estate.", "A castle overlooks a crossing on an important route.", "A coronation account presents the ruler as rightful.", "A report describes a community resisting an order."], 2,
                        "Ceremonies and their accounts can advance claims to rightful rule. A coronation account presents the ruler as rightful."),
                    new("Which case note shows evidence of disagreement?",
                        ["A castle overlooks a crossing on an important route.", "A coronation account presents the ruler as rightful.", "A report describes a community resisting an order.", "A grant names the lord receiving an estate."], 2,
                        "Recorded resistance can challenge a claim of universal acceptance. A report describes a community resisting an order."),
                    new("Why examine who wrote a coronation account?",
                        ["Dates never matter", "Ceremonies leave no evidence", "Their position may shape the presentation of authority", "Authors always invent everything"], 2,
                        "Authorship supplies context for analysing purpose and emphasis.")
                ])
        ]);
}
