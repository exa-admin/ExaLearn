using ExaLearn.Web.Data.Entities;
using static ExaLearn.Web.Data.Curriculum.IqDraw;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS4 (Years 10–11) non-verbal reasoning: three-rule matrices, grids that cancel or overlap, interleaved series and two-step analogies.</summary>
public static class Ks4NonVerbal
{
    private static IqQuestion Q(string prompt, string picture, int correct, string explanation) =>
        IqItem.Q("KS4", "NonVerbal", prompt, picture, Tiles, correct, explanation);

    private static readonly string[] Fills = [White, Grey, Black];

    private static string Small(int kind, string fill, double x, double y) => kind switch
    {
        0 => Circle(fill, 7.5, x, y),
        1 => Square(fill, 13, x, y),
        _ => Triangle(fill, 9.5, x, y + 1.5)
    };

    private static string Group(int count, int kind, string fill) => Spread(count, (x, y) => Small(kind, fill, x, y));

    private static string Dots(int count) => Spread(count, (x, y) => Dot(x, y, Black, 6));

    /// <summary>Grey squares become black and black squares become grey.</summary>
    private static string Swap(string p) => p.Replace('#', 'x').Replace('+', '#').Replace('x', '+');

    /// <summary>Every square moves one place to the right; the last column wraps round to the first.</summary>
    private static string ShiftRight(string p) => string.Join('/', p.Split('/').Select(row => row[^1] + row[..^1]));
    private static string ShiftLeft(string p) => string.Join('/', p.Split('/').Select(row => row[1..] + row[0]));
    private static string ShiftDown(string p) { var rows = p.Split('/'); return string.Join('/', rows[^1..].Concat(rows[..^1])); }

    public static List<IqQuestion> Questions
    {
        get
        {
            // Matrix 1: number rises along the row; shape and shade each appear once in every row and column.
            var three = (from r in Enumerable.Range(0, 3) from c in Enumerable.Range(0, 3) select Group(c + 1, (r + c) % 3, Fills[(r + 2 * c) % 3])).Take(8).ToArray();

            const string x1 = "##./.../...", x2 = ".##/.../...", x3 = "#../#../#..", x4 = "#../.#./#..", x5 = "#.#/.#./#..", x6 = "..#/.#./#.#";
            const string n1 = "##./#../...", n2 = "#../##./...", n3 = ".#./.##/.#.", n4 = ".../###/...", n5 = "#.#/.#./#.#", n6 = "###/.../#..";
            const string turnFrom = "##./#../...", turnTo = ".#./##./#..";
            const string swapFrom = "#../+../...", swapTo = "#+./..#/+..";
            const string shiftFrom = "#../.#./#..", shiftTo = "##./..#/.#.";

            return
            [
                Q("Shape matrix 1: three rules work together across the grid. Which tile completes it?",
                    Matrix("A 3 by 3 grid of tiles holding one, two or three small circles, squares or triangles shaded white, grey or black, with the bottom-right tile missing, and four answer tiles A to D",
                        three, [Group(3, 1, Grey), Group(3, 2, White), Group(2, 1, White), Group(3, 1, White)]), 3,
                    "The number of shapes rises 1, 2, 3 along each row. Each row and column also uses each shape once and each shade once. The bottom row has a black triangle and grey circles, so it needs three white squares."),
                Q("Shape matrix 2: in each row the first two grids combine to make the third. Which tile completes the grid?",
                    Matrix("A 3 by 3 arrangement of small grids with black squares, with the bottom-right grid missing, and four answer grids A to D",
                        [Grid(x1), Grid(x2), Grid(Xor(x1, x2)), Grid(x3), Grid(x4), Grid(Xor(x3, x4)), Grid(x5), Grid(x6)],
                        [Grid(Or(x5, x6)), Grid(Xor(x5, x6)), Grid(And(x5, x6)), Grid(Invert(Xor(x5, x6)))]), 1,
                    "A square is black in the third grid only if it is black in exactly one of the first two; squares that are black in both cancel out. In the bottom row three squares cancel, leaving the top-left and bottom-right corners."),
                Q("Shape series 1: the black square and the grey square each move round the edge of the grid in their own way. Which tile comes next?",
                    Series("A row of four 3 by 3 grids each with one black and one grey square on the edge, followed by a missing tile, and four answer grids A to D",
                        [Grid("#../.../.+."), Grid(".#./..+/..."), Grid(".+#/.../..."), Grid(".../+.#/...")],
                        [Grid(".../.../.+#"), Grid(".../.../+.#"), Grid(".../..#/.+."), Grid(".../.../.#+")]), 0,
                    "The black square moves one place clockwise round the edge each time, reaching the bottom-right corner. The grey square moves two places anticlockwise each time, reaching the bottom-middle."),
                Q("Shape analogy 1: the first grid changes into the second. Which tile shows the third grid changed in the same way?",
                    Analogy("A 3 by 3 grid with three black squares changes into a grid with six black squares; then a third grid and a missing tile, with four answer grids A to D",
                        Grid(turnFrom), Grid(Invert(Half(turnFrom))), Grid(turnTo),
                        [Grid(Half(turnTo)), Grid(Invert(turnTo)), Grid(Invert(Half(turnTo))), Grid(Invert(Cw(turnTo)))]), 2,
                    "Two steps: the grid makes a half turn, then black and white swap. A does only the turn and B does only the colour swap; C does both."),
                Q("Odd shape out 1: compare the black squares with the grey squares. Which grid is the odd one out?",
                    Choices("Four 3 by 3 grids A to D, each with some black squares and some grey squares",
                        [Grid("#+./+#./.#+"), Grid("#.+/.#./+.#"), Grid("#../.+./+.#"), Grid("##+/++#/#.+")]), 1,
                    "In A, C and D the number of black squares equals the number of grey squares (3 and 3, 2 and 2, 4 and 4). B has three black squares but only two grey."),
                Q("Shape series 2: two patterns take turns. Which tile comes next?",
                    Series("A row of four tiles showing one circle, four squares, two circles and five squares, followed by a missing tile, and four answer tiles A to D",
                        [Group(1, 0, Grey), Group(4, 1, Grey), Group(2, 0, Grey), Group(5, 1, Grey)],
                        [Group(6, 1, Grey), Group(3, 1, Grey), Group(6, 0, Grey), Group(3, 0, Grey)]), 3,
                    "Two series are interleaved. The 1st, 3rd and 5th tiles are circles counting 1, 2, 3; the 2nd and 4th are squares counting 4, 5. The next tile belongs to the circle series, so it has three circles."),
                Q("Shape matrix 3: in each row the third grid is worked out from the first two. Which tile completes the grid?",
                    Matrix("A 3 by 3 arrangement of small grids with black squares, with the bottom-right grid missing, and four answer grids A to D",
                        [Grid(n1), Grid(n2), Grid(And(n1, n2)), Grid(n3), Grid(n4), Grid(And(n3, n4)), Grid(n5), Grid(n6)],
                        [Grid(And(n5, n6)), Grid(Or(n5, n6)), Grid(Xor(n5, n6)), Grid(n6)]), 0,
                    "Only the squares that are black in both of the first two grids stay black. In the bottom row the two grids share the two top corners and the bottom-left corner."),
                Q("Shape analogy 2: the first grid changes into the second. Which tile shows the third grid changed in the same way?",
                    Analogy("A 3 by 3 grid with one black and one grey square changes into another grid; then a third grid with black and grey squares and a missing tile, with four answer grids A to D",
                        Grid(swapFrom), Grid(FlipH(Swap(swapFrom))), Grid(swapTo),
                        [Grid(FlipH(swapTo)), Grid(Swap(swapTo)), Grid(FlipV(Swap(swapTo))), Grid(FlipH(Swap(swapTo)))]), 3,
                    "Two steps: the grid is reflected left to right, and black and grey swap. A only reflects, B only swaps the colours, and C reflects top to bottom instead."),
                Q("Odd shape out 2: compare which way the inner shape points with which way the outer shape points. Which tile is the odd one out?",
                    Choices("Four tiles A to D, each showing a small grey triangle or pentagon inside a larger white one, pointing up or down",
                        [Polygon(3, White, 27) + Polygon(3, Grey, 9, turn: 180), Polygon(3, White, 27, turn: 180) + Polygon(3, Grey, 9),
                         Polygon(5, White, 27, turn: 180) + Polygon(5, Grey, 10, turn: 180), Polygon(5, White, 27) + Polygon(5, Grey, 10, turn: 180)]), 2,
                    "In A, B and D the inner shape points the opposite way to the outer shape. In C both point down."),
                Q("Shape series 3: the black region grows by a rule. Which tile comes next?",
                    Series("A row of four 4 by 4 grids in which a black staircase grows from the top-left corner, followed by a missing tile, and four answer grids A to D",
                        [Grid("#.../..../..../...."), Grid("##../#.../..../...."), Grid("###./##../#.../...."), Grid("####/###./##../#...")],
                        [Grid("####/####/###./##.."), Grid("####/####/####/###."), Grid("####/###./###./##.."), Grid("####/####/##../##..")]), 0,
                    "Each step adds the next diagonal line of squares: 1, then 2, 3 and 4 more. The fifth diagonal has only three squares, because it is past the grid's longest diagonal, giving 13 black squares arranged as in A."),
                Q("Shape matrix 4: count the dots in each row. Which tile completes the grid?",
                    Matrix("A 3 by 3 grid of tiles with different numbers of black dots, with the bottom-right tile missing, and four answer tiles A to D",
                        [Dots(1), Dots(3), Dots(3), Dots(2), Dots(2), Dots(4), Dots(3), Dots(2)],
                        [Dots(5), Dots(6), Dots(4), Dots(1)]), 1,
                    "The third tile is the first two multiplied: 1 × 3 = 3 and 2 × 2 = 4, so 3 × 2 = 6. Adding does not work for the top row (1 + 3 is not 3), which rules out 5."),
                Q("Shape analogy 3: the first grid changes into the second. Which tile shows the third grid changed in the same way?",
                    Analogy("A 3 by 3 grid with three black squares changes into another grid with three black squares; then a third grid with four black squares and a missing tile, with four answer grids A to D",
                        Grid(shiftFrom), Grid(ShiftRight(shiftFrom)), Grid(shiftTo),
                        [Grid(ShiftLeft(shiftTo)), Grid(FlipH(shiftTo)), Grid(ShiftRight(shiftTo)), Grid(ShiftDown(shiftTo))]), 2,
                    "Every black square moves one place to the right, and a square that leaves the right-hand edge comes back in on the left of the same row. C does this; B is a mirror image, which moves the squares by different amounts."),
            ];
        }
    }
}
