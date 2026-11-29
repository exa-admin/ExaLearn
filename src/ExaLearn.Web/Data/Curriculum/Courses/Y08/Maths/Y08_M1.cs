namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Indices and standard form.</summary>
public static class Y08_M1
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M1",
        Title: "Indices & Standard Form",
        DisplayOrder: 1,
        Lessons:
        [
            new LessonSpec(
                Code: "1.1",
                Title: "The Laws of Indices (Including Zero and Negative Indices)",
                SpecRef: "National Curriculum KS3 · Number: index notation and the laws of indices",
                ConceptSummary: """
                    An index (or power) tells you how many copies of the base are multiplied together: 2³ means 2 × 2 × 2. Writing the factors out in full shows why the laws of indices work. 2³ × 2² = (2 × 2 × 2) × (2 × 2) = 2⁵, so to multiply powers of the same base you add the indices. In 2⁵ ÷ 2², two of the 2s cancel and 2³ is left, so to divide you subtract. (2³)² = 2³ × 2³ = 2⁶, so a power of a power multiplies the indices.

                    With algebraic terms, deal with the numbers and the letters separately. In 3x⁴ × 5x², multiply 3 × 5 = 15 and add 4 + 2 = 6 to get 15x⁶. In 12y⁷ ÷ 4y³, divide 12 ÷ 4 = 3 and subtract 7 − 3 = 4 to get 3y⁴.

                    Now count down: 2³ = 8, 2² = 4, 2¹ = 2. Each time the index drops by 1 the value halves, so 2⁰ = 1, 2⁻¹ = ½ and 2⁻² = ¼. That is why a⁰ = 1 for any non-zero a, and a⁻ⁿ = 1/aⁿ. A negative index gives a fraction (the reciprocal), never a negative number: 3⁻² = 1/9.
                    """,
                DiagramSvg: LawsOfIndices,
                DiagramCaption: "The top panel writes the factors out in full to show why the indices are added. The bottom row halves at every step, which is why 2⁰ = 1 and 2⁻¹ = ½.",
                KeyRuleLabel: "The laws of indices",
                KeyRuleFormula: "aᵐ × aⁿ = aᵐ⁺ⁿ   aᵐ ÷ aⁿ = aᵐ⁻ⁿ   (aᵐ)ⁿ = aᵐⁿ   a⁰ = 1   a⁻ⁿ = 1/aⁿ",
                KeyRuleNote: "The laws only work when the bases are the same. Coefficients are multiplied or divided as ordinary numbers; only the indices are added or subtracted. a⁰ = 1 for any non-zero a.",
                ExamplePrompt: "Simplify (6a⁵ × 2a³) ÷ 4a², then write 5⁻² as a fraction.",
                Steps:
                [
                    new("Step 1 · Multiply the numbers", "6 × 2 = 12"),
                    new("Step 2 · Add the indices", "a⁵ × a³ = a⁵⁺³ = a⁸, so 12a⁸"),
                    new("Step 3 · Divide", "12 ÷ 4 = 3 and a⁸ ÷ a² = a⁸⁻² = a⁶"),
                    new("Step 4 · Answer", "(6a⁵ × 2a³) ÷ 4a² = 3a⁶"),
                    new("Step 5 · Negative index", "5⁻² = 1/5² = 1/25")
                ],
                CommonPitfall: "Three classic traps. 5⁰ = 1, not 0: counting down the powers divides by the base each time, so 5⁰ = 5 ÷ 5 = 1. 3⁻² = 1/9, not −9: a negative index makes a reciprocal, not a negative number. And 2³ × 2⁴ = 2⁷, not 4⁷: the base stays the same and only the indices are added.",
                Questions:
                [
                    new("Which of these is equal to 7⁵?",
                        ["7 × 7 × 7 × 7 × 7", "7 × 5", "5 × 5 × 5 × 5 × 5 × 5 × 5", "7 + 7 + 7 + 7 + 7"], 0,
                        "The index 5 means five 7s multiplied together. 7 × 5 = 35 treats the index as a multiplier, and 7 + 7 + 7 + 7 + 7 adds instead of multiplying."),
                    new("Simplify 3⁴ × 3⁶, leaving your answer as a power of 3.",
                        ["3¹⁰", "3²⁴", "9¹⁰", "3²"], 0,
                        "Same base, so add the indices: 4 + 6 = 10, giving 3¹⁰. 3²⁴ multiplies the indices, and 9¹⁰ wrongly multiplies the bases as well."),
                    new("What is the value of 8⁰?",
                        ["1", "0", "8", "1/8"], 0,
                        "8¹ = 8, and stepping the index down by 1 divides by 8, so 8⁰ = 8 ÷ 8 = 1. Any non-zero number to the power 0 is 1, not 0."),
                    new("Simplify m⁹ ÷ m³.",
                        ["m⁶", "m³", "m¹²", "m²⁷"], 0,
                        "Dividing powers of the same base means subtracting the indices: 9 − 3 = 6, so m⁶. m³ comes from dividing the indices (9 ÷ 3) instead of subtracting."),
                    new("Simplify (k⁴)³.",
                        ["k¹²", "k⁷", "k⁶⁴", "3k⁴"], 0,
                        "(k⁴)³ = k⁴ × k⁴ × k⁴ = k¹², so a power of a power multiplies the indices: 4 × 3 = 12. k⁷ adds them, and k⁶⁴ works out 4³."),
                    new("Simplify 4x³ × 7x⁵.",
                        ["28x⁸", "11x⁸", "28x¹⁵", "11x¹⁵"], 0,
                        "Multiply the coefficients (4 × 7 = 28) and add the indices (3 + 5 = 8), giving 28x⁸. 11x⁸ adds the coefficients instead of multiplying them."),
                    new("Write 2⁻⁴ as a fraction.",
                        ["1/16", "−16", "−8", "1/8"], 0,
                        "A negative index means the reciprocal: 2⁻⁴ = 1/2⁴ = 1/16. It is never a negative number, and 1/8 comes from working out 2 × 4 instead of 2⁴."),
                    new("Simplify 20y⁸ ÷ 5y².",
                        ["4y⁶", "4y⁴", "15y⁶", "100y¹⁰"], 0,
                        "Divide the coefficients (20 ÷ 5 = 4) and subtract the indices (8 − 2 = 6), giving 4y⁶. 4y⁴ divides the indices, and 15y⁶ subtracts the coefficients."),
                    new("A rectangle has an area of 24n⁸ cm² and a width of 3n⁴ cm. What is its length?",
                        ["8n⁴ cm", "8n² cm", "21n⁴ cm", "8n¹² cm"], 0,
                        "Length = area ÷ width = 24n⁸ ÷ 3n⁴. Divide 24 ÷ 3 = 8 and subtract 8 − 4 = 4, giving 8n⁴ cm. 8n² divides the indices instead of subtracting them."),
                    new("Ella wrote: 5⁰ + 4⁻¹ = 0 + (−4) = −4. What is the correct value of 5⁰ + 4⁻¹?",
                        ["1¼", "−4", "−3", "5¼"], 0,
                        "5⁰ = 1 and 4⁻¹ = 1/4, so the total is 1 + ¼ = 1¼. Ella made both classic mistakes; −3 fixes only the 5⁰ and 5¼ wrongly takes 5⁰ as 5.")
                ]),
            new LessonSpec(
                Code: "1.2",
                Title: "Writing and Ordering Numbers in Standard Form",
                SpecRef: "National Curriculum KS3 · Number: interpret and compare numbers in standard form",
                ConceptSummary: """
                    Standard form is a short way to write very large and very small numbers. A number in standard form looks like A × 10ⁿ, where A is at least 1 but less than 10, and n is an integer. Scientists use it all the time: the Earth is about 150 000 000 km from the Sun, which is 1.5 × 10⁸ km, and a red blood cell is about 0.000 007 m across, which is 7 × 10⁻⁶ m.

                    To convert, put the decimal point just after the first non-zero digit to make A, then count how many places the point has moved. For a number of 10 or more the power is positive; for a number between 0 and 1 it is negative. For 150 000 000 the point moves 8 places to give 1.5, so n = 8.

                    To order numbers in standard form, compare the powers first: the bigger the power, the bigger the number, and remember −6 is smaller than −4. Only when the powers match do you compare the A values. Always check A really is between 1 and 10: 34 × 10⁴ is not standard form, because 34 = 3.4 × 10, so it becomes 3.4 × 10⁵. In the same way, 0.6 × 10³ = 6 × 10².
                    """,
                DiagramSvg: WritingStandardForm,
                DiagramCaption: "Count how many places the decimal point moves to make A: 8 places for the Earth–Sun distance gives a positive power, 6 places for a blood cell gives a negative power. The red panel fixes A values outside 1 ≤ A < 10.",
                KeyRuleLabel: "Standard form",
                KeyRuleFormula: "A × 10ⁿ   where 1 ≤ A < 10 and n is an integer",
                KeyRuleNote: "Positive n for numbers of 10 or more, negative n for numbers between 0 and 1. To order, compare the powers first, then compare A only when the powers are the same.",
                ExamplePrompt: "Write 2 600 000 and 0.000 43 in standard form. Then put 2.6 × 10⁶, 4.3 × 10⁻⁴, 8 × 10⁵ and 9.1 × 10⁻⁴ in order, smallest first.",
                Steps:
                [
                    new("Step 1 · Large number", "2 600 000: point moves 6 places → 2.6 × 10⁶"),
                    new("Step 2 · Small number", "0.000 43: point moves 4 places → 4.3 × 10⁻⁴"),
                    new("Step 3 · Sort by power", "10⁻⁴, 10⁻⁴, 10⁵, 10⁶"),
                    new("Step 4 · Same power: compare A", "4.3 < 9.1, so 4.3 × 10⁻⁴ comes first"),
                    new("Step 5 · Order", "4.3 × 10⁻⁴, 9.1 × 10⁻⁴, 8 × 10⁵, 2.6 × 10⁶")
                ],
                CommonPitfall: "Leaving A outside the range 1 ≤ A < 10. 34 × 10⁴ is not standard form: 34 = 3.4 × 10, so it becomes 3.4 × 10⁵ (the power goes up by 1). 0.6 × 10³ becomes 6 × 10² (the power goes down by 1). When ordering, 9 × 10⁻⁵ is smaller than 1 × 10⁻⁴, because −5 is less than −4.",
                Questions:
                [
                    new("Which of these numbers is written correctly in standard form?",
                        ["6.02 × 10⁵", "60.2 × 10⁴", "0.602 × 10⁶", "602 × 10³"], 0,
                        "In standard form A must satisfy 1 ≤ A < 10, and only 6.02 does. All four have the same value, but 60.2 and 602 are too big and 0.602 is too small."),
                    new("Write 380 000 in standard form.",
                        ["3.8 × 10⁵", "3.8 × 10⁴", "38 × 10⁴", "3.8 × 10⁶"], 0,
                        "The point moves 5 places to make 3.8, so 380 000 = 3.8 × 10⁵. 3.8 × 10⁴ comes from counting the four zeros instead of the places moved."),
                    new("Write 0.0009 in standard form.",
                        ["9 × 10⁻⁴", "9 × 10⁻³", "9 × 10⁴", "0.9 × 10⁻³"], 0,
                        "The point moves 4 places to the right to make 9, so 0.0009 = 9 × 10⁻⁴. 9 × 10⁻³ counts only the three zeros after the point; 9 × 10⁴ is a large number."),
                    new("Write 5.06 × 10⁴ as an ordinary number.",
                        ["50 600", "5 060 000", "5 060", "0.000 506"], 0,
                        "5.06 × 10 000 = 50 600: the point moves 4 places to the right. 5 060 000 comes from writing four extra zeros after 506 instead of moving the point."),
                    new("Write 2.3 × 10⁻⁵ as an ordinary number.",
                        ["0.000 023", "0.000 23", "0.000 002 3", "230 000"], 0,
                        "A negative power makes a small number: move the point 5 places to the left, giving 0.000 023. 0.000 23 moves it only 4 places, and 230 000 moves it the wrong way."),
                    new("The Moon is about 384 000 km from the Earth. Write this distance in standard form.",
                        ["3.84 × 10⁵ km", "384 × 10³ km", "3.84 × 10³ km", "3.84 × 10⁶ km"], 0,
                        "Putting the point after the 3 moves it 5 places, so 384 000 = 3.84 × 10⁵ km. 384 × 10³ has the right value but A is not between 1 and 10."),
                    new("Average distances from the Sun: Mercury 5.8 × 10⁷ km, Mars 2.3 × 10⁸ km, Jupiter 7.8 × 10⁸ km, Saturn 1.4 × 10⁹ km. Which planet is furthest from the Sun?",
                        ["Saturn", "Jupiter", "Mercury", "Mars"], 0,
                        "Compare the powers first: 10⁹ is the biggest, so Saturn (1.4 × 10⁹ km, about 1 400 000 000 km) is furthest. Jupiter has the biggest A value, but its power is only 10⁸."),
                    new("Put these in order, smallest first: 4.1 × 10⁻³, 6 × 10⁻⁵, 2.7 × 10⁻³, 8 × 10⁻⁴.",
                        ["6 × 10⁻⁵, 8 × 10⁻⁴, 2.7 × 10⁻³, 4.1 × 10⁻³", "2.7 × 10⁻³, 4.1 × 10⁻³, 8 × 10⁻⁴, 6 × 10⁻⁵", "2.7 × 10⁻³, 4.1 × 10⁻³, 6 × 10⁻⁵, 8 × 10⁻⁴", "6 × 10⁻⁵, 8 × 10⁻⁴, 4.1 × 10⁻³, 2.7 × 10⁻³"], 0,
                        "−5 < −4 < −3, so 6 × 10⁻⁵ (0.000 06) is smallest, then 8 × 10⁻⁴ (0.0008). The two 10⁻³ numbers are ordered by A: 2.7 before 4.1. Ordering by A alone ignores the powers."),
                    new("Write 0.8 × 10⁴ correctly in standard form.",
                        ["8 × 10³", "8 × 10⁵", "8 × 10⁴", "80 × 10²"], 0,
                        "0.8 × 10⁴ = 8 000. Making A bigger (0.8 to 8) means the power must go down by 1, so 8 × 10³. 8 × 10⁵ moves the power the wrong way."),
                    new("Write 52 × 10⁻³ correctly in standard form.",
                        ["5.2 × 10⁻²", "5.2 × 10⁻⁴", "5.2 × 10⁻³", "0.52 × 10⁻¹"], 0,
                        "52 × 10⁻³ = 0.052. Since 52 = 5.2 × 10, the power goes up by 1: −3 + 1 = −2, giving 5.2 × 10⁻². 5.2 × 10⁻⁴ goes the wrong way, because −4 is lower than −3.")
                ]),
            new LessonSpec(
                Code: "1.3",
                Title: "Calculating with Standard Form",
                SpecRef: "National Curriculum KS3 · Number: standard form and the laws of indices (calculation)",
                ConceptSummary: """
                    To multiply numbers in standard form, multiply the A values and use the index laws on the powers of 10. For (6 × 10⁴) × (3 × 10⁵), work out 6 × 3 = 18 and 10⁴ × 10⁵ = 10⁹, giving 18 × 10⁹. That is not yet standard form, because 18 is bigger than 10. Since 18 = 1.8 × 10, the answer is 1.8 × 10¹⁰. Dividing works the same way: (4.8 × 10⁸) ÷ (1.6 × 10³) = 3 × 10⁵, because 4.8 ÷ 1.6 = 3 and 8 − 3 = 5. If A comes out less than 1, such as 0.5 × 10⁴, readjust the other way to 5 × 10³.

                    Adding and subtracting are different: you cannot add the powers. Convert to ordinary numbers first, or rewrite both numbers with the same power of 10. For example, 3.2 × 10⁴ + 5 × 10³ = 32 000 + 5 000 = 37 000 = 3.7 × 10⁴.

                    On a scientific calculator, enter standard form with the ×10ˣ key (EXP on some models): 6 × 10⁴ is typed as 6, ×10ˣ, 4. Do not also press × 10, or your answer will be 10 times too big.
                    """,
                DiagramSvg: CalculatingStandardForm,
                DiagramCaption: "Work on the A values (blue) and the powers of 10 (violet) separately, then check the result in green. 18 × 10⁹ needs readjusting to 1.8 × 10¹⁰; 3 × 10⁵ is already in standard form.",
                KeyRuleLabel: "Multiplying and dividing in standard form",
                KeyRuleFormula: "(A × 10ᵐ) × (B × 10ⁿ) = (A × B) × 10ᵐ⁺ⁿ   (A × 10ᵐ) ÷ (B × 10ⁿ) = (A ÷ B) × 10ᵐ⁻ⁿ",
                KeyRuleNote: "Afterwards readjust so that 1 ≤ A < 10. To add or subtract, first convert to ordinary numbers or rewrite both numbers with the same power of 10.",
                ExamplePrompt: "Work out (6 × 10⁴) × (3 × 10⁵) and (4.8 × 10⁸) ÷ (1.6 × 10³). Give both answers in standard form.",
                Steps:
                [
                    new("Step 1 · Multiply the A values", "6 × 3 = 18"),
                    new("Step 2 · Add the powers", "10⁴ × 10⁵ = 10⁴⁺⁵ = 10⁹, so 18 × 10⁹"),
                    new("Step 3 · Readjust (18 ≥ 10)", "18 × 10⁹ = 1.8 × 10¹ × 10⁹ = 1.8 × 10¹⁰"),
                    new("Step 4 · Divide the A values", "4.8 ÷ 1.6 = 3"),
                    new("Step 5 · Subtract the powers", "10⁸ ÷ 10³ = 10⁸⁻³ = 10⁵, so 3 × 10⁵")
                ],
                CommonPitfall: "Treating addition like multiplication. 3 × 10⁴ + 2 × 10³ is not 5 × 10⁷ or 5 × 10⁴: convert first, 30 000 + 2 000 = 32 000 = 3.2 × 10⁴. After multiplying or dividing, always check that A is between 1 and 10; an answer such as 18 × 10⁹ is not finished until it is written as 1.8 × 10¹⁰.",
                Questions:
                [
                    new("Work out (2 × 10³) × (4 × 10⁵). Give your answer in standard form.",
                        ["8 × 10⁸", "8 × 10¹⁵", "6 × 10⁸", "8 × 10²"], 0,
                        "Multiply the A values (2 × 4 = 8) and add the powers (3 + 5 = 8), giving 8 × 10⁸. 8 × 10¹⁵ multiplies the powers, and 6 × 10⁸ adds the A values."),
                    new("Work out (8 × 10⁹) ÷ (2 × 10³). Give your answer in standard form.",
                        ["4 × 10⁶", "4 × 10¹²", "6 × 10⁶", "4 × 10³"], 0,
                        "Divide the A values (8 ÷ 2 = 4) and subtract the powers (9 − 3 = 6), giving 4 × 10⁶. 4 × 10¹² adds the powers, 4 × 10³ divides them, and 6 × 10⁶ subtracts the A values."),
                    new("Ravi worked out (5 × 10³) × (4 × 10²) and got 20 × 10⁵. What is his answer in standard form?",
                        ["2 × 10⁶", "2 × 10⁵", "2 × 10⁴", "0.2 × 10⁷"], 0,
                        "20 = 2 × 10, so 20 × 10⁵ = 2 × 10¹ × 10⁵ = 2 × 10⁶. Making A smaller means the power goes up by 1. 2 × 10⁵ forgets to change the power at all."),
                    new("Work out (7 × 10⁶) × (5 × 10⁻²). Give your answer in standard form.",
                        ["3.5 × 10⁵", "3.5 × 10⁴", "35 × 10⁴", "3.5 × 10⁹"], 0,
                        "7 × 5 = 35 and 6 + (−2) = 4, giving 35 × 10⁴. Readjust: 35 = 3.5 × 10, so 3.5 × 10⁵. 3.5 × 10⁹ ignores the minus sign on the −2, and 3.5 × 10⁴ forgets to raise the power."),
                    new("Work out (1.2 × 10⁵) ÷ (4 × 10²). Give your answer in standard form.",
                        ["3 × 10²", "3 × 10³", "0.3 × 10³", "3 × 10⁴"], 0,
                        "1.2 ÷ 4 = 0.3 and 5 − 2 = 3, giving 0.3 × 10³. A is less than 1, so make it bigger and the power smaller: 3 × 10². Check: 120 000 ÷ 400 = 300."),
                    new("Work out 4 × 10⁵ + 3 × 10⁴. Give your answer in standard form.",
                        ["4.3 × 10⁵", "7 × 10⁹", "7 × 10⁵", "7 × 10⁴"], 0,
                        "Convert first: 400 000 + 30 000 = 430 000 = 4.3 × 10⁵. You cannot add the A values or the powers when adding, so 7 × 10⁹ and 7 × 10⁵ are both wrong."),
                    new("Work out 6.2 × 10⁻³ − 4 × 10⁻⁴. Give your answer in standard form.",
                        ["5.8 × 10⁻³", "2.2 × 10⁻³", "2.2 × 10¹", "5.8 × 10⁻⁴"], 0,
                        "Convert: 0.0062 − 0.0004 = 0.0058 = 5.8 × 10⁻³. 2.2 × 10⁻³ subtracts the A values even though the powers are different, and 2.2 × 10¹ subtracts the powers too."),
                    new("Light travels about 3 × 10⁵ km every second and takes about 5 × 10² seconds to reach the Earth from the Sun. About how far is the Earth from the Sun?",
                        ["1.5 × 10⁸ km", "1.5 × 10⁶ km", "8 × 10⁷ km", "1.5 × 10¹⁰ km"], 0,
                        "Distance = speed × time: 3 × 5 = 15 and 5 + 2 = 7, so 15 × 10⁷ = 1.5 × 10⁸ km. 1.5 × 10⁶ km lowers the power when readjusting instead of raising it."),
                    new("Neptune is about 4.5 × 10⁹ km from the Sun and the Earth is about 1.5 × 10⁸ km from the Sun. How many times further from the Sun is Neptune?",
                        ["About 30 times", "About 3 times", "About 300 times", "About 3 000 times"], 0,
                        "(4.5 × 10⁹) ÷ (1.5 × 10⁸): 4.5 ÷ 1.5 = 3 and 9 − 8 = 1, giving 3 × 10¹ = 30. About 3 times looks only at the A values and ignores the powers."),
                    new("A country has a population of 6.4 × 10⁷. Each person throws away about 4 × 10² kg of household waste a year. Estimate the total waste per year, in standard form.",
                        ["2.56 × 10¹⁰ kg", "2.56 × 10⁹ kg", "2.56 × 10⁸ kg", "10.4 × 10⁹ kg"], 0,
                        "6.4 × 4 = 25.6 and 7 + 2 = 9, giving 25.6 × 10⁹. Readjust: 25.6 = 2.56 × 10, so 2.56 × 10¹⁰ kg. 2.56 × 10⁹ moves the point but forgets to raise the power.")
                ])
        ]);

    private const string LawsOfIndices = """
        <svg viewBox="0 0 400 262" class="diagram-svg" role="img" aria-label="Top panel: 2 cubed times 2 squared written out as five 2s multiplied, equal to 2 to the power 5, with 3x to the 4 times 5x squared equals 15x to the 6 and 12y to the 7 divided by 4y cubed equals 3y to the 4. Bottom row: 2 cubed is 8, 2 squared is 4, 2 to the 1 is 2, 2 to the 0 is 1, 2 to the minus 1 is a half, 2 to the minus 2 is a quarter, halving at every step.">
          <defs>
            <marker id="y8m1-arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#D97706"/>
            </marker>
          </defs>
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Writing powers out in full shows the laws</text>
          <rect x="12" y="34" width="376" height="82" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="24" y="54" fill="#1D4ED8" font-size="11.5" font-weight="700">Multiply: add the indices. Divide: subtract them.</text>
          <text x="200" y="78" text-anchor="middle" fill="#0F172A" font-size="13">2³ × 2² = (2×2×2) × (2×2) = 2⁵</text>
          <text x="110" y="104" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">3x⁴ × 5x² = 15x⁶</text>
          <text x="290" y="104" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">12y⁷ ÷ 4y³ = 3y⁴</text>
          <text x="24" y="144" fill="#B45309" font-size="11.5" font-weight="700">Each step down the index divides by 2</text>
          <g font-size="12" text-anchor="middle">
            <rect x="14" y="156" width="52" height="48" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="40" y="175" fill="#1D4ED8" font-weight="700">2³</text>
            <text x="40" y="195" fill="#0F172A">8</text>
            <rect x="78" y="156" width="52" height="48" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="104" y="175" fill="#1D4ED8" font-weight="700">2²</text>
            <text x="104" y="195" fill="#0F172A">4</text>
            <rect x="142" y="156" width="52" height="48" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="168" y="175" fill="#1D4ED8" font-weight="700">2¹</text>
            <text x="168" y="195" fill="#0F172A">2</text>
            <rect x="206" y="156" width="52" height="48" rx="6" fill="#ECFDF5" stroke="#059669"/>
            <text x="232" y="175" fill="#047857" font-weight="700">2⁰</text>
            <text x="232" y="195" fill="#047857" font-weight="700">1</text>
            <rect x="270" y="156" width="52" height="48" rx="6" fill="#EDE9FE" stroke="#7C3AED"/>
            <text x="296" y="175" fill="#6D28D9" font-weight="700">2⁻¹</text>
            <text x="296" y="195" fill="#0F172A">½</text>
            <rect x="334" y="156" width="52" height="48" rx="6" fill="#EDE9FE" stroke="#7C3AED"/>
            <text x="360" y="175" fill="#6D28D9" font-weight="700">2⁻²</text>
            <text x="360" y="195" fill="#0F172A">¼</text>
          </g>
          <g stroke="#D97706" stroke-width="1.5" marker-end="url(#y8m1-arrow)">
            <line x1="67" y1="180" x2="77" y2="180"/>
            <line x1="131" y1="180" x2="141" y2="180"/>
            <line x1="195" y1="180" x2="205" y2="180"/>
            <line x1="259" y1="180" x2="269" y2="180"/>
            <line x1="323" y1="180" x2="333" y2="180"/>
          </g>
          <g fill="#B45309" font-size="10.5" text-anchor="middle" font-weight="700">
            <text x="72" y="220">÷2</text>
            <text x="136" y="220">÷2</text>
            <text x="200" y="220">÷2</text>
            <text x="264" y="220">÷2</text>
            <text x="328" y="220">÷2</text>
          </g>
          <text x="200" y="248" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">So a⁰ = 1 and a⁻ⁿ = 1/aⁿ   (3⁻² = 1/9, not −9)</text>
        </svg>
        """;

    private const string WritingStandardForm = """
        <svg viewBox="0 0 400 290" class="diagram-svg" role="img" aria-label="Three panels. The Earth to Sun distance of 150 000 000 km: the decimal point moves 8 places left, giving 1.5 times 10 to the 8 km, a positive power. A red blood cell of 0.000 007 m: the point moves 6 places right, giving 7 times 10 to the minus 6 m, a negative power. A red panel fixes 34 times 10 to the 4 as 3.4 times 10 to the 5, and 0.6 times 10 cubed as 6 times 10 squared.">
          <defs>
            <marker id="y8m1-move" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#0F172A"/>
            </marker>
          </defs>
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Standard form: A × 10ⁿ with 1 ≤ A &lt; 10</text>
          <rect x="12" y="34" width="376" height="80" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="24" y="53" fill="#1D4ED8" font-size="11.5" font-weight="700">Large: Earth to Sun</text>
          <text x="24" y="82" fill="#0F172A" font-size="13">150 000 000 km</text>
          <line x1="142" y1="78" x2="228" y2="78" stroke="#0F172A" stroke-width="1.5" marker-end="url(#y8m1-move)"/>
          <text x="185" y="68" text-anchor="middle" fill="#0F172A" font-size="10.5">point moves 8 places left</text>
          <text x="240" y="83" fill="#047857" font-size="14" font-weight="700">1.5 × 10⁸ km</text>
          <text x="24" y="104" fill="#1D4ED8" font-size="10.5">10 or more → positive power</text>
          <rect x="12" y="124" width="376" height="80" rx="8" fill="#CCFBF1" stroke="#0D9488"/>
          <text x="24" y="143" fill="#0F766E" font-size="11.5" font-weight="700">Small: red blood cell</text>
          <text x="24" y="172" fill="#0F172A" font-size="13">0.000 007 m</text>
          <line x1="142" y1="168" x2="228" y2="168" stroke="#0F172A" stroke-width="1.5" marker-end="url(#y8m1-move)"/>
          <text x="185" y="158" text-anchor="middle" fill="#0F172A" font-size="10.5">point moves 6 places right</text>
          <text x="240" y="173" fill="#047857" font-size="14" font-weight="700">7 × 10⁻⁶ m</text>
          <text x="24" y="194" fill="#0F766E" font-size="10.5">Between 0 and 1 → negative power</text>
          <rect x="12" y="214" width="376" height="66" rx="8" fill="#FEF2F2" stroke="#DC2626"/>
          <text x="24" y="234" fill="#B91C1C" font-size="11.5" font-weight="700">Not standard form? Fix A, then the power</text>
          <text x="24" y="262" fill="#0F172A" font-size="12.5">34 × 10⁴ → 3.4 × 10⁵</text>
          <text x="214" y="262" fill="#0F172A" font-size="12.5">0.6 × 10³ → 6 × 10²</text>
        </svg>
        """;

    private const string CalculatingStandardForm = """
        <svg viewBox="0 0 400 272" class="diagram-svg" role="img" aria-label="Two calculations split into columns. Multiplying 6 times 10 to the 4 by 3 times 10 to the 5: the A values give 6 times 3 equals 18, the powers give 10 to the 9, so 18 times 10 to the 9, readjusted to 1.8 times 10 to the 10. Dividing 4.8 times 10 to the 8 by 1.6 times 10 cubed: 4.8 divided by 1.6 equals 3, the powers give 10 to the 5, so 3 times 10 to the 5.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Work on A and the powers of 10 separately</text>
          <text x="115" y="44" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">A values</text>
          <text x="285" y="44" text-anchor="middle" fill="#6D28D9" font-size="11" font-weight="700">Powers of 10</text>
          <text x="200" y="66" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Multiply: (6 × 10⁴) × (3 × 10⁵)</text>
          <rect x="40" y="76" width="150" height="32" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="115" y="97" text-anchor="middle" fill="#0F172A" font-size="12.5">6 × 3 = 18</text>
          <rect x="210" y="76" width="150" height="32" rx="6" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="285" y="97" text-anchor="middle" fill="#0F172A" font-size="12.5">10⁴ × 10⁵ = 10⁹</text>
          <rect x="40" y="116" width="320" height="30" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="136" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">18 × 10⁹ = 1.8 × 10 × 10⁹ = 1.8 × 10¹⁰</text>
          <text x="200" y="176" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Divide: (4.8 × 10⁸) ÷ (1.6 × 10³)</text>
          <rect x="40" y="186" width="150" height="32" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="115" y="207" text-anchor="middle" fill="#0F172A" font-size="12.5">4.8 ÷ 1.6 = 3</text>
          <rect x="210" y="186" width="150" height="32" rx="6" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="285" y="207" text-anchor="middle" fill="#0F172A" font-size="12.5">10⁸ ÷ 10³ = 10⁵</text>
          <rect x="40" y="226" width="320" height="30" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="246" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">3 × 10⁵   (1 ≤ 3 &lt; 10, so no readjusting)</text>
        </svg>
        """;
}
