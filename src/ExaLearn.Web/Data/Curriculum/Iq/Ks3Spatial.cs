using ExaLearn.Web.Data.Entities;
using static ExaLearn.Web.Data.Curriculum.IqDraw;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS3 (Years 7–9) spatial reasoning: turns and mirror images of harder shapes, folded paper, pieces that fit and cube nets.</summary>
public static class Ks3Spatial
{
    private static IqQuestion Q(string prompt, string picture, int correct, string explanation) =>
        IqItem.Q("KS3", "Spatial", prompt, picture, Tiles, correct, explanation);

    private const string Flag = "##../#.../#.#./....";   // 4×4 pattern with no symmetry
    private const string Trail = "#.../##../..#./...#";  // 4×4 pattern with no symmetry
    private const string F = ".##/##./.#.";               // F pentomino: its mirror image is a different shape
    private const string Y = ".#/##/.#/.#";               // Y pentomino: its mirror image is a different shape
    private const string Gap = "..../.#../.#../.##.";    // an L-shaped gap of four squares

    private static string Piece(string pattern, double cell = 13) => Net(pattern, cell, Grey);

    private static string Paper(params (double X, double Y)[] holes) =>
        Square(White, 46) + string.Concat(holes.Select(h => Dot(h.X, h.Y, Black, 4)));

    public static List<IqQuestion> Questions
    {
        get
        {
            string g = Letter("G"), r = Letter("R");
            const string a = "##./.../...", b = ".../.../#.#";

            return
            [
                Q("Turning shapes 1: the top tile makes a quarter turn anticlockwise. Which tile shows it now?",
                    Study("The capital letter G, and four answer tiles A to D showing the G turned or flipped in different ways",
                        [g], [Turn(g, 90), Turn(Mirror(g), -90), Turn(g, -90), Turn(g, 180)]), 2,
                    "Anticlockwise is the opposite direction to a clock's hands, so the top of the G swings round to the left. C shows this. B is a mirror image that has then been turned."),
                Q("Turning shapes 2: the top grid makes a quarter turn clockwise. Which tile shows it now?",
                    Study("A 4 by 4 grid with five black squares, and four answer grids A to D",
                        [Grid(Flag)], [Grid(Cw(Flag)), Grid(Ccw(Flag)), Grid(FlipH(Flag)), Grid(Half(Flag))]), 0,
                    "In a quarter turn clockwise the top row becomes the right-hand column and the left-hand column becomes the top row. Only A moves every black square that way."),
                Q("Mirror puzzle 1: which tile shows the grid's reflection in the red dashed mirror line?",
                    Reflection("A 4 by 4 grid with five black squares next to a dashed mirror line, and four answer grids A to D",
                        Grid(Trail), [Grid(FlipV(Trail)), Grid(Half(Trail)), Grid(Cw(Trail)), Grid(FlipH(Trail))]), 3,
                    "A mirror at the side swaps left and right but keeps every square on its own row. The pattern in D is the original with each row written backwards."),
                Q("Turned or flipped 1: three of these pieces are the same shape turned round. One has been flipped over. Which one?",
                    Choices("Four grey pieces A to D, each made of five squares",
                        [Piece(F), Piece(Cw(F)), Piece(FlipV(F)), Piece(Ccw(F))]), 2,
                    "A, B and D can be turned to match each other. C is the mirror image of the shape: no amount of turning on the page makes it match the others."),
                Q("Cube nets 1: which flat shape can NOT be folded into a closed cube?",
                    Choices("Four flat shapes A to D, each made of six squares joined edge to edge",
                        [Net(".#../####/.#..", 12), Net("##../####", 12), Net("##../.##./..##", 12), Net("#.../####/...#", 12)]), 1,
                    "A row of four squares wraps round to make four sides, so the other two squares must be on opposite sides of the row to make the top and the bottom. In B both are on the same side, so they would fold onto the same face and leave a gap."),
                IqItem.Q("KS3", "Spatial", "Cube nets 2: this net folds into a cube. Which face ends up opposite the face marked C?",
                    Figure("A cross-shaped cube net: a row of four squares lettered B, C, D, E, with square A above C and square F below C",
                        Net(".A../BCDE/.F..")),
                    ["Face A", "Face D", "Face E", "Face F"], 2,
                    "In a straight line of squares, faces two apart end up opposite each other because the square between them is the side that joins them. C and E are two apart, so they are opposite. (B is opposite D, and A is opposite F.)"),
                Q("Folding paper 1: a square of paper is folded in half along the dashed line, left side over right. Two holes are punched where the dots are, through both layers. Which tile shows the paper opened out?",
                    Study("A square of paper with a dashed fold line down the middle and two dots on the right-hand half, and four answer squares A to D with two or four holes",
                        [Paper((10, -12), (16, 8)) + Line(0, -23, 0, 23, dashed: true)],
                        [Paper((10, -12), (16, 8), (-13, -12), (-7, 8)), Paper((10, -12), (16, 8)),
                         Paper((10, -12), (16, 8), (-10, 12), (-16, -8)), Paper((10, -12), (16, 8), (-10, -12), (-16, 8))]), 3,
                    "Each punch makes two holes, and the fold line acts as a mirror. Each new hole is the same distance from the fold as its partner, on the other side: the hole nearer the fold stays nearer the fold. D shows this. In A the holes have slid across instead of being reflected, and in C they have been turned upside down as well."),
                Q("Fit the gap 1: which grey piece fills the white gap exactly? You may turn the piece round, but you may not flip it over.",
                    Study("A black 4 by 4 square with an L-shaped white gap of four squares, and four grey pieces A to D each made of four squares",
                        [Grid(Invert(Gap))], [Piece(FlipH(Gap), 12), Piece(Cw(Gap), 12), Piece("..../.#../.##./.#..", 12), Piece("..../..##/.##./....", 12)]), 1,
                    "The gap is an L: three squares in a line with one more at the end, turning to the right. B is that L turned a quarter turn. A is the mirror-image L, which would need flipping, and C and D are different shapes."),
                Q("Turned or flipped 2: which piece is the top piece turned round, not flipped over?",
                    Study("A grey piece made of five squares, and four answer pieces A to D",
                        [Piece(Y)], [Piece(Cw(FlipH(Y))), Piece(Half(Y)), Piece(FlipH(Y)), Piece(Ccw(FlipH(Y)))]), 1,
                    "B is the top piece after a half turn. A, C and D are all made from its mirror image, so the side branch sticks out on the wrong side."),
                Q("Mirror puzzle 2: the top tile is reflected in a horizontal mirror line, so top and bottom swap while left and right stay the same. Which tile shows the reflection?",
                    Study("The capital letter R, and four answer tiles A to D showing the R turned or flipped in different ways",
                        [r], [FlipUp(r), Mirror(r), Turn(r, 180), Turn(r, 90)]), 0,
                    "The R turns upside down but still faces the same way: its straight back stays on the left. That is A. C is a half turn, which also swaps left and right."),
                Q("Stacking grids 1: the first grid is given a quarter turn clockwise and then laid on top of the second. Both are see-through. Which tile shows what you see?",
                    Study("Two 3 by 3 grids, each with two black squares, and four answer grids A to D",
                        [Grid(a), Grid(b)], [Grid(Or(a, b)), Grid(Or(Ccw(a), b)), Grid(Cw(a)), Grid(Or(Cw(a), b))]), 3,
                    "Turning the first grid a quarter turn clockwise moves its two black squares from the top row to the right-hand column. Add the second grid's two bottom corners and you get D. A forgets to turn the first grid."),
                Q("Turn by turn 1: the arrow in the top tile makes a quarter turn clockwise, then a half turn, then a quarter turn anticlockwise. Which tile shows it at the end?",
                    Study("An arrow pointing to the right, and four answer arrows A to D pointing left, right, up and down",
                        [Arrow(90)], [Arrow(270), Arrow(90), Arrow(0), Arrow(180)]), 0,
                    "The quarter turn clockwise and the quarter turn anticlockwise cancel each other out, leaving just the half turn. An arrow pointing right ends up pointing left."),
            ];
        }
    }
}
