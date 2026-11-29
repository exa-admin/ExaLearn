namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Transformations, congruence and similarity.</summary>
public static class Y08_M7
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M7",
        Title: "Transformations, Congruence & Similarity",
        DisplayOrder: 7,
        Lessons:
        [
            new LessonSpec(
                Code: "7.1",
                Title: "Reflections and Rotations on a Coordinate Grid",
                SpecRef: "National Curriculum KS3 · Geometry: reflections and rotations",
                ConceptSummary: """
                    A reflection flips a shape over a mirror line. Each point of the image is the same perpendicular distance from the line as the matching point of the object, but on the other side, so the image is the same size and shape but reversed. Vertical lines have equations such as x = 2, horizontal lines such as y = −1, and reflecting in the diagonal line y = x swaps the coordinates: (4, 1) goes to (1, 4).

                    A rotation turns a shape about a fixed point, the centre of rotation. Trace the shape, hold the tracing paper down with your pencil point on the centre, turn it through the angle (90° is a quarter turn) and mark the new corners. A turn of 180° gives the same result clockwise or anticlockwise.

                    Rotating the triangle (1, 1), (3, 1), (1, 2) by 90° clockwise about the origin gives (1, −1), (1, −3), (2, −1). To describe a transformation fully, name it and give every detail: for a reflection, the equation of the mirror line; for a rotation, the centre, the angle and the direction.
                    """,
                DiagramSvg: RotateTriangleAboutOrigin,
                DiagramCaption: "Triangle A is turned a quarter turn clockwise about the origin to give triangle B. Read each corner's new position from the panel and check it with the rule (x, y) → (y, −x).",
                KeyRuleLabel: "Describing reflections and rotations fully",
                KeyRuleFormula: "Reflection: equation of the mirror line · Rotation: centre, angle, direction",
                KeyRuleNote: "Reflecting in y = x swaps the coordinates. About the origin, 90° clockwise sends (x, y) to (y, −x) and 180° sends (x, y) to (−x, −y). Tracing paper works for any centre.",
                ExamplePrompt: "Triangle A has vertices (1, 1), (3, 1) and (1, 2). Rotate A by 90° clockwise about the origin to give triangle B. Then describe fully the single transformation that maps B back onto A.",
                Steps:
                [
                    new("Step 1 · Trace and pin", "Trace A; pencil point on (0, 0)"),
                    new("Step 2 · Turn a quarter turn", "Clockwise: the edge on y = 1 now lies on x = 1"),
                    new("Step 3 · Read the corners", "(1, 1)→(1, −1), (3, 1)→(1, −3), (1, 2)→(2, −1)"),
                    new("Step 4 · Check with the rule", "(x, y) → (y, −x): (3, 1) → (1, −3) ✓"),
                    new("Step 5 · Map B back to A", "Rotation 90° anticlockwise, centre (0, 0)")
                ],
                CommonPitfall: "Leaving out details when asked to describe fully. 'Rotation of 90°' earns little: give the centre, the angle and the direction, as in 'rotation 90° clockwise about (0, 0)'. For a reflection, write the mirror line as an equation such as x = 2, not just 'in the line'. Check the direction too: anticlockwise is the opposite way to a clock's hands.",
                Questions:
                [
                    new("Which details are needed to describe a rotation fully?",
                        ["The centre, the angle and the direction", "The angle and the direction only", "The mirror line and the angle", "The centre and the scale factor"], 0,
                        "A rotation needs all three: where it turns about (centre), how far (angle) and which way (clockwise or anticlockwise). Without the centre, the same turn could land the shape anywhere."),
                    new("The point (5, 3) is reflected in the line x = 2. What are the coordinates of its image?",
                        ["(−1, 3)", "(5, 1)", "(−5, 3)", "(3, 5)"], 0,
                        "x = 2 is a vertical line. (5, 3) is 3 squares to the right of it, so the image is 3 squares to the left: x = 2 − 3 = −1, and y stays 3. (5, 1) comes from reflecting in y = 2 instead; (−5, 3) is a reflection in the y-axis."),
                    new("What happens to the coordinates of a point when it is reflected in the line y = x?",
                        ["The x- and y-coordinates swap places", "Both coordinates change sign", "Only the y-coordinate changes sign", "The coordinates swap and both change sign"], 0,
                        "The line y = x runs diagonally through (0, 0), (1, 1), (2, 2) and so on, and reflecting in it swaps the coordinates: (4, 1) goes to (1, 4). Swapping and changing both signs is a reflection in y = −x."),
                    new("The point (4, 2) is reflected in the line y = −1. Where is its image?",
                        ["(4, −4)", "(4, −2)", "(−6, 2)", "(4, −3)"], 0,
                        "y = −1 is horizontal. The point is 3 squares above it (from 2 down to −1), so the image is 3 squares below: −1 − 3 = −4. (4, −2) is a reflection in the x-axis; (4, −3) uses a distance of 2 instead of 3."),
                    new("The point (2, 5) is rotated 180° about the origin. Where does it end up?",
                        ["(−2, −5)", "(5, −2)", "(−5, 2)", "(2, −5)"], 0,
                        "A half turn about (0, 0) changes the sign of both coordinates: (x, y) → (−x, −y). (5, −2) is a 90° clockwise turn, (−5, 2) a 90° anticlockwise turn and (2, −5) a reflection in the x-axis."),
                    new("The point (4, 1) is rotated 90° anticlockwise about the origin. What are the coordinates of its image?",
                        ["(−1, 4)", "(1, −4)", "(−4, −1)", "(1, 4)"], 0,
                        "A quarter turn anticlockwise about (0, 0) sends (x, y) to (−y, x), so (4, 1) → (−1, 4): the point moves from near the positive x-axis up to near the positive y-axis. (1, −4) is the clockwise answer; (1, 4) is a reflection in y = x."),
                    new("Triangle P has vertices (1, 2), (4, 2) and (1, 4). It is reflected in the line y = x. Which list gives the vertices of the image?",
                        ["(2, 1), (2, 4), (4, 1)", "(−1, 2), (−4, 2), (−1, 4)", "(1, −2), (4, −2), (1, −4)", "(−2, −1), (−2, −4), (−4, −1)"], 0,
                        "Reflecting in y = x swaps each pair of coordinates: (1, 2) → (2, 1), (4, 2) → (2, 4), (1, 4) → (4, 1). The other lists are reflections in the y-axis, the x-axis and the line y = −x."),
                    new("Under a reflection, (1, 4) maps to (5, 4) and (2, 7) maps to (4, 7). Which is the full description of the reflection?",
                        ["Reflection in the line x = 3", "Reflection in the line y = 3", "Reflection in the line x = 2", "Reflection in the y-axis"], 0,
                        "The y-coordinates do not change, so the mirror line is vertical. It lies halfway between each point and its image: (1 + 5) ÷ 2 = 3 and (2 + 4) ÷ 2 = 3, so x = 3. x = 2 is half of the 4 squares the first point moves, not the halfway point between the point and its image."),
                    new("Triangle T has vertices (2, 1), (4, 1) and (4, 2). It is rotated 90° clockwise about the point (1, 1). Where does the vertex (4, 2) go?",
                        ["(2, −2)", "(2, −4)", "(0, 4)", "(−2, 0)"], 0,
                        "From the centre (1, 1), the vertex is 3 right and 1 up. A quarter turn clockwise makes that 1 right and 3 down, giving (1 + 1, 1 − 3) = (2, −2). (2, −4) is the answer for a turn about the origin; (0, 4) is an anticlockwise turn."),
                    new("Triangle A is reflected in the x-axis to give triangle B. Triangle B is then reflected in the y-axis to give triangle C. Which single transformation maps A onto C?",
                        ["Rotation 180° about (0, 0)", "Reflection in the line y = x", "Reflection in the line y = −x", "Rotation 90° clockwise about (0, 0)"], 0,
                        "The x-axis reflection sends (x, y) to (x, −y); the y-axis reflection then sends it to (−x, −y). That is a half turn about the origin. Two reflections never leave the shape reversed, so the answer cannot be a single reflection such as y = −x.")
                ]),

            new LessonSpec(
                Code: "7.2",
                Title: "Translations and Column Vectors",
                SpecRef: "National Curriculum KS3 · Geometry: translations and column vectors",
                ConceptSummary: """
                    A translation slides a shape without turning or flipping it, so every point moves the same distance in the same direction and the image is congruent to the object, facing the same way. The movement is written as a column vector: the top number is the move right (+) or left (−) and the bottom number is the move up (+) or down (−). On paper it is a column, 3 above −2; here it is written (3, −2), meaning 3 right and 2 down.

                    To find the vector between two shapes, choose one vertex of the object and count to the matching vertex of the image: across first, then up or down. Counting from one corner of the object to a different corner of the image gives the wrong vector.

                    Two translations in a row add: (3, −2) followed by (−1, 5) is the same as (2, 3), because 3 + (−1) = 2 and −2 + 5 = 3. To map the image back onto the object, change the sign of both numbers: the reverse of (3, −2) is (−3, 2).
                    """,
                DiagramSvg: TranslateTriangleByVector,
                DiagramCaption: "Every vertex of A moves 3 right and 2 down to give B, so the column vector has 3 on top and −2 below. Count from a vertex to its own image, across first and then up or down.",
                KeyRuleLabel: "Column vectors",
                KeyRuleFormula: "(top, bottom) = (right + / left −, up + / down −); add vectors to combine; change both signs to reverse",
                KeyRuleNote: "Always count from a vertex of the object to the matching vertex of the image. The top number is always the horizontal move, just as x comes first in a coordinate.",
                ExamplePrompt: "Triangle A has vertices (1, 1), (3, 1) and (1, 3). Translate A by the column vector (3, −2) to give B. B is then translated by (−1, 5) to give C. Find the single vector that maps A to C, and the vector that maps C back to A.",
                Steps:
                [
                    new("Step 1 · Read the vector", "(3, −2): 3 right, 2 down"),
                    new("Step 2 · Move each vertex", "(1, 1)→(4, −1), (3, 1)→(6, −1), (1, 3)→(4, 1)"),
                    new("Step 3 · Add the vectors", "(3 + (−1), −2 + 5) = (2, 3)"),
                    new("Step 4 · Check one vertex", "(1, 1) + (2, 3) = (3, 4); (4, −1) + (−1, 5) = (3, 4) ✓"),
                    new("Step 5 · Reverse it", "C to A: (−2, −3)")
                ],
                CommonPitfall: "Swapping the two numbers: (3, −2) means 3 right and 2 down, not 3 down and 2 right. The horizontal move always goes on top. The other trap is counting from one corner of the object to a different corner of the image; always pick a vertex and its own image, and check a second vertex moves the same way.",
                Questions:
                [
                    new("A column vector has top number −4 and bottom number 1. What movement does it describe?",
                        ["4 left and 1 up", "4 down and 1 right", "4 right and 1 up", "1 left and 4 up"], 0,
                        "The top number is the horizontal move and the bottom number the vertical move. −4 on top means 4 left; 1 below means 1 up. '4 down and 1 right' swaps the two numbers' jobs."),
                    new("Which column vector, written (top, bottom), describes a move of 5 squares left and 2 squares up?",
                        ["(−5, 2)", "(2, −5)", "(5, 2)", "(−5, −2)"], 0,
                        "Left is negative and goes on top: −5. Up is positive and goes below: 2. (2, −5) puts the vertical move first; (5, 2) loses the minus sign for left."),
                    new("Which statement about the image after a translation is true?",
                        ["It is the same size and faces the same way", "It is reversed, as in a mirror", "It is turned through 90°", "It is larger than the object"], 0,
                        "A translation only slides the shape, so size, shape and direction all stay the same. Being reversed is a property of reflections, and turning is a rotation."),
                    new("The point (2, −3) is translated by the column vector (4, 5). Where does it go?",
                        ["(6, 2)", "(7, 1)", "(−2, −8)", "(6, −8)"], 0,
                        "Add the top number to x and the bottom number to y: 2 + 4 = 6 and −3 + 5 = 2. (7, 1) adds the numbers to the wrong coordinates; (−2, −8) subtracts the vector instead of adding it."),
                    new("The point P(−1, 4) is translated to P′(3, 1). Which column vector describes the translation?",
                        ["(4, −3)", "(−4, 3)", "(−3, 4)", "(2, 5)"], 0,
                        "Image minus object: 3 − (−1) = 4 across and 1 − 4 = −3, so 4 right and 3 down. (−4, 3) is the vector from P′ back to P; (2, 5) adds the coordinates instead of finding the change."),
                    new("A translation by (2, −6) is followed by a translation by (−5, 1). Which single column vector has the same effect?",
                        ["(−3, −5)", "(7, −7)", "(−3, 5)", "(−10, −6)"], 0,
                        "Add the tops and add the bottoms: 2 + (−5) = −3 and −6 + 1 = −5. (7, −7) subtracts the second vector instead of adding it; (−10, −6) multiplies the numbers."),
                    new("Shape A is mapped to shape B by the column vector (−7, 3). Which column vector maps B back onto A?",
                        ["(7, −3)", "(3, −7)", "(−7, −3)", "(−3, 7)"], 0,
                        "To undo a translation, reverse both moves: 7 left becomes 7 right and 3 up becomes 3 down, so (7, −3). (−7, −3) changes only one sign; (3, −7) just swaps the two numbers round."),
                    new("Triangle A has vertices (1, 2), (4, 2) and (1, 5). Triangle B is a translation of A with vertices (3, −1), (6, −1) and (3, 2). Which column vector maps A to B?",
                        ["(2, −3)", "(2, −6)", "(−2, 3)", "(5, −3)"], 0,
                        "Match each vertex with its own image: (1, 2) → (3, −1) is 2 right and 3 down, and (4, 2) → (6, −1) agrees. (2, −6) counts from (1, 5) to (3, −1), which are not matching corners; (5, −3) counts from (1, 2) to (6, −1)."),
                    new("A translation by the column vector (3, −4) maps point Q onto (−2, 1). What were the coordinates of Q?",
                        ["(−5, 5)", "(1, −3)", "(2, −2)", "(−5, −3)"], 0,
                        "Work backwards with the reverse vector (−3, 4): −2 − 3 = −5 and 1 + 4 = 5. Check: (−5, 5) + (3, −4) = (−2, 1) ✓. (1, −3) applies the vector again instead of undoing it."),
                    new("A robot starts at (0, 0). It moves by (4, 1), then by (−2, 3), then by (2, −7). Which single column vector takes it straight back to the start?",
                        ["(−4, 3)", "(4, −3)", "(−3, 4)", "(−4, −3)"], 0,
                        "Add the moves: 4 − 2 + 2 = 4 and 1 + 3 − 7 = −3, so the robot ends at (4, −3). To return, reverse both signs: (−4, 3). (4, −3) is where it ends up, not the way back; (−3, 4) swaps the numbers.")
                ]),

            new LessonSpec(
                Code: "7.3",
                Title: "Enlargement from a Centre",
                SpecRef: "National Curriculum KS3 · Geometry: enlargement and scale factors",
                ConceptSummary: """
                    An enlargement changes the size of a shape but not its shape: the angles stay the same and every length is multiplied by the scale factor. It needs a centre of enlargement. In the ray method you find how far each vertex is from the centre (across, then up or down), multiply both distances by the scale factor, and plot the new point that far from the centre in the same direction.

                    Enlarging (2, 1), (4, 1), (2, 3) by scale factor 2 about (0, 0) gives (4, 2), (8, 2), (4, 6): each image vertex is twice as far from the origin along the same ray. A scale factor between 0 and 1 makes the shape smaller and pulls it towards the centre, yet it is still called an enlargement. With scale factor ½ about (0, 0), the point (4, 2) moves to (2, 1).

                    To find the centre of a given enlargement, draw straight lines through each pair of matching vertices and extend them back; they meet at the centre. The scale factor is an image length divided by the matching object length.
                    """,
                DiagramSvg: EnlargeTriangleScaleFactorTwo,
                DiagramCaption: "Each dashed ray starts at the centre (0, 0), passes through a vertex of A and reaches the matching vertex of A′, twice as far out. The base and height of A′ are double those of A.",
                KeyRuleLabel: "Enlargement by the ray method",
                KeyRuleFormula: "new distance from centre = scale factor × old distance;  scale factor = image length ÷ object length",
                KeyRuleNote: "Measure distances from the centre of enlargement. Multiplying the coordinates only works when the centre is (0, 0). A scale factor between 0 and 1 makes the image smaller.",
                ExamplePrompt: "Enlarge the triangle with vertices (2, 1), (4, 1) and (2, 3) by scale factor 2 about the origin. Give the vertices of the image and compare its side lengths with the original.",
                Steps:
                [
                    new("Step 1 · Distance from the centre", "(2, 1) is 2 right, 1 up from (0, 0)"),
                    new("Step 2 · Multiply by 2", "4 right, 2 up → (4, 2)"),
                    new("Step 3 · Repeat for each vertex", "(4, 1) → (8, 2);  (2, 3) → (4, 6)"),
                    new("Step 4 · Check with a ray", "(0, 0), (4, 1) and (8, 2) lie on one line ✓"),
                    new("Step 5 · Compare lengths", "base 2 → 4, height 2 → 4: every length × 2")
                ],
                CommonPitfall: "Multiplying the coordinates by the scale factor when the centre is not the origin. Coordinates are distances from (0, 0), so that shortcut only works for centre (0, 0). For any other centre, count across and up from the centre to each vertex, multiply those distances, then count out from the centre again. Also, multiply lengths: never add the scale factor.",
                Questions:
                [
                    new("A shape is enlarged by scale factor 3. What happens to its angles and side lengths?",
                        ["The angles stay the same and every length is multiplied by 3", "The angles and the lengths are all multiplied by 3", "The angles stay the same and every length increases by 3", "The angles are multiplied by 3 and the lengths stay the same"], 0,
                        "An enlargement keeps the shape, so the angles do not change; only the lengths are multiplied by the scale factor. Adding 3 to each length would distort the shape."),
                    new("A rectangle measuring 3 cm by 5 cm is enlarged by scale factor ½. What size is the image?",
                        ["1.5 cm by 2.5 cm", "6 cm by 10 cm", "2.5 cm by 4.5 cm", "1.5 cm by 5 cm"], 0,
                        "Multiply every length by ½: 3 × ½ = 1.5 and 5 × ½ = 2.5. 6 cm by 10 cm multiplies by 2; 2.5 cm by 4.5 cm subtracts ½ instead of multiplying."),
                    new("Which scale factor gives an image smaller than the original shape?",
                        ["¼", "4", "1", "1¼"], 0,
                        "Multiplying lengths by a number between 0 and 1 makes them shorter, so ¼ shrinks the shape. Scale factor 1 leaves it the same size, and 4 and 1¼ make it bigger."),
                    new("The point (3, 2) is enlarged by scale factor 3 about the origin. Where is its image?",
                        ["(9, 6)", "(6, 5)", "(9, 2)", "(6, 4)"], 0,
                        "With the centre at (0, 0), the coordinates are the distances from the centre, so multiply both by 3: (9, 6). (6, 5) adds 3 instead of multiplying; (9, 2) only scales the x-coordinate."),
                    new("The point (5, 3) is enlarged by scale factor 2 about the centre (1, 1). Where is its image?",
                        ["(9, 5)", "(10, 6)", "(8, 4)", "(11, 7)"], 0,
                        "From (1, 1) the point is 4 right and 2 up. Doubled, that is 8 right and 4 up, so the image is (1 + 8, 1 + 4) = (9, 5). (10, 6) doubles the coordinates as if the centre were the origin; (8, 4) forgets to start from the centre."),
                    new("The triangle with vertices (4, 6), (8, 6) and (4, 10) is enlarged by scale factor ½ about the origin. What are the vertices of the image?",
                        ["(2, 3), (4, 3), (2, 5)", "(8, 12), (16, 12), (8, 20)", "(3.5, 5.5), (7.5, 5.5), (3.5, 9.5)", "(2, 6), (4, 6), (2, 10)"], 0,
                        "Centre (0, 0), so halve every coordinate: (4, 6) → (2, 3), (8, 6) → (4, 3), (4, 10) → (2, 5). Doubling gives the second list; subtracting ½ gives the third; the last halves only the x-coordinates."),
                    new("A triangle with a base of 4 cm is enlarged to a similar triangle with a base of 10 cm. What is the scale factor?",
                        ["2.5", "6", "0.4", "2"], 0,
                        "Scale factor = image length ÷ object length = 10 ÷ 4 = 2.5. 6 is the difference in lengths, which is not a scale factor; 0.4 divides the wrong way round."),
                    new("An enlargement maps A(2, 2) to A′(4, 4) and B(3, 2) to B′(7, 4). What are the centre and the scale factor?",
                        ["Centre (1, 1), scale factor 3", "Centre (0, 0), scale factor 2", "Centre (1, 1), scale factor 2", "Centre (0, 0), scale factor 3"], 0,
                        "AB = 1 and A′B′ = 3, so the scale factor is 3. The line through A and A′ is y = x and the line through B and B′ passes through (1, 1) too, so they meet at (1, 1). Check: A is 1 right, 1 up from (1, 1) and A′ is 3 right, 3 up ✓. Looking only at A suggests doubling, which B′ disproves."),
                    new("Triangle T′ is an enlargement of triangle T by scale factor 3 about the origin. One vertex of T′ is (12, 6). Which vertex of T did it come from?",
                        ["(4, 2)", "(36, 18)", "(9, 3)", "(6, 3)"], 0,
                        "Going back from the image to the object, divide the distances from the centre by 3: 12 ÷ 3 = 4 and 6 ÷ 3 = 2. (36, 18) enlarges a second time instead of undoing it; (9, 3) subtracts 3."),
                    new("A rectangle measuring 6 cm by 4 cm is enlarged by scale factor 2.5. What is the perimeter of the image?",
                        ["50 cm", "25 cm", "125 cm", "22.5 cm"], 0,
                        "The image measures 15 cm by 10 cm, so its perimeter is 2 × (15 + 10) = 50 cm, which is also 20 cm × 2.5. 25 cm forgets to double; 125 cm multiplies by 2.5² = 6.25, which is how areas change, not lengths.")
                ]),

            new LessonSpec(
                Code: "7.4",
                Title: "Congruent and Similar Shapes",
                SpecRef: "National Curriculum KS3 · Geometry: congruence and similarity",
                ConceptSummary: """
                    Two shapes are congruent if they are exactly the same shape and size, so one fits on the other after a reflection, rotation or translation. Shapes are similar if one is an enlargement of the other: matching angles are equal and every pair of matching sides is in the same ratio, the scale factor.

                    Two triangles are congruent if they satisfy one of four conditions: SSS (three pairs of equal sides), SAS (two sides and the angle between them), ASA or AAS (two angles and a matching side) or RHS (right angle, hypotenuse and one other side). Three equal angles (AAA) are not enough: a small and a large equilateral triangle share all their angles but differ in size, so AAA proves only similarity.

                    For a missing side, find the scale factor from one pair of matching sides, then multiply. A 4 cm by 6 cm rectangle is similar to one with short side 10 cm: 10 ÷ 4 = 2.5, so the long side is 6 × 2.5 = 15 cm. If a shape is turned or flipped, match vertices by their equal angles, not by position on the page.
                    """,
                DiagramSvg: SimilarTrianglesTurned,
                DiagramCaption: "PQR is triangle ABC enlarged by scale factor 1.5 and turned upside down. The matching angle marks pair A with P and B with Q, so AB pairs with PQ, BC with QR and AC with PR.",
                KeyRuleLabel: "Congruence and similarity",
                KeyRuleFormula: "Congruent triangles: SSS, SAS, ASA/AAS, RHS · Similar: scale factor = side on image ÷ matching side on object",
                KeyRuleNote: "AAA shows only that triangles are similar. Match sides through the equal angles, not by where they sit on the page, then multiply every length by the same scale factor.",
                ExamplePrompt: "Triangles ABC and PQR are similar, with angle A = angle P and angle B = angle Q. AB = 4 cm, BC = 6 cm and AC = 5 cm. PQR is drawn upside down and PQ = 6 cm. Find QR and PR.",
                Steps:
                [
                    new("Step 1 · Match the vertices", "A ↔ P,  B ↔ Q,  C ↔ R"),
                    new("Step 2 · Pair the sides", "AB ↔ PQ,  BC ↔ QR,  AC ↔ PR"),
                    new("Step 3 · Find the scale factor", "PQ ÷ AB = 6 ÷ 4 = 1.5"),
                    new("Step 4 · Multiply", "QR = 6 × 1.5 = 9 cm;  PR = 5 × 1.5 = 7.5 cm"),
                    new("Step 5 · Check the ratios", "9 ÷ 6 = 1.5 and 7.5 ÷ 5 = 1.5 ✓")
                ],
                CommonPitfall: "Pairing sides by where they sit on the page. When a similar shape is turned or flipped, use the equal angles to match the vertices first, then pair the sides between them. The other trap is adding instead of multiplying: a 4 cm by 6 cm rectangle grown to a short side of 10 cm is not 10 cm by 12 cm, because the sides must grow in the same ratio.",
                Questions:
                [
                    new("What does it mean for two shapes to be congruent?",
                        ["They are exactly the same shape and size", "They are the same shape but may be different sizes", "They have the same area", "They have the same perimeter"], 0,
                        "Congruent shapes are identical in shape and size; one would fit exactly on the other. Same shape but a different size describes similar shapes."),
                    new("Two triangles both have angles of 50°, 60° and 70°. What can you be sure of?",
                        ["They are similar, but may not be congruent", "They are congruent", "They are neither similar nor congruent", "They have the same perimeter"], 0,
                        "Equal angles fix the shape but not the size, so the triangles are similar. One could be an enlargement of the other, so AAA does not prove congruence."),
                    new("Triangle 1 has sides of 5 cm and 7 cm with an angle of 40° between them. Triangle 2 has sides of 5 cm and 7 cm with 40° between them. Which condition proves they are congruent?",
                        ["SAS", "SSS", "RHS", "AAA"], 0,
                        "Two sides and the included angle (the angle between them) match, which is SAS. SSS would need all three sides, and RHS needs a right angle."),
                    new("Which set of facts is NOT enough to prove that two triangles are congruent?",
                        ["All three pairs of angles are equal", "All three pairs of sides are equal", "Both have a right angle, equal hypotenuses and one other equal side", "Two pairs of angles and a matching side are equal"], 0,
                        "Equal angles (AAA) only prove the triangles are similar; one could be bigger. The others are SSS, RHS and AAS, which all prove congruence."),
                    new("A rectangle measuring 3 cm by 8 cm is similar to a rectangle whose short side is 12 cm. How long is the long side of the larger rectangle?",
                        ["32 cm", "17 cm", "4.5 cm", "96 cm"], 0,
                        "Scale factor = 12 ÷ 3 = 4, so the long side is 8 × 4 = 32 cm. 17 cm adds 9 to both sides, which changes the shape; 96 cm multiplies 12 by 8."),
                    new("Triangle X has sides of 6 cm, 8 cm and 10 cm. Which of these triangles is similar to X?",
                        ["9 cm, 12 cm, 15 cm", "8 cm, 10 cm, 12 cm", "6 cm, 8 cm, 12 cm", "3 cm, 4 cm, 6 cm"], 0,
                        "Every side of X × 1.5 gives 9, 12 and 15, so the ratios all match. 8, 10, 12 adds 2 to each side, which does not keep the same ratio; 3, 4, 6 halves only two of the sides."),
                    new("Shapes A and B are similar. A side of 15 cm on A matches a side of 6 cm on B. Another side of A is 10 cm. How long is the matching side on B?",
                        ["4 cm", "1 cm", "25 cm", "2.5 cm"], 0,
                        "From A to B the scale factor is 6 ÷ 15 = 0.4, so 10 × 0.4 = 4 cm. 25 cm uses the scale factor the wrong way round (10 × 2.5); 1 cm subtracts 9, the difference between 15 and 6."),
                    new("Triangles ABC and DEF are similar, with angle A = angle D, angle B = angle E and angle C = angle F. DEF is drawn reflected and turned. AB = 6 cm, BC = 9 cm, AC = 7 cm and EF = 12 cm. How long is DE?",
                        ["8 cm", "9 cm", "18 cm", "9⅓ cm"], 0,
                        "Match by angles: EF lies between E and F, so it pairs with BC. Scale factor = 12 ÷ 9 = 4/3, and DE pairs with AB: 6 × 4/3 = 8 cm. 18 cm pairs EF with AB by position; 9 cm adds 3 instead of multiplying; 9⅓ cm uses AC."),
                    new("Two right-angled triangles both have a hypotenuse of 13 cm and one other side of 5 cm. Which statement is correct?",
                        ["They are congruent by RHS", "They are similar but not necessarily congruent", "Nothing can be said without the third sides", "They are congruent only if they face the same way"], 0,
                        "A right angle, equal hypotenuses and one other equal side is the RHS condition, so the triangles are congruent; the third sides need not be given. Congruent shapes can face different ways, because a reflection or rotation does not change size or shape."),
                    new("In triangle ABC, D lies on AB and E lies on AC, with DE parallel to BC. AD = 3 cm, DB = 4.5 cm and DE = 4 cm. How long is BC?",
                        ["10 cm", "6 cm", "8.5 cm", "1.6 cm"], 0,
                        "DE is parallel to BC, so triangles ADE and ABC have equal angles and are similar. AB = 3 + 4.5 = 7.5 cm, so the scale factor is 7.5 ÷ 3 = 2.5 and BC = 4 × 2.5 = 10 cm. 6 cm uses DB instead of AB; 8.5 cm adds 4.5 instead of multiplying.")
                ]),
        ]);

    private const string RotateTriangleAboutOrigin = """
        <svg viewBox="0 0 400 236" class="diagram-svg" role="img" aria-label="Coordinate grid showing triangle A with vertices (1, 1), (3, 1) and (1, 2) rotated 90 degrees clockwise about the origin to give triangle B with vertices (1, −1), (1, −3) and (2, −1), with the rule (x, y) maps to (y, −x)">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Rotating triangle A 90° clockwise about the origin</text>
          <path d="M30 40V208M54 40V208M102 40V208M126 40V208M150 40V208M174 40V208M198 40V208M30 40H198M30 64H198M30 88H198M30 136H198M30 160H198M30 184H198M30 208H198" stroke="#CBD5E1" stroke-width="1" fill="none"/>
          <line x1="30" y1="112" x2="198" y2="112" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="78" y1="40" x2="78" y2="208" stroke="#0F172A" stroke-width="1.5"/>
          <text x="204" y="116" fill="#0F172A" font-size="11" font-style="italic">x</text>
          <text x="84" y="50" fill="#0F172A" font-size="11" font-style="italic">y</text>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="102" y="125">1</text>
            <text x="126" y="125">2</text>
            <text x="150" y="125">3</text>
            <text x="174" y="125">4</text>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="73" y="68">2</text>
            <text x="73" y="92">1</text>
            <text x="73" y="140">−1</text>
            <text x="73" y="164">−2</text>
            <text x="73" y="188">−3</text>
          </g>
          <polygon points="102,88 150,88 102,64" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="112" y="84" fill="#1D4ED8" font-size="11" font-weight="700">A</text>
          <polygon points="102,136 102,184 126,136" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <text x="105" y="154" fill="#0F766E" font-size="11" font-weight="700">B</text>
          <defs>
            <marker id="rot-arrow" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#D97706"/>
            </marker>
          </defs>
          <path d="M 89.3 100.7 A 16 16 0 0 1 89.3 123.3" fill="none" stroke="#D97706" stroke-width="1.8" marker-end="url(#rot-arrow)"/>
          <circle cx="78" cy="112" r="3.5" fill="#D97706"/>
          <text x="58" y="104" text-anchor="end" fill="#B45309" font-size="10.5" font-weight="700">O</text>
          <rect x="214" y="40" width="176" height="180" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g font-size="11" fill="#0F172A">
            <text x="226" y="60" font-weight="700">Rotate A 90° clockwise</text>
            <text x="226" y="76" font-weight="700">about (0, 0) to give B</text>
            <text x="226" y="100">(1, 1) → (1, −1)</text>
            <text x="226" y="118">(3, 1) → (1, −3)</text>
            <text x="226" y="136">(1, 2) → (2, −1)</text>
            <text x="226" y="160" fill="#6D28D9" font-weight="700">Rule: (x, y) → (y, −x)</text>
            <text x="226" y="182" fill="#047857" font-weight="700">Describe fully:</text>
            <text x="226" y="198" fill="#047857">rotation, 90° clockwise,</text>
            <text x="226" y="212" fill="#047857">centre (0, 0)</text>
          </g>
        </svg>
        """;

    private const string TranslateTriangleByVector = """
        <svg viewBox="0 0 400 214" class="diagram-svg" role="img" aria-label="Coordinate grid showing triangle A with vertices (1, 1), (3, 1) and (1, 3) translated 3 right and 2 down to triangle B with vertices (4, −1), (6, −1) and (4, 1), with the column vector 3 over −2">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Translating triangle A by the column vector (3, −2)</text>
          <path d="M24 36V190M68 36V190M90 36V190M112 36V190M134 36V190M156 36V190M178 36V190M200 36V190M24 36H200M24 58H200M24 80H200M24 102H200M24 146H200M24 168H200M24 190H200" stroke="#CBD5E1" stroke-width="1" fill="none"/>
          <line x1="24" y1="124" x2="200" y2="124" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="46" y1="36" x2="46" y2="190" stroke="#0F172A" stroke-width="1.5"/>
          <text x="40" y="136" text-anchor="end" fill="#64748B" font-size="10">O</text>
          <polygon points="68,102 112,102 68,58" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="74" y="96" fill="#1D4ED8" font-size="11" font-weight="700">A</text>
          <polygon points="134,146 178,146 134,102" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <text x="140" y="140" fill="#0F766E" font-size="11" font-weight="700">B</text>
          <defs>
            <marker id="vec-arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#D97706"/>
            </marker>
          </defs>
          <line x1="68" y1="58" x2="134" y2="58" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <line x1="134" y1="58" x2="134" y2="102" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <line x1="68" y1="58" x2="131" y2="100" stroke="#D97706" stroke-width="2" marker-end="url(#vec-arrow)"/>
          <text x="101" y="52" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">3 right</text>
          <text x="139" y="84" fill="#B45309" font-size="10.5" font-weight="700">2 down</text>
          <text x="50" y="52" fill="#64748B" font-size="10">(1, 3)</text>
          <text x="141" y="98" fill="#64748B" font-size="10">(4, 1)</text>
          <rect x="214" y="36" width="176" height="164" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="226" y="56" fill="#0F172A" font-size="11.5" font-weight="700">Column vector</text>
          <path d="M 240 68 Q 231 89 240 110" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 268 68 Q 277 89 268 110" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="254" y="85" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">3</text>
          <text x="254" y="105" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">−2</text>
          <text x="288" y="85" fill="#0F172A" font-size="11">3 right</text>
          <text x="288" y="105" fill="#0F172A" font-size="11">2 down</text>
          <g font-size="10.5" fill="#0F172A">
            <text x="226" y="130">top: right +, left −</text>
            <text x="226" y="146">bottom: up +, down −</text>
            <text x="226" y="170" fill="#6D28D9">(3, −2) + (−1, 5) = (2, 3)</text>
            <text x="226" y="188" fill="#047857" font-weight="700">undo it: (−3, 2)</text>
          </g>
        </svg>
        """;

    private const string EnlargeTriangleScaleFactorTwo = """
        <svg viewBox="0 0 400 228" class="diagram-svg" role="img" aria-label="Coordinate grid showing triangle A with vertices (2, 1), (4, 1) and (2, 3) enlarged by scale factor 2 about the origin to give triangle A prime with vertices (4, 2), (8, 2) and (4, 6), with dashed rays from the origin through each pair of matching vertices">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Enlarging triangle A by scale factor 2 about (0, 0)</text>
          <path d="M48 36V204M72 36V204M96 36V204M120 36V204M144 36V204M168 36V204M192 36V204M216 36V204M240 36V204M24 36H240M24 60H240M24 84H240M24 108H240M24 132H240M24 156H240M24 180H240" stroke="#CBD5E1" stroke-width="1" fill="none"/>
          <line x1="24" y1="204" x2="240" y2="204" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="24" y1="36" x2="24" y2="204" stroke="#0F172A" stroke-width="1.5"/>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="120" y="217">4</text>
            <text x="168" y="217">6</text>
            <text x="216" y="217">8</text>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="19" y="160">2</text>
            <text x="19" y="112">4</text>
            <text x="19" y="64">6</text>
          </g>
          <polygon points="120,156 216,156 120,60" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <text x="140" y="138" fill="#0F766E" font-size="11" font-weight="700">A′</text>
          <polygon points="72,180 120,180 72,132" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="84" y="166" fill="#1D4ED8" font-size="11" font-weight="700">A</text>
          <g stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3">
            <line x1="24" y1="204" x2="120" y2="60"/>
            <line x1="24" y1="204" x2="120" y2="156"/>
            <line x1="24" y1="204" x2="216" y2="156"/>
          </g>
          <circle cx="24" cy="204" r="3.5" fill="#D97706"/>
          <text x="28" y="218" fill="#B45309" font-size="10.5" font-weight="700">centre (0, 0)</text>
          <rect x="254" y="36" width="138" height="170" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g font-size="11" fill="#0F172A">
            <text x="264" y="56" font-weight="700">Scale factor 2</text>
            <text x="264" y="72" font-weight="700">centre (0, 0)</text>
            <text x="264" y="96">(2, 1) → (4, 2)</text>
            <text x="264" y="114">(4, 1) → (8, 2)</text>
            <text x="264" y="132">(2, 3) → (4, 6)</text>
            <text x="264" y="156" fill="#6D28D9">base 2 → 4</text>
            <text x="264" y="172" fill="#6D28D9">height 2 → 4</text>
            <text x="264" y="194" fill="#047857" font-weight="700">every length × 2</text>
          </g>
        </svg>
        """;

    private const string SimilarTrianglesTurned = """
        <svg viewBox="0 0 400 226" class="diagram-svg" role="img" aria-label="Triangle ABC with AB 4 cm, BC 6 cm and AC 5 cm, and a similar triangle PQR drawn upside down with PQ 6 cm. Matching angle marks pair A with P and B with Q. The scale factor is 6 divided by 4, which is 1.5, so QR is 9 cm and PR is 7.5 cm">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Similar triangles in different orientations</text>
          <polygon points="40,180 130,180 73.8,130.4" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M 52 180 A 12 12 0 0 0 46.75 170.08" fill="none" stroke="#0D9488" stroke-width="2"/>
          <path d="M 67.04 140.32 A 12 12 0 0 0 82.79 138.34" fill="none" stroke="#D97706" stroke-width="2"/>
          <g font-size="12" font-weight="700" fill="#0F172A" text-anchor="middle">
            <text x="73.8" y="122">A</text>
            <text x="33" y="192">B</text>
            <text x="138" y="192">C</text>
          </g>
          <g font-size="11" fill="#1D4ED8" font-weight="700">
            <text x="52" y="152" text-anchor="end">4 cm</text>
            <text x="85" y="196" text-anchor="middle">6 cm</text>
            <text x="108" y="150">5 cm</text>
          </g>
          <polygon points="370,60 235,60 319.4,134.4" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <path d="M 358 60 A 12 12 0 0 0 363.25 69.92" fill="none" stroke="#0D9488" stroke-width="2"/>
          <path d="M 326.15 124.48 A 12 12 0 0 0 310.4 126.46" fill="none" stroke="#D97706" stroke-width="2"/>
          <g font-size="12" font-weight="700" fill="#0F172A" text-anchor="middle">
            <text x="380" y="58">Q</text>
            <text x="226" y="58">R</text>
            <text x="319.4" y="151">P</text>
          </g>
          <g font-size="11" fill="#0F766E" font-weight="700">
            <text x="302" y="50" text-anchor="middle">QR = ?</text>
            <text x="352" y="104">6 cm</text>
            <text x="268" y="104" text-anchor="end">PR = ?</text>
          </g>
          <g font-size="11" text-anchor="middle">
            <text x="310" y="178" fill="#6D28D9" font-weight="700">Scale factor = 6 ÷ 4 = 1.5</text>
            <text x="310" y="196" fill="#047857" font-weight="700">QR = 9 cm,  PR = 7.5 cm</text>
            <text x="310" y="214" fill="#64748B">∠A = ∠P and ∠B = ∠Q</text>
          </g>
        </svg>
        """;
}
