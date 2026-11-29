namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 9, Code: "Y9-H2",
        Title: "Campaigns for political change", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Explain how a campaign could influence Parliament",
                SpecRef: "ExaLearn · Year 9 History · Historical enquiry",
                ConceptSummary: "Campaigners used public meetings, petitions, publicity and arguments inside Parliament to press for change. These activities can reinforce one another. A sequence of events alone does not prove that a particular tactic caused a particular decision. Use a British suffrage campaign as the setting. Compare four routes by which campaign activity could affect political debate, then distinguish evidence of attention from evidence of a voting decision.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Trace a mechanism between a campaign action and its possible effect.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Mobilisation</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Local organisers recruit volunteers for</text>
                    <text x="178" y="98" fill="#182845" font-size="13">a public meeting.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Petitioning</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Supporters collect signatures for</text>
                    <text x="178" y="149" fill="#182845" font-size="13">submission to Parliament.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Publicity</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A newspaper reproduces the campaign’s</text>
                    <text x="178" y="200" fill="#182845" font-size="13">argument.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Parliamentary</text>
                    <text x="14" y="251" fill="#182845" font-size="13">action</text>
                    <text x="178" y="234" fill="#182845" font-size="13">An MP proposes an amendment during</text>
                    <text x="178" y="251" fill="#182845" font-size="13">debate.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Trace a mechanism between a campaign action and its possible effect.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Trace a mechanism between a campaign action and its possible effect.",
                KeyRuleNote: "Use a British suffrage campaign as the setting. Compare four routes by which campaign activity could affect political debate, then distinguish evidence of attention from evidence of a voting decision.",
                ExamplePrompt: "Use a British suffrage campaign as the setting. Compare four routes by which campaign activity could affect political debate, then distinguish evidence of attention from evidence of a voting decision.",
                Steps:
                [
                    new("Mobilisation", "Local organisers recruit volunteers for a public meeting. Recruitment gives a campaign people who can organise further action."),
                    new("Petitioning", "Supporters collect signatures for submission to Parliament. Signatures demonstrate expressed support for the wording of a petition."),
                    new("Publicity", "A newspaper reproduces the campaign’s argument. Publication expands the potential audience without proving agreement."),
                    new("Parliamentary action", "An MP proposes an amendment during debate. An amendment is a formal proposal in the process of making legislation.")
                ],
                CommonPitfall: "Newspaper coverage measures visibility more directly than persuasion.",
                Questions:
                [
                    new("Which activity builds the number of people able to act together?",
                        ["Publicity", "Parliamentary action", "Mobilisation", "Petitioning"], 2,
                        "Recruitment gives a campaign people who can organise further action."),
                    new("Which tactic formally presents a collective request?",
                        ["Parliamentary action", "Mobilisation", "Petitioning", "Publicity"], 2,
                        "Signatures demonstrate expressed support for the wording of a petition."),
                    new("Which mechanism spreads a message beyond those at a meeting?",
                        ["Mobilisation", "Petitioning", "Publicity", "Parliamentary action"], 2,
                        "Publication expands the potential audience without proving agreement."),
                    new("Which mechanism acts directly within legislative procedure?",
                        ["Petitioning", "Publicity", "Parliamentary action", "Mobilisation"], 2,
                        "An amendment is a formal proposal in the process of making legislation."),
                    new("What would strengthen a claim that a campaign changed an MP’s mind?",
                        ["Two events merely close in time", "A modern slogan", "A dated letter explaining the MP’s change", "A poster printed years later"], 2,
                        "Direct evidence of reasoning helps establish a causal connection."),
                    new("Which case directly builds a local network of supporters?",
                        ["An MP proposes an amendment during debate.", "Local organisers recruit volunteers for a public meeting.", "Supporters collect signatures for submission to Parliament.", "A newspaper reproduces the campaign’s argument."], 1,
                        "Recruitment gives a campaign people who can organise further action. Local organisers recruit volunteers for a public meeting."),
                    new("Which case supplies a count of people willing to sign a demand?",
                        ["Local organisers recruit volunteers for a public meeting.", "Supporters collect signatures for submission to Parliament.", "A newspaper reproduces the campaign’s argument.", "An MP proposes an amendment during debate."], 1,
                        "Signatures demonstrate expressed support for the wording of a petition. Supporters collect signatures for submission to Parliament."),
                    new("Which case most directly demonstrates public circulation of an argument?",
                        ["Supporters collect signatures for submission to Parliament.", "A newspaper reproduces the campaign’s argument.", "An MP proposes an amendment during debate.", "Local organisers recruit volunteers for a public meeting."], 1,
                        "Publication expands the potential audience without proving agreement. A newspaper reproduces the campaign’s argument."),
                    new("Which case brings a change to wording before legislators?",
                        ["A newspaper reproduces the campaign’s argument.", "An MP proposes an amendment during debate.", "Local organisers recruit volunteers for a public meeting.", "Supporters collect signatures for submission to Parliament."], 1,
                        "An amendment is a formal proposal in the process of making legislation. An MP proposes an amendment during debate."),
                    new("Why avoid calling all campaigners a single voice?",
                        ["Parliament had no role", "Groups used different methods and priorities", "They never had shared aims", "No records survive"], 1,
                        "Groups may share a broad aim while disagreeing about how to pursue it.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Judge whether a reform marked a turning point",
                SpecRef: "ExaLearn · Year 9 History · Evidence and reasoning",
                ConceptSummary: "Calling an event a turning point is a claim about change over time. Specify a measure, compare the period before and after and check which groups benefited. Formal changes to rights can precede practical changes in participation. Use a fictional case in which a new law extends voting eligibility. The archive includes an earlier rule, the revised rule, later registers and testimony from people who still faced obstacles.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Test change against a baseline, evidence of implementation and continuing limitations.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Baseline</text>
                    <text x="178" y="81" fill="#182845" font-size="13">An older rule describes eligibility</text>
                    <text x="178" y="98" fill="#182845" font-size="13">before reform.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Formal change</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The revised rule adds a newly eligible</text>
                    <text x="178" y="149" fill="#182845" font-size="13">group.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Implementation</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Later registers include members of the</text>
                    <text x="178" y="200" fill="#182845" font-size="13">new group.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Continuity</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Some eligible people still report</text>
                    <text x="178" y="251" fill="#182845" font-size="13">obstacles to registration.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Test change against a baseline, evidence of implementation and continuing limitations.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Test change against a baseline, evidence of implementation and continuing limitations.",
                KeyRuleNote: "Use a fictional case in which a new law extends voting eligibility. The archive includes an earlier rule, the revised rule, later registers and testimony from people who still faced obstacles.",
                ExamplePrompt: "Use a fictional case in which a new law extends voting eligibility. The archive includes an earlier rule, the revised rule, later registers and testimony from people who still faced obstacles.",
                Steps:
                [
                    new("Baseline", "An older rule describes eligibility before reform. A baseline gives later change a point of comparison."),
                    new("Formal change", "The revised rule adds a newly eligible group. The new wording specifies the formal scope of reform."),
                    new("Implementation", "Later registers include members of the new group. Records made after reform can demonstrate practical uptake."),
                    new("Continuity", "Some eligible people still report obstacles to registration. Continuing obstacles limit the reach of a formal change.")
                ],
                CommonPitfall: "A law’s date is evidence of a formal change but cannot alone measure its practical effect.",
                Questions:
                [
                    new("You need a starting position for comparison. Which role in the argument fits?",
                        ["Continuity", "Baseline", "Formal change", "Implementation"], 1,
                        "A baseline gives later change a point of comparison."),
                    new("You identify what the legislation actually permitted. Which role in the argument fits?",
                        ["Baseline", "Formal change", "Implementation", "Continuity"], 1,
                        "The new wording specifies the formal scope of reform."),
                    new("You look for evidence that rights were exercised in practice. Which role in the argument fits?",
                        ["Formal change", "Implementation", "Continuity", "Baseline"], 1,
                        "Records made after reform can demonstrate practical uptake."),
                    new("You identify an important barrier that endured. Which role in the argument fits?",
                        ["Implementation", "Continuity", "Baseline", "Formal change"], 1,
                        "Continuing obstacles limit the reach of a formal change."),
                    new("Which conclusion is best supported if registration rose unevenly?",
                        ["The law never existed", "The effect varied between groups or places", "Nobody gained anything", "Every obstacle disappeared"], 1,
                        "Uneven uptake qualifies the scale and distribution of the change."),
                    new("Which case note describes the situation before the change?",
                        ["An older rule describes eligibility before reform.", "The revised rule adds a newly eligible group.", "Later registers include members of the new group.", "Some eligible people still report obstacles to registration."], 0,
                        "A baseline gives later change a point of comparison. An older rule describes eligibility before reform."),
                    new("Which case note documents a change in the legal position?",
                        ["The revised rule adds a newly eligible group.", "Later registers include members of the new group.", "Some eligible people still report obstacles to registration.", "An older rule describes eligibility before reform."], 0,
                        "The new wording specifies the formal scope of reform. The revised rule adds a newly eligible group."),
                    new("Which case note tests whether the reform affected recorded participation?",
                        ["Later registers include members of the new group.", "Some eligible people still report obstacles to registration.", "An older rule describes eligibility before reform.", "The revised rule adds a newly eligible group."], 0,
                        "Records made after reform can demonstrate practical uptake. Later registers include members of the new group."),
                    new("Which case note qualifies the extent of change?",
                        ["Some eligible people still report obstacles to registration.", "An older rule describes eligibility before reform.", "The revised rule adds a newly eligible group.", "Later registers include members of the new group."], 0,
                        "Continuing obstacles limit the reach of a formal change. Some eligible people still report obstacles to registration."),
                    new("Why compare multiple years after reform?",
                        ["To distinguish a temporary shift from a sustained change", "To avoid examining any evidence", "To make the date uncertain", "To ignore the earlier period"], 0,
                        "A series of observations helps establish the duration of change.")
                ])
        ]);
}
