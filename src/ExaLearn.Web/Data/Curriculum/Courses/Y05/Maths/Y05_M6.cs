namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_M6
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 5, Code: "Y5-M6",
        Title: "Fractions in a design studio", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Find a unit fraction of a set",
                SpecRef: "ExaLearn · Year 5 Maths · Unit fraction",
                ConceptSummary: "A unit fraction has numerator one. Splitting a set into equal parts means every part has the same size. When the total divides exactly, the denominator tells you how many equal groups to make and the quotient tells you the size of each. Check by multiplying the share size by the number of shares. Sharing 24 beads equally among 6 groups gives 4 beads per group.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Sharing 24 beads equally among 6 groups gives 4 beads per group.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">one share = total ÷ number of shares</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Sharing 24 beads equally among 6 groups</text>
                    <text x="178" y="132" fill="#182845" font-size="13">gives 4 beads per group.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">4</text>
                    </svg>
                    """,
                DiagramCaption: "Sharing 24 beads equally among 6 groups gives 4 beads per group.",
                KeyRuleLabel: "Unit fraction",
                KeyRuleFormula: "one share = total ÷ number of shares",
                KeyRuleNote: "Check by multiplying the share size by the number of shares.",
                ExamplePrompt: "A set of 24 beads is split into 6 equal groups. How many beads form one group?",
                Steps:
                [
                    new("Identify the quantities", "A set of 24 beads is split into 6 equal groups. How many beads form one group?"),
                    new("Choose a rule", "one share = total ÷ number of shares. Check by multiplying the share size by the number of shares."),
                    new("Calculate and interpret", "Sharing 24 beads equally among 6 groups gives 4 beads per group.")
                ],
                CommonPitfall: "Dividing by the numerator one always returns the whole set.",
                Questions:
                [
                    new("What does the denominator count here?",
                        ["All possible colours", "The largest bead", "Equal parts in the whole", "Beads in one part"], 2,
                        "The denominator specifies how many equal parts make one whole."),
                    new("A set of 35 beads is split into 5 equal groups. How many beads form one group?",
                        ["175", "7", "30", "40"], 1,
                        "Sharing 35 beads equally among 5 groups gives 7 beads per group."),
                    new("A set of 42 beads is split into 7 equal groups. How many beads form one group?",
                        ["6", "49", "294", "42"], 0,
                        "Sharing 42 beads equally among 7 groups gives 6 beads per group."),
                    new("One quarter of 20 is which amount?",
                        ["4", "16", "80", "5"], 3,
                        "Four equal groups of five make the whole set of twenty."),
                    new("One equal share has 4 beads. There are 3 such shares. What is the whole set?",
                        ["3", "13", "12", "4"], 2,
                        "There are 3 shares of 4 beads, so rebuilding the whole gives 12 beads."),
                    new("A set of 48 beads is split into 8 equal groups. How many beads form one group?",
                        ["384", "6", "40", "56"], 1,
                        "Sharing 48 beads equally among 8 groups gives 6 beads per group."),
                    new("What happens to one share when a fixed whole is split into more equal groups?",
                        ["It gets smaller", "It gets larger", "It stays the same", "It becomes the whole"], 0,
                        "The same beads must be shared among a greater number of groups."),
                    new("One equal share has 7 beads. There are 5 such shares. What is the whole set?",
                        ["2", "12", "7", "35"], 3,
                        "There are 5 shares of 7 beads, so rebuilding the whole gives 35 beads."),
                    new("A set of 18 beads is split into 3 equal groups. How many beads form one group?",
                        ["54", "18", "6", "21"], 2,
                        "Sharing 18 beads equally among 3 groups gives 6 beads per group."),
                    new("One equal share has 9 beads. There are 2 such shares. What is the whole set?",
                        ["19", "18", "9", "2"], 1,
                        "There are 2 shares of 9 beads, so rebuilding the whole gives 18 beads.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Scale a recipe without changing its taste",
                SpecRef: "ExaLearn · Year 5 Maths · Proportional scaling",
                ConceptSummary: "A recipe has an amount per batch. Scaling to several identical batches multiplies every ingredient by the same factor. Doubling only the water would give a different mixture, even if the final bowl were large enough. Write the ingredient unit beside each quantity so grams and millilitres stay separate. The 3 tablespoons recur in each of 4 batches, making 12 tablespoons altogether.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="The 3 tablespoons recur in each of 4 batches, making 12 tablespoons altogether.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">new amount = original amount × batch</text>
                    <text x="178" y="98" fill="#182845" font-size="13">factor</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The 3 tablespoons recur in each of 4</text>
                    <text x="178" y="149" fill="#182845" font-size="13">batches, making 12 tablespoons</text>
                    <text x="178" y="166" fill="#182845" font-size="13">altogether.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "The 3 tablespoons recur in each of 4 batches, making 12 tablespoons altogether.",
                KeyRuleLabel: "Proportional scaling",
                KeyRuleFormula: "new amount = original amount × batch factor",
                KeyRuleNote: "Write the ingredient unit beside each quantity so grams and millilitres stay separate.",
                ExamplePrompt: "One batch uses 3 tablespoons of oats. How many tablespoons do 4 identical batches need?",
                Steps:
                [
                    new("Identify the quantities", "One batch uses 3 tablespoons of oats. How many tablespoons do 4 identical batches need?"),
                    new("Choose a rule", "new amount = original amount × batch factor. Write the ingredient unit beside each quantity so grams and millilitres stay separate."),
                    new("Calculate and interpret", "The 3 tablespoons recur in each of 4 batches, making 12 tablespoons altogether.")
                ],
                CommonPitfall: "Adding the batch factor instead of multiplying it changes the ratio.",
                Questions:
                [
                    new("A recipe is tripled. What happens to each ingredient?",
                        ["Only the first changes", "Multiply it by 3", "Add 3 g to it", "Divide it by 3"], 1,
                        "The same scale factor keeps the proportions of the ingredients."),
                    new("One batch uses 5 tablespoons of oats. How many tablespoons do 6 identical batches need?",
                        ["30", "5", "6", "31"], 0,
                        "The 5 tablespoons recur in each of 6 batches, making 30 tablespoons altogether."),
                    new("One batch uses 2 tablespoons of oats. How many tablespoons do 7 identical batches need?",
                        ["9", "2", "7", "14"], 3,
                        "The 2 tablespoons recur in each of 7 batches, making 14 tablespoons altogether."),
                    new("Four batches use 28 spoons. How many per batch?",
                        ["32", "112", "7", "24"], 2,
                        "Sharing 28 spoons equally among four batches gives seven."),
                    new("There are 75 g of flour and each batch needs 15 g. How many complete batches can be made?",
                        ["15", "5", "1125", "75"], 1,
                        "The number of complete 15 g portions in 75 g is 5; any leftover flour cannot make another batch."),
                    new("One batch uses 8 tablespoons of oats. How many tablespoons do 3 identical batches need?",
                        ["24", "8", "3", "25"], 0,
                        "The 8 tablespoons recur in each of 3 batches, making 24 tablespoons altogether."),
                    new("Which comparison checks a scaled recipe?",
                        ["Bowl colour", "Total stirring time alone", "Number of labels", "Amount per batch"], 3,
                        "The per-batch quantity should match the original recipe."),
                    new("There are 100 g of flour and each batch needs 30 g. How many complete batches can be made?",
                        ["100", "30", "3", "3000"], 2,
                        "The number of complete 30 g portions in 100 g is 3; any leftover flour cannot make another batch."),
                    new("One batch uses 4 tablespoons of oats. How many tablespoons do 9 identical batches need?",
                        ["9", "36", "13", "4"], 1,
                        "The 4 tablespoons recur in each of 9 batches, making 36 tablespoons altogether."),
                    new("There are 24 g of flour and each batch needs 6 g. How many complete batches can be made?",
                        ["4", "144", "24", "6"], 0,
                        "The number of complete 6 g portions in 24 g is 4; any leftover flour cannot make another batch.")
                ])
        ]);
}
