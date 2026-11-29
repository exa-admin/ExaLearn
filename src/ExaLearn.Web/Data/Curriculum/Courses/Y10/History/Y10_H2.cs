namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 10, Code: "Y10-H2",
        Title: "Public health in industrial Britain", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Distinguish evidence, explanation and intervention",
                SpecRef: "ExaLearn · Year 10 History · Historical enquiry",
                ConceptSummary: "Investigating an outbreak requires separating a pattern from a proposed cause and from action taken in response. In nineteenth-century Britain, investigators and reformers could act on evidence even while explanations of disease were contested. Use a classroom reconstruction of a water-supply enquiry. Decide which stage each statement belongs to, then consider how further evidence might test the proposed explanation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Separate the observed pattern, proposed cause, comparison and response.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Observation</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Cases are marked near several streets</text>
                    <text x="178" y="98" fill="#182845" font-size="13">served by one pump.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Hypothesis</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Investigators suggest the shared water</text>
                    <text x="178" y="149" fill="#182845" font-size="13">supply may be involved.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Comparison</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Households using different supplies are</text>
                    <text x="178" y="200" fill="#182845" font-size="13">compared.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Intervention</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Access to a suspected water supply is</text>
                    <text x="178" y="251" fill="#182845" font-size="13">restricted.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Separate the observed pattern, proposed cause, comparison and response.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Separate the observed pattern, proposed cause, comparison and response.",
                KeyRuleNote: "Use a classroom reconstruction of a water-supply enquiry. Decide which stage each statement belongs to, then consider how further evidence might test the proposed explanation.",
                ExamplePrompt: "Use a classroom reconstruction of a water-supply enquiry. Decide which stage each statement belongs to, then consider how further evidence might test the proposed explanation.",
                Steps:
                [
                    new("Observation", "Cases are marked near several streets served by one pump. A map records an association that still needs investigation."),
                    new("Hypothesis", "Investigators suggest the shared water supply may be involved. A hypothesis offers a testable explanation for an observed pattern."),
                    new("Comparison", "Households using different supplies are compared. Comparing groups helps judge whether the proposed exposure matters."),
                    new("Intervention", "Access to a suspected water supply is restricted. An intervention alters the situation in response to the suspected risk.")
                ],
                CommonPitfall: "A later fall in cases cannot establish by itself how much a single action caused.",
                Questions:
                [
                    new("Which stage records a pattern before giving its cause?",
                        ["Intervention", "Observation", "Hypothesis", "Comparison"], 1,
                        "A map records an association that still needs investigation."),
                    new("Which stage suggests an explanation that could be examined?",
                        ["Observation", "Hypothesis", "Comparison", "Intervention"], 1,
                        "A hypothesis offers a testable explanation for an observed pattern."),
                    new("Which stage checks whether the proposed factor varies with illness?",
                        ["Hypothesis", "Comparison", "Intervention", "Observation"], 1,
                        "Comparing groups helps judge whether the proposed exposure matters."),
                    new("Which stage attempts to reduce risk by changing conditions?",
                        ["Comparison", "Intervention", "Observation", "Hypothesis"], 1,
                        "An intervention alters the situation in response to the suspected risk."),
                    new("Why is clustering alone insufficient to prove a cause?",
                        ["No comparisons are possible", "Other factors may cluster in the same streets", "Maps always lie", "Street names change daily"], 1,
                        "A common location can reflect several shared conditions."),
                    new("Which statement reports the location of cases?",
                        ["Cases are marked near several streets served by one pump.", "Investigators suggest the shared water supply may be involved.", "Households using different supplies are compared.", "Access to a suspected water supply is restricted."], 0,
                        "A map records an association that still needs investigation. Cases are marked near several streets served by one pump."),
                    new("Which statement advances a possible cause?",
                        ["Investigators suggest the shared water supply may be involved.", "Households using different supplies are compared.", "Access to a suspected water supply is restricted.", "Cases are marked near several streets served by one pump."], 0,
                        "A hypothesis offers a testable explanation for an observed pattern. Investigators suggest the shared water supply may be involved."),
                    new("Which action could test the water explanation against another group?",
                        ["Households using different supplies are compared.", "Access to a suspected water supply is restricted.", "Cases are marked near several streets served by one pump.", "Investigators suggest the shared water supply may be involved."], 0,
                        "Comparing groups helps judge whether the proposed exposure matters. Households using different supplies are compared."),
                    new("Which action changes access rather than collecting observations?",
                        ["Access to a suspected water supply is restricted.", "Cases are marked near several streets served by one pump.", "Investigators suggest the shared water supply may be involved.", "Households using different supplies are compared."], 0,
                        "An intervention alters the situation in response to the suspected risk. Access to a suspected water supply is restricted."),
                    new("Why ask when cases began to fall?",
                        ["The decline may have started before an intervention", "Dates have no relevance", "Every action works instantly", "It proves all theories"], 0,
                        "The timing matters when attributing a change to a specific action.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Evaluate the impact of a public-health reform",
                SpecRef: "ExaLearn · Year 10 History · Evidence and reasoning",
                ConceptSummary: "A reform can pass into law before it is funded, implemented or felt by residents. Reconstruct the stages using evidence appropriate to each stage. A falling death rate can have several causes, so examine timing and comparison areas when evaluating impact. A fictional industrial town approves a clean-water scheme, commissions pipes, connects households and later reports a fall in illness. Decide what each piece of evidence establishes.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Distinguish authorisation, delivery, reach and outcomes.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Authorisation</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Council minutes approve the scheme.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Construction</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Engineering accounts record pipes being</text>
                    <text x="178" y="132" fill="#182845" font-size="13">installed.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Household reach</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Connection lists identify the streets</text>
                    <text x="178" y="183" fill="#182845" font-size="13">supplied.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Outcome</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Health records show rates before and</text>
                    <text x="178" y="234" fill="#182845" font-size="13">after connection.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Distinguish authorisation, delivery, reach and outcomes.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Distinguish authorisation, delivery, reach and outcomes.",
                KeyRuleNote: "A fictional industrial town approves a clean-water scheme, commissions pipes, connects households and later reports a fall in illness. Decide what each piece of evidence establishes.",
                ExamplePrompt: "A fictional industrial town approves a clean-water scheme, commissions pipes, connects households and later reports a fall in illness. Decide what each piece of evidence establishes.",
                Steps:
                [
                    new("Authorisation", "Council minutes approve the scheme. Authorisation documents permission or commitment to act."),
                    new("Construction", "Engineering accounts record pipes being installed. Construction records help date the creation of infrastructure."),
                    new("Household reach", "Connection lists identify the streets supplied. Access records distinguish availability from a town-wide announcement."),
                    new("Outcome", "Health records show rates before and after connection. Outcomes can be compared with service timing while testing other explanations.")
                ],
                CommonPitfall: "Two trends occurring together do not prove that one caused the whole of the other.",
                Questions:
                [
                    new("A law permits the authority to provide a service. Which stage fits?",
                        ["Authorisation", "Construction", "Household reach", "Outcome"], 0,
                        "Authorisation documents permission or commitment to act."),
                    new("Invoices show mains were laid in a district. Which stage fits?",
                        ["Construction", "Household reach", "Outcome", "Authorisation"], 0,
                        "Construction records help date the creation of infrastructure."),
                    new("A register shows which homes could draw the new supply. Which stage fits?",
                        ["Household reach", "Outcome", "Authorisation", "Construction"], 0,
                        "Access records distinguish availability from a town-wide announcement."),
                    new("Researchers compare illness rates across connected streets over time. Which stage fits?",
                        ["Outcome", "Authorisation", "Construction", "Household reach"], 0,
                        "Outcomes can be compared with service timing while testing other explanations."),
                    new("Why compare connected and unconnected districts over time?",
                        ["To examine whether changes track access", "To guarantee no other influences", "To replace all local records", "To assume equal populations"], 0,
                        "Comparison can strengthen an explanation while leaving confounding factors to investigate."),
                    new("Which case note establishes the decision to proceed?",
                        ["Engineering accounts record pipes being installed.", "Connection lists identify the streets supplied.", "Health records show rates before and after connection.", "Council minutes approve the scheme."], 3,
                        "Authorisation documents permission or commitment to act. Council minutes approve the scheme."),
                    new("Which case note provides evidence that physical works happened?",
                        ["Connection lists identify the streets supplied.", "Health records show rates before and after connection.", "Council minutes approve the scheme.", "Engineering accounts record pipes being installed."], 3,
                        "Construction records help date the creation of infrastructure. Engineering accounts record pipes being installed."),
                    new("Which case note tests who could use the service?",
                        ["Health records show rates before and after connection.", "Council minutes approve the scheme.", "Engineering accounts record pipes being installed.", "Connection lists identify the streets supplied."], 3,
                        "Access records distinguish availability from a town-wide announcement. Connection lists identify the streets supplied."),
                    new("Which case note measures effects experienced by residents?",
                        ["Council minutes approve the scheme.", "Engineering accounts record pipes being installed.", "Connection lists identify the streets supplied.", "Health records show rates before and after connection."], 3,
                        "Outcomes can be compared with service timing while testing other explanations. Health records show rates before and after connection."),
                    new("Why use rates as well as counts?",
                        ["Rates remove all uncertainty", "Counts can never be known", "A rate is always a percentage", "Population size may change"], 3,
                        "Raw totals can change simply because more or fewer people live in a district.")
                ])
        ]);
}
