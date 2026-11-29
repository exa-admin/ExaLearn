namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Pythagoras' theorem and probability (Venn diagrams, tree diagrams, relative frequency).</summary>
public static class Y08_M4
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M4",
        Title: "Pythagoras' Theorem & Probability",
        DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Pythagoras' Theorem: Finding Any Side",
                SpecRef: "National Curriculum KS3 · Geometry and measures: Pythagoras' theorem",
                ConceptSummary: """
                    The hypotenuse is the side opposite the right angle in a right-angled triangle, and it is always the longest side. Find the small square that marks the right angle and look straight across from it: that side is c.

                    Pythagoras' theorem says a² + b² = c². To find the hypotenuse, square the two shorter sides, add, then square root: sides of 6 cm and 8 cm give 36 + 64 = 100, so c = 10 cm. To find a shorter side, subtract instead: a hypotenuse of 13 m and a side of 5 m give 169 − 25 = 144, so the missing side is √144 = 12 m.

                    Many answers are not whole numbers. Sides of 4 cm and 7 cm give c² = 16 + 49 = 65, so c = √65 = 8.06… ≈ 8.1 cm to 1 decimal place. The theorem also works backwards (the converse): if the squares of the two shorter sides add up to the square of the longest side, the triangle is right-angled. For 7, 24 and 25, 49 + 576 = 625 = 25², so it is. Always check that your hypotenuse is the longest side.
                    """,
                DiagramSvg: LadderAgainstWall,
                DiagramCaption: "The ladder is opposite the right angle, so it is the hypotenuse. To find the height up the wall, subtract the squares: 169 − 25 = 144, so h = 12 m.",
                KeyRuleLabel: "Pythagoras' theorem",
                KeyRuleFormula: "a² + b² = c²   (c is the hypotenuse)",
                KeyRuleNote: "Only for right-angled triangles. c is opposite the right angle and is always the longest side. Finding c: add the squares. Finding a shorter side: subtract the smaller square from c².",
                ExamplePrompt: "A 13 m ladder leans against a vertical wall. Its foot is on level ground, 5 m from the bottom of the wall. How high up the wall does the ladder reach?",
                Steps:
                [
                    new("Step 1 · Find the hypotenuse", "The ladder is opposite the right angle: c = 13"),
                    new("Step 2 · Write the theorem", "h² + 5² = 13²"),
                    new("Step 3 · Subtract the squares", "h² = 169 − 25 = 144"),
                    new("Step 4 · Square root", "h = √144 = 12 m"),
                    new("Step 5 · Check it makes sense", "12 m is shorter than the 13 m ladder ✓")
                ],
                CommonPitfall: "Adding the squares when you need a shorter side. For the ladder, 13² + 5² = 194 and √194 ≈ 13.9 m, which is longer than the 13 m ladder itself, so it cannot be the height up the wall. Decide first: finding the hypotenuse means add; finding a shorter side means subtract. Then check that the hypotenuse is the longest side.",
                Questions:
                [
                    new("Triangle PQR has a right angle at Q. Which side is the hypotenuse?",
                        ["PR, the side opposite Q", "PQ, a side touching Q", "QR, a side touching Q", "Whichever side is drawn horizontally"], 0,
                        "The hypotenuse is always opposite the right angle, so it is the side that does not touch Q: PR. PQ and QR both meet at the right angle, so they are the two shorter sides."),
                    new("A right-angled triangle has shorter sides p and q and hypotenuse r. Which equation is correct?",
                        ["p² + q² = r²", "p + q = r", "p² + r² = q²", "q² + r² = p²"], 0,
                        "The squares of the two shorter sides add up to the square of the hypotenuse, so p² + q² = r². p + q = r forgets to square, and the other two put a shorter side where the hypotenuse belongs."),
                    new("You know the hypotenuse and one shorter side. How do you find the other shorter side?",
                        ["Square both, subtract the smaller square from the larger, then square root", "Square both, add them, then square root", "Subtract the shorter side from the hypotenuse", "Square both, subtract, and stop there"], 0,
                        "a² = c² − b², so subtract the squares and then square root. Adding would give a side longer than the hypotenuse, and stopping before the square root leaves you with a², not a."),
                    new("The shorter sides of a right-angled triangle are 9 cm and 12 cm. How long is the hypotenuse?",
                        ["15 cm", "21 cm", "225 cm", "7.9 cm"], 0,
                        "9² + 12² = 81 + 144 = 225 and √225 = 15 cm. 21 cm adds the sides without squaring, 225 is c² not c, and 7.9 cm comes from subtracting when you should add."),
                    new("A right-angled triangle has hypotenuse 17 cm and one shorter side 8 cm. Find the other side.",
                        ["15 cm", "18.8 cm", "9 cm", "225 cm"], 0,
                        "17² − 8² = 289 − 64 = 225 and √225 = 15 cm. 18.8 cm comes from adding the squares, but a shorter side cannot be longer than the 17 cm hypotenuse. 9 cm just subtracts the lengths."),
                    new("The shorter sides of a right-angled triangle are 5 cm and 9 cm. Find the hypotenuse to 1 decimal place.",
                        ["10.3 cm", "14.0 cm", "7.5 cm", "10.2 cm"], 0,
                        "5² + 9² = 25 + 81 = 106 and √106 = 10.295…, which rounds up to 10.3 cm. 10.2 cm cuts the decimal off instead of rounding, and 7.5 cm comes from subtracting the squares."),
                    new("A right-angled triangle has hypotenuse 10 cm and one shorter side 7 cm. Find the other side to 1 decimal place.",
                        ["7.1 cm", "12.2 cm", "3.0 cm", "51.0 cm"], 0,
                        "10² − 7² = 100 − 49 = 51 and √51 = 7.141… ≈ 7.1 cm. 12.2 cm adds the squares (√149), which would be longer than the hypotenuse. 51 is the square of the side, not the side."),
                    new("A 6.5 m ladder leans against a vertical wall with its foot 2.5 m from the wall on level ground. How high up the wall does it reach?",
                        ["6 m", "7.0 m", "4 m", "36 m"], 0,
                        "The ladder is the hypotenuse, so subtract: 6.5² − 2.5² = 42.25 − 6.25 = 36 and √36 = 6 m. 7.0 m comes from adding the squares, but the wall height cannot be more than the ladder's length."),
                    new("A triangle has sides 20 cm, 21 cm and 29 cm. Which statement correctly decides whether it is right-angled?",
                        ["Yes, because 20² + 21² = 400 + 441 = 841 = 29²", "No, because 20 + 21 = 41, which is not 29", "Yes, because 20 + 21 is bigger than 29", "No, because 21² + 29² = 1282, which is not 20²"], 0,
                        "Use the converse: square the two shorter sides and compare with the longest side squared. 400 + 441 = 841 = 29², so it is right-angled. The last option wrongly treats the shortest side as the hypotenuse."),
                    new("A rectangular field is 40 m long and 30 m wide. Sam walks along two edges from one corner to the opposite corner. Priya walks straight along the diagonal. How much further does Sam walk?",
                        ["20 m", "50 m", "70 m", "43.5 m"], 0,
                        "The diagonal is the hypotenuse: √(40² + 30²) = √(1600 + 900) = √2500 = 50 m. Sam walks 40 + 30 = 70 m, so he walks 70 − 50 = 20 m further. 50 m and 70 m stop part-way; 43.5 m subtracts the squares for the diagonal."),
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Venn Diagrams and Set Notation",
                SpecRef: "National Curriculum KS3 · Probability: sets, Venn diagrams and set notation",
                ConceptSummary: """
                    A Venn diagram sorts things into sets. The rectangle is the universal set ξ (everything being counted) and each circle is a set. The overlap, A ∩ B (A intersection B), holds the items in both sets. A ∪ B (A union B) means everything inside either circle, overlap included. A′ (the complement of A) means everything not in A, including anything outside both circles.

                    Always fill the intersection first. In a class of 30, 18 play football, 12 play tennis and 5 play both. Put 5 in the overlap. Football only is 18 − 5 = 13 and tennis only is 12 − 5 = 7. That makes 13 + 5 + 7 = 25 pupils who play at least one of the sports, so 30 − 25 = 5 play neither. Check: 13 + 5 + 7 + 5 = 30.

                    To find a probability, add the regions you want and divide by the total in ξ. For a pupil chosen at random, P(F ∪ T) = 25/30 = 5/6, P(F ∩ T) = 5/30 = 1/6 and P(F′) = (7 + 5)/30 = 12/30 = 2/5.
                    """,
                DiagramSvg: FootballTennisVenn,
                DiagramCaption: "The 5 pupils who play both sports go in the overlap first. Then 18 − 5 = 13 play football only, 12 − 5 = 7 play tennis only, and 30 − 25 = 5 play neither.",
                KeyRuleLabel: "Set notation",
                KeyRuleFormula: "A ∩ B: in both   A ∪ B: in A or B or both   A′: not in A",
                KeyRuleNote: "Fill the intersection first, then each 'only' region, then 'neither'. The four regions must add up to the total in ξ. Probability = number in the region ÷ total in ξ.",
                ExamplePrompt: "In a class of 30 pupils, 18 play football (F), 12 play tennis (T) and 5 play both. Draw a Venn diagram, then find P(F ∪ T) for a pupil chosen at random.",
                Steps:
                [
                    new("Step 1 · Intersection first", "F ∩ T = 5"),
                    new("Step 2 · Football only", "18 − 5 = 13"),
                    new("Step 3 · Tennis only", "12 − 5 = 7"),
                    new("Step 4 · Neither", "30 − (13 + 5 + 7) = 30 − 25 = 5"),
                    new("Step 5 · Probability", "P(F ∪ T) = 25/30 = 5/6")
                ],
                CommonPitfall: "Writing 18 in the 'football only' region. The 18 footballers include the 5 who also play tennis, so football only is 18 − 5 = 13. If you write 18, the regions add up to 35, more than the 30 pupils in the class. Fill the intersection first, subtract it from each set's total, and check the four regions add up to ξ.",
                Questions:
                [
                    new("What does A ∩ B mean?",
                        ["Items in both A and B", "Items in A or B or both", "Items not in A", "Items in A but not in B"], 0,
                        "∩ is intersection: the overlap of the two circles, where items belong to both sets. 'A or B or both' is the union A ∪ B, which uses the other symbol."),
                    new("ξ = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10} and A = {even numbers}. What is A′?",
                        ["{1, 3, 5, 7, 9}", "{2, 4, 6, 8, 10}", "{1, 2, 3, 4, 5}", "{1, 3, 5, 7, 9, 11}"], 0,
                        "A′ is everything in ξ that is not in A, so it is the odd numbers from 1 to 10. {2, 4, 6, 8, 10} is A itself, and 11 cannot be included because it is not in ξ."),
                    new("ξ = {whole numbers from 1 to 12}, A = {2, 4, 6, 8} and B = {4, 8, 12}. What is A ∪ B?",
                        ["{2, 4, 6, 8, 12}", "{4, 8}", "{2, 6, 12}", "{1, 3, 5, 7, 9, 10, 11}"], 0,
                        "The union is everything in A or B or both, with each number written once: {2, 4, 6, 8, 12}. {4, 8} is the intersection A ∩ B, and {2, 6, 12} wrongly leaves out the numbers in both."),
                    new("In a group of 40 people, 25 have a cat, 20 have a dog and 8 have both. How many have a cat only?",
                        ["17", "25", "12", "33"], 0,
                        "Fill the overlap first: 8 have both, so cat only is 25 − 8 = 17. Writing 25 is the classic trap, because the 25 cat owners include the 8 who also have a dog. 12 is dog only (20 − 8)."),
                    new("In a club of 50 members, 28 swim, 19 cycle and 7 do both. How many members do neither?",
                        ["10", "3", "17", "40"], 0,
                        "Swim only = 28 − 7 = 21, cycle only = 19 − 7 = 12, both = 7, so 21 + 7 + 12 = 40 do at least one and 50 − 40 = 10 do neither. 3 comes from 50 − 28 − 19, which counts the 7 who do both twice."),
                    new("A Venn diagram of 40 pupils shows 14 in A only, 6 in A ∩ B, 11 in B only and 9 in neither. A pupil is chosen at random. Find P(A).",
                        ["1/2", "7/20", "3/20", "31/40"], 0,
                        "Set A is the whole circle: A only plus the overlap, 14 + 6 = 20. P(A) = 20/40 = 1/2. 7/20 uses only the 'A only' region (14/40), and 31/40 is P(A ∪ B)."),
                    new("A Venn diagram of 60 people shows 25 in A only, 10 in A ∩ B, 15 in B only and 10 in neither. A person is chosen at random. Find P(A′).",
                        ["5/12", "1/6", "7/12", "5/6"], 0,
                        "A′ is everything outside circle A: B only plus neither, 15 + 10 = 25. P(A′) = 25/60 = 5/12. 1/6 counts only the 'neither' region, and 7/12 is P(A) = 35/60."),
                    new("Of 80 people, 45 like tea, 38 like coffee and 12 like neither. How many like both tea and coffee?",
                        ["15", "3", "12", "68"], 0,
                        "80 − 12 = 68 people like at least one drink. 45 + 38 = 83 counts the 'both' group twice, so both = 83 − 68 = 15. 3 comes from 83 − 80, which forgets the 12 people who like neither."),
                    new("In a year group of 100, 60 study French, 45 study Spanish and 20 study both. Ben writes 60 in 'French only', 20 in the overlap, 25 in 'Spanish only' and gets −5 for neither. What has he done wrong?",
                        ["French only should be 60 − 20 = 40", "The overlap should be 45", "Spanish only should be 45", "Nothing, because 'neither' can be negative"], 0,
                        "He did not subtract the overlap from the French total. French only = 60 − 20 = 40, which makes 40 + 20 + 25 = 85 and leaves 15 for neither. A region can never hold a negative number of people."),
                    new("Of 120 pupils, 70 have a mobile phone (M), 50 have a tablet (T) and 30 have both. A pupil is chosen at random. Find P(M ∪ T).",
                        ["3/4", "1", "1/4", "1/2"], 0,
                        "M only = 70 − 30 = 40 and T only = 50 − 30 = 20, so M ∪ T holds 40 + 30 + 20 = 90 pupils and the probability is 90/120 = 3/4. The answer 1 adds 70 + 50 and counts the 30 twice; 1/2 leaves out the overlap."),
                ]),
            new LessonSpec(
                Code: "4.3",
                Title: "Probability Tree Diagrams for Independent Events",
                SpecRef: "National Curriculum KS3 · Probability: combined events and sample spaces",
                ConceptSummary: """
                    Two events are independent when the result of the first does not change the probabilities for the second. Flipping a coin and then rolling a dice are independent, and so are two picks from a bag when the first counter is put back (with replacement).

                    A tree diagram shows every outcome. Each set of branches from one point covers all the possibilities, so its probabilities add up to 1: if P(bus late) = 0.2, then P(not late) = 0.8. For two days, draw a second set of branches from the end of each first branch. Multiply along a path to find the probability of that 'and' outcome: late on Monday and on time on Tuesday is 0.2 × 0.8 = 0.16.

                    When more than one path fits what you want, add the results of those paths. Exactly one late day means late then on time, or on time then late: 0.16 + 0.16 = 0.32. For 'at least one', it is quicker to use 1 − P(none): 1 − 0.8 × 0.8 = 1 − 0.64 = 0.36. The four path results always total 1: 0.04 + 0.16 + 0.16 + 0.64 = 1.
                    """,
                DiagramSvg: BusLateTree,
                DiagramCaption: "Multiply along each path to get its result. The two amber paths each have exactly one late day, so add them: 0.16 + 0.16 = 0.32.",
                KeyRuleLabel: "Tree diagram rules",
                KeyRuleFormula: "AND: multiply along a path   OR: add the results of separate paths",
                KeyRuleNote: "Branches from each point add up to 1. For independent events the second set of branches is the same whatever happened first, as when a counter is replaced. P(at least one) = 1 − P(none).",
                ExamplePrompt: "Each school day, the probability that Jas's bus is late is 0.2, independently of other days. Use a tree diagram for Monday and Tuesday to find P(the bus is late on exactly one day) and P(the bus is late on at least one day).",
                Steps:
                [
                    new("Step 1 · Fill in the branches", "P(L) = 0.2,  P(not L) = 1 − 0.2 = 0.8"),
                    new("Step 2 · Multiply along paths", "L then O: 0.2 × 0.8 = 0.16;  O then L: 0.8 × 0.2 = 0.16"),
                    new("Step 3 · Add the 'or' paths", "P(exactly one) = 0.16 + 0.16 = 0.32"),
                    new("Step 4 · Probability of none", "P(neither day late) = 0.8 × 0.8 = 0.64"),
                    new("Step 5 · Use 1 minus", "P(at least one) = 1 − 0.64 = 0.36"),
                    new("Step 6 · Check the total", "0.04 + 0.16 + 0.16 + 0.64 = 1 ✓")
                ],
                CommonPitfall: "Adding along a branch instead of multiplying. 'Late on both days' is 0.2 × 0.2 = 0.04, not 0.2 + 0.2 = 0.4. Adding along a path makes probabilities grow, but two things both happening must be less likely than either one alone. Multiply along a path for 'and'; only add the end results of different paths for 'or'.",
                Questions:
                [
                    new("On a probability tree diagram, the probabilities on the branches coming from one point must:",
                        ["add up to 1", "multiply to give 1", "all be equal", "add up to 1 only when there are two branches"], 0,
                        "The branches from one point cover every possible outcome at that stage, so they always add up to 1, however many branches there are. They do not have to be equal unless the outcomes are equally likely, and multiplying is for moving along a path, not across branches."),
                    new("Which pair of events is independent?",
                        ["Rolling a dice, then flipping a coin", "Taking a sweet from a bag and eating it, then taking another", "It rains heavily today, then the football match is cancelled", "Revising hard for a test, then passing it"], 0,
                        "The coin does not know what the dice showed, so the probabilities do not change. Eating the first sweet changes what is left in the bag, and heavy rain makes a cancellation more likely, so those events depend on each other."),
                    new("The probability that a team wins a match is 0.35. What probability goes on the 'does not win' branch?",
                        ["0.65", "0.35", "0.75", "1.35"], 0,
                        "The two branches must add up to 1, so 1 − 0.35 = 0.65. 0.75 is a subtraction slip (check: 0.35 + 0.75 = 1.1), and 1.35 adds 1 instead of subtracting."),
                    new("A bag has 3 red and 2 blue counters. A counter is taken, put back, and a second counter is taken. Find P(both red).",
                        ["9/25", "6/5", "6/10", "3/10"], 0,
                        "With replacement, P(red) = 3/5 both times, so P(red and red) = 3/5 × 3/5 = 9/25. 6/5 adds along the path and is bigger than 1, which is impossible. 3/10 treats it as without replacement (3/5 × 2/4)."),
                    new("A spinner lands on green with probability 0.3. It is spun twice. Find P(neither spin lands on green).",
                        ["0.49", "0.09", "1.4", "0.7"], 0,
                        "P(not green) = 1 − 0.3 = 0.7 on each spin, so P(not green and not green) = 0.7 × 0.7 = 0.49. 0.09 is P(both green), and 1.4 adds 0.7 + 0.7 along the path."),
                    new("Ali scores a penalty with probability 0.7, independently each time. He takes two penalties. Find P(he scores exactly one).",
                        ["0.42", "0.21", "0.49", "1"], 0,
                        "Two paths fit: score then miss is 0.7 × 0.3 = 0.21, and miss then score is 0.3 × 0.7 = 0.21. Add them: 0.21 + 0.21 = 0.42. 0.21 uses only one of the two paths, and 0.49 is scoring both."),
                    new("A spinner lands on blue with probability 0.25. It is spun twice. Find P(blue on the first spin and not blue on the second).",
                        ["0.1875", "0.375", "1", "0.0625"], 0,
                        "This is one path only: 0.25 × 0.75 = 0.1875. 0.375 adds the 'not blue then blue' path too, which answers 'exactly one blue' instead. 0.0625 is blue on both spins."),
                    new("The probability of rain is 0.4 on each of two days, independently. Tom says P(rain on both days) = 0.4 + 0.4 = 0.8. What is the correct probability?",
                        ["0.16", "0.8", "0.36", "0.48"], 0,
                        "'Both days' is one path, so multiply: 0.4 × 0.4 = 0.16. Tom added along the branch, which gives a probability bigger than rain on just one day. 0.36 is P(dry both days) and 0.48 is P(rain on exactly one day)."),
                    new("A bag has 4 red and 6 yellow counters. A counter is taken, its colour noted and it is replaced. Then a second counter is taken. Find P(both counters are the same colour).",
                        ["0.52", "0.48", "0.36", "0.16"], 0,
                        "P(red) = 0.4 and P(yellow) = 0.6. Same colour means red-red or yellow-yellow: 0.4 × 0.4 + 0.6 × 0.6 = 0.16 + 0.36 = 0.52. 0.48 is P(different colours), and 0.36 or 0.16 uses only one of the two paths."),
                    new("A fair six-sided dice is rolled twice. Find P(at least one six).",
                        ["11/36", "1/3", "1/36", "5/18"], 0,
                        "P(no six) = 5/6 × 5/6 = 25/36, so P(at least one six) = 1 − 25/36 = 11/36. 1/3 adds 1/6 + 1/6 and counts double six twice. 5/18 (10/36) is exactly one six, which leaves out the double six."),
                ]),
            new LessonSpec(
                Code: "4.4",
                Title: "Relative Frequency, Expected Outcomes and Frequency Trees",
                SpecRef: "National Curriculum KS3 · Probability: analysing the frequency of outcomes of probability experiments",
                ConceptSummary: """
                    Some probabilities cannot be worked out from equally likely outcomes, such as a drawing pin landing point up. Instead you carry out an experiment and find the relative frequency: frequency ÷ number of trials. A pin that lands point up 33 times in 50 throws has relative frequency 33 ÷ 50 = 0.66, which is an estimate of the probability.

                    To predict, multiply the probability by the number of trials: in 400 throws we expect about 0.66 × 400 = 264 point up. The more trials, the more reliable the estimate, because lucky runs even out. This is also how to spot bias: a fair dice rolled 300 times should show each number about 50 times, so 90 sixes would suggest the dice is biased.

                    A frequency tree splits a total into groups, then splits each group again. Of 200 pupils, 120 walk to school and 80 do not; 18 walkers and 10 non-walkers were late. So 102 walkers and 70 non-walkers were on time, 28 pupils were late in total, and P(a pupil was late) = 28/200 = 0.14.
                    """,
                DiagramSvg: DrawingPinAndFrequencyTree,
                DiagramCaption: "Top: 33 of the 50 throws landed point up, so the relative frequency is 0.66 and we expect about 264 in 400 throws. Bottom: a frequency tree splits 200 pupils by how they travel, then by whether they were late.",
                KeyRuleLabel: "Relative frequency and expected outcomes",
                KeyRuleFormula: "Relative frequency = frequency ÷ number of trials;   Expected number = probability × number of trials",
                KeyRuleNote: "Relative frequency is an estimate of probability, and more trials make it more reliable. A big gap from the theoretical probability after many trials suggests bias. Expected numbers are estimates, not guarantees.",
                ExamplePrompt: "A drawing pin is thrown 50 times and lands point up 33 times. (a) Estimate the probability that it lands point up. (b) How many times would you expect it to land point up in 400 throws? (c) How could the estimate be made more reliable?",
                Steps:
                [
                    new("Step 1 · Relative frequency", "33 ÷ 50 = 0.66"),
                    new("Step 2 · Expected number", "0.66 × 400 = 264 times"),
                    new("Step 3 · Check another way", "400 = 8 × 50, and 8 × 33 = 264 ✓"),
                    new("Step 4 · More reliable", "Throw the pin many more times, e.g. 500")
                ],
                CommonPitfall: "Dividing the wrong way round (50 ÷ 33 = 1.52) or ignoring the experiment and assuming 0.5. Relative frequency is frequency ÷ trials, so it is always between 0 and 1. Remember too that an expected number is an estimate: in 400 real throws you might get 259 or 270 point up, not exactly 264.",
                Questions:
                [
                    new("How is relative frequency calculated?",
                        ["Frequency ÷ number of trials", "Number of trials ÷ frequency", "Frequency × number of trials", "Number of trials − frequency"], 0,
                        "Relative frequency is the fraction of trials in which the outcome happened, so divide the frequency by the number of trials. Dividing the other way gives a number bigger than 1, which cannot be a probability."),
                    new("Why does an experiment with 1000 trials give a better estimate of a probability than one with 20 trials?",
                        ["More trials let lucky runs even out, so the relative frequency settles near the true probability", "With 1000 trials the result must equal the theoretical probability exactly", "It does not: 20 trials is better because there are fewer chances to make a mistake", "The number of trials makes no difference to how reliable an estimate is"], 0,
                        "With a small number of trials, a few lucky or unlucky results change the relative frequency a lot. Over many trials they even out. It is still an estimate, though: 1000 trials will rarely give the theoretical value exactly."),
                    new("A coin lands heads 23 times in 40 flips. What is the relative frequency of heads?",
                        ["0.575", "0.5", "0.23", "1.74"], 0,
                        "Relative frequency = 23 ÷ 40 = 0.575. 0.5 is the theoretical probability for a fair coin, not the result of this experiment, and 1.74 divides 40 ÷ 23 the wrong way round."),
                    new("The probability that a seed grows is 0.85. Lily plants 60 seeds. How many would she expect to grow?",
                        ["51", "9", "70.6", "85"], 0,
                        "Expected number = probability × number of trials = 0.85 × 60 = 51. 9 is the number expected not to grow (60 − 51), and 70.6 divides 60 ÷ 0.85 instead of multiplying."),
                    new("A spinner landed on red 18 times in 60 spins. Estimate how many times it will land on red in 250 spins.",
                        ["75", "18", "0.3", "833"], 0,
                        "Relative frequency = 18 ÷ 60 = 0.3, then 0.3 × 250 = 75. 0.3 stops at the probability without using the 250 spins, and 833 comes from dividing 60 ÷ 18 the wrong way round before multiplying by 250."),
                    new("A dice is rolled 600 times. Which result most strongly suggests the dice is biased towards six?",
                        ["Six came up 180 times", "Six came up 104 times", "Six came up 97 times", "Six came up 100 times"], 0,
                        "For a fair dice we expect 600 ÷ 6 = 100 sixes. Results like 97 or 104 are normal small variations, but 180 is nearly double what we expect over a large number of rolls, which suggests bias."),
                    new("Ravi flips a coin 10 times and gets 7 heads. He says the coin must be biased. Which is the best response?",
                        ["10 flips are too few to tell; flip it many more times before deciding", "He is right, because 7 is more than 5", "He is right, because 0.7 is the true probability of heads", "The coin must be fair, because a coin always gives half heads"], 0,
                        "In only 10 flips a fair coin gives 7 or more heads about 1 time in 6, so this is weak evidence. The relative frequency 0.7 is only an estimate. A fair coin does not always give exactly half heads either; flip it hundreds of times and see if the gap stays."),
                    new("At a cinema there are 120 people: 75 adults and the rest children. 40 of the adults and 30 of the children buy popcorn. Complete a frequency tree. How many people do not buy popcorn?",
                        ["50", "35", "15", "70"], 0,
                        "Children = 120 − 75 = 45. Adults without popcorn = 75 − 40 = 35 and children without = 45 − 30 = 15, so 35 + 15 = 50. 35 and 15 are only one branch each, and 70 is the number who do buy popcorn."),
                    new("Of 80 pupils, 50 have school dinners and 30 bring a packed lunch. 20 of the school-dinner pupils and 18 of the packed-lunch pupils eat fruit. A pupil is picked at random from all 80. Find P(the pupil eats fruit).",
                        ["19/40", "2/5", "3/5", "19/25"], 0,
                        "Add the fruit branches: 20 + 18 = 38 out of all 80 pupils, so P = 38/80 = 19/40. 2/5 (20/50) uses only the school-dinner branch, and 19/25 (38/50) divides by the wrong total."),
                    new("Nadia flips a coin 50 times and gets 28 heads. Leo flips the same coin 250 times and gets 118 heads. Using all their results together, how many heads would you expect in 600 throws?",
                        ["292", "283.2", "336", "300"], 0,
                        "Together: 28 + 118 = 146 heads in 300 throws, a relative frequency of 146/300. In 600 throws expect 146/300 × 600 = 146 × 2 = 292. 336 uses only Nadia's 0.56, 283.2 only Leo's 0.472, and 300 ignores the experiment."),
                ]),
        ]);

    private const string LadderAgainstWall = """
        <svg viewBox="0 0 400 240" class="diagram-svg" role="img" aria-label="A 13 metre ladder leans against a vertical wall with its foot 5 metres from the wall, making a right angle at the base of the wall. The working shows h squared equals 169 minus 25 equals 144, so the height h is 12 metres.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">A 13 m ladder against a wall: find the height h</text>
          <rect x="52" y="44" width="18" height="156" fill="#F8FAFC" stroke="#64748B" stroke-width="1.5"/>
          <text x="61" y="38" text-anchor="middle" fill="#64748B" font-size="10.5">wall</text>
          <line x1="30" y1="200" x2="200" y2="200" stroke="#64748B" stroke-width="1.5"/>
          <text x="180" y="194" text-anchor="middle" fill="#64748B" font-size="10.5">ground</text>
          <line x1="70" y1="56" x2="70" y2="200" stroke="#2563EB" stroke-width="3"/>
          <line x1="70" y1="200" x2="130" y2="200" stroke="#2563EB" stroke-width="3"/>
          <line x1="70" y1="56" x2="130" y2="200" stroke="#D97706" stroke-width="4"/>
          <path d="M 70 188 H 82 V 200" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="78" y="160" fill="#1D4ED8" font-size="14" font-weight="700">h</text>
          <text x="100" y="218" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">5 m</text>
          <text x="110" y="116" fill="#B45309" font-size="12" font-weight="700">13 m</text>
          <text x="112" y="130" fill="#B45309" font-size="10.5">(hypotenuse)</text>
          <rect x="220" y="44" width="166" height="162" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="12" fill="#0F172A">
            <text x="303" y="68" font-weight="700">h² + 5² = 13²</text>
            <text x="303" y="92">h² = 13² − 5²</text>
            <text x="303" y="116">h² = 169 − 25 = 144</text>
            <text x="303" y="140">h = √144</text>
          </g>
          <text x="303" y="168" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">h = 12 m</text>
          <text x="303" y="192" text-anchor="middle" fill="#64748B" font-size="10.5">Check: 12 m &lt; 13 m ladder ✓</text>
        </svg>
        """;

    private const string FootballTennisVenn = """
        <svg viewBox="0 0 400 252" class="diagram-svg" role="img" aria-label="Venn diagram for a class of 30. Circle F for football and circle T for tennis overlap. 13 are in football only, 5 in the overlap, 7 in tennis only and 5 outside both circles. Below, P of F union T equals 25 over 30, which is 5 over 6.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Football (F) and tennis (T) in a class of 30</text>
          <rect x="20" y="32" width="360" height="170" fill="#FFFFFF" stroke="#64748B" stroke-width="1.5"/>
          <text x="30" y="48" fill="#0F172A" font-size="12" font-weight="700">ξ = 30</text>
          <circle cx="160" cy="122" r="66" fill="#DBEAFE" stroke="none"/>
          <circle cx="240" cy="122" r="66" fill="#CCFBF1" stroke="none"/>
          <path d="M 200 69.5 A 66 66 0 0 1 200 174.5 A 66 66 0 0 1 200 69.5 Z" fill="#FEF3C7" stroke="none"/>
          <circle cx="160" cy="122" r="66" fill="none" stroke="#2563EB" stroke-width="2"/>
          <circle cx="240" cy="122" r="66" fill="none" stroke="#0D9488" stroke-width="2"/>
          <text x="120" y="50" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">F: 18 in total</text>
          <text x="282" y="50" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">T: 12 in total</text>
          <text x="128" y="128" text-anchor="middle" fill="#1D4ED8" font-size="16" font-weight="700">13</text>
          <text x="128" y="144" text-anchor="middle" fill="#64748B" font-size="10">F only</text>
          <text x="200" y="128" text-anchor="middle" fill="#B45309" font-size="16" font-weight="700">5</text>
          <text x="200" y="144" text-anchor="middle" fill="#B45309" font-size="10">F ∩ T</text>
          <text x="272" y="128" text-anchor="middle" fill="#0F766E" font-size="16" font-weight="700">7</text>
          <text x="272" y="144" text-anchor="middle" fill="#64748B" font-size="10">T only</text>
          <text x="350" y="178" text-anchor="middle" fill="#64748B" font-size="10">neither</text>
          <text x="350" y="194" text-anchor="middle" fill="#0F172A" font-size="14" font-weight="700">5</text>
          <text x="200" y="224" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">P(F ∪ T) = (13 + 5 + 7) ÷ 30 = 25/30 = 5/6</text>
          <text x="200" y="242" text-anchor="middle" fill="#B91C1C" font-size="10.5">Football only is 18 − 5 = 13, not 18</text>
        </svg>
        """;

    private const string BusLateTree = """
        <svg viewBox="0 0 400 280" class="diagram-svg" role="img" aria-label="Tree diagram for a bus being late on two days. Each day the late branch is 0.2 and the on-time branch is 0.8. The outcomes are late, late 0.04; late, on time 0.16; on time, late 0.16; on time, on time 0.64. The two outcomes with exactly one late day are highlighted and add to 0.32, and at least one late is 1 minus 0.64, which is 0.36.">
          <text x="200" y="16" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Bus late (L) or on time (O): P(L) = 0.2 each day</text>
          <g font-size="10.5" fill="#64748B" text-anchor="middle">
            <text x="65" y="32">Monday</text>
            <text x="170" y="32">Tuesday</text>
            <text x="310" y="32">Outcome and probability</text>
          </g>
          <rect x="230" y="90" width="136" height="20" rx="4" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="230" y="150" width="136" height="20" rx="4" fill="#FEF3C7" stroke="#D97706"/>
          <g stroke="#2563EB" stroke-width="2">
            <line x1="20" y1="130" x2="110" y2="70"/>
            <line x1="20" y1="130" x2="110" y2="190"/>
            <line x1="130" y1="70" x2="210" y2="44"/>
            <line x1="130" y1="70" x2="210" y2="100"/>
            <line x1="130" y1="190" x2="210" y2="160"/>
            <line x1="130" y1="190" x2="210" y2="220"/>
          </g>
          <circle cx="20" cy="130" r="4" fill="#0F172A"/>
          <g font-size="12" font-weight="700" fill="#0F172A" text-anchor="middle">
            <text x="120" y="74">L</text>
            <text x="120" y="194">O</text>
            <text x="218" y="48">L</text>
            <text x="218" y="104">O</text>
            <text x="218" y="164">L</text>
            <text x="218" y="224">O</text>
          </g>
          <g font-size="11" fill="#1D4ED8" text-anchor="middle">
            <text x="54" y="92">0.2</text>
            <text x="54" y="178">0.8</text>
            <text x="164" y="50">0.2</text>
            <text x="168" y="98">0.8</text>
            <text x="164" y="168">0.2</text>
            <text x="168" y="218">0.8</text>
          </g>
          <g font-size="11" fill="#0F172A">
            <text x="236" y="48">L, L:  0.2 × 0.2 = 0.04</text>
            <text x="236" y="164" fill="#B45309" font-weight="700">O, L:  0.8 × 0.2 = 0.16</text>
            <text x="236" y="104" fill="#B45309" font-weight="700">L, O:  0.2 × 0.8 = 0.16</text>
            <text x="236" y="224">O, O:  0.8 × 0.8 = 0.64</text>
          </g>
          <text x="200" y="252" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">Exactly one late: 0.16 + 0.16 = 0.32</text>
          <text x="200" y="270" text-anchor="middle" fill="#0F172A" font-size="11">At least one late: 1 − 0.64 = 0.36</text>
        </svg>
        """;

    private const string DrawingPinAndFrequencyTree = """
        <svg viewBox="0 0 400 300" class="diagram-svg" role="img" aria-label="Top: a bar of 50 drawing pin throws with 33 point up and 17 point down, giving relative frequency 33 divided by 50 equals 0.66 and an expected 264 point up in 400 throws. Bottom: a frequency tree of 200 pupils split into 120 who walk and 80 who do not; of the walkers 18 were late and 102 on time; of the others 10 were late and 70 on time; 28 late in total, so P of late is 0.14.">
          <text x="200" y="18" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Drawing pin: 33 point up in 50 throws</text>
          <rect x="20" y="30" width="198" height="26" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="218" y="30" width="102" height="26" fill="#F8FAFC" stroke="#64748B" stroke-width="1.5"/>
          <text x="119" y="47" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">point up: 33</text>
          <text x="269" y="47" text-anchor="middle" fill="#0F172A" font-size="11">point down: 17</text>
          <text x="358" y="47" text-anchor="middle" fill="#64748B" font-size="10.5">50 throws</text>
          <text x="20" y="76" fill="#0F172A" font-size="11.5">Relative frequency = 33 ÷ 50 = 0.66</text>
          <text x="20" y="94" fill="#047857" font-size="11.5" font-weight="700">Expected in 400 throws: 0.66 × 400 = 264</text>
          <line x1="20" y1="108" x2="380" y2="108" stroke="#CBD5E1" stroke-width="1"/>
          <text x="20" y="128" fill="#0F172A" font-size="12" font-weight="700">Frequency tree: 200 pupils</text>
          <g stroke="#0D9488" stroke-width="1.5">
            <line x1="64" y1="212" x2="120" y2="162"/>
            <line x1="64" y1="212" x2="120" y2="262"/>
            <line x1="216" y1="162" x2="270" y2="145"/>
            <line x1="216" y1="162" x2="270" y2="179"/>
            <line x1="216" y1="262" x2="270" y2="245"/>
            <line x1="216" y1="262" x2="270" y2="279"/>
          </g>
          <rect x="14" y="200" width="50" height="24" rx="4" fill="#CCFBF1" stroke="#0D9488"/>
          <rect x="120" y="150" width="96" height="24" rx="4" fill="#CCFBF1" stroke="#0D9488"/>
          <rect x="120" y="250" width="96" height="24" rx="4" fill="#CCFBF1" stroke="#0D9488"/>
          <rect x="270" y="134" width="110" height="22" rx="4" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="270" y="168" width="110" height="22" rx="4" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="270" y="234" width="110" height="22" rx="4" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="270" y="268" width="110" height="22" rx="4" fill="#FFFFFF" stroke="#CBD5E1"/>
          <g font-size="11.5" fill="#0F172A" text-anchor="middle">
            <text x="39" y="216" font-weight="700">200</text>
            <text x="168" y="166">Walk: 120</text>
            <text x="168" y="266">Not walk: 80</text>
            <text x="325" y="149" fill="#B45309" font-weight="700">Late: 18</text>
            <text x="325" y="183">On time: 102</text>
            <text x="325" y="249" fill="#B45309" font-weight="700">Late: 10</text>
            <text x="325" y="283">On time: 70</text>
          </g>
          <text x="14" y="292" fill="#047857" font-size="11" font-weight="700">P(late) = 28/200 = 0.14</text>
        </svg>
        """;
}
