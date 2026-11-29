namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 5, Code: "Y5-H2",
        Title: "Debate in ancient Athens", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Who could take part in Athenian democracy?",
                SpecRef: "ExaLearn · Year 5 History · Historical enquiry",
                ConceptSummary: "Classical Athens involved some inhabitants directly in political decisions. Citizenship, residence and participation were different things. A useful comparison with a modern democracy begins by asking who was included and whose voice was excluded. Read these classroom descriptions of classical Athens. Contrast assembly participation with work, residence and family life, then explain why the word democracy alone does not tell us who could vote.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Historical enquiry. Separate residence, citizenship and political participation.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Male citizen</text>
                    <text x="178" y="81" fill="#182845" font-size="13">An adult male Athenian citizen attends</text>
                    <text x="178" y="98" fill="#182845" font-size="13">the assembly.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Woman in a citizen</text>
                    <text x="14" y="149" fill="#182845" font-size="13">family</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A woman in a citizen family manages</text>
                    <text x="178" y="149" fill="#182845" font-size="13">household affairs.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Resident foreigner</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A free merchant lives in Athens but</text>
                    <text x="178" y="200" fill="#182845" font-size="13">lacks Athenian citizenship.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Enslaved person</text>
                    <text x="178" y="234" fill="#182845" font-size="13">An enslaved worker is treated as another</text>
                    <text x="178" y="251" fill="#182845" font-size="13">person’s property.</text>
                    </svg>
                    """,
                DiagramCaption: "Historical enquiry. Separate residence, citizenship and political participation.",
                KeyRuleLabel: "Historical enquiry",
                KeyRuleFormula: "Separate residence, citizenship and political participation.",
                KeyRuleNote: "Read these classroom descriptions of classical Athens. Contrast assembly participation with work, residence and family life, then explain why the word democracy alone does not tell us who could vote.",
                ExamplePrompt: "Read these classroom descriptions of classical Athens. Contrast assembly participation with work, residence and family life, then explain why the word democracy alone does not tell us who could vote.",
                Steps:
                [
                    new("Male citizen", "An adult male Athenian citizen attends the assembly. Adult male citizens could take part directly in assembly voting."),
                    new("Woman in a citizen family", "A woman in a citizen family manages household affairs. Women in citizen families were excluded from assembly participation."),
                    new("Resident foreigner", "A free merchant lives in Athens but lacks Athenian citizenship. A resident foreigner could live and work in Athens without citizen voting rights."),
                    new("Enslaved person", "An enslaved worker is treated as another person’s property. Enslavement denied personal freedom and assembly membership.")
                ],
                CommonPitfall: "Modern expectations about the vote can hide the exclusions in ancient Athens.",
                Questions:
                [
                    new("Who among these groups could normally vote in the assembly?",
                        ["Resident foreigner", "Enslaved person", "Male citizen", "Woman in a citizen family"], 2,
                        "Adult male citizens could take part directly in assembly voting."),
                    new("Which group could belong to citizen families but lacked assembly votes because of sex?",
                        ["Enslaved person", "Male citizen", "Woman in a citizen family", "Resident foreigner"], 2,
                        "Women in citizen families were excluded from assembly participation."),
                    new("Which status shows residence alone did not give political membership?",
                        ["Male citizen", "Woman in a citizen family", "Resident foreigner", "Enslaved person"], 2,
                        "A resident foreigner could live and work in Athens without citizen voting rights."),
                    new("Which group lacked personal freedom as well as political rights?",
                        ["Woman in a citizen family", "Resident foreigner", "Enslaved person", "Male citizen"], 2,
                        "Enslavement denied personal freedom and assembly membership."),
                    new("Why qualify the phrase “the Athenians voted”?",
                        ["Every visitor voted", "The assembly never met", "Only a restricted citizen group could vote", "Nobody lived in Athens"], 2,
                        "The phrase can otherwise imply participation by all residents."),
                    new("Which example describes direct participation in assembly decisions?",
                        ["An enslaved worker is treated as another person’s property.", "An adult male Athenian citizen attends the assembly.", "A woman in a citizen family manages household affairs.", "A free merchant lives in Athens but lacks Athenian citizenship."], 1,
                        "Adult male citizens could take part directly in assembly voting. An adult male Athenian citizen attends the assembly."),
                    new("Which case shows that family citizenship did not give a woman an assembly vote?",
                        ["An adult male Athenian citizen attends the assembly.", "A woman in a citizen family manages household affairs.", "A free merchant lives in Athens but lacks Athenian citizenship.", "An enslaved worker is treated as another person’s property."], 1,
                        "Women in citizen families were excluded from assembly participation. A woman in a citizen family manages household affairs."),
                    new("Which example distinguishes a resident foreigner from a visiting traveller?",
                        ["A woman in a citizen family manages household affairs.", "A free merchant lives in Athens but lacks Athenian citizenship.", "An enslaved worker is treated as another person’s property.", "An adult male Athenian citizen attends the assembly."], 1,
                        "A resident foreigner could live and work in Athens without citizen voting rights. A free merchant lives in Athens but lacks Athenian citizenship."),
                    new("Which case shows the greatest legal restriction on personal freedom?",
                        ["A free merchant lives in Athens but lacks Athenian citizenship.", "An enslaved worker is treated as another person’s property.", "An adult male Athenian citizen attends the assembly.", "A woman in a citizen family manages household affairs."], 1,
                        "Enslavement denied personal freedom and assembly membership. An enslaved worker is treated as another person’s property."),
                    new("What does direct voting mean here?",
                        ["Each family had two votes", "Participants voted on decisions themselves", "Every resident elected a king", "Every city followed Athens"], 1,
                        "Citizens participating in the assembly could vote directly on proposals.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Compare two ways of making a public decision",
                SpecRef: "ExaLearn · Year 5 History · Evidence and reasoning",
                ConceptSummary: "In classical Athens, eligible citizens could attend the Assembly and take part directly. In a representative system voters choose people to make many decisions on their behalf. Comparing decision-making requires asking both how a decision is taken and who can take part. Use an invented Assembly debate and a modern classroom council as models. Identify whether people vote on an issue themselves, delegate the decision, are eligible or have been excluded.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Separate the decision-making method from the rules about participation.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Direct decision</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Citizens present vote on the proposal</text>
                    <text x="178" y="98" fill="#182845" font-size="13">themselves.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Representation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A class chooses councillors who decide</text>
                    <text x="178" y="149" fill="#182845" font-size="13">on its behalf.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Eligibility</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The meeting checks who is entitled to</text>
                    <text x="178" y="200" fill="#182845" font-size="13">take part.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Exclusion</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Women and enslaved people cannot vote in</text>
                    <text x="178" y="251" fill="#182845" font-size="13">the Athenian Assembly.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Separate the decision-making method from the rules about participation.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Separate the decision-making method from the rules about participation.",
                KeyRuleNote: "Use an invented Assembly debate and a modern classroom council as models. Identify whether people vote on an issue themselves, delegate the decision, are eligible or have been excluded.",
                ExamplePrompt: "Use an invented Assembly debate and a modern classroom council as models. Identify whether people vote on an issue themselves, delegate the decision, are eligible or have been excluded.",
                Steps:
                [
                    new("Direct decision", "Citizens present vote on the proposal themselves. A direct decision is taken by those participating in the vote."),
                    new("Representation", "A class chooses councillors who decide on its behalf. Representatives act on behalf of those who chose them."),
                    new("Eligibility", "The meeting checks who is entitled to take part. Eligibility concerns the boundary of permitted participation."),
                    new("Exclusion", "Women and enslaved people cannot vote in the Athenian Assembly. Political participation in classical Athens was restricted.")
                ],
                CommonPitfall: "A direct vote can still exclude large groups of people.",
                Questions:
                [
                    new("Everyone eligible at a meeting votes on a motion. Which feature fits?",
                        ["Exclusion", "Direct decision", "Representation", "Eligibility"], 1,
                        "A direct decision is taken by those participating in the vote."),
                    new("A group elects delegates to vote later. Which feature fits?",
                        ["Direct decision", "Representation", "Eligibility", "Exclusion"], 1,
                        "Representatives act on behalf of those who chose them."),
                    new("An organiser applies the rules for admission. Which feature fits?",
                        ["Representation", "Eligibility", "Exclusion", "Direct decision"], 1,
                        "Eligibility concerns the boundary of permitted participation."),
                    new("Residents affected by a decision are barred from the vote. Which feature fits?",
                        ["Eligibility", "Exclusion", "Direct decision", "Representation"], 1,
                        "Political participation in classical Athens was restricted."),
                    new("Which statement compares institutions precisely?",
                        ["Election and direct voting mean the same thing", "Both the method and the eligible population matter", "Ancient Athens used universal adult suffrage", "Every resident always attended"], 1,
                        "A comparison must consider both how decisions were made and whose voices counted."),
                    new("Which case note shows participants deciding the issue in person?",
                        ["Citizens present vote on the proposal themselves.", "A class chooses councillors who decide on its behalf.", "The meeting checks who is entitled to take part.", "Women and enslaved people cannot vote in the Athenian Assembly."], 0,
                        "A direct decision is taken by those participating in the vote. Citizens present vote on the proposal themselves."),
                    new("Which case note delegates the issue to chosen people?",
                        ["A class chooses councillors who decide on its behalf.", "The meeting checks who is entitled to take part.", "Women and enslaved people cannot vote in the Athenian Assembly.", "Citizens present vote on the proposal themselves."], 0,
                        "Representatives act on behalf of those who chose them. A class chooses councillors who decide on its behalf."),
                    new("Which case note asks who has the right to participate?",
                        ["The meeting checks who is entitled to take part.", "Women and enslaved people cannot vote in the Athenian Assembly.", "Citizens present vote on the proposal themselves.", "A class chooses councillors who decide on its behalf."], 0,
                        "Eligibility concerns the boundary of permitted participation. The meeting checks who is entitled to take part."),
                    new("Which case note shows an affected group left outside the decision?",
                        ["Women and enslaved people cannot vote in the Athenian Assembly.", "Citizens present vote on the proposal themselves.", "A class chooses councillors who decide on its behalf.", "The meeting checks who is entitled to take part."], 0,
                        "Political participation in classical Athens was restricted. Women and enslaved people cannot vote in the Athenian Assembly."),
                    new("Why use a classroom vote cautiously as a model?",
                        ["Its membership and consequences differ from ancient Athens", "It cannot involve a decision", "School pupils lived in ancient Athens", "Voting never changes"], 0,
                        "An analogy illustrates a process while leaving important historical differences.")
                ])
        ]);
}
