namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_M4
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 11, Code: "Y11-M4",
        Title: "Counting and probability", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Construct a product count",
                SpecRef: "ExaLearn · Year 11 Maths · Product rule",
                ConceptSummary: "A two-stage choice can be drawn as a tree. If every first choice has the same number of second choices, multiply the branch counts. If an option is removed, update the second-stage count before multiplying. Count the stages in order and check whether replacement is allowed. Each of 3 first branches has 4 second branches, giving 12 complete meals.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Each of 3 first branches has 4 second branches, giving 12 complete meals.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">ordered outcomes = first choices ×</text>
                    <text x="178" y="98" fill="#182845" font-size="13">second choices</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Each of 3 first branches has 4 second</text>
                    <text x="178" y="149" fill="#182845" font-size="13">branches, giving 12 complete meals.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Each of 3 first branches has 4 second branches, giving 12 complete meals.",
                KeyRuleLabel: "Product rule",
                KeyRuleFormula: "ordered outcomes = first choices × second choices",
                KeyRuleNote: "Count the stages in order and check whether replacement is allowed.",
                ExamplePrompt: "A menu has 3 starters and 4 mains. How many ordered starter-main meals are possible?",
                Steps:
                [
                    new("Identify the quantities", "A menu has 3 starters and 4 mains. How many ordered starter-main meals are possible?"),
                    new("Choose a rule", "ordered outcomes = first choices × second choices. Count the stages in order and check whether replacement is allowed."),
                    new("Calculate and interpret", "Each of 3 first branches has 4 second branches, giving 12 complete meals.")
                ],
                CommonPitfall: "Adding the stage counts counts individual options rather than complete outcomes.",
                Questions:
                [
                    new("Why does captain then deputy depend on order?",
                        ["The roles differ", "The names are alphabetical", "The group is small", "Order never matters"], 0,
                        "Swapping the people changes which person holds each role."),
                    new("A menu has 5 starters and 6 mains. How many ordered starter-main meals are possible?",
                        ["5", "6", "31", "30"], 3,
                        "Each of 5 first branches has 6 second branches, giving 30 complete meals."),
                    new("A menu has 2 starters and 7 mains. How many ordered starter-main meals are possible?",
                        ["2", "7", "14", "9"], 2,
                        "Each of 2 first branches has 7 second branches, giving 14 complete meals."),
                    new("A tree has two first branches with 3 and 5 possible endings. How many total endings?",
                        ["6", "8", "15", "10"], 1,
                        "The branch groups are disjoint so add three and five."),
                    new("From 4 different people choose a captain then a different deputy. How many ordered choices exist?",
                        ["12", "4", "3", "13"], 0,
                        "After choosing the captain from 4 people, one fewer person is available, giving 12 ordered pairs."),
                    new("A menu has 8 starters and 3 mains. How many ordered starter-main meals are possible?",
                        ["8", "3", "25", "24"], 3,
                        "Each of 8 first branches has 3 second branches, giving 24 complete meals."),
                    new("For two draws with replacement, what can remain unchanged?",
                        ["The first result must repeat", "The second choice disappears", "The number available on draw two", "The identity of every result"], 2,
                        "Replacing the first item restores the original number of options."),
                    new("From 7 different people choose a captain then a different deputy. How many ordered choices exist?",
                        ["35", "42", "2", "12"], 1,
                        "After choosing the captain from 7 people, one fewer person is available, giving 42 ordered pairs."),
                    new("A menu has 4 starters and 9 mains. How many ordered starter-main meals are possible?",
                        ["36", "13", "4", "9"], 0,
                        "Each of 4 first branches has 9 second branches, giving 36 complete meals."),
                    new("From 9 different people choose a captain then a different deputy. How many ordered choices exist?",
                        ["9", "2", "73", "72"], 3,
                        "After choosing the captain from 9 people, one fewer person is available, giving 72 ordered pairs.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Use conditional frequencies",
                SpecRef: "ExaLearn · Year 11 Maths · Conditional percentage",
                ConceptSummary: "Restrict the group first when a condition is given. A frequency table records counts in overlapping categories. The denominator for a conditional proportion is the size of the group meeting the condition, rather than the size of the whole survey. Look for wording such as among, given or of those who. The relevant denominator is the 20 members. Divide 6 by 20 and multiply by 100 to obtain 30%.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="The relevant denominator is the 20 members. Divide 6 by 20 and multiply by 100 to obtain 30%.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">percent in subgroup = matching count ÷</text>
                    <text x="178" y="98" fill="#182845" font-size="13">subgroup total × 100</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The relevant denominator is the 20</text>
                    <text x="178" y="149" fill="#182845" font-size="13">members. Divide 6 by 20 and multiply by</text>
                    <text x="178" y="166" fill="#182845" font-size="13">100 to obtain 30%.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">30</text>
                    </svg>
                    """,
                DiagramCaption: "The relevant denominator is the 20 members. Divide 6 by 20 and multiply by 100 to obtain 30%.",
                KeyRuleLabel: "Conditional percentage",
                KeyRuleFormula: "percent in subgroup = matching count ÷ subgroup total × 100",
                KeyRuleNote: "Look for wording such as among, given or of those who.",
                ExamplePrompt: "Among 20 club members, 6 cycle to school. What percentage of these members cycle?",
                Steps:
                [
                    new("Identify the quantities", "Among 20 club members, 6 cycle to school. What percentage of these members cycle?"),
                    new("Choose a rule", "percent in subgroup = matching count ÷ subgroup total × 100. Look for wording such as among, given or of those who."),
                    new("Calculate and interpret", "The relevant denominator is the 20 members. Divide 6 by 20 and multiply by 100 to obtain 30%.")
                ],
                CommonPitfall: "Using the grand total answers a different question about the full population.",
                Questions:
                [
                    new("Which denominator answers “of the swimmers, how many also run?”",
                        ["All runners", "Everyone surveyed", "Only non-swimmers", "All swimmers"], 3,
                        "The condition restricts the group to people who swim."),
                    new("Among 40 club members, 10 cycle to school. What percentage of these members cycle?",
                        ["40", "10", "25", "400"], 2,
                        "The relevant denominator is the 40 members. Divide 10 by 40 and multiply by 100 to obtain 25%."),
                    new("Among 25 club members, 15 cycle to school. What percentage of these members cycle?",
                        ["375", "60", "10", "40"], 1,
                        "The relevant denominator is the 25 members. Divide 15 by 25 and multiply by 100 to obtain 60%."),
                    new("If 8 of 20 cyclists wear blue, how many cyclists do not?",
                        ["12", "8", "20", "28"], 0,
                        "The complementary count within cyclists is twenty minus eight."),
                    new("A subgroup contains 40 people. If 25% cycle, how many subgroup members cycle?",
                        ["65", "1000", "40", "10"], 3,
                        "Apply 25% to the subgroup size 40, giving a matching count of 10."),
                    new("Among 50 club members, 0 cycle to school. What percentage of these members cycle?",
                        ["1", "2", "0", "50"], 2,
                        "The relevant denominator is the 50 members. Divide 0 by 50 and multiply by 100 to obtain 0%."),
                    new("Why might P(run given swim) differ from P(swim given run)?",
                        ["One must be zero", "The conditioning group sizes may differ", "Their overlap must differ", "They always sum to one"], 1,
                        "The overlap is the same count but the denominator can change."),
                    new("A subgroup contains 60 people. If 10% cycle, how many subgroup members cycle?",
                        ["6", "600", "60", "10"], 0,
                        "Apply 10% to the subgroup size 60, giving a matching count of 6."),
                    new("Among 80 club members, 60 cycle to school. What percentage of these members cycle?",
                        ["20", "140", "4800", "75"], 3,
                        "The relevant denominator is the 80 members. Divide 60 by 80 and multiply by 100 to obtain 75%."),
                    new("A subgroup contains 80 people. If 75% cycle, how many subgroup members cycle?",
                        ["75", "61", "60", "80"], 2,
                        "Apply 75% to the subgroup size 80, giving a matching count of 60.")
                ])
        ]);
}
