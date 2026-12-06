using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS3 (Years 7–9) number reasoning: series with two-step rules, number pairs, bracket puzzles and short problems.</summary>
public static class Ks3Quantitative
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS3", "Quantitative", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("What comes next?  3,  7,  15,  31,  ?", ["47", "62", "63", "65"], 2,
            "Each term is double the one before plus 1: 31 × 2 + 1 = 63. Equally, the differences double: +4, +8, +16, +32."),
        Q("What comes next?  2,  3,  5,  8,  12,  ?", ["17", "16", "15", "18"], 0,
            "The differences grow by one each time: +1, +2, +3, +4, so next is +5. 12 + 5 = 17."),
        Q("What comes next?  1,  8,  27,  64,  ?", ["81", "100", "125", "216"], 2,
            "These are the cube numbers 1³, 2³, 3³, 4³, so next is 5³ = 125. 216 is 6³, one step too far."),
        Q("These number pairs follow one rule:  4 → 13,  7 → 22,  10 → 31.  What does 6 change into?", ["18", "19", "20", "25"], 1,
            "Multiply by 3 and add 1: 4 → 13, 7 → 22, 10 → 31. So 6 × 3 + 1 = 19."),
        Q("These number pairs follow one rule:  5 → 24,  6 → 35,  8 → 63.  What does 9 change into?", ["72", "81", "99", "80"], 3,
            "Square the number and subtract 1: 25 − 1, 36 − 1, 64 − 1. So 9² − 1 = 80. 81 forgets the subtraction."),
        Q("The number in brackets is made from the two outside it in the same way each time:  2 (10) 3,   4 (22) 7,   5 (?) 6", ["30", "22", "11", "32"], 1,
            "Add the outside numbers and double: (2 + 3) × 2 = 10 and (4 + 7) × 2 = 22. So (5 + 6) × 2 = 22."),
        Q("What number goes in the box?  3 × □ − 4 = 20", ["6", "7", "8", "9"], 2,
            "Undo the steps in reverse: 20 + 4 = 24, then 24 ÷ 3 = 8. Check: 3 × 8 − 4 = 20."),
        Q("What comes next?  144,  121,  100,  81,  ?", ["72", "64", "69", "60"], 1,
            "These are square numbers going down: 12², 11², 10², 9², so next is 8² = 64."),
        Q("What comes next?  5,  6,  8,  12,  20,  ?", ["36", "28", "32", "40"], 0,
            "The differences double each time: +1, +2, +4, +8, so next is +16. 20 + 16 = 36."),
        Q("A number is multiplied by 4 and then 6 is subtracted, giving 30. What was the number?", ["6", "9", "24", "8"], 1,
            "Work backwards: 30 + 6 = 36, and 36 ÷ 4 = 9. Check: 9 × 4 − 6 = 30."),
        Q("What comes next?  2,  6,  18,  54,  ?", ["108", "72", "216", "162"], 3,
            "Each term is 3 times the one before: 54 × 3 = 162. 108 doubles instead of trebling."),
        Q("Which number is the odd one out?  17,  23,  27,  31", ["17", "23", "27", "31"], 2,
            "17, 23 and 31 are prime numbers. 27 is not prime because 27 = 3 × 9."),
        Q("These number pairs follow one rule:  12 → 5,  20 → 9,  30 → 14.  What does 44 change into?", ["21", "22", "23", "20"], 0,
            "Halve the number and subtract 1: 6 − 1, 10 − 1, 15 − 1. So 44 ÷ 2 − 1 = 21."),
        Q("The mean of four numbers is 9. Three of the numbers are 6, 8 and 12. What is the fourth number?", ["12", "11", "9", "10"], 3,
            "A mean of 9 for four numbers means a total of 4 × 9 = 36. The three known numbers total 26, so the fourth is 36 − 26 = 10."),
        Q("What comes next?  1,  3,  6,  10,  15,  ?", ["18", "20", "21", "25"], 2,
            "These are the triangular numbers: the differences are +2, +3, +4, +5, so next is +6. 15 + 6 = 21."),
        Q("What comes next?  80,  40,  20,  10,  ?", ["0", "5", "2", "8"], 1,
            "Each term is half of the one before: 10 ÷ 2 = 5. Halving never jumps straight to 0."),
        Q("In a magic square every row, column and diagonal adds up to 15. One row starts 3, 5. What is the third number in that row?", ["7", "4", "9", "2"], 0,
            "The row must total 15, and 3 + 5 = 8, so the missing number is 15 − 8 = 7."),
        Q("Two numbers add up to 20 and have a difference of 4. What is the larger number?", ["8", "10", "16", "12"], 3,
            "Half of 20 is 10; move 2 either way to make a difference of 4: 12 and 8. Check: 12 + 8 = 20 and 12 − 8 = 4."),
    ];
}
