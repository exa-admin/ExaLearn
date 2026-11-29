namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 11, Code: "Y11-H2",
        Title: "Cold War interpretations", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Evaluate competing explanations of a crisis",
                SpecRef: "ExaLearn · Year 11 History · Historical enquiry",
                ConceptSummary: "During the Cold War, governments explained their actions to audiences at home and abroad. Public statements, confidential discussions and later historical interpretations serve different purposes. Evaluation asks what each source can support about decisions at a particular moment. Consider four source types for investigating a diplomatic crisis. These are invented descriptions, not direct quotations. Select the evidence most appropriate to a precise claim about motives, public messages or later interpretation.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Judge value for a named enquiry and corroborate the claim.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Public</text>
                    <text x="14" y="98" fill="#182845" font-size="13">justification</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A televised address explains policy to a</text>
                    <text x="178" y="98" fill="#182845" font-size="13">domestic audience.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Internal</text>
                    <text x="14" y="149" fill="#182845" font-size="13">deliberation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Meeting minutes record options and</text>
                    <text x="178" y="149" fill="#182845" font-size="13">objections before a decision.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Private diplomacy</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A confidential message proposes terms to</text>
                    <text x="178" y="200" fill="#182845" font-size="13">the opposing government.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Later</text>
                    <text x="14" y="251" fill="#182845" font-size="13">interpretation</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A historian compares declassified</text>
                    <text x="178" y="251" fill="#182845" font-size="13">material from both governments.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Judge value for a named enquiry and corroborate the claim.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Judge value for a named enquiry and corroborate the claim.",
                KeyRuleNote: "Consider four source types for investigating a diplomatic crisis. These are invented descriptions, not direct quotations. Select the evidence most appropriate to a precise claim about motives, public messages or later interpretation.",
                ExamplePrompt: "Consider four source types for investigating a diplomatic crisis. These are invented descriptions, not direct quotations. Select the evidence most appropriate to a precise claim about motives, public messages or later interpretation.",
                Steps:
                [
                    new("Public justification", "A televised address explains policy to a domestic audience. A speech is direct evidence of a public message, though it may omit private doubts."),
                    new("Internal deliberation", "Meeting minutes record options and objections before a decision. Minutes may preserve the sequence and substance of internal debate."),
                    new("Private diplomacy", "A confidential message proposes terms to the opposing government. A diplomatic message records terms actually communicated to the other side."),
                    new("Later interpretation", "A historian compares declassified material from both governments. A later synthesis can use evidence that participants could not see together.")
                ],
                CommonPitfall: "Calling a source biased without explaining its use or limits is not an evaluation.",
                Questions:
                [
                    new("Which source best reveals how leaders wanted policy to appear publicly?",
                        ["Public justification", "Internal deliberation", "Private diplomacy", "Later interpretation"], 0,
                        "A speech is direct evidence of a public message, though it may omit private doubts."),
                    new("Which source may show alternatives considered at the time?",
                        ["Internal deliberation", "Private diplomacy", "Later interpretation", "Public justification"], 0,
                        "Minutes may preserve the sequence and substance of internal debate."),
                    new("Which source can reveal what one government offered another?",
                        ["Private diplomacy", "Later interpretation", "Public justification", "Internal deliberation"], 0,
                        "A diplomatic message records terms actually communicated to the other side."),
                    new("Which source constructs an argument with retrospective access?",
                        ["Later interpretation", "Public justification", "Internal deliberation", "Private diplomacy"], 0,
                        "A later synthesis can use evidence that participants could not see together."),
                    new("Why might a confidential source still need scrutiny?",
                        ["Its author had a purpose and limited knowledge", "Privacy guarantees honesty", "It has no author", "All secret sources are fiction"], 0,
                        "Confidentiality does not remove perspective, incentives or gaps in knowledge."),
                    new("Which item is strongest for studying the message given to citizens?",
                        ["Meeting minutes record options and objections before a decision.", "A confidential message proposes terms to the opposing government.", "A historian compares declassified material from both governments.", "A televised address explains policy to a domestic audience."], 3,
                        "A speech is direct evidence of a public message, though it may omit private doubts. A televised address explains policy to a domestic audience."),
                    new("Which item could reveal disagreement among advisers?",
                        ["A confidential message proposes terms to the opposing government.", "A historian compares declassified material from both governments.", "A televised address explains policy to a domestic audience.", "Meeting minutes record options and objections before a decision."], 3,
                        "Minutes may preserve the sequence and substance of internal debate. Meeting minutes record options and objections before a decision."),
                    new("Which item would help reconstruct the bargaining position communicated privately?",
                        ["A historian compares declassified material from both governments.", "A televised address explains policy to a domestic audience.", "Meeting minutes record options and objections before a decision.", "A confidential message proposes terms to the opposing government."], 3,
                        "A diplomatic message records terms actually communicated to the other side. A confidential message proposes terms to the opposing government."),
                    new("Which item can bring archives from both sides into one analysis?",
                        ["A televised address explains policy to a domestic audience.", "Meeting minutes record options and objections before a decision.", "A confidential message proposes terms to the opposing government.", "A historian compares declassified material from both governments."], 3,
                        "A later synthesis can use evidence that participants could not see together. A historian compares declassified material from both governments."),
                    new("What makes an evaluation persuasive?",
                        ["Label every source biased", "Choose the longest text", "Trust the newest account automatically", "Test a precise claim against context and other evidence"], 3,
                        "The evidential value of a source depends on the claim and corroboration.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Test an interpretation against a changing archive",
                SpecRef: "ExaLearn · Year 11 History · Evidence and reasoning",
                ConceptSummary: "Historians construct interpretations by asking questions of the evidence available to them. Newly opened records can qualify an explanation without automatically overturning it. Evaluate what the new material changes and what earlier evidence still supports. Two fictional historians interpret a Cold War diplomatic disagreement. One uses published speeches, the other also has internal meeting notes. Compare audience, timing, corroboration and the scope of each conclusion.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Identify the precise claim that a new source supports, qualifies or leaves unresolved.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Audience analysis</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A public speech seeks support from</text>
                    <text x="178" y="98" fill="#182845" font-size="13">domestic listeners.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Chronology</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Dated minutes precede a later change in</text>
                    <text x="178" y="149" fill="#182845" font-size="13">public wording.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Corroboration</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Independent notes from both delegations</text>
                    <text x="178" y="200" fill="#182845" font-size="13">agree on a meeting date.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Qualification</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Internal debate complicates the claim of</text>
                    <text x="178" y="251" fill="#182845" font-size="13">unanimous motives.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Identify the precise claim that a new source supports, qualifies or leaves unresolved.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Identify the precise claim that a new source supports, qualifies or leaves unresolved.",
                KeyRuleNote: "Two fictional historians interpret a Cold War diplomatic disagreement. One uses published speeches, the other also has internal meeting notes. Compare audience, timing, corroboration and the scope of each conclusion.",
                ExamplePrompt: "Two fictional historians interpret a Cold War diplomatic disagreement. One uses published speeches, the other also has internal meeting notes. Compare audience, timing, corroboration and the scope of each conclusion.",
                Steps:
                [
                    new("Audience analysis", "A public speech seeks support from domestic listeners. Audience and purpose can shape how policy is presented."),
                    new("Chronology", "Dated minutes precede a later change in public wording. Establishing sequence helps distinguish contemporary knowledge from hindsight."),
                    new("Corroboration", "Independent notes from both delegations agree on a meeting date. Agreement between independent sources can strengthen a specific claim."),
                    new("Qualification", "Internal debate complicates the claim of unanimous motives. Conflicting evidence can require a more limited interpretation.")
                ],
                CommonPitfall: "A confidential record is still a produced source with an author, purpose and limits.",
                Questions:
                [
                    new("A historian asks whom a statement was intended to persuade. Which analytical move fits?",
                        ["Chronology", "Corroboration", "Qualification", "Audience analysis"], 3,
                        "Audience and purpose can shape how policy is presented."),
                    new("A historian asks what each official knew at the time. Which analytical move fits?",
                        ["Corroboration", "Qualification", "Audience analysis", "Chronology"], 3,
                        "Establishing sequence helps distinguish contemporary knowledge from hindsight."),
                    new("A historian checks a disputed detail against a separate archive. Which analytical move fits?",
                        ["Qualification", "Audience analysis", "Chronology", "Corroboration"], 3,
                        "Agreement between independent sources can strengthen a specific claim."),
                    new("A historian narrows an earlier conclusion in light of disagreement. Which analytical move fits?",
                        ["Audience analysis", "Chronology", "Corroboration", "Qualification"], 3,
                        "Conflicting evidence can require a more limited interpretation."),
                    new("What follows from a newly opened file recording one official’s doubts?",
                        ["Every official opposed the policy", "The public speeches were never delivered", "All earlier research is worthless", "At least one recorded view complicates a claim of unanimity"], 3,
                        "An individual dissent qualifies a universal claim but does not establish a majority view."),
                    new("Which case note addresses the public purpose of a statement?",
                        ["Independent notes from both delegations agree on a meeting date.", "Internal debate complicates the claim of unanimous motives.", "A public speech seeks support from domestic listeners.", "Dated minutes precede a later change in public wording."], 2,
                        "Audience and purpose can shape how policy is presented. A public speech seeks support from domestic listeners."),
                    new("Which case note guards against reading later knowledge into earlier decisions?",
                        ["Internal debate complicates the claim of unanimous motives.", "A public speech seeks support from domestic listeners.", "Dated minutes precede a later change in public wording.", "Independent notes from both delegations agree on a meeting date."], 2,
                        "Establishing sequence helps distinguish contemporary knowledge from hindsight. Dated minutes precede a later change in public wording."),
                    new("Which case note adds independent support for a particular point?",
                        ["A public speech seeks support from domestic listeners.", "Dated minutes precede a later change in public wording.", "Independent notes from both delegations agree on a meeting date.", "Internal debate complicates the claim of unanimous motives."], 2,
                        "Agreement between independent sources can strengthen a specific claim. Independent notes from both delegations agree on a meeting date."),
                    new("Which case note revises the scope without discarding all earlier evidence?",
                        ["Dated minutes precede a later change in public wording.", "Independent notes from both delegations agree on a meeting date.", "Internal debate complicates the claim of unanimous motives.", "A public speech seeks support from domestic listeners."], 2,
                        "Conflicting evidence can require a more limited interpretation. Internal debate complicates the claim of unanimous motives."),
                    new("What would best test whether doubts affected the eventual decision?",
                        ["Assume secret material is decisive", "Ignore the chronology", "Compare the discussion with subsequent decisions and actions", "Count pages in the file"], 2,
                        "Linking debate, decisions and actions tests influence rather than merely documenting a view.")
                ])
        ]);
}
