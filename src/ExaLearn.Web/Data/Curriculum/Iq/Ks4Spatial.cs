using ExaLearn.Web.Data.Entities;
using static ExaLearn.Web.Data.Curriculum.IqDraw;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS4 (Years 10–11) spatial reasoning: combined turns and reflections, paper folded twice, harder nets and pieces.</summary>
public static class Ks4Spatial
{
    private static IqQuestion Q(string prompt, string picture, int correct, string explanation) =>
        IqItem.Q("KS4", "Spatial", prompt, picture, Tiles, correct, explanation);

    private const string Mixed = "#+../#.../..+./....";  // 4×4 pattern in black and grey with no symmetry
    private const string Flag = "##../#.../..../..#.";   // 4×4 pattern with no symmetry (distinct under Cw, FlipH, Cw(FlipH), FlipH(Cw))
    private const string Y = ".#/##/.#/.#";               // Y pentomino: its mirror image is a different shape
    private const string Gap = ".##./##../.#../....";    // an F-shaped gap of five squares

    private static string Piece(string pattern, double cell = 13) => Net(pattern, cell, Grey);

    private static string Paper(params (double X, double Y)[] holes) =>
        Square(White, 46) + string.Concat(holes.Select(h => Dot(h.X, h.Y, Black, 4)));

    public static List<IqQuestion> Questions
    {
        get
        {
            string f = Letter("F");
            string pointer = Arrow() + Dot(-20, 20);
            const string a = "##./.#./...", b = ".../##./..#", d = "##./..#/...";

            return
            [
                Q("Turning shapes 1: the top grid makes a quarter turn anticlockwise. Which tile shows it now?",
                    Study("A 4 by 4 grid with two black squares and two grey squares, and four answer grids A to D",
                        [Grid(Mixed)], [Grid(Ccw(Mixed)), Grid(Cw(Mixed)), Grid(Half(Mixed)), Grid(FlipH(Mixed))]), 0,
                    "In a quarter turn anticlockwise the top row becomes the left-hand column, read from the bottom up. Follow one black and one grey square to check: only A places both correctly."),
                Q("Turning shapes 2: the top grid is reflected in a vertical mirror line and THEN given a quarter turn clockwise. Which tile shows the result?",
                    Study("A 4 by 4 grid with four black squares, and four answer grids A to D",
                        [Grid(Flag)], [Grid(FlipH(Cw(Flag))), Grid(Cw(FlipH(Flag))), Grid(Cw(Flag)), Grid(FlipH(Flag))]), 1,
                    "Do the steps in order: swap left and right first, then turn. A does the turn before the reflection, which gives a different result; C and D each do only one of the two steps."),
                Q("Turned or flipped 1: three of these pieces are the same shape turned round. One has been flipped over. Which one?",
                    Choices("Four grey pieces A to D, each made of five squares in a line of four with one square on the side",
                        [Piece(FlipH(Y)), Piece(Cw(Y)), Piece(Half(Y)), Piece(Ccw(Y))]), 0,
                    "B, C and D are the same piece in different positions. A is its mirror image: travelling along the line of four from the end nearest the side square, that square sticks out on the other side."),
                IqItem.Q("KS4", "Spatial", "Cube nets 1: this net folds into a cube. Which face ends up opposite the face marked A?",
                    Figure("A cube net of six lettered squares: A and B side by side on the top row; C, D and E in a row beneath, with C directly below B; and F directly below C",
                        Net("AB../.CDE/.F..")),
                    ["Face C", "Face D", "Face E", "Face F"], 1,
                    "Faces two apart in a straight line are opposite: C and E, and also B and F (with C between them). That leaves A and D as the third opposite pair."),
                Q("Cube nets 2: which flat shape can be folded into a closed cube?",
                    Choices("Four flat shapes A to D, each made of six squares joined edge to edge",
                        [Net("###./.###", 12), Net("#.#./####", 12), Net("##../.###/...#", 12), Net("##../####", 12)]), 2,
                    "A and D each contain a 2 by 2 block of squares, which cannot fold round a corner of a cube. In B both extra squares are on the same side of the row of four, so they would cover the same face. C folds with no overlaps."),
                Q("Folding paper 1: a square of paper is folded in half left over right, then in half again top over bottom, along the dashed lines. A hole is punched where the dot is, through all four layers. Which tile shows the paper opened out?",
                    Study("A square of paper with dashed fold lines down and across the middle and a dot in the bottom-right quarter, and four answer squares A to D with two or four holes",
                        [Paper((12, 10)) + Line(0, -23, 0, 23, dashed: true) + Line(-23, 0, 23, 0, dashed: true)],
                        [Paper((12, 10), (-12, 10)), Paper((12, 10), (-12, 10), (12, -10), (-12, -10)),
                         Paper((12, 10), (-10, 12), (-12, -10), (10, -12)), Paper((12, 10), (-12, 10), (12, -16), (-12, -16))]), 1,
                    "Four layers give four holes, and each fold line acts as a mirror. The holes are reflected across both lines, so every quarter has a hole the same distance from each fold, as in B."),
                Q("Turning shapes 3: the arrow and its dot turn together through three quarter turns clockwise. Which tile shows them now?",
                    Study("An arrow pointing up with a dot at its bottom left, and four answer tiles A to D showing the arrow and dot in different positions",
                        [pointer], [Turn(pointer, 90), Turn(pointer, 180), FlipUp(Turn(pointer, 270)), Turn(pointer, 270)]), 3,
                    "Three quarter turns clockwise is the same as one quarter turn anticlockwise, so the arrow points left. The dot keeps its place relative to the arrow and ends at the bottom right, as in D."),
                Q("Fit the gap 1: which grey piece fills the white gap exactly? You may turn the piece round, but you may not flip it over.",
                    Study("A black 4 by 4 square with a white gap of five squares, and four grey pieces A to D each made of five squares",
                        [Grid(Invert(Gap))], [Piece(FlipH(Gap), 12), Piece(Half(FlipH(Gap)), 12), Piece(".##./.##./.#../....", 12), Piece(Cw(Gap), 12)]), 3,
                    "D is the gap's shape after a quarter turn. A and B are made from the mirror image of the gap, which would need flipping over, and C is a different five-square shape."),
                Q("Stacking grids 1: the second grid is given a half turn and laid on top of the first. Where two black squares land on each other they cancel out and turn white. Which tile shows the result?",
                    Study("Two 3 by 3 grids, each with three black squares, and four answer grids A to D",
                        [Grid(a), Grid(b)], [Grid(Or(a, Half(b))), Grid(Xor(a, b)), Grid(Xor(a, Half(b))), Grid(And(a, Half(b)))]), 2,
                    "After its half turn the second grid has black squares in the top-left corner, the centre and the middle-right. The top-left and centre squares meet black squares in the first grid and cancel, leaving the top-middle and middle-right squares."),
                Q("Mirror puzzle 1: the top grid is reflected in the diagonal line running from its top-left corner to its bottom-right corner. Which tile shows the reflection?",
                    Study("A 3 by 3 grid with three black squares, and four answer grids A to D",
                        [Grid(d)], [Grid(FlipH(Cw(d))), Grid(FlipH(d)), Grid(FlipH(Ccw(d))), Grid(Cw(d))]), 0,
                    "Reflecting in that diagonal swaps rows with columns: the square in row 1, column 2 moves to row 2, column 1, and so on. Squares on the diagonal itself stay where they are. That gives A."),
                IqItem.Q("KS4", "Spatial", "Cube nets 3: this staircase-shaped net folds into a cube. Which face ends up opposite the face marked B?",
                    Figure("A staircase-shaped cube net of six lettered squares: A and B on the top row, C and D on the middle row one step to the right with C below B, and E and F on the bottom row one more step to the right with E below D",
                        Net("AB../.CD./..EF")),
                    ["Face C", "Face D", "Face E", "Face F"], 2,
                    "Take C as the base. B and D fold up as two walls that meet at a corner; A folds round from B to be the wall facing D, and E folds round from D to be the wall facing B. F closes the top. So B is opposite E."),
                Q("Mirror puzzle 2: the top tile is reflected in a vertical mirror line and then in a horizontal mirror line. Which tile shows the result?",
                    Study("The capital letter F, and four answer tiles A to D showing the F turned or flipped in different ways",
                        [f], [Mirror(f), FlipUp(f), Turn(f, 90), Turn(f, 180)]), 3,
                    "Swapping left and right and then top and bottom is exactly the same as a half turn, so the F ends up upside down and facing the other way, as in D."),
            ];
        }
    }
}
