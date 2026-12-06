using ExaLearn.Web.Data.Entities;
using static ExaLearn.Web.Data.Curriculum.IqDraw;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS3 (Years 7–9) non-verbal reasoning: two-rule matrices, grids that combine, series, analogies and odd one out.</summary>
public static class Ks3NonVerbal
{
    private static IqQuestion Q(string prompt, string picture, int correct, string explanation) =>
        IqItem.Q("KS3", "NonVerbal", prompt, picture, Tiles, correct, explanation);

    private static readonly string[] Fills = [White, Grey, Black];

    private static string Shape(int kind, string fill) => kind switch { 0 => Circle(fill), 1 => Square(fill), _ => Triangle(fill) };

    private static string Dots(int count) => Spread(count, (x, y) => Dot(x, y, Black, 6));

    /// <summary>The first grid with every square that is black in the second grid rubbed out.</summary>
    private static string Without(string a, string b) => And(a, Invert(b));

    public static List<IqQuestion> Questions
    {
        get
        {
            // Matrix 1: every row and column has each shape once and each shade once.
            var latin = (from r in Enumerable.Range(0, 3) from c in Enumerable.Range(0, 3) select Shape((r + c) % 3, Fills[(r + 2 * c) % 3])).Take(8).ToArray();
            // Matrix 2: the arrow turns 45° along a row and 90° down a column.
            var arrows = (from r in Enumerable.Range(0, 3) from c in Enumerable.Range(0, 3) select Arrow(90 * r + 45 * c)).Take(8).ToArray();

            const string o1 = "#../.../...", o2 = ".../.../..#", o3 = ".#./.#./...", o4 = ".../.#./.#.", o5 = "#.#/.../#..", o6 = "#../.../#.#";
            const string w1 = "###/#../#..", w2 = "#../#../#.#", w3 = "#.#/.#./#.#", w4 = "..#/.#./.#.", w5 = "##./##./..#", w6 = ".#./#../#..";

            return
            [
                Q("Shape matrix 1: every row and every column follows the same rule. Which tile completes the grid?",
                    Matrix("A 3 by 3 grid of circles, squares and triangles shaded white, grey or black, with the bottom-right tile missing, and four answer tiles A to D",
                        latin, [Square(Grey), Circle(White), Square(White), Triangle(White)]), 2,
                    "Every row and column contains one circle, one square and one triangle, and one white, one grey and one black shape. The bottom row already has a black triangle and a grey circle, so it needs a white square."),
                Q("Shape matrix 2: the arrow turns as you move across and down the grid. Which tile completes it?",
                    Matrix("A 3 by 3 grid of black arrows pointing in different directions, with the bottom-right tile missing, and four answer arrows A to D",
                        arrows, [Arrow(225), Arrow(270), Arrow(315), Arrow(180)]), 1,
                    "Along each row the arrow turns 45° clockwise; down each column it turns 90° clockwise. The bottom row goes down, down-left, so the last arrow points left."),
                Q("Shape matrix 3: in each row the first two grids combine to make the third. Which tile completes the grid?",
                    Matrix("A 3 by 3 arrangement of small grids with black squares, with the bottom-right grid missing, and four answer grids A to D",
                        [Grid(o1), Grid(o2), Grid(Or(o1, o2)), Grid(o3), Grid(o4), Grid(Or(o3, o4)), Grid(o5), Grid(o6)],
                        [Grid(Xor(o5, o6)), Grid(And(o5, o6)), Grid(o5), Grid(Or(o5, o6))]), 3,
                    "The third grid is the first two laid on top of each other: a square is black if it is black in either grid. The middle row shows that a square black in both stays black. That gives all four corners black."),
                Q("Shape series 1: two things change from tile to tile. Which tile comes next?",
                    Series("A row of four shapes with 3, 4, 5 and 6 sides, shaded white, black, white, black, followed by a missing tile, and four answer tiles A to D",
                        [Polygon(3, White), Polygon(4, Black), Polygon(5, White), Polygon(6, Black)],
                        [Polygon(7, Black), Polygon(8, White), Polygon(7, White), Polygon(6, White)]), 2,
                    "The shape gains one side each time (3, 4, 5, 6, so next 7) and the shading alternates white, black, white, black, so next is white. The answer is a white seven-sided shape."),
                Q("Shape series 2: the black square moves round the edge of the grid. Which tile comes next?",
                    Series("A row of four 3 by 3 grids each with one black square on the edge, followed by a missing tile, and four answer grids A to D",
                        [Grid("#../.../..."), Grid(".../..#/..."), Grid(".../.../#.."), Grid(".#./.../...")],
                        [Grid("..#/.../..."), Grid(".../.../..#"), Grid(".../#../..."), Grid(".../.../.#.")]), 1,
                    "The black square moves three places clockwise round the edge each time: top-left, middle-right, bottom-left, top-middle. Three more places takes it to the bottom-right corner."),
                Q("Odd shape out 1: compare the small shape with the big shape around it. Which tile is the odd one out?",
                    Choices("Four tiles A to D, each showing a small grey shape inside a larger white shape",
                        [Polygon(6, White, 27) + Polygon(6, Grey, 10), Polygon(5, White, 27) + Square(Grey, 15),
                         Polygon(3, White, 28) + Polygon(3, Grey, 9), Square(White, 46) + Square(Grey, 16)]), 1,
                    "In A, C and D the small shape is a copy of the big shape. In B a square sits inside a pentagon, so the two shapes do not match."),
                Q("Odd shape out 2: count carefully. Which grid is the odd one out?",
                    Choices("Four 3 by 3 grids A to D, each with several black squares",
                        [Grid("#.#/##./..#"), Grid("##./..#/.#."), Grid(".#./#../.##"), Grid("#../.#./##.")]), 0,
                    "Grids B, C and D each have exactly four black squares. Grid A has five."),
                Q("Shape analogy 1: the first tile changes into the second. Which tile shows the third tile changed in the same way?",
                    Analogy("A white arrow pointing up changes into a black arrow pointing right; then a white triangle pointing up and a missing tile, with four answer triangles A to D",
                        Arrow(0, White), Arrow(90, Black), Triangle(White),
                        [Triangle(White, turn: 90), Triangle(Black), Triangle(Black, turn: 270), Triangle(Black, turn: 90)]), 3,
                    "Two things happen: the shape makes a quarter turn clockwise, and white becomes black. The triangle must point right and be black."),
                Q("Shape analogy 2: the first tile changes into the second. Which tile shows the third tile changed in the same way?",
                    Analogy("A white triangle changes into a grey four-sided shape; then a white pentagon and a missing tile, with four answer tiles A to D",
                        Polygon(3, White), Polygon(4, Grey), Polygon(5, White),
                        [Polygon(5, Grey), Polygon(6, White), Polygon(6, Grey), Polygon(7, Grey)]), 2,
                    "The shape gains one side (3 becomes 4) and white becomes grey. A five-sided shape becomes a grey six-sided shape."),
                Q("Shape matrix 4: count the dots in each row. Which tile completes the grid?",
                    Matrix("A 3 by 3 grid of tiles with different numbers of black dots, with the bottom-right tile missing, and four answer tiles A to D",
                        [Dots(1), Dots(2), Dots(3), Dots(2), Dots(2), Dots(4), Dots(3), Dots(2)],
                        [Dots(5), Dots(4), Dots(6), Dots(1)]), 0,
                    "In each row the third tile has as many dots as the first two together: 1 + 2 = 3, 2 + 2 = 4, so 3 + 2 = 5."),
                Q("Shape series 3: watch the direction and the colour of the arrow. Which tile comes next?",
                    Series("A row of four arrows turning step by step and alternating black and white, followed by a missing tile, and four answer arrows A to D",
                        [Arrow(0, Black), Arrow(45, White), Arrow(90, Black), Arrow(135, White)],
                        [Arrow(180, White), Arrow(225, Black), Arrow(135, Black), Arrow(180, Black)]), 3,
                    "The arrow turns 45° clockwise each time (up, up-right, right, down-right, so next is straight down) and the colour alternates black, white, black, white, so next is black."),
                Q("Shape matrix 5: in each row the second grid is taken away from the first. Which tile completes the grid?",
                    Matrix("A 3 by 3 arrangement of small grids with black squares, with the bottom-right grid missing, and four answer grids A to D",
                        [Grid(w1), Grid(w2), Grid(Without(w1, w2)), Grid(w3), Grid(w4), Grid(Without(w3, w4)), Grid(w5), Grid(w6)],
                        [Grid(Without(w5, w6)), Grid(Xor(w5, w6)), Grid(And(w5, w6)), Grid(Or(w5, w6))]), 0,
                    "Any square that is black in the second grid is rubbed out of the first; black squares that are only in the second grid do not appear. In the bottom row that leaves three black squares on the diagonal, as in A."),
            ];
        }
    }
}
