namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Sequences and the nth term.</summary>
public static class Y08_M5
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M5",
        Title: "Sequences and the nth Term",
        DisplayOrder: 5,
        Lessons:
        [
            new LessonSpec(
                Code: "5.1",
                Title: "Term-to-Term and Position-to-Term Rules",
                SpecRef: "National Curriculum KS3 · Algebra: Sequences and the nth term",
                ConceptSummary: """
                    A sequence is a list of numbers, called terms, that follow a rule. A term-to-term rule tells you how to get from one term to the next, such as 'start at 5 and add 3'. A position-to-term rule, called the nth term, works out a term straight from its position n. For 3n + 2, the 1st term is 3 × 1 + 2 = 5, the 2nd is 3 × 2 + 2 = 8 and the 3rd is 11.

                    The nth term lets you jump to any term without listing the ones before it: the 100th term of 3n + 2 is 3 × 100 + 2 = 302. In the tile pattern, each new pattern adds a column of 3 tiles, while 2 extra tiles never change. That is why the number multiplying n equals the common difference: when n goes up by 1, 3n goes up by 3.

                    Decreasing sequences work the same way. For 20 − 4n, substituting n = 1, 2, 3 and 4 gives 16, 12, 8 and 4, then 0 and −4. The −4n makes each term 4 less than the one before.

                    Key words: term, position, term-to-term rule, nth term (position-to-term rule), common difference.
                    """,
                DiagramSvg: TilePattern3nPlus2,
                DiagramCaption: "Each new pattern adds a column of 3 tiles, which is why 3 multiplies n; the 2 amber tiles never change, giving + 2. Substituting n = 100 gives the 100th term, 302, straight away.",
                KeyRuleLabel: "Position-to-term rule (nth term)",
                KeyRuleFormula: "Substitute the position for n:  3n + 2 with n = 100 gives 3 × 100 + 2 = 302",
                KeyRuleNote: "The number multiplying n is the common difference: 3n + 2 goes up in 3s and 20 − 4n goes down in 4s. A term-to-term rule only gives the next term; the nth term gives any term directly.",
                ExamplePrompt: "The nth term of a sequence is 20 − 4n. (a) Write down the first four terms. (b) Find the 15th term. (c) State the term-to-term rule.",
                Steps:
                [
                    new("Step 1 · Substitute n = 1", "20 − 4 × 1 = 20 − 4 = 16"),
                    new("Step 2 · Substitute n = 2, 3, 4", "20 − 8 = 12,  20 − 12 = 8,  20 − 16 = 4"),
                    new("Step 3 · Write the sequence", "16, 12, 8, 4, …"),
                    new("Step 4 · Find the 15th term", "20 − 4 × 15 = 20 − 60 = −40"),
                    new("Step 5 · Term-to-term rule", "subtract 4 each time (the −4 in front of n)")
                ],
                CommonPitfall: "Reading 3n + 2 as a term-to-term rule, 'add 2', or as 'start at 3'. The + 2 is not the step: substitute n = 1, 2, 3 to get 5, 8, 11, which go up in 3s. Also remember 3n means 3 × n, so when n = 4 it is 12, not 34.",
                Questions:
                [
                    new("Which of these is a position-to-term rule?",
                        ["Start at 4 and add 5 each time", "nth term = 5n − 1", "Double the previous term", "Add the two previous terms"], 1,
                        "A position-to-term rule uses the position n to find a term directly, so 5n − 1 is one. The other three only tell you how to get from one term to the next, so they are term-to-term rules."),
                    new("What is the term-to-term rule for the sequence 6, 13, 20, 27, …?",
                        ["Add 6", "Multiply by 2 and add 1", "Add 7", "Subtract 7"], 2,
                        "13 − 6 = 7, 20 − 13 = 7 and 27 − 20 = 7, so the rule is add 7. 'Multiply by 2 and add 1' works for 6 → 13 but gives 27 after 13, not 20: a rule must fit every step. 6 is the first term, not the step."),
                    new("The nth term of a sequence is 8n + 1. Why do the terms go up by 8 each time?",
                        ["Each term is 8 times the previous term", "The first term is 8", "The + 1 is added eight times", "When n goes up by 1, 8n goes up by 8"], 3,
                        "Moving to the next term increases n by 1, which adds another 8 to 8n, while the + 1 stays the same. The terms are 9, 17, 25, …, so they are not multiplied by 8, and the first term is 9, not 8."),
                    new("Find the first three terms of the sequence with nth term 4n − 3.",
                        ["1, 5, 9", "4, 8, 12", "−3, 1, 5", "4, 1, −2"], 0,
                        "n = 1: 4 − 3 = 1; n = 2: 8 − 3 = 5; n = 3: 12 − 3 = 9. 4, 8, 12 forgets the − 3, −3, 1, 5 wrongly starts at n = 0, and 4, 1, −2 treats the rule as 'start at 4, subtract 3'."),
                    new("What is the 50th term of the sequence with nth term 6n + 5?",
                        ["330", "655", "305", "550"], 2,
                        "6 × 50 + 5 = 300 + 5 = 305. 655 writes 6n as 650 instead of multiplying, 330 multiplies 6 by (50 + 5), and 550 adds 6 + 5 first. Multiply first, then add."),
                    new("The nth term of a sequence is 30 − 2n. What are its first four terms?",
                        ["30, 28, 26, 24", "28, 26, 24, 22", "32, 34, 36, 38", "−28, −26, −24, −22"], 1,
                        "n = 1: 30 − 2 = 28, then 30 − 4 = 26, 30 − 6 = 24, 30 − 8 = 22. Starting at 30 uses n = 0, which is not a position. 32, 34, … adds 2n instead of subtracting it, and the negative list works out 2n − 30."),
                    new("Leo finds the 10th term of 2n + 9 by writing 2n as 210 and adding 9 to get 219. What is the correct 10th term?",
                        ["219", "21", "38", "29"], 3,
                        "2n means 2 × n, so the 10th term is 2 × 10 + 9 = 20 + 9 = 29. Leo joined the digits together. 38 comes from 2 × (10 + 9) and 21 from 2 + 10 + 9."),
                    new("Squares are made in a row from matchsticks, with neighbouring squares sharing a side. 1 square uses 4 matchsticks, 2 squares use 7 and 3 squares use 10, so n squares use 3n + 1. How many matchsticks are needed for 40 squares?",
                        ["121", "160", "120", "43"], 0,
                        "3 × 40 + 1 = 120 + 1 = 121. 160 counts 4 sides for every square, but each new square shares a side so only adds 3. 120 forgets the + 1 for the first left-hand side, and 43 adds instead of multiplying."),
                    new("A tile design uses 5n + 4 tiles for Pattern n. Ben has 160 tiles. Can he make Pattern 30?",
                        ["No: it needs 270 tiles", "Yes: it needs 154 tiles, leaving 6", "No: it needs 170 tiles", "Yes: it needs 150 tiles, leaving 10"], 1,
                        "Pattern 30 needs 5 × 30 + 4 = 150 + 4 = 154 tiles, and 160 − 154 = 6 left over. 150 forgets the + 4, 170 works out 5 × (30 + 4), and 270 multiplies the 9 tiles in Pattern 1 by 30."),
                    new("A decreasing sequence has nth term 45 − 4n. What is the first negative term?",
                        ["1", "−4", "−3", "−7"], 2,
                        "The 11th term is 45 − 44 = 1, which is still positive. The 12th term is 45 − 48 = −3, the first negative term. −7 is the 13th term, and −4 is the common difference, not a term."),
                ]),

            new LessonSpec(
                Code: "5.2",
                Title: "Finding and Using the nth Term of a Linear Sequence",
                SpecRef: "National Curriculum KS3 · Algebra: Sequences and the nth term",
                ConceptSummary: """
                    In a linear sequence the terms go up or down by the same amount each time, the common difference d. To find the nth term, start with dn, because the d times table also goes up in steps of d. Then compare: work out what you must add to or subtract from dn to reach each term. That adjustment is always first term − d, the term that would come just before the first.

                    For 7, 11, 15, 19 the difference is 4. The 4 times table is 4, 8, 12, 16, and every term is 3 more, so the nth term is 4n + 3. For 20, 17, 14 the difference is −3, and 20 − (−3) = 23, so the nth term is 23 − 3n. Always check with n = 1: 23 − 3 = 20.

                    The nth term also tells you whether a number belongs to the sequence. Set the rule equal to the number and solve. 4n + 3 = 99 gives 4n = 96 and n = 24, a whole number, so 99 is the 24th term. 4n + 3 = 100 gives n = 24.25, and there is no 24.25th term, so 100 is not in the sequence.
                    """,
                DiagramSvg: FindingTheNthTerm,
                DiagramCaption: "Compare the sequence with the 4 times table: every term is 3 more, so the nth term is 4n + 3. Setting 4n + 3 equal to a number and solving shows whether that number is in the sequence.",
                KeyRuleLabel: "nth term of a linear sequence",
                KeyRuleFormula: "nth term = dn + (first term − d)     d = common difference",
                KeyRuleNote: "Check your rule with n = 1 and n = 2. To test whether a number is in the sequence, set the nth term equal to it and solve: a positive whole-number n means yes; a decimal or negative n means no.",
                ExamplePrompt: "Find the nth term of the sequence 20, 17, 14, 11, … and decide whether −40 is a term of the sequence.",
                Steps:
                [
                    new("Step 1 · Find the difference", "20 → 17 → 14 → 11, so d = −3"),
                    new("Step 2 · Start with dn", "−3n"),
                    new("Step 3 · Adjust", "first term − d = 20 − (−3) = 23, so nth term = 23 − 3n"),
                    new("Step 4 · Check n = 1 and n = 2", "23 − 3 = 20 ✓   23 − 6 = 17 ✓"),
                    new("Step 5 · Test −40", "23 − 3n = −40  →  3n = 63  →  n = 21"),
                    new("Step 6 · Conclude", "n is a whole number, so −40 is the 21st term ✓")
                ],
                CommonPitfall: "Writing n + 4 for a sequence that goes up in 4s. 'Add 4' is the term-to-term rule, but the nth term needs 4n, because 4n is what goes up in 4s; n + 4 gives 5, 6, 7, 8, which goes up in 1s. Always test your rule with n = 1 and n = 2 against the sequence.",
                Questions:
                [
                    new("The sequence 5, 8, 11, 14, … has an nth term of the form an + b. What is the value of a, the number multiplying n?",
                        ["5", "3", "1", "8"], 1,
                        "The common difference is 8 − 5 = 3, so the nth term starts 3n (it is 3n + 2). 5 is the first term, not the difference, and 1 is what you get from the trap of writing n + 3."),
                    new("Which is the nth term of 9, 15, 21, 27, …?",
                        ["n + 6", "6n + 9", "6n + 3", "3n + 6"], 2,
                        "The difference is 6, so start with 6n: 6, 12, 18, 24. Each term is 3 more, giving 6n + 3 (check: 6 + 3 = 9). n + 6 confuses 'add 6' with the nth term, and 6n + 9 adds the first term instead of first term − d."),
                    new("Priya says the nth term of 4, 8, 12, 16, … is n + 4. Which statement is correct?",
                        ["She is right, because the sequence adds 4 each time", "She is wrong: it is 4n + 4, because the first term is 4", "She is wrong: it is 4n − 4, because you subtract d", "She is wrong: it is 4n, because n + 4 gives 5, 6, 7, 8"], 3,
                        "The sequence is the 4 times table, so the nth term is 4n, and first term − d = 4 − 4 = 0. Substituting into n + 4 gives 5, 6, 7, 8, which goes up in 1s. 4n + 4 adds the first term and gives 8, 12, 16, …, and 4n − 4 gives 0, 4, 8, …"),
                    new("Find the nth term of 2, 9, 16, 23, …",
                        ["7n − 5", "7n + 2", "n + 7", "2n + 7"], 0,
                        "d = 7, so start with 7n: 7, 14, 21, 28. Each term is 5 less, so the nth term is 7n − 5 (check: 7 − 5 = 2). 7n + 2 adds the first term, and 2n + 7 swaps the first term and the difference."),
                    new("Find the nth term of the decreasing sequence 50, 44, 38, 32, …",
                        ["50 − 6n", "44 − 6n", "6n + 44", "56 − 6n"], 3,
                        "d = −6, and first term − d = 50 − (−6) = 56, so the nth term is 56 − 6n (check: 56 − 6 = 50, 56 − 12 = 44). 50 − 6n gives 44 as the first term, 44 − 6n works out first term − 6 instead of first term − (−6), and 6n + 44 goes up instead of down."),
                    new("Is 150 a term of the sequence with nth term 7n + 3?",
                        ["Yes, it is the 21st term", "No, because 150 ÷ 7 is not a whole number", "Yes, it is the 22nd term", "No, because 150 is even and every term is odd"], 0,
                        "7n + 3 = 150 gives 7n = 147 and n = 21, a whole number, so 150 is the 21st term. Dividing 150 by 7 forgets to subtract the 3 first. The terms 10, 17, 24, … are not all odd."),
                    new("Which of these numbers is not a term of the sequence 3, 8, 13, 18, …?",
                        ["98", "148", "100", "203"], 2,
                        "The nth term is 5n − 2. 5n − 2 = 100 gives 5n = 102 and n = 20.4, which is not whole, so 100 is not a term. 98, 148 and 203 give n = 20, 30 and 41. Every term ends in 3 or 8."),
                    new("Row 1 of a theatre has 14 seats, row 2 has 17 seats, row 3 has 20 seats, and so on. Which row has 62 seats?",
                        ["Row 16", "Row 17", "Row 21", "Row 18"], 1,
                        "The nth term is 3n + 11. 3n + 11 = 62 gives 3n = 51 and n = 17 (check: 3 × 17 + 11 = 62). Row 16 comes from (62 − 14) ÷ 3 = 16, which counts the steps after row 1, not the row number; 21 rounds 62 ÷ 3."),
                    new("The 1st term of a linear sequence is 11 and the 5th term is 31. What is its nth term?",
                        ["4n + 7", "5n + 11", "20n − 9", "5n + 6"], 3,
                        "From the 1st to the 5th term there are 4 steps, and 31 − 11 = 20, so d = 20 ÷ 4 = 5. Then 11 − 5 = 6, giving 5n + 6 (check: 25 + 6 = 31). 4n + 7 divides by 5 instead of 4, counting terms instead of steps."),
                    new("Sequence A has nth term 5n + 1 and sequence B has nth term 3n + 25. For which value of n do the two sequences have the same term?",
                        ["n = 13 (the term is 66)", "n = 3 (the term is 16)", "n = 12 (the term is 61)", "n = 24 (the term is 121)"], 2,
                        "5n + 1 = 3n + 25 gives 2n = 24, so n = 12, and both terms are 61 (5 × 12 + 1 = 3 × 12 + 25). n = 24 forgets to divide by 2, n = 13 adds the 1 instead of subtracting it, and n = 3 adds 5n and 3n."),
                ]),

            new LessonSpec(
                Code: "5.3",
                Title: "Geometric, Fibonacci-Type and Quadratic Sequences",
                SpecRef: "National Curriculum KS3 · Algebra: Geometric and other sequences",
                ConceptSummary: """
                    Not every sequence changes by adding the same amount. In a geometric sequence each term is multiplied by the same number, the common ratio. 3, 6, 12, 24 multiplies by 2, and 81, 27, 9, 3 multiplies by ⅓, which is the same as dividing by 3. In a Fibonacci-type sequence each term is the sum of the two before it, as in 1, 1, 2, 3, 5, 8 or 2, 5, 7, 12, 19.

                    Some sequences are worth knowing by sight: square numbers 1, 4, 9, 16, 25 (n²), cube numbers 1, 8, 27, 64 (n³) and triangular numbers 1, 3, 6, 10, 15, which add 2, then 3, then 4 and count the dots in growing triangles.

                    To classify a sequence, find the first differences. If they are all equal, it is linear. If not, find the differences between them, the second differences. If those are constant, the sequence is quadratic and its nth term contains n². For 2, 5, 10, 17 the first differences are 3, 5, 7 and the second differences are 2, 2. Compare with n² = 1, 4, 9, 16: each term is 1 more, so the nth term is n² + 1.
                    """,
                DiagramSvg: QuadraticDifferences,
                DiagramCaption: "The first differences change, but the second differences are all 2, so the sequence is quadratic. Each term is 1 more than the square number in the same position, so the nth term is n² + 1.",
                KeyRuleLabel: "Classifying sequences",
                KeyRuleFormula: "Same difference → linear;  same ratio (×) → geometric;  add the previous two → Fibonacci-type;  same 2nd difference → quadratic (n²)",
                KeyRuleNote: "Check at least three steps before deciding: 1, 2, 4 could continue 8, 16 (× 2) or 7, 11 (+ 1, + 2, + 3, + 4). Divide a term by the one before to test for a ratio; subtract to find a difference.",
                ExamplePrompt: "Classify each sequence, justify your choice and give the next term.  A: 5, 15, 45, 135   B: 3, 4, 7, 11, 18   C: 4, 7, 12, 19, 28",
                Steps:
                [
                    new("Step 1 · A: test for a ratio", "15 ÷ 5 = 3,  45 ÷ 15 = 3,  135 ÷ 45 = 3"),
                    new("Step 2 · A is geometric (× 3)", "next term = 135 × 3 = 405"),
                    new("Step 3 · B: test the sums", "3 + 4 = 7,  4 + 7 = 11,  7 + 11 = 18"),
                    new("Step 4 · B is Fibonacci-type", "next term = 11 + 18 = 29"),
                    new("Step 5 · C: find the differences", "1st: 3, 5, 7, 9   2nd: 2, 2, 2"),
                    new("Step 6 · C is quadratic (n² + 3)", "next 1st difference 11, so 28 + 11 = 39")
                ],
                CommonPitfall: "Calling any sequence that grows faster and faster 'geometric'. 2, 5, 10, 17 is not geometric: 5 ÷ 2 = 2.5 but 10 ÷ 5 = 2, so there is no common ratio. Its second differences are constant, so it is quadratic. A rule that fits only the first pair of terms is not the rule: test every step.",
                Questions:
                [
                    new("What type of sequence is 2, 8, 32, 128, …?",
                        ["Linear: add 6 each time", "Geometric: multiply by 4 each time", "Fibonacci-type: add the two previous terms", "Quadratic: the second differences are constant"], 1,
                        "8 ÷ 2 = 4, 32 ÷ 8 = 4 and 128 ÷ 32 = 4, so there is a common ratio of 4. 'Add 6' fits only 2 → 8, and the differences 6, 24, 96 give second differences 18, 72, which are not constant."),
                    new("What is the next term of the geometric sequence 81, 27, 9, 3, …?",
                        ["0", "−3", "1", "⅓"], 2,
                        "Each term is divided by 3 (multiplied by ⅓), so the next term is 3 ÷ 3 = 1. 0 and −3 treat it as subtracting a fixed amount. ⅓ is the common ratio, not a term (it is the term after 1)."),
                    new("Which of these is a Fibonacci-type sequence?",
                        ["4, 6, 8, 10, 12", "4, 6, 9, 13, 18", "4, 6, 10, 16, 26", "4, 6, 9, 13.5, 20.25"], 2,
                        "4 + 6 = 10, 6 + 10 = 16 and 10 + 16 = 26, so each term is the sum of the two before. 4, 6, 8, … is linear, 4, 6, 9, 13, 18 adds 2, 3, 4, 5, and the last list multiplies by 1.5, so it is geometric."),
                    new("The triangular numbers begin 1, 3, 6, 10, 15. What are the next two?",
                        ["20, 25", "21, 27", "25, 36", "21, 28"], 3,
                        "The differences are 2, 3, 4, 5, so add 6 then 7: 15 + 6 = 21 and 21 + 7 = 28. 20, 25 keeps adding 5, 21, 27 adds 6 twice, and 25, 36 are square numbers."),
                    new("Which list contains only cube numbers?",
                        ["1, 4, 9, 16", "1, 8, 27, 64", "3, 6, 9, 12", "1, 9, 27, 81"], 1,
                        "1³ = 1, 2³ = 8, 3³ = 27 and 4³ = 64. 1, 4, 9, 16 are square numbers, 3, 6, 9, 12 multiply by 3 instead of cubing, and 1, 9, 27, 81 are powers of 3 (9 and 81 are not cubes)."),
                    new("The first differences of a sequence are 4, 6, 8, 10. What are the second differences, and what type of sequence is it?",
                        ["2, 2, 2, so it is linear", "2, 2, 2, so it is quadratic", "10, 14, 18, so it is quadratic", "4, 6, 8, 10, so it is geometric"], 1,
                        "6 − 4 = 2, 8 − 6 = 2 and 10 − 8 = 2. Constant second differences mean the sequence is quadratic. A linear sequence has constant first differences, and 10, 14, 18 adds neighbouring differences instead of subtracting them."),
                    new("A Fibonacci-type sequence starts 3, 5, … What is its 6th term?",
                        ["34", "21", "13", "55"], 0,
                        "3, 5, 8, 13, 21, 34: each term adds the two before, so the 6th term is 34. 21 is the 5th term, 13 is the 6th term if you just add 2 each time, and 55 is the 7th term."),
                    new("What is the nth term of the quadratic sequence 0, 3, 8, 15, 24, …?",
                        ["n² + 1", "3n − 3", "n² − 1", "2n² − 2"], 2,
                        "First differences 3, 5, 7, 9 and second differences 2, 2, 2, so compare with n² = 1, 4, 9, 16, 25: each term is 1 less, giving n² − 1. 3n − 3 fits only the first two terms, and 2n² − 2 gives 0, 6, 16, …"),
                    new("Sam says 1, 2, 4, 8, 16 and 1, 2, 4, 7, 11 are the same type of sequence because they both start 1, 2, 4. Which statement is correct?",
                        ["He is right: both are geometric because they double at the start", "He is wrong: the first is linear and the second is geometric", "He is right: both are quadratic because their differences grow", "He is wrong: the first is geometric and the second is quadratic"], 3,
                        "1, 2, 4, 8, 16 multiplies by 2 every time. 1, 2, 4, 7, 11 has first differences 1, 2, 3, 4 and second differences 1, 1, 1, so it is quadratic. Matching the first three terms does not make two sequences the same type."),
                    new("The sequence 7, 10, 15, 22, 31, … is quadratic. What is its 10th term?",
                        ["100", "87", "106", "34"], 2,
                        "The second differences are all 2 and each term is 6 more than n², so the nth term is n² + 6 and the 10th term is 100 + 6 = 106. 87 is the 9th term, 100 forgets the + 6, and 34 treats the sequence as linear with difference 3."),
                ]),
        ]);

    private const string TilePattern3nPlus2 = """
        <svg viewBox="0 0 400 240" class="diagram-svg" role="img" aria-label="Tile patterns 1, 2 and 3 with 5, 8 and 11 tiles. Each pattern adds a column of 3 blue tiles and keeps the same 2 amber tiles, so the nth term is 3n + 2. A table shows positions 1, 2, 3, 4 and 100 with terms 5, 8, 11, 14 and 302.">
          <defs>
            <marker id="y8m5-arrow1" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#D97706"/>
            </marker>
          </defs>
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Tile pattern with nth term 3n + 2</text>
          <g stroke="#D97706" stroke-width="1" fill="#FEF3C7">
            <rect x="20" y="52" width="16" height="16"/><rect x="20" y="68" width="16" height="16"/>
            <rect x="90" y="52" width="16" height="16"/><rect x="90" y="68" width="16" height="16"/>
            <rect x="172" y="52" width="16" height="16"/><rect x="172" y="68" width="16" height="16"/>
          </g>
          <g stroke="#2563EB" stroke-width="1" fill="#DBEAFE">
            <rect x="36" y="44" width="16" height="16"/><rect x="36" y="60" width="16" height="16"/><rect x="36" y="76" width="16" height="16"/>
            <rect x="106" y="44" width="16" height="16"/><rect x="106" y="60" width="16" height="16"/><rect x="106" y="76" width="16" height="16"/>
            <rect x="122" y="44" width="16" height="16"/><rect x="122" y="60" width="16" height="16"/><rect x="122" y="76" width="16" height="16"/>
            <rect x="188" y="44" width="16" height="16"/><rect x="188" y="60" width="16" height="16"/><rect x="188" y="76" width="16" height="16"/>
            <rect x="204" y="44" width="16" height="16"/><rect x="204" y="60" width="16" height="16"/><rect x="204" y="76" width="16" height="16"/>
            <rect x="220" y="44" width="16" height="16"/><rect x="220" y="60" width="16" height="16"/><rect x="220" y="76" width="16" height="16"/>
          </g>
          <text x="71" y="62" text-anchor="middle" fill="#B45309" font-size="12" font-weight="700">+3</text>
          <line x1="60" y1="72" x2="82" y2="72" stroke="#D97706" stroke-width="1.5" marker-end="url(#y8m5-arrow1)"/>
          <text x="155" y="62" text-anchor="middle" fill="#B45309" font-size="12" font-weight="700">+3</text>
          <line x1="144" y1="72" x2="166" y2="72" stroke="#D97706" stroke-width="1.5" marker-end="url(#y8m5-arrow1)"/>
          <g text-anchor="middle" font-size="11">
            <text x="36" y="110" fill="#64748B">Pattern 1</text>
            <text x="114" y="110" fill="#64748B">Pattern 2</text>
            <text x="204" y="110" fill="#64748B">Pattern 3</text>
            <text x="36" y="125" fill="#1D4ED8" font-weight="700">5 tiles</text>
            <text x="114" y="125" fill="#1D4ED8" font-weight="700">8 tiles</text>
            <text x="204" y="125" fill="#1D4ED8" font-weight="700">11 tiles</text>
          </g>
          <rect x="248" y="38" width="144" height="96" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="11">
            <text x="320" y="60" fill="#1D4ED8">Each pattern adds</text>
            <text x="320" y="76" fill="#1D4ED8" font-weight="700">a column of 3 → 3n</text>
            <text x="320" y="102" fill="#B45309">2 amber tiles never</text>
            <text x="320" y="118" fill="#B45309" font-weight="700">change → + 2</text>
          </g>
          <rect x="10" y="146" width="378" height="52" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="10" y="146" width="108" height="52" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="343" y="146" width="45" height="52" fill="#ECFDF5" stroke="#059669"/>
          <line x1="10" y1="172" x2="388" y2="172" stroke="#CBD5E1"/>
          <g stroke="#CBD5E1">
            <line x1="163" y1="146" x2="163" y2="198"/><line x1="208" y1="146" x2="208" y2="198"/>
            <line x1="253" y1="146" x2="253" y2="198"/><line x1="298" y1="146" x2="298" y2="198"/>
          </g>
          <text x="18" y="163" fill="#0F172A" font-size="11" font-weight="700">Position n</text>
          <text x="18" y="189" fill="#0F172A" font-size="11" font-weight="700">Term 3n + 2</text>
          <g text-anchor="middle" font-size="12">
            <text x="140.5" y="163" fill="#0F172A">1</text>
            <text x="185.5" y="163" fill="#0F172A">2</text>
            <text x="230.5" y="163" fill="#0F172A">3</text>
            <text x="275.5" y="163" fill="#0F172A">4</text>
            <text x="320.5" y="163" fill="#64748B">…</text>
            <text x="365.5" y="163" fill="#047857" font-weight="700">100</text>
            <text x="140.5" y="189" fill="#1D4ED8" font-weight="700">5</text>
            <text x="185.5" y="189" fill="#1D4ED8" font-weight="700">8</text>
            <text x="230.5" y="189" fill="#1D4ED8" font-weight="700">11</text>
            <text x="275.5" y="189" fill="#1D4ED8" font-weight="700">14</text>
            <text x="320.5" y="189" fill="#64748B">…</text>
            <text x="365.5" y="189" fill="#047857" font-weight="700">302</text>
          </g>
          <text x="200" y="224" text-anchor="middle" fill="#047857" font-size="11.5" font-weight="700">100th term: 3 × 100 + 2 = 302 (straight from n)</text>
        </svg>
        """;

    private const string FindingTheNthTerm = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="A table compares positions 1 to 4, the 4 times table 4, 8, 12, 16 and the sequence 7, 11, 15, 19, which goes up in 4s and is 3 more than 4n each time, so the nth term is 4n + 3. Two panels test numbers: 4n + 3 = 99 gives n = 24, so 99 is a term; 4n + 3 = 100 gives n = 24.25, so 100 is not.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Finding the nth term of 7, 11, 15, 19, …</text>
          <rect x="12" y="32" width="300" height="78" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="12" y="32" width="100" height="78" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g stroke="#CBD5E1">
            <line x1="12" y1="58" x2="312" y2="58"/><line x1="12" y1="84" x2="312" y2="84"/>
            <line x1="162" y1="32" x2="162" y2="110"/><line x1="212" y1="32" x2="212" y2="110"/><line x1="262" y1="32" x2="262" y2="110"/>
          </g>
          <g font-size="11" font-weight="700" fill="#0F172A">
            <text x="20" y="49">Position n</text>
            <text x="20" y="75">4n</text>
            <text x="20" y="101">Sequence</text>
          </g>
          <g text-anchor="middle" font-size="12">
            <text x="137" y="49" fill="#0F172A">1</text><text x="187" y="49" fill="#0F172A">2</text>
            <text x="237" y="49" fill="#0F172A">3</text><text x="287" y="49" fill="#0F172A">4</text>
            <text x="137" y="75" fill="#0F766E">4</text><text x="187" y="75" fill="#0F766E">8</text>
            <text x="237" y="75" fill="#0F766E">12</text><text x="287" y="75" fill="#0F766E">16</text>
            <text x="137" y="101" fill="#1D4ED8" font-weight="700">7</text><text x="187" y="101" fill="#1D4ED8" font-weight="700">11</text>
            <text x="237" y="101" fill="#1D4ED8" font-weight="700">15</text><text x="287" y="101" fill="#1D4ED8" font-weight="700">19</text>
          </g>
          <rect x="320" y="58" width="72" height="52" rx="6" fill="#FEF3C7" stroke="#D97706"/>
          <text x="356" y="80" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">+3 each</text>
          <text x="356" y="98" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">→ 4n + 3</text>
          <g fill="none" stroke="#0D9488" stroke-width="1.5">
            <path d="M 137 113 Q 162 130 187 113"/>
            <path d="M 187 113 Q 212 130 237 113"/>
            <path d="M 237 113 Q 262 130 287 113"/>
          </g>
          <g text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">
            <text x="162" y="140">+4</text><text x="212" y="140">+4</text><text x="262" y="140">+4</text>
          </g>
          <text x="200" y="161" text-anchor="middle" fill="#0F172A" font-size="11.5">d = 4, so start with 4n.  First term − d = 7 − 4 = 3</text>
          <rect x="12" y="172" width="184" height="88" rx="8" fill="#ECFDF5" stroke="#059669"/>
          <g text-anchor="middle" font-size="11.5">
            <text x="104" y="192" fill="#0F172A" font-weight="700">Is 99 a term?</text>
            <text x="104" y="210" fill="#0F172A">4n + 3 = 99</text>
            <text x="104" y="228" fill="#0F172A">4n = 96, so n = 24</text>
            <text x="104" y="248" fill="#047857" font-weight="700">whole number → yes ✓</text>
          </g>
          <rect x="204" y="172" width="184" height="88" rx="8" fill="#FEF2F2" stroke="#DC2626"/>
          <g text-anchor="middle" font-size="11.5">
            <text x="296" y="192" fill="#0F172A" font-weight="700">Is 100 a term?</text>
            <text x="296" y="210" fill="#0F172A">4n + 3 = 100</text>
            <text x="296" y="228" fill="#0F172A">4n = 97, so n = 24.25</text>
            <text x="296" y="248" fill="#B91C1C" font-weight="700">not whole → no ✗</text>
          </g>
        </svg>
        """;

    private const string QuadraticDifferences = """
        <svg viewBox="0 0 400 250" class="diagram-svg" role="img" aria-label="The sequence 2, 5, 10, 17, 26 with first differences 3, 5, 7, 9 and second differences 2, 2, 2, showing it is quadratic. Below, the square numbers 1, 4, 9, 16, 25 sit above the terms, which are each 1 more, so the nth term is n² + 1.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Spotting a quadratic sequence: 2, 5, 10, 17, 26</text>
          <g font-size="11" fill="#64748B">
            <text x="12" y="60">Terms</text>
            <text x="12" y="104">1st differences</text>
            <text x="12" y="148">2nd differences</text>
          </g>
          <g stroke="#CBD5E1" stroke-width="1.2">
            <line x1="130" y1="68" x2="156" y2="90"/><line x1="182" y1="68" x2="156" y2="90"/>
            <line x1="182" y1="68" x2="208" y2="90"/><line x1="234" y1="68" x2="208" y2="90"/>
            <line x1="234" y1="68" x2="260" y2="90"/><line x1="286" y1="68" x2="260" y2="90"/>
            <line x1="286" y1="68" x2="312" y2="90"/><line x1="338" y1="68" x2="312" y2="90"/>
            <line x1="156" y1="108" x2="182" y2="134"/><line x1="208" y1="108" x2="182" y2="134"/>
            <line x1="208" y1="108" x2="234" y2="134"/><line x1="260" y1="108" x2="234" y2="134"/>
            <line x1="260" y1="108" x2="286" y2="134"/><line x1="312" y1="108" x2="286" y2="134"/>
          </g>
          <g fill="#DBEAFE" stroke="#2563EB">
            <rect x="114" y="44" width="32" height="24" rx="4"/><rect x="166" y="44" width="32" height="24" rx="4"/>
            <rect x="218" y="44" width="32" height="24" rx="4"/><rect x="270" y="44" width="32" height="24" rx="4"/>
            <rect x="322" y="44" width="32" height="24" rx="4"/>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#1D4ED8">
            <text x="130" y="61">2</text><text x="182" y="61">5</text><text x="234" y="61">10</text>
            <text x="286" y="61">17</text><text x="338" y="61">26</text>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#0F766E">
            <text x="156" y="104">+3</text><text x="208" y="104">+5</text><text x="260" y="104">+7</text><text x="312" y="104">+9</text>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#B45309">
            <text x="182" y="148">+2</text><text x="234" y="148">+2</text><text x="286" y="148">+2</text>
          </g>
          <text x="200" y="174" text-anchor="middle" fill="#B45309" font-size="11.5" font-weight="700">Second differences all 2 → quadratic, so it contains n²</text>
          <rect x="12" y="188" width="376" height="54" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g font-size="11" font-weight="700">
            <text x="24" y="208" fill="#6D28D9">n²</text>
            <text x="24" y="232" fill="#047857">n² + 1 (add 1)</text>
          </g>
          <g text-anchor="middle" font-size="12">
            <text x="130" y="208" fill="#6D28D9">1</text><text x="182" y="208" fill="#6D28D9">4</text>
            <text x="234" y="208" fill="#6D28D9">9</text><text x="286" y="208" fill="#6D28D9">16</text>
            <text x="338" y="208" fill="#6D28D9">25</text>
            <text x="130" y="232" fill="#047857" font-weight="700">2</text><text x="182" y="232" fill="#047857" font-weight="700">5</text>
            <text x="234" y="232" fill="#047857" font-weight="700">10</text><text x="286" y="232" fill="#047857" font-weight="700">17</text>
            <text x="338" y="232" fill="#047857" font-weight="700">26</text>
          </g>
        </svg>
        """;
}
