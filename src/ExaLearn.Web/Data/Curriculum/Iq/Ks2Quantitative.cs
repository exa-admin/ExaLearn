using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS2 (Years 3–6) number reasoning: number series, number pairs that share a rule, and missing numbers.</summary>
public static class Ks2Quantitative
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS2", "Quantitative", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("What comes next?  2,  4,  6,  8,  ?", ["9", "10", "12", "16"], 1,
            "The numbers go up by 2 each time: 8 + 2 = 10."),
        Q("What comes next?  5,  10,  15,  20,  ?", ["22", "30", "25", "24"], 2,
            "This is counting in fives: 20 + 5 = 25."),
        Q("What comes next?  30,  27,  24,  21,  ?", ["20", "19", "17", "18"], 3,
            "The numbers go down by 3 each time: 21 − 3 = 18."),
        Q("What comes next?  1,  2,  4,  8,  ?", ["16", "10", "12", "14"], 0,
            "Each number is double the one before: 8 × 2 = 16."),
        Q("What comes next?  1,  4,  9,  16,  ?", ["20", "24", "25", "32"], 2,
            "These are square numbers: 1×1, 2×2, 3×3, 4×4, so next is 5×5 = 25. You can also see the jumps grow: +3, +5, +7, +9."),
        Q("What comes next?  3,  4,  6,  9,  13,  ?", ["18", "17", "16", "19"], 0,
            "The jump gets one bigger each time: +1, +2, +3, +4, so next is +5. 13 + 5 = 18."),
        Q("These number pairs follow one rule:  2 → 6,  5 → 15,  7 → 21.  What does 9 change into?", ["18", "24", "27", "30"], 2,
            "Each number is multiplied by 3: 2 × 3 = 6, 5 × 3 = 15, 7 × 3 = 21. So 9 × 3 = 27."),
        Q("These number pairs follow one rule:  3 → 8,  6 → 11,  10 → 15.  What does 14 change into?", ["19", "20", "18", "24"], 0,
            "Each number has 5 added: 3 + 5 = 8, 6 + 5 = 11, 10 + 5 = 15. So 14 + 5 = 19."),
        Q("These number pairs follow one rule:  20 → 10,  14 → 7,  8 → 4.  What does 30 change into?", ["10", "20", "25", "15"], 3,
            "Each number is halved: half of 20 is 10, half of 14 is 7, half of 8 is 4. Half of 30 is 15."),
        Q("What number goes in the box?  7 + □ = 15", ["7", "8", "9", "22"], 1,
            "Count on from 7 to 15, or work out 15 − 7 = 8. Check: 7 + 8 = 15."),
        Q("What number goes in the box?  □ × 4 = 28", ["6", "8", "7", "24"], 2,
            "Use the 4 times table: 7 × 4 = 28, so the box is 7. Or divide: 28 ÷ 4 = 7."),
        Q("What comes next?  100,  90,  81,  73,  ?", ["65", "66", "64", "63"], 1,
            "The amount taken away gets one smaller each time: −10, −9, −8, so next is −7. 73 − 7 = 66."),
        Q("Both sides must balance:  6 + 6 = 3 × □", ["2", "3", "6", "4"], 3,
            "The left side is 6 + 6 = 12. The right side must also be 12, and 3 × 4 = 12."),
        Q("These number pairs follow one rule:  4 → 9,  6 → 13,  10 → 21.  What does 5 change into?", ["10", "11", "12", "15"], 1,
            "Each number is doubled, then 1 is added: 4 → 8 → 9, 6 → 12 → 13, 10 → 20 → 21. So 5 → 10 → 11."),
        Q("What comes next?  2,  5,  11,  23,  ?", ["46", "35", "47", "45"], 2,
            "Each number is doubled, then 1 is added: 2 → 5, 5 → 11, 11 → 23. So 23 × 2 + 1 = 47."),
        Q("Which number is the odd one out?  12,  18,  30,  25", ["12", "18", "30", "25"], 3,
            "12, 18 and 30 are all in the 6 times table (and are all even). 25 is not."),
        Q("I think of a number, double it and add 3. The answer is 17. What was my number?", ["7", "10", "8", "6"], 0,
            "Work backwards: 17 − 3 = 14, and half of 14 is 7. Check: 7 doubled is 14, and 14 + 3 = 17."),
        Q("What comes next?  81,  27,  9,  3,  ?", ["0", "2", "1", "6"], 2,
            "Each number is divided by 3: 81 ÷ 3 = 27, 27 ÷ 3 = 9, 9 ÷ 3 = 3. So 3 ÷ 3 = 1."),
        Q("In a number pyramid, each brick is the sum of the two bricks below it. The two bottom bricks are 8 and 13. What is the brick above them?", ["21", "5", "20", "104"], 0,
            "Add the two bricks underneath: 8 + 13 = 21."),
        Q("What comes next?  1,  1,  2,  3,  5,  8,  ?", ["11", "12", "13", "16"], 2,
            "Each number is the sum of the two before it: 1 + 1 = 2, 1 + 2 = 3, 2 + 3 = 5, 3 + 5 = 8. So 5 + 8 = 13."),
        Q("A rule turns 3 into 12 and 5 into 20. Using the same rule, which number is turned into 36?", ["8", "32", "40", "9"], 3,
            "The rule is multiply by 4: 3 × 4 = 12 and 5 × 4 = 20. Which number times 4 makes 36? 9 × 4 = 36."),
        Q("Which number is exactly halfway between 20 and 50?", ["30", "35", "40", "25"], 1,
            "The gap from 20 to 50 is 30, and half of 30 is 15. 20 + 15 = 35, and 35 + 15 = 50."),
        Q("What comes next?  64,  32,  16,  8,  ?", ["6", "2", "0", "4"], 3,
            "Each number is half of the one before: half of 8 is 4."),
        Q("Three numbers in a row add up to 30. Each number is 1 more than the one before. What is the middle number?", ["9", "10", "11", "15"], 1,
            "The middle number is the total shared equally by 3: 30 ÷ 3 = 10. Check: 9 + 10 + 11 = 30."),
    ];
}
