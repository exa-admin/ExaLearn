namespace ExaLearn.Web.Data.Curriculum;

public static class MathsKs3Ks4Curriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== YEAR 7 MATHS (5 Topics, 11 Lessons) ====================
        new("MATHS", 7, "Y7-M1", "Directed Numbers, HCF/LCM & Rounding", 1,
        [
            new("1.1", "Operations with Negative Numbers", "UK NC KS3-N1",
                "Subtracting a negative is equivalent to adding a positive: a - (-b) = a + b. When multiplying or dividing two numbers, same signs produce a positive result and different signs produce a negative result.",
                DiagramLibrary.NumberLineRounding, "Movement right increases value; movement left decreases value past zero.",
                "Sign Laws", "(-) × (-) = (+)   |   (+) × (-) = (-)   |   a - (-b) = a + b", "Do NOT confuse addition (-4 + -3 = -7) with multiplication (-4 × -3 = +12)!",
                "Evaluate -6 - (-11) and (-4) × (-7).",
                [new("Step 1 · Double negative", "-6 - (-11) = -6 + 11 = 5"), new("Step 2 · Product of two negatives", "(-4) × (-7) = +28")],
                "Writing -5 + (-3) = +8 is a classic trap — adding two negatives stays MORE negative (-8).",
                [
                    new("Calculate -8 - (-13).", ["5", "-21", "-5", "21"], 0, "-8 + 13 = 5."),
                    new("Calculate (-6) × 7.", ["-42", "42", "-13", "1"], 0, "Different signs give negative: -42."),
                    new("Calculate (-36) ÷ (-4).", ["9", "-9", "-32", "32"], 0, "Same signs give positive: +9."),
                    new("Calculate (-5)².", ["25", "-25", "-10", "10"], 0, "(-5) × (-5) = +25.")
                ]),
            new("1.2", "Prime Factor Trees, HCF & LCM", "UK NC KS3-N2",
                "Every integer greater than 1 can be written uniquely as a product of prime factors. Placing prime factors into a Venn diagram gives HCF (product of the overlap) and LCM (product of all numbers in the Venn).",
                DiagramLibrary.ProbabilityVenn, "Prime factor Venn diagram cleanly separates shared factors (HCF) from all factors (LCM).",
                "Venn Rule", "HCF = Product of intersection  |  LCM = Product of union", "Always write prime factorisation in index form (e.g. 24 = 2³ × 3).",
                "Find the HCF and LCM of 24 and 36.",
                [new("Step 1 · Prime factors", "24 = 2 × 2 × 2 × 3;  36 = 2 × 2 × 3 × 3"), new("Step 2 · Overlap (HCF)", "2 × 2 × 3 = 12"), new("Step 3 · Union (LCM)", "12 × 2 × 3 = 72")],
                "Remember HCF ≤ smaller number, and LCM ≥ larger number!",
                [
                    new("Write 60 as a product of prime factors.", ["2² × 3 × 5", "2 × 3 × 10", "4 × 15", "2³ × 3 × 5"], 0, "60 = 4 × 15 = 2 × 2 × 3 × 5 = 2² × 3 × 5."),
                    new("Find the HCF of 18 and 30.", ["6", "3", "90", "9"], 0, "Shared prime factors: 2 × 3 = 6."),
                    new("Find the LCM of 8 and 12.", ["24", "4", "96", "48"], 0, "Multiples of 12: 12, 24 (divisible by 8) → 24."),
                    new("Buses leave every 12 min and 15 min. If both leave at 09:00, when next together?", ["10:00", "09:30", "09:45", "10:15"], 0, "LCM(12, 15) = 60 minutes → 10:00.")
                ]),
            new("1.3", "Significant Figures & Estimation", "UK NC KS3-N3",
                "Significant figures count from the FIRST non-zero digit. Estimation rounds each value to 1 significant figure (1 s.f.) to check reasonableness without a calculator.",
                DiagramLibrary.NumberLineRounding, "Significant figure rounding preserves magnitude while simplifying calculations.",
                "1 s.f. Estimation", "Round EVERY number to 1 s.f. BEFORE calculating", "Leading zeros in decimals (0.0042) are NEVER significant!",
                "Estimate (48.7 × 19.2) ÷ 0.51.",
                [new("Step 1 · Round to 1 s.f.", "50 × 20 ÷ 0.5"), new("Step 2 · Numerator", "50 × 20 = 1,000"), new("Step 3 · Divide by 0.5", "1,000 ÷ 0.5 = 2,000")],
                "Dividing by 0.5 DOUBLES a number (it does not halve it!).",
                [
                    new("Round 0.004782 to 2 significant figures.", ["0.0048", "0.00", "0.0047", "0.05"], 0, "First two non-zero digits are 4 and 7; next is 8 → 0.0048."),
                    new("Round 38,490 to 2 significant figures.", ["38,000", "39,000", "38", "38,500"], 0, "Keep 3 and 8 (next digit 4 rounds down) → 38,000."),
                    new("Estimate (31.4 × 4.9) ÷ 0.52.", ["300", "75", "150", "30"], 0, "(30 × 5) ÷ 0.5 = 150 ÷ 0.5 = 300."),
                    new("How many significant figures does 0.0502 have?", ["3", "5", "4", "2"], 0, "Count from first non-zero digit 5: 5, 0, 2 → 3 s.f.")
                ])
        ]),
        new("MATHS", 7, "Y7-M2", "Algebra: Brackets, Substitution & Linear Equations", 2,
        [
            new("2.1", "Collecting Like Terms & Expanding Single Brackets", "UK NC KS3-A1",
                "Only like terms (same variable raised to the exact same power) can be combined. Expanding a(b + c) multiplies EVERY term inside the bracket by the term outside.",
                DiagramLibrary.MultiplicationArray, "Area model demonstrates a(b + c) = ab + ac visually.",
                "Distributive Expansion", "a(b + c) = ab + ac", "Watch negative signs outside brackets: -3(x - 4) = -3x + 12!",
                "Expand and simplify 4(2x + 3) - 2(x - 5).",
                [new("Step 1 · Expand first bracket", "8x + 12"), new("Step 2 · Expand second bracket", "-2x + 10"), new("Step 3 · Collect like terms", "(8x - 2x) + (12 + 10) = 6x + 22")],
                "A negative times a negative gives a POSITIVE (-2 × -5 = +10).",
                [
                    new("Expand 5(3x - 4).", ["15x - 20", "15x - 4", "8x - 9", "15x + 20"], 0, "5×3x = 15x; 5×(-4) = -20."),
                    new("Simplify 3x + 4y - x + 2y.", ["2x + 6y", "4x + 6y", "2x + 2y", "8xy"], 0, "3x - x = 2x; 4y + 2y = 6y."),
                    new("Expand and simplify 3(x + 2) + 2(x - 1).", ["5x + 4", "5x + 1", "5x + 8", "6x + 4"], 0, "3x + 6 + 2x - 2 = 5x + 4."),
                    new("Factorise 12x + 18 fully.", ["6(2x + 3)", "3(4x + 6)", "2(6x + 9)", "6(2x + 18)"], 0, "HCF of 12 and 18 is 6 → 6(2x + 3).")
                ]),
            new("2.2", "Solving Linear Equations (Unknowns on Both Sides)", "UK NC KS3-A2",
                "When x appears on both sides of an equation, eliminate the SMALLER x term first so the remaining coefficient of x stays positive, then isolate x step-by-step.",
                DiagramLibrary.LinearGraph, "Balancing both sides preserves equality until x stands alone.",
                "Both-Sides Strategy", "1. Remove smaller x term → 2. Move constants → 3. Divide", "Substitute your solution into BOTH sides to guarantee 100% accuracy.",
                "Solve 7x - 4 = 3x + 12.",
                [new("Step 1 · Subtract 3x both sides", "4x - 4 = 12"), new("Step 2 · Add 4 both sides", "4x = 16"), new("Step 3 · Divide by 4", "x = 4")],
                "Always apply each operation to BOTH sides of the equals sign.",
                [
                    new("Solve 5x + 3 = 2x + 18.", ["x = 5", "x = 7", "x = 3", "x = 15"], 0, "3x + 3 = 18 → 3x = 15 → x = 5."),
                    new("Solve 4(x - 2) = 20.", ["x = 7", "x = 5.5", "x = 3", "x = 6"], 0, "Divide by 4 → x - 2 = 5 → x = 7."),
                    new("Solve 8x - 7 = 5x + 8.", ["x = 5", "x = 1/3", "x = 3", "x = 4"], 0, "3x = 15 → x = 5."),
                    new("Solve 2x + 9 = 5x - 6.", ["x = 5", "x = 1", "x = 3", "x = -5"], 0, "9 + 6 = 5x - 2x → 15 = 3x → x = 5.")
                ])
        ]),
        new("MATHS", 7, "Y7-M3", "Percentage Multipliers, Ratio & Speed-Distance-Time", 3,
        [
            new("3.1", "Percentage Increase & Decrease Using Multipliers", "UK NC KS3-R1",
                "Decimal multipliers perform percentage changes in one step: to increase by r%, multiply by (1 + r/100); to decrease by r%, multiply by (1 - r/100).",
                DiagramLibrary.RatioBarModel, "Multipliers scale the original 100% cleanly in one calculation.",
                "Multiplier Rule", "+15% → ×1.15   |   -20% → ×0.80   |   +4% → ×1.04", "Watch single-digit percentages: +5% is ×1.05 (NOT ×1.5!).",
                "Increase £180 by 15% and decrease £250 by 12%.",
                [new("Step 1 · Increase by 15%", "£180 × 1.15 = £207"), new("Step 2 · Decrease by 12%", "£250 × 0.88 = £220")],
                "×1.5 is a 50% increase, whereas ×1.05 is a 5% increase.",
                [
                    new("What multiplier decreases an amount by 18%?", ["0.82", "1.18", "0.18", "0.88"], 0, "100% - 18% = 82% = 0.82."),
                    new("What multiplier increases an amount by 7%?", ["1.07", "1.7", "0.93", "0.07"], 0, "100% + 7% = 107% = 1.07."),
                    new("Increase £80 by 25%.", ["£100", "£105", "£60", "£95"], 0, "£80 × 1.25 = £100."),
                    new("A £120 bike is reduced by 15%. New price?", ["£102", "£105", "£18", "£108"], 0, "£120 × 0.85 = £102.")
                ]),
            new("3.2", "Speed, Distance & Time", "UK NC KS3-R2",
                "Speed measures distance travelled per unit time: Speed = Distance ÷ Time. Convert minutes into fractional hours (e.g. 30 min = 0.5 h, 15 min = 0.25 h) before calculating in km/h or mph.",
                DiagramLibrary.ForcesDiagram, "Compound measures relate two different rates directly.",
                "SDT Formulae", "Speed = D ÷ T  |  Distance = S × T  |  Time = D ÷ S", "1 hour 30 minutes is 1.5 hours — NEVER 1.3 hours!",
                "A car travels 135 miles in 2 hours 15 minutes. Calculate its average speed.",
                [new("Step 1 · Convert time to hours", "2h 15m = 2.25 hours"), new("Step 2 · Divide", "135 ÷ 2.25 = 60 mph")],
                "Always convert minutes to hours by dividing minutes by 60!",
                [
                    new("A cyclist rides 36 km in 1.5 hours. Average speed?", ["24 km/h", "54 km/h", "18 km/h", "27 km/h"], 0, "36 ÷ 1.5 = 24 km/h."),
                    new("How far does a train travel at 80 mph in 2 hours 30 minutes?", ["200 miles", "184 miles", "160 miles", "240 miles"], 0, "80 × 2.5 = 200 miles."),
                    new("How long does it take to walk 12 km at 4 km/h?", ["3 hours", "48 hours", "0.33 hours", "4 hours"], 0, "12 ÷ 4 = 3 hours."),
                    new("Write 45 minutes as a decimal number of hours.", ["0.75 h", "0.45 h", "0.6 h", "0.25 h"], 0, "45 ÷ 60 = 3/4 = 0.75 hours.")
                ])
        ]),
        new("MATHS", 7, "Y7-M4", "Parallel Line Angles, Polygons & Circles", 4,
        [
            new("4.1", "Angles on Parallel Lines (Alternate, Corresponding, Co-Interior)", "UK NC KS3-G1",
                "When a transversal crosses two parallel lines: Alternate angles (Z-shape) are equal, Corresponding angles (F-shape) are equal, and Co-interior angles (C-shape) sum to 180°.",
                DiagramLibrary.AnglesParallel, "Parallel arrows mark equal alternate angles (a = b) and supplementary co-interior angles (a + c = 180°).",
                "UK Exam Reasoning Words", "Alternate = Equal  |  Corresponding = Equal  |  Co-interior = 180°", "In UK exams, ALWAYS write the formal geometric name — never write 'Z-angle'!",
                "On parallel lines, angle a = 65°. Find its co-interior partner c.",
                [new("Step 1 · State rule", "Co-interior angles sum to 180°"), new("Step 2 · Subtract", "c = 180° - 65° = 115°")],
                "Marks are deducted in GCSE/KS3 exams if you write 'Z-angle' instead of 'Alternate angles are equal'.",
                [
                    new("What is the relationship between co-interior angles on parallel lines?", ["They sum to 180°", "They are always equal", "They sum to 90°", "They sum to 360°"], 0, "Co-interior angles are supplementary (180°)."),
                    new("If an angle is 72°, what is its alternate angle on parallel lines?", ["72°", "108°", "18°", "144°"], 0, "Alternate angles on parallel lines are equal (72°)."),
                    new("What is the sum of interior angles of a pentagon (5 sides)?", ["540°", "360°", "720°", "450°"], 0, "(n - 2) × 180° = 3 × 180° = 540°."),
                    new("What is each exterior angle of a regular hexagon (6 sides)?", ["60°", "120°", "72°", "90°"], 0, "360° ÷ 6 = 60°.")
                ]),
            new("4.2", "Area of Trapeziums & Circles (πr² and πd)", "UK NC KS3-G2",
                "A trapezium with parallel sides a and b and height h has Area = ½(a + b)h. For any circle of radius r and diameter d = 2r: Circumference = πd and Area = πr².",
                DiagramLibrary.CircleTheorem, "Radius runs from centre to edge; diameter passes straight through the centre (d = 2r).",
                "Circle & Trapezium", "C = πd = 2πr  |  Circle Area = πr²  |  Trapezium = ½(a+b)h", "Always check whether the question gives radius r or diameter d!",
                "Find the area of a circle with diameter 10 cm (leave in terms of π).",
                [new("Step 1 · Find radius", "r = 10 ÷ 2 = 5 cm"), new("Step 2 · Apply πr²", "Area = π × 5² = 25π cm²")],
                "Squaring the diameter instead of the radius makes your circle area 4× too big!",
                [
                    new("Find the area of a trapezium with parallel sides 6 cm and 10 cm and height 5 cm.", ["40 cm²", "80 cm²", "30 cm²", "50 cm²"], 0, "½(6 + 10) × 5 = 8 × 5 = 40 cm²."),
                    new("What is the circumference of a circle with diameter 8 cm in terms of π?", ["8π cm", "16π cm", "64π cm", "4π cm"], 0, "C = πd = 8π cm."),
                    new("What is the area of a circle of radius 6 cm in terms of π?", ["36π cm²", "12π cm²", "6π cm²", "144π cm²"], 0, "A = πr² = 36π cm²."),
                    new("If diameter = 14 cm, what is the radius?", ["7 cm", "28 cm", "14 cm", "3.5 cm"], 0, "Radius is half the diameter: 14 ÷ 2 = 7 cm.")
                ])
        ]),
        new("MATHS", 7, "Y7-M5", "Probability & Averages (Mean, Median, Mode, Range)", 5,
        [
            new("5.1", "Probability Scale & Averages Comparison", "UK NC KS3-SP1",
                "Probability always lies between 0 (impossible) and 1 (certain). Mutually exclusive outcomes sum to 1. Mean uses all data, Median is the middle ordered value (resistant to outliers), Mode is most frequent, and Range = Max - Min measures spread.",
                DiagramLibrary.StatsChart, "Comparing central tendency (mean/median) and spread (range).",
                "Key Probability & Stats", "P(not A) = 1 - P(A)  |  Range = Largest - Smallest", "Always order data from smallest to largest before finding the Median!",
                "Find the median and range of: 14, 7, 19, 11, 7.",
                [new("Step 1 · Order ascending", "7, 7, 11, 14, 19"), new("Step 2 · Middle value (Median)", "11"), new("Step 3 · Spread (Range)", "19 - 7 = 12")],
                "Range is a measure of SPREAD, not an average!",
                [
                    new("The probability of rain is 0.35. What is the probability it does NOT rain?", ["0.65", "0.35", "0.75", "1.35"], 0, "1 - 0.35 = 0.65."),
                    new("Find the median of 4, 9, 2, 11, 6, 8.", ["7", "6", "8", "6.5"], 0, "Ordered: 2, 4, 6, 8, 9, 11 → midpoint of 6 and 8 is 7."),
                    new("A bag has 3 red, 5 blue, and 2 green balls. P(Blue)?", ["1/2", "5/8", "3/10", "2/5"], 0, "5 out of 10 = 5/10 = 1/2."),
                    new("Which statistic is LEAST affected by an extreme outlier?", ["Median", "Mean", "Range", "Total"], 0, "The median only looks at the middle rank, ignoring extreme values.")
                ])
        ]),

        // ==================== YEAR 8 MATHS (5 Topics, 11 Lessons) ====================
        new("MATHS", 8, "Y8-M1", "Laws of Indices & Standard Form", 1,
        [
            new("1.1", "Index Laws (Multiply, Divide, Power & Zero/Negative)", "UK NC KS3-N4",
                "When bases match: multiplying adds powers (aᵐ × aⁿ = aᵐ⁺ⁿ), dividing subtracts powers (aᵐ ÷ aⁿ = aᵐ⁻ⁿ), and raising a power to a power multiplies indices ((aᵐ)ⁿ = aᵐⁿ). Any non-zero base to power 0 equals 1, and a⁻ⁿ = 1/aⁿ.",
                DiagramLibrary.BinaryLogic, "Powers grow exponentially with each step of the index.",
                "Index Laws", "aᵐ×aⁿ = aᵐ⁺ⁿ  |  aᵐ÷aⁿ = aᵐ⁻ⁿ  |  a⁰ = 1  |  a⁻ⁿ = 1/aⁿ", "A negative index gives a FRACTION (reciprocal), NOT a negative number!",
                "Simplify (x⁵ × x³) ÷ x² and evaluate 2⁻³.",
                [new("Step 1 · Numerator", "x⁵ × x³ = x⁸"), new("Step 2 · Divide", "x⁸ ÷ x² = x⁶"), new("Step 3 · Negative power", "2⁻³ = 1 / 2³ = 1/8")],
                "5⁰ = 1 (NOT 0!), and 3⁻² = 1/9 (NOT -9!).",
                [
                    new("Simplify y⁶ × y⁴.", ["y¹⁰", "y²⁴", "y²", "2y¹⁰"], 0, "Add indices: 6 + 4 = 10 → y¹⁰."),
                    new("Simplify (m³)⁴.", ["m¹²", "m⁷", "m⁸¹", "4m³"], 0, "Multiply indices: 3 × 4 = 12 → m¹²."),
                    new("Evaluate 4⁻².", ["1/16", "-16", "-8", "1/8"], 0, "4⁻² = 1 / 4² = 1/16."),
                    new("Evaluate 9⁰ + 5¹.", ["6", "5", "14", "1"], 0, "9⁰ = 1 and 5¹ = 5 → 1 + 5 = 6.")
                ]),
            new("1.2", "Standard Form (A × 10ⁿ)", "UK NC KS3-N5",
                "Standard form writes very large or very small numbers concisely as A × 10ⁿ where 1 ≤ A < 10 and n is an integer. Large numbers have positive n; decimals between 0 and 1 have negative n.",
                DiagramLibrary.PlaceValueGrid, "The power of 10 records how many place-value columns the digits shift.",
                "Standard Form Format", "A × 10ⁿ   where   1 ≤ A < 10", "A MUST be at least 1 and strictly less than 10 (e.g. 3.4 × 10⁵, never 34 × 10⁴).",
                "Write 450,000 and 0.0032 in standard form.",
                [new("Step 1 · Large number", "Move decimal 5 places → 4.5 × 10⁵"), new("Step 2 · Small decimal", "Move decimal 3 places → 3.2 × 10⁻³")],
                "After multiplying two standard form numbers, always re-adjust if A ≥ 10!",
                [
                    new("Write 72,000 in standard form.", ["7.2 × 10⁴", "72 × 10³", "7.2 × 10⁵", "0.72 × 10⁵"], 0, "7.2 × 10,000 = 7.2 × 10⁴."),
                    new("Write 0.00056 in standard form.", ["5.6 × 10⁻⁴", "5.6 × 10⁴", "56 × 10⁻⁵", "5.6 × 10⁻³"], 0, "First non-zero digit sits in the 10⁻⁴ column."),
                    new("Write 3.04 × 10³ as an ordinary number.", ["3,040", "304", "30,400", "0.00304"], 0, "3.04 × 1,000 = 3,040."),
                    new("Calculate (3 × 10⁴) × (2 × 10⁵).", ["6 × 10⁹", "6 × 10²⁰", "5 × 10⁹", "6 × 10¹"], 0, "3×2 = 6; 10⁴ × 10⁵ = 10⁹.")
                ])
        ]),
        new("MATHS", 8, "Y8-M2", "Double Brackets, Straight-Line Graphs & Simultaneous Equations", 2,
        [
            new("2.1", "Expanding Double Brackets & Factorising Quadratics", "UK NC KS3-A3",
                "Expand (x + a)(x + b) using FOIL or a 2×2 grid: x² + (a + b)x + ab. Factorising reverses this by finding two integers that ADD to the x-coefficient and MULTIPLY to the constant.",
                DiagramLibrary.MultiplicationArray, "A 2×2 area grid ensures all 4 cross-terms are multiplied cleanly.",
                "Quadratic Identity", "(x + a)(x + b) = x² + (a + b)x + ab", "Notice the Difference of Two Squares: (x + a)(x - a) = x² - a².",
                "Expand (x + 4)(x - 3) and factorise x² + 7x + 12.",
                [new("Step 1 · Expand", "x² - 3x + 4x - 12 = x² + x - 12"), new("Step 2 · Factorise x²+7x+12", "Numbers multiplying to 12 and adding to 7 are 3 & 4 → (x + 3)(x + 4)")],
                "Don't forget the middle term when squaring: (x + 3)² = x² + 6x + 9 (NOT x² + 9!).",
                [
                    new("Expand (x + 5)(x + 2).", ["x² + 7x + 10", "x² + 10x + 7", "x² + 10", "2x + 7"], 0, "x² + 2x + 5x + 10 = x² + 7x + 10."),
                    new("Expand (x - 4)².", ["x² - 8x + 16", "x² - 16", "x² + 16", "x² - 4x + 16"], 0, "(x - 4)(x - 4) = x² - 8x + 16."),
                    new("Factorise x² + 5x + 6.", ["(x + 2)(x + 3)", "(x + 1)(x + 6)", "(x - 2)(x - 3)", "(x + 5)(x + 1)"], 0, "2 + 3 = 5 and 2 × 3 = 6."),
                    new("Factorise x² - 49.", ["(x + 7)(x - 7)", "(x - 7)²", "(x + 7)²", "x(x - 49)"], 0, "Difference of two squares: x² - 7² = (x + 7)(x - 7).")
                ]),
            new("2.2", "Straight-Line Graphs: Gradient & Intercept (y = mx + c)", "UK NC KS3-A4",
                "Every straight line has equation y = mx + c where m = Rise ÷ Run is the gradient and c is the y-intercept. Parallel lines have equal gradients (m₁ = m₂).",
                DiagramLibrary.LinearGraph, "Coordinate plane plotting y = 2x + 1 with Rise = +2, Run = +1, and intercept (0, 1).",
                "Linear Graph Formula", "y = mx + c   |   m = (y₂ - y₁) / (x₂ - x₁)", "Always rearrange to make y the subject before reading off m and c!",
                "Find the equation of the line through (1, 3) and (4, 9).",
                [new("Step 1 · Gradient m", "m = (9 - 3) ÷ (4 - 1) = 6 ÷ 3 = 2"), new("Step 2 · Substitute (1, 3) into y = 2x + c", "3 = 2(1) + c → c = 1"), new("Step 3 · Equation", "y = 2x + 1")],
                "For 2y = 6x + 8, divide by 2 first (y = 3x + 4) — the gradient is 3, NOT 6!",
                [
                    new("What is the gradient of y = 5x - 3?", ["5", "-3", "3", "1/5"], 0, "Coefficient of x is m = 5."),
                    new("What is the gradient of 2y = 8x + 10?", ["4", "8", "5", "10"], 0, "Divide by 2 → y = 4x + 5, so m = 4."),
                    new("Find the gradient between (2, 1) and (5, 10).", ["3", "1/3", "9", "4"], 0, "(10 - 1) ÷ (5 - 2) = 9 ÷ 3 = 3."),
                    new("Which line is parallel to y = -3x + 2?", ["y = -3x - 7", "y = 3x + 2", "y = 2x - 3", "y = 1/3x + 2"], 0, "Parallel lines share identical gradient m = -3.")
                ]),
            new("2.3", "Simultaneous Linear Equations (Elimination)", "UK NC KS3-A5",
                "Simultaneous equations find the exact (x, y) pair satisfying two equations at once. Match the coefficients of one variable, then Subtract if Signs are Same (SSS) or Add if Signs are Different (SDA).",
                DiagramLibrary.LinearGraph, "Geometrically, the solution (x, y) is the intersection point of two lines.",
                "Elimination Rule", "Same Signs → Subtract  |  Different Signs → Add", "Always substitute BOTH x and y into the second equation to check!",
                "Solve 2x + y = 11 and x - y = 4.",
                [new("Step 1 · Add equations (+y and -y cancel)", "3x = 15 → x = 5"), new("Step 2 · Substitute x = 5 into 2x + y = 11", "10 + y = 11 → y = 1"), new("Step 3 · Check in eq 2", "5 - 1 = 4 ✓")],
                "Always find BOTH variables (x AND y) — stopping after x loses half the marks.",
                [
                    new("Solve x + y = 10 and x - y = 2.", ["x = 6, y = 4", "x = 5, y = 5", "x = 8, y = 2", "x = 4, y = 6"], 0, "Add: 2x = 12 → x = 6; y = 4."),
                    new("Solve 3x + 2y = 16 and x + 2y = 8.", ["x = 4, y = 2", "x = 2, y = 5", "x = 6, y = -1", "x = 3, y = 3.5"], 0, "Subtract: 2x = 8 → x = 4; 4 + 2y = 8 → y = 2."),
                    new("Solve 2x + y = 9 and x + y = 5.", ["x = 4, y = 1", "x = 3, y = 3", "x = 5, y = 0", "x = 2, y = 5"], 0, "Subtract: x = 4; y = 1."),
                    new("What does the solution of simultaneous linear equations represent on a graph?", ["The point where the two lines intersect", "The y-intercept", "The gradient", "The area under the line"], 0, "The common (x, y) point is where both lines cross.")
                ])
        ]),
        new("MATHS", 8, "Y8-M3", "Reverse Percentages, Compound Interest & Density", 3,
        [
            new("3.1", "Reverse Percentages & Compound Interest", "UK NC KS3-R3",
                "Compound interest applies the multiplier repeatedly: Final = Initial × (Multiplier)ⁿ. Reverse percentages find the original 100% value by DIVIDING by the multiplier.",
                DiagramLibrary.RatioBarModel, "Forward percentage change multiplies; reverse percentage divides by the same multiplier.",
                "Compound & Reverse", "Compound: P × (1 + r)ⁿ  |  Original = New ÷ Multiplier", "Never simply add 20% back onto a 20%-discounted price — divide by 0.80!",
                "After a 20% discount, a coat costs £64. Find its original price.",
                [new("Step 1 · Identify % remaining", "100% - 20% = 80% = 0.80"), new("Step 2 · Divide to reverse", "£64 ÷ 0.80 = £80"), new("Step 3 · Check", "£80 × 0.80 = £64 ✓")],
                "Adding 20% to £64 gives £76.80 (WRONG!) — always divide by 0.80.",
                [
                    new("After a 10% pay rise, a salary is £33,000. What was the original salary?", ["£30,000", "£29,700", "£31,000", "£28,000"], 0, "£33,000 ÷ 1.10 = £30,000."),
                    new("£1,000 earns 10% compound interest per year for 2 years. Final amount?", ["£1,210", "£1,200", "£1,100", "£1,220"], 0, "1,000 × 1.10² = £1,210."),
                    new("A car worth £10,000 depreciates by 10% per year for 2 years. Value?", ["£8,100", "£8,000", "£9,000", "£7,900"], 0, "10,000 × 0.9² = £8,100."),
                    new("A jacket is £75 after 25% off. Original price?", ["£100", "£93.75", "£95", "£105"], 0, "£75 ÷ 0.75 = £100.")
                ]),
            new("3.2", "Density, Mass & Volume", "UK NC KS3-R4",
                "Density measures how tightly packed mass is inside a given volume: Density = Mass ÷ Volume (usually g/cm³ or kg/m³).",
                DiagramLibrary.ForcesDiagram, "Compound unit g/cm³ tells you the exact formula: grams divided by cm³.",
                "DMV Formulae", "Density = Mass ÷ Volume  |  Mass = Density × Volume", "Read the unit of density (g/cm³) to remember which quantity is on top!",
                "A metal block has mass 540 g and volume 60 cm³. Find its density.",
                [new("Step 1 · Formula", "Density = Mass ÷ Volume"), new("Step 2 · Divide", "540 ÷ 60 = 9 g/cm³")],
                "Ensure mass and volume match the density units (convert kg to g if density is in g/cm³).",
                [
                    new("A block has mass 240 g and volume 30 cm³. Density?", ["8 g/cm³", "7,200 g/cm³", "0.125 g/cm³", "6 g/cm³"], 0, "240 ÷ 30 = 8 g/cm³."),
                    new("Iron has density 7.8 g/cm³. Mass of a 10 cm³ cube?", ["78 g", "0.78 g", "17.8 g", "780 g"], 0, "Mass = 7.8 × 10 = 78 g."),
                    new("Liquid has mass 400 g and density 0.8 g/cm³. Volume?", ["500 cm³", "320 cm³", "400.8 cm³", "200 cm³"], 0, "Volume = 400 ÷ 0.8 = 500 cm³."),
                    new("Which object floats in water (density 1 g/cm³)?", ["Wood (0.6 g/cm³)", "Iron (7.8 g/cm³)", "Aluminium (2.7 g/cm³)", "Gold (19.3 g/cm³)"], 0, "Materials less dense than water (< 1 g/cm³) float.")
                ])
        ]),
        new("MATHS", 8, "Y8-M4", "Pythagoras’ Theorem, Prisms & Probability Trees", 4,
        [
            new("4.1", "Pythagoras’ Theorem (Hypotenuse & Shorter Sides)", "UK NC KS3-G3",
                "In any right-angled triangle, a² + b² = c² where c is the hypotenuse opposite 90°. Add squares to find the hypotenuse; subtract squares to find a shorter side.",
                DiagramLibrary.PythagorasSquares, "Visual area proof showing a² (36) + b² (64) = c² (100).",
                "Pythagoras’ Theorem", "Hypotenuse: c = √(a² + b²)  |  Shorter side: a = √(c² - b²)", "Memorise Pythagorean triples: (3,4,5), (5,12,13), (8,15,17).",
                "A right triangle has hypotenuse 13 cm and one side 5 cm. Find the other side.",
                [new("Step 1 · Rearrange", "b² = 13² - 5² = 169 - 25 = 144"), new("Step 2 · Square root", "b = √144 = 12 cm")],
                "Always check if you are finding the LONGEST side (add) or a SHORTER side (subtract).",
                [
                    new("A ladder base is 5 m from a wall and reaches 12 m high. Ladder length?", ["13 m", "17 m", "169 m", "11 m"], 0, "√(25 + 144) = √169 = 13 m."),
                    new("Hypotenuse = 10 cm, side a = 6 cm. Find shorter side b.", ["8 cm", "11.7 cm", "4 cm", "64 cm"], 0, "√(100 - 36) = √64 = 8 cm."),
                    new("Find the hypotenuse for sides 8 cm and 15 cm.", ["17 cm", "23 cm", "16 cm", "19 cm"], 0, "√(64 + 225) = √289 = 17 cm."),
                    new("Is a triangle with sides 6, 8, 11 right-angled?", ["No (6²+8² = 100 ≠ 121)", "Yes", "Only if isosceles", "Cannot tell"], 0, "36 + 64 = 100 ≠ 121, so not right-angled.")
                ]),
            new("4.2", "Venn Diagrams & Probability Tree Diagrams", "UK NC KS3-SP2",
                "In probability trees, branches from the same node sum to 1. Multiply along branches for AND events (P(A and B)), and add separate valid pathways for OR events.",
                DiagramLibrary.ProbabilityVenn, "Venn diagram clearly isolates A only, Both (A ∩ B), B only, and Neither.",
                "Tree & Venn Laws", "AND → Multiply along branches  |  OR → Add outcomes", "Always fill in the intersection (overlap) FIRST when building a Venn diagram!",
                "A biased coin has P(Heads) = 0.6. It is flipped twice. Find P(two Heads).",
                [new("Step 1 · Branch 1", "P(H) = 0.6"), new("Step 2 · Branch 2 (independent)", "P(H) = 0.6"), new("Step 3 · Multiply AND", "0.6 × 0.6 = 0.36")],
                "Never add probabilities along a single path — AND multiplies, OR adds!",
                [
                    new("P(Win) = 0.7 in two independent games. Find P(Win both).", ["0.49", "1.4", "0.35", "0.21"], 0, "0.7 × 0.7 = 0.49."),
                    new("In the Venn diagram of 30 students (11 Maths only, 7 Both, 8 Science only, 4 Neither), find P(Both).", ["7/30", "18/30", "15/30", "4/30"], 0, "7 students are in the intersection out of 30."),
                    new("If P(Rain) = 0.3, what is P(Dry two days in a row)?", ["0.49", "0.09", "0.7", "0.6"], 0, "P(Dry) = 0.7; 0.7 × 0.7 = 0.49."),
                    new("All branches leaving any single node of a probability tree must sum to:", ["1", "0.5", "100", "2"], 0, "Exhaustive probabilities always total 1.")
                ])
        ]),

        // ==================== YEAR 9 MATHS — PRE-GCSE BRIDGE (4 Topics, 10 Lessons) ====================
        new("MATHS", 9, "Y9-M1", "Surds, Fractional Indices & Error Bounds", 1,
        [
            new("1.1", "Simplifying Surds & Fractional Indices", "UK NC KS3-N6",
                "A surd (like √50) is an irrational root kept in exact form. Simplify by splitting out the largest square factor: √50 = √(25×2) = 5√2. Fractional indices represent roots: a^(1/2) = √a and a^(1/3) = ∛a.",
                DiagramLibrary.PythagorasSquares, "Exact surds preserve full precision without rounding errors.",
                "Surd & Root Rules", "√(ab) = √a × √b  |  a^(1/n) = ⁿ√a  |  a^(m/n) = (ⁿ√a)ᵐ", "Always take the root FIRST before raising to power m when evaluating a^(m/n)!",
                "Simplify √72 and evaluate 27^(2/3).",
                [new("Step 1 · Largest square factor of 72", "72 = 36 × 2 → √72 = 6√2"), new("Step 2 · Cube root of 27", "∛27 = 3"), new("Step 3 · Square result", "3² = 9")],
                "√(a + b) is NEVER equal to √a + √b (e.g. √(9+16) = 5, not 3+4=7!).",
                [
                    new("Simplify √48.", ["4√3", "2√12", "16√3", "6√2"], 0, "√(16 × 3) = 4√3."),
                    new("Evaluate 16^(1/2).", ["4", "8", "2", "32"], 0, "16^(1/2) = √16 = 4."),
                    new("Evaluate 8^(2/3).", ["4", "16", "6", "5.33"], 0, "(∛8)² = 2² = 4."),
                    new("Simplify 3√5 + 4√5.", ["7√5", "7√10", "12√5", "7√25"], 0, "Collect like surds just like 3x + 4x = 7x.")
                ]),
            new("1.2", "Upper & Lower Bounds (Error Intervals)", "UK NC KS3-N7",
                "When a measurement is rounded to an accuracy unit u, its true value lies within ±(u/2). The error interval is written Lower Bound ≤ x < Upper Bound.",
                DiagramLibrary.NumberLineRounding, "Error interval spans half a rounding unit below and above the rounded value.",
                "Bounds Rule", "Rounded value ± (Half the rounding unit)", "Note the strict '<' sign on the upper bound (e.g. 12.5 ≤ x < 13.5).",
                "A length is 14 cm to the nearest cm. Write its error interval.",
                [new("Step 1 · Half rounding unit", "1 cm ÷ 2 = 0.5 cm"), new("Step 2 · Bounds", "LB = 13.5 cm, UB = 14.5 cm"), new("Step 3 · Interval", "13.5 ≤ L < 14.5")],
                "Always check the rounding unit: nearest 10 cm gives ±5 cm; nearest 0.1 cm gives ±0.05 cm!",
                [
                    new("Weight is 65 kg to the nearest kg. Error interval?", ["64.5 ≤ w < 65.5", "64 ≤ w < 66", "64.5 ≤ w ≤ 65.5", "60 ≤ w < 70"], 0, "±0.5 kg with strict < on upper bound."),
                    new("Length = 4.2 m to 1 d.p. What is the Lower Bound?", ["4.15 m", "4.1 m", "4.25 m", "4.05 m"], 0, "Half of 0.1 is 0.05 → 4.2 - 0.05 = 4.15 m."),
                    new("To maximise A ÷ B using bounds, you calculate:", ["UB(A) ÷ LB(B)", "UB(A) ÷ UB(B)", "LB(A) ÷ UB(B)", "LB(A) ÷ LB(B)"], 0, "Largest numerator divided by smallest denominator maximises a quotient."),
                    new("Speed is 50 mph to the nearest 10 mph. Upper bound?", ["55 mph", "50.5 mph", "60 mph", "51 mph"], 0, "Half of 10 is 5 → 55 mph.")
                ])
        ]),
        new("MATHS", 9, "Y9-M2", "Quadratics, Inequalities & Rearranging Formulae", 2,
        [
            new("2.1", "Solving Quadratics by Factorising", "UK NC KS3-A6",
                "Set the quadratic equal to zero (x² + bx + c = 0), factorise into (x + p)(x + q) = 0, then set each bracket to zero (giving x = -p or x = -q).",
                DiagramLibrary.QuadraticCurve, "Solutions of x² + bx + c = 0 are the x-axis roots of the parabola.",
                "Zero Product Law", "If (x + p)(x + q) = 0, then x = -p or x = -q", "ALWAYS rearrange so the right-hand side equals 0 before factorising!",
                "Solve x² - 5x + 6 = 0.",
                [new("Step 1 · Factorise", "(x - 2)(x - 3) = 0"), new("Step 2 · Solve brackets", "x = 2  or  x = 3")],
                "Notice the sign flip: (x - 2) = 0 gives x = +2, NOT -2!",
                [
                    new("Solve x² + 6x + 8 = 0.", ["x = -2 or x = -4", "x = 2 or x = 4", "x = -1 or x = -8", "x = 2 or x = -4"], 0, "(x + 2)(x + 4) = 0 → x = -2 or -4."),
                    new("Solve x² - x - 12 = 0.", ["x = 4 or x = -3", "x = -4 or x = 3", "x = 6 or x = -2", "x = 12 or x = -1"], 0, "(x - 4)(x + 3) = 0 → x = 4 or -3."),
                    new("Solve x² - 9x = 0.", ["x = 0 or x = 9", "x = 9 only", "x = 3 or x = -3", "x = -9 or x = 0"], 0, "Factor out x: x(x - 9) = 0 → x = 0 or 9."),
                    new("Solve x² - 25 = 0.", ["x = 5 or x = -5", "x = 5 only", "x = 25", "x = 12.5"], 0, "(x - 5)(x + 5) = 0 → x = ±5.")
                ]),
            new("2.2", "Linear Inequalities & Rearranging Formulae", "UK NC KS3-A7",
                "Solve linear inequalities identically to equations — with one crucial rule: multiplying or dividing both sides by a NEGATIVE number reverses the inequality sign.",
                DiagramLibrary.NumberLineRounding, "Open circle ○ means < or >; filled circle ● means ≤ or ≥.",
                "Inequality Golden Rule", "Multiply or divide by a negative → FLIP the inequality sign!", "When rearranging a formula where the subject appears twice, collect both terms on one side and factorise.",
                "Solve 5 - 2x ≤ 13 and make r the subject of A = πr².",
                [new("Step 1 · Subtract 5", "-2x ≤ 8"), new("Step 2 · Divide by -2 (flip sign!)", "x ≥ -4"), new("Step 3 · Rearrange A = πr²", "r² = A/π  →  r = √(A/π)")],
                "Forgetting to reverse ≤ to ≥ when dividing by a negative reverses the entire solution set.",
                [
                    new("Solve 3x + 4 > 19.", ["x > 5", "x < 5", "x ≥ 5", "x > 7.6"], 0, "3x > 15 → x > 5."),
                    new("Solve -4x < 20.", ["x > -5", "x < -5", "x > 5", "x < 5"], 0, "Dividing by -4 flips < to > → x > -5."),
                    new("List the integers satisfying -2 < n ≤ 2.", ["-1, 0, 1, 2", "-2, -1, 0, 1, 2", "-1, 0, 1", "0, 1, 2"], 0, "-2 is excluded (<), 2 is included (≤)."),
                    new("Make u the subject of v = u + at.", ["u = v - at", "u = v + at", "u = v / at", "u = (v - t)/a"], 0, "Subtract at from both sides: u = v - at.")
                ])
        ]),
        new("MATHS", 9, "Y9-M3", "Trigonometry (SOHCAHTOA) & Kinematics Graphs", 3,
        [
            new("3.1", "Right-Angled Trigonometry: SOHCAHTOA", "UK NC KS3-G4",
                "Relative to angle θ in a right-angled triangle, label Hypotenuse (H, opposite 90°), Opposite (O, across from θ), and Adjacent (A, next to θ). Use sin θ = O/H, cos θ = A/H, tan θ = O/A.",
                DiagramLibrary.TrigRightTriangle, "Right-angled triangle labelled H, O, and A relative to acute angle θ.",
                "SOHCAHTOA", "sin θ = O/H   |   cos θ = A/H   |   tan θ = O/A", "Use inverse trig (sin⁻¹, cos⁻¹, tan⁻¹) when finding an unknown ANGLE.",
                "In a right triangle, θ = 30° and Hypotenuse H = 14 cm. Find Opposite side O (given sin 30° = 0.5).",
                [new("Step 1 · Choose ratio (O & H)", "sin θ = O / H"), new("Step 2 · Substitute", "sin 30° = O / 14  →  0.5 = O / 14"), new("Step 3 · Solve", "O = 14 × 0.5 = 7 cm")],
                "Ensure your calculator is in DEGREES mode (D), never Radians (R)!",
                [
                    new("Which trig ratio links Opposite and Adjacent?", ["tan θ = O / A", "sin θ = O / H", "cos θ = A / H", "sin θ = A / O"], 0, "TOA → tan θ = Opposite / Adjacent."),
                    new("Given cos 60° = 0.5 and H = 16 cm, find Adjacent A.", ["8 cm", "32 cm", "12 cm", "4 cm"], 0, "A = H × cos 60° = 16 × 0.5 = 8 cm."),
                    new("If tan θ = 1 in a right triangle, what is angle θ?", ["45°", "30°", "60°", "90°"], 0, "tan 45° = 1 (O = A in an isosceles right triangle)."),
                    new("What exact value is sin 30°?", ["1/2 (0.5)", "√3/2", "1", "0"], 0, "Memorise GCSE exact value: sin 30° = 1/2.")
                ]),
            new("3.2", "Distance-Time & Velocity-Time Graphs", "UK NC KS3-A8",
                "On a Distance-Time graph, gradient equals Speed (flat line = stationary). On a Velocity-Time graph, gradient equals Acceleration and the AREA under the graph equals total Distance travelled.",
                DiagramLibrary.LinearGraph, "Gradient represents rate of change; area under velocity-time gives total distance.",
                "Kinematics Graph Rules", "D-T Gradient = Speed  |  V-T Gradient = Accel  |  V-T Area = Distance", "Split V-T area into triangles (½bh) and trapeziums (½(a+b)h).",
                "A runner accelerates uniformly from 0 to 8 m/s in 4 seconds. Find acceleration and distance.",
                [new("Step 1 · Acceleration (gradient)", "a = (8 - 0) ÷ 4 = 2 m/s²"), new("Step 2 · Distance (triangle area)", "d = ½ × 4 × 8 = 16 m")],
                "A horizontal line on a Velocity-Time graph means CONSTANT SPEED (not stationary!).",
                [
                    new("What does a horizontal line represent on a Distance-Time graph?", ["Stationary (stopped)", "Constant speed", "Accelerating", "Returning home"], 0, "Distance does not change over time → speed = 0."),
                    new("What does a horizontal line at v = 12 m/s mean on a Velocity-Time graph?", ["Constant speed of 12 m/s", "Stopped", "Accelerating at 12 m/s²", "Moving backwards"], 0, "Velocity stays constant at 12 m/s (acceleration = 0)."),
                    new("How do you find distance from a Velocity-Time graph?", ["Area under the graph", "Gradient of the line", "y-intercept", "Maximum velocity only"], 0, "Distance = Speed × Time = area beneath the V-T curve."),
                    new("A car slows from 20 m/s to 0 m/s in 5 s. What is its acceleration?", ["-4 m/s²", "4 m/s²", "100 m/s²", "-20 m/s²"], 0, "(0 - 20) ÷ 5 = -4 m/s² (deceleration).")
                ])
        ]),

        // ==================== YEAR 10 MATHS — GCSE PAPER 1 & 2 (4 Topics, 10 Lessons) ====================
        new("MATHS", 10, "Y10-M1", "GCSE Quadratics: Completing the Square & Formula", 1,
        [
            new("1.1", "Completing the Square & Turning Points", "GCSE Higher A11",
                "Writing x² + bx + c as (x + p)² + q immediately reveals the exact vertex (turning point) of the parabola at (-p, q) and solves equations without the quadratic formula.",
                DiagramLibrary.QuadraticCurve, "Parabola y = x² - 2x - 3 = (x - 1)² - 4 with turning point (1, -4) and roots -1, 3.",
                "Vertex Form", "y = (x - p)² + q  →  Minimum Turning Point at (p, q)", "Sign inside bracket flips for x-coordinate; q keeps its exact sign!",
                "Write y = x² - 6x + 11 in completed square form and state its minimum point.",
                [new("Step 1 · Halve -6", "(x - 3)²"), new("Step 2 · Subtract 3² and add 11", "(x - 3)² - 9 + 11 = (x - 3)² + 2"), new("Step 3 · Turning point", "(3, 2)")],
                "Forgetting to subtract p² after halving b shifts the vertex vertically.",
                [
                    new("What is the turning point of y = (x - 4)² + 7?", ["(4, 7)", "(-4, 7)", "(4, -7)", "(-4, -7)"], 0, "Minimum occurs at x = 4, y = 7."),
                    new("Write x² + 8x + 10 in completed square form.", ["(x + 4)² - 6", "(x + 4)² + 10", "(x + 8)² - 54", "(x + 4)² + 6"], 0, "(x+4)² - 16 + 10 = (x+4)² - 6."),
                    new("What is the line of symmetry of y = (x + 2)² - 5?", ["x = -2", "x = 2", "x = -5", "y = -2"], 0, "Symmetry passes through the turning point x-coordinate: x = -2."),
                    new("Why does y = (x - 3)² + 2 have NO real roots?", ["Its minimum value is +2 (always > 0)", "It opens downwards", "Its gradient is 0", "x cannot equal 3"], 0, "(x-3)² ≥ 0, so (x-3)² + 2 ≥ 2 > 0 everywhere.")
                ]),
            new("1.2", "The Quadratic Formula & Composite/Inverse Functions", "GCSE Higher A18",
                "For any ax² + bx + c = 0, x = [-b ± √(b² - 4ac)] / 2a. Composite function fg(x) applies g first, then feeds the output into f. Inverse function f⁻¹(x) swaps x and y and rearranges.",
                DiagramLibrary.QuadraticCurve, "The discriminant b² - 4ac tells you how many real roots the parabola has (2, 1, or 0).",
                "Quadratic Formula", "x = (-b ± √(b² - 4ac)) / (2a)", "Always put negative b values in brackets when squaring: (-5)² = +25!",
                "Given f(x) = 3x - 2 and g(x) = x², find fg(4) and f⁻¹(x).",
                [new("Step 1 · Apply g(4) first", "g(4) = 4² = 16"), new("Step 2 · Apply f(16)", "f(16) = 3(16) - 2 = 46"), new("Step 3 · Inverse f⁻¹(x)", "y = 3x - 2 → x = (y+2)/3 → f⁻¹(x) = (x+2)/3")],
                "fg(x) applies the RIGHT-hand function g FIRST, not f!",
                [
                    new("If f(x) = 2x + 5, what is f⁻¹(x)?", ["(x - 5)/2", "2x - 5", "(x + 5)/2", "1/(2x + 5)"], 0, "y = 2x + 5 → x = (y - 5)/2."),
                    new("If f(x) = x + 3 and g(x) = 2x, find fg(5).", ["13", "16", "10", "26"], 0, "g(5) = 10; f(10) = 13."),
                    new("For 2x² + 5x + 3 = 0, what is the discriminant b² - 4ac?", ["1", "49", "-1", "25"], 0, "5² - 4(2)(3) = 25 - 24 = 1."),
                    new("If b² - 4ac < 0, how many real roots does the quadratic have?", ["0 real roots", "2 distinct roots", "1 repeated root", "Infinite roots"], 0, "You cannot take the real square root of a negative number.")
                ])
        ]),
        new("MATHS", 10, "Y10-M2", "Advanced Trigonometry (Sine/Cosine Rules) & Circle Theorems", 2,
        [
            new("2.1", "Sine Rule, Cosine Rule & Area = ½ab sin C", "GCSE Higher G22",
                "For non-right-angled triangles: use the Sine Rule (a/sin A = b/sin B) when you have a matching side-angle pair; use the Cosine Rule (a² = b² + c² - 2bc cos A) for SAS or SSS triangles. Area = ½ab sin C.",
                DiagramLibrary.TrigRightTriangle, "Generalise trigonometry beyond 90° triangles using opposite side-angle pairs.",
                "Non-Right Trig", "a/sin A = b/sin B  |  a² = b² + c² - 2bc cos A  |  Area = ½ab sin C", "Check for matching opposite pair first: Pair → Sine Rule; No pair → Cosine Rule.",
                "Find the area of a triangle with sides 8 cm and 10 cm and included angle 30°.",
                [new("Step 1 · Formula", "Area = ½ × 8 × 10 × sin 30°"), new("Step 2 · Substitute sin 30° = 0.5", "40 × 0.5 = 20 cm²")],
                "Angle C in Area = ½ab sin C MUST be the angle strictly BETWEEN sides a and b!",
                [
                    new("Find the area of a triangle with a = 6 cm, b = 9 cm, included angle C = 30°.", ["13.5 cm²", "27 cm²", "54 cm²", "23.4 cm²"], 0, "½ × 6 × 9 × 0.5 = 13.5 cm²."),
                    new("When you know all 3 sides (SSS) of a triangle and want an angle, use:", ["Cosine Rule", "Sine Rule", "SOHCAHTOA", "Pythagoras"], 0, "cos A = (b² + c² - a²) / (2bc)."),
                    new("In the Cosine Rule a² = b² + c² - 2bc cos A, if A = 90° it reduces to:", ["Pythagoras (a² = b² + c²)", "Area formula", "Sine rule", "0"], 0, "cos 90° = 0, eliminating the -2bc cos A term."),
                    new("Which angle must be used in Area = ½ab sin C?", ["The included angle between a and b", "Any angle", "The largest angle", "90° only"], 0, "Side a and side b must meet at angle C.")
                ]),
            new("2.2", "GCSE Circle Theorems", "GCSE Higher G10",
                "Circle theorems link angles formed by radii, chords, and tangents: (1) Angle at centre = 2 × angle at circumference; (2) Angle in a semicircle = 90°; (3) Opposite angles in a cyclic quadrilateral sum to 180°; (4) Tangent meets radius at 90°; (5) Alternate Segment Theorem.",
                DiagramLibrary.CircleTheorem, "Angle at the centre (110°) is exactly double the angle at the circumference (55°).",
                "Top 4 Circle Theorems", "Centre = 2×Circumference | Semicircle = 90° | Cyclic Opp = 180° | Radius⊥Tangent = 90°", "Always state the FULL formal wording of each theorem in GCSE proof questions!",
                "A cyclic quadrilateral has one corner angle of 78°. Find the opposite angle.",
                [new("Step 1 · Theorem", "Opposite angles in a cyclic quadrilateral sum to 180°"), new("Step 2 · Subtract", "180° - 78° = 102°")],
                "A quadrilateral is ONLY cyclic if ALL FOUR vertices touch the circumference (not the centre!).",
                [
                    new("An angle at the circumference is 42°. What is the angle at the centre?", ["84°", "21°", "138°", "90°"], 0, "Angle at centre = 2 × 42° = 84°."),
                    new("A triangle is inscribed in a circle with one side as the diameter. What is the angle opposite the diameter?", ["90°", "60°", "180°", "45°"], 0, "Angle in a semicircle is always 90°."),
                    new("Opposite angles of a cyclic quadrilateral are 112° and x. Find x.", ["68°", "112°", "248°", "78°"], 0, "180° - 112° = 68°."),
                    new("At what angle does a tangent meet the radius at the point of contact?", ["90°", "180°", "45°", "60°"], 0, "A tangent and radius are always perpendicular (90°).")
                ])
        ]),
        new("MATHS", 10, "Y10-M3", "Histograms, Cumulative Frequency & Box Plots", 3,
        [
            new("3.1", "Histograms (Frequency Density) & Box Plots", "GCSE Higher S3",
                "In a GCSE histogram with unequal class widths, the AREA of each bar equals Frequency, so bar height is Frequency Density = Frequency ÷ Class Width. Box plots display 5 key stats: Min, LQ, Median, UQ, and Max (IQR = UQ - LQ).",
                DiagramLibrary.StatsChart, "Comparing distributions always requires 1 comment on Median (average) and 1 on IQR (consistency).",
                "Histogram & IQR", "Frequency Density = Frequency ÷ Class Width  |  IQR = UQ - LQ", "NEVER plot raw Frequency on the y-axis of a GCSE histogram!",
                "A class interval 20 ≤ t < 35 has frequency 45. Calculate its Frequency Density.",
                [new("Step 1 · Class width", "35 - 20 = 15"), new("Step 2 · Frequency Density", "45 ÷ 15 = 3.0")],
                "A smaller IQR means the data is MORE consistent (less spread out).",
                [
                    new("Class 10 ≤ x < 30 has frequency 50. What is its Frequency Density?", ["2.5", "50", "1,000", "5"], 0, "Width = 20; FD = 50 ÷ 20 = 2.5."),
                    new("A histogram bar has width 15 and height (FD) 4. What is its Frequency?", ["60", "3.75", "19", "11"], 0, "Frequency = Area = 15 × 4 = 60."),
                    new("Box plot has LQ = 18 and UQ = 31. What is the Interquartile Range (IQR)?", ["13", "49", "24.5", "18"], 0, "IQR = UQ - LQ = 31 - 18 = 13."),
                    new("What percentage of data lies inside the box (between LQ and UQ) of a box plot?", ["50%", "25%", "75%", "100%"], 0, "Middle 50% of values sit between the 25th and 75th percentiles.")
                ])
        ]),

        // ==================== YEAR 11 MATHS — GCSE HIGHER EXAM MASTERY (4 Topics, 9 Lessons) ====================
        new("MATHS", 11, "Y11-M1", "Algebraic Proof, Algebraic Fractions & Iteration", 1,
        [
            new("1.1", "Formal Algebraic Proofs (Even, Odd & Consecutive Integers)", "GCSE Higher A6",
                "In algebraic proofs, represent an even integer as 2n, an odd integer as 2n + 1, and consecutive integers as n, n + 1, n + 2. Expand, simplify, and factor out the target divisor to prove divisibility for ALL integers.",
                DiagramLibrary.QuadraticCurve, "Factoring out k proves an expression is ALWAYS a multiple of k.",
                "Proof Templates", "Even = 2n  |  Odd = 2n + 1  |  Multiple of k = k(integer)", "Never prove a general statement by testing 2 or 3 numerical examples — that scores 0 marks!",
                "Prove algebraically that the sum of any 3 consecutive integers is always a multiple of 3.",
                [new("Step 1 · Define terms", "Let integers be n, n+1, n+2"), new("Step 2 · Sum", "n + (n+1) + (n+2) = 3n + 3"), new("Step 3 · Factorise", "3(n + 1), which is a multiple of 3 for all integer n ✓")],
                "If proving a statement about TWO DIFFERENT odd numbers, use DIFFERENT letters: 2n + 1 and 2m + 1!",
                [
                    new("How should two DIFFERENT even numbers be represented in a GCSE proof?", ["2n and 2m", "2n and 2n", "2n and 2n + 2", "n and m"], 0, "Using distinct variables n and m covers ANY two even numbers, not just consecutive ones."),
                    new("Expand (2n + 1)² - 1 to prove it is always a multiple of 4.", ["4n² + 4n = 4n(n + 1)", "4n² + 1", "2n² + 2n", "4n² - 1"], 0, "(4n² + 4n + 1) - 1 = 4(n² + n), always divisible by 4."),
                    new("How do you disprove a claim like 'all primes are odd'?", ["Give a single counterexample (2 is prime and even)", "Test 10 odd primes", "Expand (2n+1)²", "Plot a graph"], 0, "One valid counterexample completely disproves a universal statement."),
                    new("Which expression guarantees an ODD integer for any integer n?", ["2n + 1", "3n", "n + 1", "n²"], 0, "2n is always even, so 2n + 1 is strictly odd.")
                ]),
            new("1.2", "Simplifying Algebraic Fractions & Iteration", "GCSE Higher A4",
                "Factorise numerators and denominators completely BEFORE cancelling common brackets in algebraic fractions. Iteration uses xₙ₊₁ = f(xₙ) repeatedly to converge onto an accurate root.",
                DiagramLibrary.LinearGraph, "Factorising reveals common binomial factors cleanly.",
                "Algebraic Fraction Rule", "Factorise FIRST → Cancel whole matching factors ONLY", "NEVER cancel individual terms added inside a sum (e.g. (x+4)/x ≠ 4!).",
                "Simplify (x² - 9) / (x² + 5x + 6).",
                [new("Step 1 · Factorise top", "(x - 3)(x + 3)"), new("Step 2 · Factorise bottom", "(x + 2)(x + 3)"), new("Step 3 · Cancel (x + 3)", "(x - 3) / (x + 2)")],
                "To show a root lies between a and b, show a SIGN CHANGE between f(a) and f(b)!",
                [
                    new("Simplify (x² - 16) / (x + 4).", ["x - 4", "x + 4", "x - 16", "x² - 4"], 0, "(x-4)(x+4)/(x+4) = x - 4."),
                    new("Simplify (2x + 6) / (x² + 3x).", ["2 / x", "2 + 2/x", "2 / (x + 3)", "6 / x"], 0, "2(x+3) / [x(x+3)] = 2/x."),
                    new("If f(1) = -2 and f(2) = +3 for a continuous curve, what does the sign change prove?", ["A root lies between x = 1 and x = 2", "The gradient is 5", "The turning point is at x = 1.5", "There are no roots"], 0, "Crossing from negative to positive means f(x) = 0 somewhere in (1, 2)."),
                    new("Given xₙ₊₁ = √(10 - xₙ) with x₀ = 2, find x₁.", ["√8 (≈ 2.83)", "√12", "8", "3"], 0, "x₁ = √(10 - 2) = √8.")
                ])
        ]),
        new("MATHS", 11, "Y11-M2", "Circle Equations, Tangents & Similarity (k, k², k³)", 2,
        [
            new("2.1", "Equation of a Circle & Perpendicular Tangent Lines", "GCSE Higher A16",
                "A circle centred at (0, 0) with radius r has equation x² + y² = r². A tangent at point P(x₁, y₁) is perpendicular to the radius OP, so m_tangent = -1 / m_radius.",
                DiagramLibrary.CircleTheorem, "Tangent meets the radius at 90°, giving negative reciprocal gradients (m₁ × m₂ = -1).",
                "Circle & Tangent", "x² + y² = r²  |  m_tangent = -1 / m_radius", "Remember r² is on the right-hand side: x² + y² = 25 has radius 5 (not 25!).",
                "Find the gradient of the tangent to x² + y² = 25 at P(3, 4).",
                [new("Step 1 · Gradient of radius OP", "m_radius = 4 / 3"), new("Step 2 · Negative reciprocal", "m_tangent = -3 / 4")],
                "Always take BOTH the reciprocal AND flip the sign for perpendicular gradients!",
                [
                    new("What is the radius of the circle x² + y² = 49?", ["7", "49", "14", "24.5"], 0, "r² = 49 → r = 7."),
                    new("A line has gradient 2/5. What is the perpendicular gradient?", ["-5/2", "5/2", "-2/5", "-3/5"], 0, "Negative reciprocal of 2/5 is -5/2."),
                    new("Find the gradient of the tangent to x² + y² = 100 at (6, 8).", ["-3/4", "4/3", "-4/3", "3/4"], 0, "Radius gradient = 8/6 = 4/3 → tangent = -3/4."),
                    new("Does point (3, -4) lie on x² + y² = 25?", ["Yes (9 + 16 = 25)", "No", "Only at (3, 4)", "Cannot tell"], 0, "3² + (-4)² = 9 + 16 = 25 ✓.")
                ]),
            new("2.2", "Similar Shapes: Length (k), Area (k²) & Volume (k³) Scale Factors", "GCSE Higher G19",
                "If two 3D solids are mathematically similar with Linear Scale Factor k, then their Surface Areas scale by k² and their Volumes scale by k³.",
                DiagramLibrary.AreaPerimeter, "Scaling length by k multiplies area by k² and volume by k³.",
                "Similarity Scaling", "Length: × k   |   Area: × k²   |   Volume: × k³", "Going from Volume ratio back to Length ratio requires taking the CUBE ROOT (∛)!",
                "Two similar cones have heights 4 cm and 12 cm. If the smaller has volume 20 cm³, find the larger volume.",
                [new("Step 1 · Length scale factor k", "k = 12 ÷ 4 = 3"), new("Step 2 · Volume scale factor k³", "k³ = 3³ = 27"), new("Step 3 · Multiply", "20 × 27 = 540 cm³")],
                "Never multiply volume by the linear scale factor k — ALWAYS cube k!",
                [
                    new("Two similar shapes have length ratio 2 : 5. What is their AREA ratio?", ["4 : 25", "2 : 5", "8 : 125", "4 : 10"], 0, "Square both sides: 2² : 5² = 4 : 25."),
                    new("Two similar spheres have length scale factor 2. If small volume = 15 cm³, large volume?", ["120 cm³", "30 cm³", "60 cm³", "45 cm³"], 0, "Volume scales by 2³ = 8 → 15 × 8 = 120 cm³."),
                    new("Two similar cylinders have volumes 8 cm³ and 27 cm³. What is their length ratio?", ["2 : 3", "8 : 27", "4 : 9", "1 : 3"], 0, "Cube root both: ∛8 : ∛27 = 2 : 3."),
                    new("Area scale factor is 9. What is the volume scale factor?", ["27", "81", "3", "18"], 0, "k = √9 = 3 → volume factor = 3³ = 27.")
                ])
        ]),
        new("MATHS", 11, "Y11-M3", "Vectors, Exact Trig Values & Curve Gradients", 3,
        [
            new("3.1", "Column Vectors, Geometric Vector Proofs & Exact Trig Values", "GCSE Higher G25",
                "Vectors carry both magnitude and direction. Two vectors are parallel if one is a scalar multiple of the other (e.g. 2(a + b) and 5(a + b)). GCSE Paper 1 also requires memorising exact sin/cos/tan values for 0°, 30°, 45°, 60°, 90°.",
                DiagramLibrary.TrigRightTriangle, "Exact trigonometric triangles (30-60-90 and 45-45-90) derive all non-calculator GCSE values.",
                "Parallel Vector Proof", "AB = k · CD  ⇒  Parallel  (+ shared point ⇒ Collinear!)", "To prove 3 points A, B, C lie on a straight line, show AB and BC are parallel AND share point B.",
                "Given OA = a and OB = b, find vector AB and exact value of sin 60° × cos 30°.",
                [new("Step 1 · Travel A → O → B", "AB = -a + b = b - a"), new("Step 2 · Exact values", "sin 60° = √3/2; cos 30° = √3/2"), new("Step 3 · Multiply", "(√3/2)(√3/2) = 3/4")],
                "Always reverse the sign when travelling AGAINST a vector arrow!",
                [
                    new("Given a = (3, -2) and b = (1, 5), find 2a + b.", ["(7, 1)", "(4, 3)", "(7, 8)", "(5, 8)"], 0, "(6, -4) + (1, 5) = (7, 1)."),
                    new("What is the exact value of cos 60° + sin 30°?", ["1", "√3", "1/2", "√2"], 0, "0.5 + 0.5 = 1."),
                    new("If PQ = 2a + 4b and RS = 3a + 6b, what is true about PQ and RS?", ["They are parallel (RS = 1.5 PQ)", "They are perpendicular", "They are equal", "Nothing"], 0, "PQ = 2(a+2b) and RS = 3(a+2b) — scalar multiples!"),
                    new("What is the exact value of tan 60°?", ["√3", "1/√3", "1", "√3/2"], 0, "tan 60° = sin 60° / cos 60° = √3.")
                ])
        ])
    ];
}
