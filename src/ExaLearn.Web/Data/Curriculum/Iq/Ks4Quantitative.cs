using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS4 (Years 10–11) number reasoning: quadratic and geometric series, function pairs, ratio and percentage logic.</summary>
public static class Ks4Quantitative
{
    private static IqQuestion Q(string prompt, string[] options, int correct, string explanation) =>
        IqItem.Q("KS4", "Quantitative", prompt, null, options, correct, explanation);

    public static List<IqQuestion> Questions =>
    [
        Q("What comes next?  0,  3,  8,  15,  24,  ?", ["33", "35", "36", "48"], 1,
            "Each term is one less than a square number: 1² − 1, 2² − 1, … so next is 6² − 1 = 35. The differences also rise by 2: +3, +5, +7, +9, +11."),
        Q("What comes next?  1,  4,  10,  22,  46,  ?", ["90", "92", "94", "96"], 2,
            "Each term is double the previous one plus 2: 46 × 2 + 2 = 94. The differences double: +3, +6, +12, +24, +48."),
        Q("These number pairs follow one rule:  2 → 9,  3 → 28,  4 → 65.  What does 5 change into?", ["124", "125", "126", "150"], 2,
            "Cube the number and add 1: 8 + 1, 27 + 1, 64 + 1. So 5³ + 1 = 126."),
        Q("These number pairs follow one rule:  3 → 6,  4 → 12,  6 → 30.  What does 8 change into?", ["56", "48", "64", "72"], 0,
            "Multiply the number by one less than itself: 3 × 2, 4 × 3, 6 × 5. So 8 × 7 = 56. That is n² − n."),
        Q("The number in brackets is made from the two outside it in the same way each time:  3 (25) 4,   5 (61) 6,   2 (?) 7", ["45", "81", "49", "53"], 3,
            "Add the squares of the outside numbers: 9 + 16 = 25 and 25 + 36 = 61. So 4 + 49 = 53. 81 squares the sum instead."),
        Q("What comes next?  1,  2,  6,  24,  120,  ?", ["240", "600", "720", "840"], 2,
            "The multiplier goes up by one each time: ×2, ×3, ×4, ×5, so next is ×6. 120 × 6 = 720. These are the factorials."),
        Q("If 3x + 5 = 2x + 12, what is the value of x²?", ["49", "7", "14", "17"], 0,
            "Subtract 2x from both sides: x + 5 = 12, so x = 7 and x² = 49. The question asks for x², not x."),
        Q("What comes next?  2,  3,  5,  7,  11,  13,  ?", ["15", "17", "19", "16"], 1,
            "These are the prime numbers in order. 15 = 3 × 5 is not prime, so the next prime after 13 is 17."),
        Q("What comes next?  1,  1/2,  1/4,  1/8,  ?", ["1/10", "1/12", "1/16", "1/9"], 2,
            "Each term is half of the one before, so the denominator doubles: 1/16. It is a geometric sequence with common ratio 1/2."),
        Q("A price rises by 20% and then the new price falls by 20%. Compared with the original, the final price is…", ["the same", "4% higher", "20% lower", "4% lower"], 3,
            "Multiply the multipliers: 1.2 × 0.8 = 0.96, which is 4% lower. The 20% fall is taken from the larger amount, so it removes more than the rise added."),
        Q("What comes next?  4,  9,  19,  39,  79,  ?", ["119", "149", "159", "158"], 2,
            "Each term is double the previous one plus 1: 79 × 2 + 1 = 159. The differences double: +5, +10, +20, +40, +80."),
        Q("These number pairs follow one rule:  16 → 4,  81 → 9,  144 → 12.  What does 225 change into?", ["15", "13", "14", "25"], 0,
            "Each number is replaced by its square root: √16 = 4, √81 = 9, √144 = 12. √225 = 15, because 15 × 15 = 225."),
        Q("Red and blue counters are in the ratio 3 : 5. There are 12 more blue counters than red. How many counters are there altogether?", ["32", "48", "40", "96"], 1,
            "Blue has 5 − 3 = 2 more parts than red, and those 2 parts are 12 counters, so one part is 6. There are 8 parts in total: 8 × 6 = 48."),
        Q("What comes next?  100,  96,  88,  76,  60,  ?", ["40", "44", "36", "48"], 0,
            "The amount subtracted grows by 4 each time: −4, −8, −12, −16, so next is −20. 60 − 20 = 40."),
        Q("Three consecutive odd numbers add up to 81. What is the largest of them?", ["27", "31", "25", "29"], 3,
            "The middle number is the mean: 81 ÷ 3 = 27. The three numbers are 25, 27 and 29, so the largest is 29."),
        Q("The number in brackets is made from the two outside it in the same way each time:  6 (20) 4,   9 (45) 6,   10 (?) 8", ["18", "36", "80", "28"], 1,
            "Subtract the square of the second number from the square of the first: 36 − 16 = 20 and 81 − 36 = 45. So 100 − 64 = 36."),
        Q("A sequence has nth term 3n² − 2. What is the difference between its 5th and 4th terms?", ["21", "29", "27", "33"], 2,
            "5th term: 3 × 25 − 2 = 73. 4th term: 3 × 16 − 2 = 46. The difference is 73 − 46 = 27."),
        Q("What comes next?  2,  5,  4,  7,  6,  9,  ?", ["10", "11", "12", "8"], 3,
            "Two steps alternate: +3, then −1. After 9 the next step is −1, giving 8. Equally, two interleaved series: 2, 4, 6, 8 and 5, 7, 9."),
    ];
}
