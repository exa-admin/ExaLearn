namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Double brackets, straight-line graphs and simultaneous equations.</summary>
public static class Y08_M2
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M2",
        Title: "Double Brackets, Straight-Line Graphs & Simultaneous Equations",
        DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Expanding Double Brackets",
                SpecRef: "National Curriculum KS3 · Algebra: expanding products of two binomials",
                ConceptSummary: """
                    Expanding double brackets means multiplying every term in the first bracket by every term in the second. Two brackets with two terms each always give four products before you simplify. The grid (area) method lays these out: write x and +4 along the top, x and −3 down the side, and fill each cell by multiplying its row by its column.

                    For (x + 4)(x − 3) the four cells are x², +4x, −3x and −12. The two x terms are like terms, so collect them: 4x − 3x = x, giving x² + x − 12. Once you are confident, multiply term by term without the grid, keeping each sign attached to the number after it.

                    Watch the special cases. A perfect square such as (x + 5)² means (x + 5)(x + 5) = x² + 10x + 25, not x² + 25. In the difference of two squares, (x + 6)(x − 6), the middle terms +6x and −6x cancel, leaving x² − 36. With a coefficient, (2x + 1)(x + 3) = 2x² + 6x + x + 3 = 2x² + 7x + 3.

                    Key words: binomial (an expression with two terms), expand (multiply out the brackets), like terms (terms with the same letter and power).
                    """,
                DiagramSvg: GridMethodDoubleBrackets,
                DiagramCaption: "Each cell is its row term times its column term. The two amber cells, +4x and −3x, are like terms: collect them to get x² + x − 12.",
                KeyRuleLabel: "Expanding two binomials",
                KeyRuleFormula: "(x + a)(x + b) = x² + (a + b)x + ab",
                KeyRuleNote: "Multiply every term in one bracket by every term in the other (four products), then collect the two middle terms. Keep each sign with the number that follows it.",
                ExamplePrompt: "Expand and simplify (x + 4)(x − 3).",
                Steps:
                [
                    new("Step 1 · Set up the grid", "columns: x, +4    rows: x, −3"),
                    new("Step 2 · Top row (× x)", "x × x = x²    x × 4 = +4x"),
                    new("Step 3 · Bottom row (× −3)", "−3 × x = −3x    −3 × 4 = −12"),
                    new("Step 4 · Collect the middle terms", "+4x − 3x = +x"),
                    new("Step 5 · Write the answer", "x² + x − 12"),
                    new("Step 6 · Check with x = 2", "(6)(−1) = −6 and 4 + 2 − 12 = −6 ✓")
                ],
                CommonPitfall: "Squaring each term of a bracket: (x + 5)² is not x² + 25. Write it as (x + 5)(x + 5) and the two middle terms appear, 5x + 5x = 10x, giving x² + 10x + 25. Also keep the sign with its number: in (x − 3) it is −3 that multiplies x, giving −3x, and −3 × 4 = −12.",
                Questions:
                [
                    new("When you expand (x + a)(x + b) with the grid method, how many products do you write before collecting like terms?",
                        ["4", "2", "3", "1"], 0,
                        "Each of the 2 terms in the first bracket multiplies each of the 2 terms in the second: 2 × 2 = 4 cells. Writing only 2 products (first × first and last × last) misses the middle terms."),
                    new("In a grid for (x + 7)(x + 2), what goes in the cell where the row +2 meets the column +7?",
                        ["+14", "+9", "+14x", "+2x"], 0,
                        "The cell is row × column: +2 × +7 = +14, a plain number with no x. +9 comes from adding instead of multiplying; +2x is the cell where +2 meets the x column."),
                    new("Expand and simplify (x + 3)(x + 5).",
                        ["x² + 8x + 15", "x² + 15x + 8", "x² + 15", "x² + 8x + 8"], 0,
                        "x² + 5x + 3x + 15 = x² + 8x + 15. The middle terms add (3 + 5 = 8) and the numbers multiply (3 × 5 = 15). x² + 15 forgets the middle terms altogether."),
                    new("Expand and simplify (x − 2)(x + 6).",
                        ["x² + 4x − 12", "x² − 4x − 12", "x² + 8x − 12", "x² + 4x + 12"], 0,
                        "x² + 6x − 2x − 12 = x² + 4x − 12. The middle terms are +6x and −2x, which collect to +4x. A positive constant comes from forgetting that −2 × 6 is negative."),
                    new("Expand and simplify (x − 4)(x − 5).",
                        ["x² − 9x + 20", "x² − 9x − 20", "x² + 9x + 20", "x² − x + 20"], 0,
                        "x² − 5x − 4x + 20 = x² − 9x + 20. The constant is −4 × −5 = +20, because a negative times a negative is positive. Writing −20 is the most common slip here."),
                    new("Expand and simplify (x − 7)².",
                        ["x² − 14x + 49", "x² + 49", "x² − 49", "x² − 7x + 49"], 0,
                        "(x − 7)(x − 7) = x² − 7x − 7x + 49 = x² − 14x + 49. Squaring each term separately gives x² + 49 and loses the two middle terms; −7x only counts one of them."),
                    new("Expand and simplify (x + 9)(x − 9).",
                        ["x² − 81", "x² + 81", "x² − 18", "x² + 18x − 81"], 0,
                        "x² − 9x + 9x − 81 = x² − 81, because +9x and −9x cancel. This is the difference of two squares. x² − 18 doubles 9 instead of squaring it, and +81 ignores that 9 × −9 is negative."),
                    new("A rectangular patio is (3x + 2) metres long and (x + 4) metres wide. Which expression gives its area in m²?",
                        ["3x² + 14x + 8", "3x² + 6x + 8", "4x² + 14x + 8", "3x² + 12x + 8"], 0,
                        "Area = (3x + 2)(x + 4) = 3x² + 12x + 2x + 8 = 3x² + 14x + 8. 3x² + 12x + 8 forgets the 2 × x term; 3x² + 6x + 8 multiplies 4 by x instead of by 3x, so it gets 4x instead of 12x."),
                    new("Sam writes (x − 3)² = x² − 9. Which statement is correct?",
                        ["He missed the middle terms; it should be x² − 6x + 9", "He got the sign wrong; it should be x² + 9", "He is correct, because each term is squared", "He missed a term; it should be x² − 3x + 9"], 0,
                        "(x − 3)(x − 3) = x² − 3x − 3x + 9 = x² − 6x + 9. You cannot square a bracket by squaring each term; there are always two middle terms, and here they are both −3x."),
                    new("Simplify (x + 5)(x + 1) − (x + 3)².",
                        ["−4", "6x − 4", "12x + 14", "2x² + 12x + 14"], 0,
                        "(x + 5)(x + 1) = x² + 6x + 5 and (x + 3)² = x² + 6x + 9. Subtracting: x² + 6x + 5 − x² − 6x − 9 = −4. 6x − 4 comes from writing (x + 3)² as x² + 9; 12x + 14 from not changing every sign when subtracting the bracket.")
                ]),

            new LessonSpec(
                Code: "2.2",
                Title: "Straight-Line Graphs: Gradient and Intercept (y = mx + c)",
                SpecRef: "National Curriculum KS3 · Algebra: graphs of linear functions, gradient and y = mx + c",
                ConceptSummary: """
                    A straight-line graph can be drawn from a table of values. For y = 2x + 1, substitute x = 0, 1, 2, 3 to get y = 1, 3, 5, 7, plot (0, 1), (1, 3), (2, 5) and (3, 7), and join them with a ruler. Every step of 1 to the right goes up 2. That steady rate is the gradient: gradient = change in y ÷ change in x.

                    Every straight line except a vertical one (such as x = 3) can be written as y = mx + c. The number multiplying x, m, is the gradient, and c is the y-intercept, where the line crosses the y-axis at (0, c). In y = −2x + 5, m = −2, so the line slopes downwards from left to right. Make y the subject before reading m: 2y = 6x + 8 divided by 2 gives y = 3x + 4, so m = 3, not 6. Parallel lines have equal gradients.

                    For the line through (1, 3) and (4, 9): m = (9 − 3) ÷ (4 − 1) = 6 ÷ 3 = 2. Substitute (1, 3) into y = 2x + c to get 3 = 2 + c, so c = 1 and the line is y = 2x + 1.

                    Key words: gradient (the steepness of a line), y-intercept (where a line crosses the y-axis), parallel (same direction, never meeting).
                    """,
                DiagramSvg: GradientAndInterceptGraph,
                DiagramCaption: "The line y = 2x + 1 through (1, 3) and (4, 9). Between the points it rises 6 while moving 3 across, so the gradient is 6 ÷ 3 = 2, and it crosses the y-axis at (0, 1).",
                KeyRuleLabel: "Equation of a straight line",
                KeyRuleFormula: "y = mx + c     m = (y₂ − y₁) ÷ (x₂ − x₁)",
                KeyRuleNote: "Make y the subject first. m is the gradient (negative means the line goes downhill), c is where the line crosses the y-axis. Parallel lines have the same value of m.",
                ExamplePrompt: "Find the equation of the straight line that passes through the points (1, 3) and (4, 9).",
                Steps:
                [
                    new("Step 1 · Change in y", "9 − 3 = 6"),
                    new("Step 2 · Change in x", "4 − 1 = 3"),
                    new("Step 3 · Gradient", "m = 6 ÷ 3 = 2"),
                    new("Step 4 · Find c using (1, 3)", "3 = 2 × 1 + c, so c = 1"),
                    new("Step 5 · Write the equation", "y = 2x + 1"),
                    new("Step 6 · Check with (4, 9)", "2 × 4 + 1 = 9 ✓")
                ],
                CommonPitfall: "Reading the gradient before making y the subject. In 2y = 6x + 8 the gradient is not 6: divide every term by 2 to get y = 3x + 4, so m = 3 and c = 4. When using two points, keep the same order on top and bottom, (y₂ − y₁) ÷ (x₂ − x₁), and put change in y on top, not change in x.",
                Questions:
                [
                    new("What is the gradient of the line y = 4x − 7?",
                        ["4", "−7", "−4", "7"], 0,
                        "In y = mx + c the gradient m is the number multiplying x, so m = 4. −7 is the y-intercept c, not the gradient."),
                    new("Where does the line y = 3x + 5 cross the y-axis?",
                        ["(0, 5)", "(5, 0)", "(0, 3)", "(3, 5)"], 0,
                        "On the y-axis x = 0, so y = 3 × 0 + 5 = 5, giving (0, 5). (5, 0) swaps the coordinates; (0, 3) uses the gradient instead of c."),
                    new("Which of these lines slopes downwards from left to right?",
                        ["y = −3x + 8", "y = 3x − 8", "y = 8x − 3", "y = x + 8"], 0,
                        "A line slopes downwards when its gradient is negative. Only y = −3x + 8 has a negative m. The minus sign in y = 3x − 8 belongs to c, which only moves the line down."),
                    new("For y = 3x − 2, what are the y values when x = −1, 0, 1 and 2?",
                        ["−5, −2, 1, 4", "−1, −2, 1, 4", "1, −2, 1, 4", "−3, 0, 3, 6"], 0,
                        "3 × (−1) − 2 = −5, 3 × 0 − 2 = −2, 3 × 1 − 2 = 1, 3 × 2 − 2 = 4. −1 comes from −3 + 2 instead of −3 − 2; −3, 0, 3, 6 forgets to subtract 2."),
                    new("What is the gradient of the line through (2, 1) and (6, 13)?",
                        ["3", "⅓", "12", "4"], 0,
                        "Change in y ÷ change in x = (13 − 1) ÷ (6 − 2) = 12 ÷ 4 = 3. ⅓ puts the change in x on top; 12 is the change in y before dividing."),
                    new("What is the gradient of the line 3y = 12x − 6?",
                        ["4", "12", "−2", "−6"], 0,
                        "Divide every term by 3 to make y the subject: y = 4x − 2, so m = 4. 12 is read off before rearranging; −2 is the y-intercept."),
                    new("Which line is parallel to y = 5x − 1?",
                        ["y = 2 + 5x", "y = −5x − 1", "y = 3x − 1", "y = x + 5"], 0,
                        "Parallel lines have equal gradients. y = 2 + 5x is y = 5x + 2, so m = 5. y = −5x − 1 has gradient −5 and slopes the other way; y = 3x − 1 only shares the intercept."),
                    new("Find the equation of the line through (0, 7) and (2, 1).",
                        ["y = −3x + 7", "y = 3x + 7", "y = −3x + 1", "y = −⅓x + 7"], 0,
                        "m = (1 − 7) ÷ (2 − 0) = −6 ÷ 2 = −3, and (0, 7) is on the y-axis, so c = 7. y = 3x + 7 loses the negative sign: the line falls from 7 to 1, so the gradient must be negative."),
                    new("Line L passes through (2, 9) and (5, 18). What is the equation of L?",
                        ["y = 3x + 3", "y = 3x + 9", "y = ⅓x + 3", "y = 3x − 3"], 0,
                        "m = (18 − 9) ÷ (5 − 2) = 9 ÷ 3 = 3. Then 9 = 3 × 2 + c, so c = 3. Check: 3 × 5 + 3 = 18. y = 3x + 9 wrongly uses the y-coordinate 9 as the intercept."),
                    new("Find the equation of the line that is parallel to 2y = 8x + 3 and passes through (0, −5).",
                        ["y = 4x − 5", "y = 8x − 5", "y = 4x + 1.5", "y = −5x + 4"], 0,
                        "2y = 8x + 3 becomes y = 4x + 1.5, so the gradient is 4. Through (0, −5) means c = −5, giving y = 4x − 5. y = 8x − 5 reads the gradient before dividing by 2; y = 4x + 1.5 is the original line.")
                ]),

            new LessonSpec(
                Code: "2.3",
                Title: "Solving Simultaneous Linear Equations",
                SpecRef: "National Curriculum KS3 · Algebra: solutions of simultaneous linear equations from graphs, extended to elimination",
                ConceptSummary: """
                    Simultaneous equations are two equations that are true at the same time. A linear equation such as 2x + y = 11 has endless solutions, and its graph is a straight line through all of them. A point on both lines satisfies both equations, so the solution of the pair is where the lines cross. The lines for 2x + y = 11 and x − y = 4 cross at (5, 1). When lines cross between gridlines, a hand-drawn graph gives only an estimate, such as x ≈ 1.7.

                    For an exact answer, use elimination: make the coefficients of one letter match, then add or subtract the equations so that letter disappears. In 2x + y = 11 and x − y = 4 the y terms are +y and −y, so adding gives 3x = 15 and x = 5. Substitute: 10 + y = 11, so y = 1. Check in the other equation: 5 − 1 = 4.

                    If nothing matches, scale one equation first. For 3x + 2y = 12 and x + y = 5, multiply the second by 2 to get 2x + 2y = 10, then subtract to get x = 2, so y = 3. Subtract when the matching terms have the same sign; add when the signs are different.

                    Key words: simultaneous (true at the same time), eliminate (remove a letter), coefficient (the number in front of a letter).
                    """,
                DiagramSvg: SimultaneousEquationsGraph,
                DiagramCaption: "The lines 2x + y = 11 and x − y = 4 cross at (5, 1). That point lies on both lines, so x = 5, y = 1 solves both equations at once.",
                KeyRuleLabel: "Solving by elimination",
                KeyRuleFormula: "Match a coefficient → add (signs differ) or subtract (signs same) → solve → substitute → check",
                KeyRuleNote: "To make coefficients match, multiply a whole equation: every term on both sides. Always find both letters and check them in the equation you did not substitute into.",
                ExamplePrompt: "At a cinema, 3 adult tickets and 2 child tickets cost £47. 1 adult ticket and 1 child ticket cost £18. Find the price of an adult ticket and of a child ticket.",
                Steps:
                [
                    new("Step 1 · Write the equations", "3a + 2c = 47  (1)    a + c = 18  (2)"),
                    new("Step 2 · Scale (2) by 2", "2a + 2c = 36  (3)"),
                    new("Step 3 · Subtract (3) from (1)", "a = 47 − 36 = 11"),
                    new("Step 4 · Substitute into (2)", "11 + c = 18, so c = 7"),
                    new("Step 5 · Check in (1)", "3 × 11 + 2 × 7 = 33 + 14 = 47 ✓"),
                    new("Step 6 · Answer in context", "adult £11, child £7")
                ],
                CommonPitfall: "Stopping after the first letter, or checking in the same equation you substituted into. Find both values and test them in the other equation. When scaling, multiply every term, including the number on the right: 2 × (a + c = 18) gives 2a + 2c = 36, not 2a + 2c = 18. When subtracting, subtract every term of the equation.",
                Questions:
                [
                    new("On a graph, where is the solution of a pair of simultaneous linear equations?",
                        ["Where the two lines cross", "Where the first line meets the y-axis", "Where both lines meet the x-axis", "Halfway between the two y-intercepts"], 0,
                        "Every point on a line satisfies that line's equation, so the only point that satisfies both is the one on both lines: the crossing point. A y-intercept only satisfies one of the equations."),
                    new("Is x = 3, y = 2 a solution of the pair x + y = 5 and 2x − y = 4?",
                        ["Yes, it fits both equations", "No, it only fits x + y = 5", "No, it only fits 2x − y = 4", "No, it fits neither equation"], 0,
                        "3 + 2 = 5 ✓ and 2 × 3 − 2 = 6 − 2 = 4 ✓. Checking in both equations is the only way to be sure; a pair that fits one equation is not enough."),
                    new("To solve 4x + y = 17 and 2x − y = 7, which first step eliminates a letter?",
                        ["Add the equations, so +y and −y cancel", "Subtract the equations, so the y terms cancel", "Add the equations, so the x terms cancel", "Subtract the equations, so the x terms cancel"], 0,
                        "The y terms have different signs, so adding removes them: 6x = 24, x = 4, then y = 1. Subtracting gives 2x + 2y = 10, and the x terms 4x and 2x do not match, so neither is removed."),
                    new("Solve x + y = 9 and x − y = 3.",
                        ["x = 6, y = 3", "x = 3, y = 6", "x = 6, y = −3", "x = 12, y = −3"], 0,
                        "Add: 2x = 12, so x = 6. Then 6 + y = 9, so y = 3. Check: 6 − 3 = 3 ✓. x = 3, y = 6 fits the first equation but gives 3 − 6 = −3 in the second."),
                    new("Solve 3x + y = 19 and x + y = 7.",
                        ["x = 6, y = 1", "x = 6, y = 13", "x = 3, y = 4", "x = 1, y = 6"], 0,
                        "Both have +y, so subtract: 2x = 12, x = 6. Then 6 + y = 7, so y = 1. Check: 18 + 1 = 19 ✓. y = 13 comes from substituting into 3x + y but writing 6 + y instead of 18 + y."),
                    new("Solve 5x + 2y = 23 and 3x + 2y = 17.",
                        ["x = 3, y = 4", "x = 4, y = 3", "x = 6, y = −0.5", "x = 3, y = 8"], 0,
                        "Subtract: 2x = 6, so x = 3. Then 9 + 2y = 17, 2y = 8, y = 4. Check: 15 + 8 = 23 ✓. y = 8 forgets to divide 2y = 8 by 2; x = 6 treats 23 − 17 = 6 as x instead of 2x."),
                    new("Solve 2x + 3y = 19 and x + y = 8.",
                        ["x = 5, y = 3", "x = 3, y = 5", "x = −3, y = 11", "x = 6, y = 2"], 0,
                        "Multiply x + y = 8 by 2: 2x + 2y = 16. Subtract from 2x + 3y = 19: y = 3, so x = 5. Check: 10 + 9 = 19 ✓. x = −3, y = 11 comes from scaling only the left side to 2x + 2y = 8; x = 6, y = 2 fits x + y = 8 but gives 12 + 6 = 18."),
                    new("At a theme park, 2 adult tickets and 1 child ticket cost £85. 1 adult ticket and 1 child ticket cost £55. How much is one adult ticket?",
                        ["£30", "£25", "£42.50", "£15"], 0,
                        "2a + c = 85 and a + c = 55. Subtract: a = £30, so c = £25. Check: 2 × 30 + 25 = 85 ✓. £25 is the child price, found second; £42.50 simply halves £85."),
                    new("A pupil draws accurate graphs of x + y = 5 and y = 2x. Which is the best estimate of where they cross?",
                        ["(1.7, 3.3)", "(3.3, 1.7)", "(2, 4)", "(5, 10)"], 0,
                        "The point must fit both: 1.7 + 3.3 = 5 and 2 × 1.7 = 3.4, close to 3.3, so it is the best estimate (exactly x = 5 ÷ 3). (2, 4) is on y = 2x but 2 + 4 = 6, not 5; (3.3, 1.7) swaps x and y."),
                    new("At a café, 4 teas and 3 cakes cost £14.20, and 2 teas and 1 cake cost £5.80. What is the cost of one cake?",
                        ["£2.60", "£1.60", "£8.40", "£2.90"], 0,
                        "4t + 3k = 14.20 and 2t + k = 5.80. Double the second: 4t + 2k = 11.60. Subtract: k = £2.60, so 2t = 3.20 and t = £1.60. Check: 6.40 + 7.80 = 14.20 ✓. £1.60 is the tea price; £8.40 subtracts without scaling.")
                ]),
        ]);

    private const string GridMethodDoubleBrackets = """
        <svg viewBox="0 0 400 240" class="diagram-svg" role="img" aria-label="Grid method for (x + 4)(x − 3): columns x and +4, rows x and −3, giving cells x², +4x, −3x and −12, which collect to x² + x − 12">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Grid method: (x + 4)(x − 3)</text>
          <text x="110" y="52" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">x</text>
          <text x="190" y="52" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">+4</text>
          <text x="55" y="95" text-anchor="middle" fill="#6D28D9" font-size="13" font-weight="700">x</text>
          <text x="55" y="155" text-anchor="middle" fill="#6D28D9" font-size="13" font-weight="700">−3</text>
          <rect x="70" y="60" width="80" height="60" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="150" y="60" width="80" height="60" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="70" y="120" width="80" height="60" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="150" y="120" width="80" height="60" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <text x="110" y="95" text-anchor="middle" fill="#0F172A" font-size="13" font-weight="700">x²</text>
          <text x="190" y="95" text-anchor="middle" fill="#B45309" font-size="13" font-weight="700">+4x</text>
          <text x="110" y="155" text-anchor="middle" fill="#B45309" font-size="13" font-weight="700">−3x</text>
          <text x="190" y="155" text-anchor="middle" fill="#0F766E" font-size="13" font-weight="700">−12</text>
          <rect x="248" y="60" width="142" height="120" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="319" y="82" font-weight="700">Four products</text>
            <text x="319" y="101">x² + 4x − 3x − 12</text>
            <text x="319" y="125" font-weight="700">Collect middle terms</text>
            <text x="319" y="143">4x − 3x = x</text>
          </g>
          <text x="319" y="168" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">= x² + x − 12</text>
          <text x="200" y="208" text-anchor="middle" fill="#64748B" font-size="11">Each cell = row term × column term</text>
          <text x="200" y="226" text-anchor="middle" fill="#64748B" font-size="11">Amber cells are like terms: add them together</text>
        </svg>
        """;

    private const string GradientAndInterceptGraph = """
        <svg viewBox="0 0 400 240" class="diagram-svg" role="img" aria-label="Graph of y = 2x + 1 drawn to scale through (0, 1), (1, 3) and (4, 9). A gradient triangle from (1, 3) to (4, 9) shows a rise of 6 and a run of 3, so the gradient is 2 and the y-intercept is 1">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">The line through (1, 3) and (4, 9)</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="82" y1="45" x2="82" y2="215"/>
            <line x1="114" y1="45" x2="114" y2="215"/>
            <line x1="146" y1="45" x2="146" y2="215"/>
            <line x1="178" y1="45" x2="178" y2="215"/>
            <line x1="210" y1="45" x2="210" y2="215"/>
            <line x1="50" y1="198" x2="210" y2="198"/>
            <line x1="50" y1="181" x2="210" y2="181"/>
            <line x1="50" y1="164" x2="210" y2="164"/>
            <line x1="50" y1="147" x2="210" y2="147"/>
            <line x1="50" y1="130" x2="210" y2="130"/>
            <line x1="50" y1="113" x2="210" y2="113"/>
            <line x1="50" y1="96" x2="210" y2="96"/>
            <line x1="50" y1="79" x2="210" y2="79"/>
            <line x1="50" y1="62" x2="210" y2="62"/>
            <line x1="50" y1="45" x2="210" y2="45"/>
          </g>
          <line x1="50" y1="215" x2="218" y2="215" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="50" y1="215" x2="50" y2="40" stroke="#0F172A" stroke-width="1.5"/>
          <text x="222" y="219" fill="#0F172A" font-size="11" font-style="italic">x</text>
          <text x="50" y="35" text-anchor="middle" fill="#0F172A" font-size="11" font-style="italic">y</text>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="82" y="228">1</text>
            <text x="114" y="228">2</text>
            <text x="146" y="228">3</text>
            <text x="178" y="228">4</text>
            <text x="210" y="228">5</text>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="45" y="185">2</text>
            <text x="45" y="151">4</text>
            <text x="45" y="117">6</text>
            <text x="45" y="83">8</text>
            <text x="45" y="49">10</text>
          </g>
          <line x1="50" y1="198" x2="194" y2="45" stroke="#2563EB" stroke-width="2.5"/>
          <line x1="82" y1="164" x2="82" y2="62" stroke="#D97706" stroke-width="2" stroke-dasharray="5 3"/>
          <line x1="82" y1="62" x2="178" y2="62" stroke="#D97706" stroke-width="2" stroke-dasharray="5 3"/>
          <text x="88" y="118" fill="#B45309" font-size="11" font-weight="700">+6</text>
          <text x="130" y="56" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">+3</text>
          <circle cx="50" cy="198" r="4" fill="#059669"/>
          <circle cx="82" cy="164" r="4" fill="#1D4ED8"/>
          <circle cx="178" cy="62" r="4" fill="#1D4ED8"/>
          <text x="88" y="180" fill="#1D4ED8" font-size="10.5" font-weight="700">(1, 3)</text>
          <text x="184" y="74" fill="#1D4ED8" font-size="10.5" font-weight="700">(4, 9)</text>
          <text x="57" y="208" fill="#047857" font-size="10.5" font-weight="700">c = 1</text>
          <rect x="236" y="40" width="156" height="175" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="314" y="62" font-weight="700">Gradient m</text>
            <text x="314" y="80">(9 − 3) ÷ (4 − 1)</text>
            <text x="314" y="98">= 6 ÷ 3 = 2</text>
            <text x="314" y="126" font-weight="700">Intercept c</text>
            <text x="314" y="144">3 = 2 × 1 + c</text>
            <text x="314" y="162">so c = 1</text>
          </g>
          <text x="314" y="196" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">y = 2x + 1</text>
        </svg>
        """;

    private const string SimultaneousEquationsGraph = """
        <svg viewBox="0 0 400 210" class="diagram-svg" role="img" aria-label="Graph of the lines 2x + y = 11 and x − y = 4 drawn to scale. They cross at the point (5, 1), so x = 5 and y = 1 satisfy both equations, checked by 2 × 5 + 1 = 11 and 5 − 1 = 4">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">The solution is where the lines cross</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="70" y1="40" x2="70" y2="184"/>
            <line x1="100" y1="40" x2="100" y2="184"/>
            <line x1="130" y1="40" x2="130" y2="184"/>
            <line x1="160" y1="40" x2="160" y2="184"/>
            <line x1="190" y1="40" x2="190" y2="184"/>
            <line x1="220" y1="40" x2="220" y2="184"/>
            <line x1="250" y1="40" x2="250" y2="184"/>
            <line x1="40" y1="184" x2="250" y2="184"/>
            <line x1="40" y1="160" x2="250" y2="160"/>
            <line x1="40" y1="148" x2="250" y2="148"/>
            <line x1="40" y1="136" x2="250" y2="136"/>
            <line x1="40" y1="124" x2="250" y2="124"/>
            <line x1="40" y1="112" x2="250" y2="112"/>
            <line x1="40" y1="100" x2="250" y2="100"/>
            <line x1="40" y1="88" x2="250" y2="88"/>
            <line x1="40" y1="76" x2="250" y2="76"/>
            <line x1="40" y1="64" x2="250" y2="64"/>
            <line x1="40" y1="52" x2="250" y2="52"/>
            <line x1="40" y1="40" x2="250" y2="40"/>
          </g>
          <line x1="40" y1="172" x2="252" y2="172" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="40" y1="184" x2="40" y2="38" stroke="#0F172A" stroke-width="1.5"/>
          <text x="40" y="34" text-anchor="middle" fill="#0F172A" font-size="11" font-style="italic">y</text>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="70" y="197">1</text>
            <text x="100" y="197">2</text>
            <text x="130" y="197">3</text>
            <text x="160" y="197">4</text>
            <text x="190" y="197">5</text>
            <text x="220" y="197">6</text>
            <text x="250" y="197">7</text>
          </g>
          <text x="255" y="176" fill="#0F172A" font-size="11" font-style="italic">x</text>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="35" y="152">2</text>
            <text x="35" y="128">4</text>
            <text x="35" y="104">6</text>
            <text x="35" y="80">8</text>
            <text x="35" y="56">10</text>
          </g>
          <line x1="40" y1="40" x2="220" y2="184" stroke="#2563EB" stroke-width="2.5"/>
          <line x1="130" y1="184" x2="250" y2="136" stroke="#0D9488" stroke-width="2.5"/>
          <text x="75" y="60" fill="#1D4ED8" font-size="11" font-weight="700">2x + y = 11</text>
          <text x="222" y="122" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">x − y = 4</text>
          <line x1="190" y1="160" x2="190" y2="172" stroke="#D97706" stroke-width="1.5" stroke-dasharray="3 2"/>
          <circle cx="190" cy="160" r="4.5" fill="#059669"/>
          <text x="200" y="147" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">(5, 1)</text>
          <rect x="262" y="40" width="132" height="152" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="328" y="60" font-weight="700">Where they cross</text>
            <text x="328" y="106" font-weight="700">Check both</text>
            <text x="328" y="124">2 × 5 + 1 = 11 ✓</text>
            <text x="328" y="142">5 − 1 = 4 ✓</text>
          </g>
          <text x="328" y="82" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">x = 5, y = 1</text>
          <g text-anchor="middle" fill="#64748B" font-size="10.5">
            <text x="328" y="166">Graphs give estimates;</text>
            <text x="328" y="181">elimination is exact.</text>
          </g>
        </svg>
        """;
}
