using ExaLearn.Web.Data.Entities;
using static ExaLearn.Web.Data.Curriculum.IqDraw;

namespace ExaLearn.Web.Data.Curriculum.Iq;

/// <summary>KS2 (Years 3–6) spatial reasoning: turning shapes, mirror images, folding paper, fitting pieces and cube nets.</summary>
public static class Ks2Spatial
{
    private static IqQuestion Q(string prompt, string picture, int correct, string explanation) =>
        IqItem.Q("KS2", "Spatial", prompt, picture, Tiles, correct, explanation);

    // Shapes that look different after every turn and flip.
    private const string Hook = "##./#../#..";     // an L made of four squares
    private const string Step = "#../##./...";     // three squares in a corner
    private const string Tall = "#./#./##";        // an L three squares tall
    private const string Hole = "###/#../#.#";     // a black square with a white gap

    private static string Paper(params (double X, double Y)[] holes) =>
        Square(White, 46) + string.Concat(holes.Select(h => Dot(h.X, h.Y, Black, 4)));

    public static List<IqQuestion> Questions
    {
        get
        {
            string f = Letter("F"), p = Letter("P"), r = Letter("R"), j = Letter("J");
            string pointer = Arrow() + Dot(20, -20);
            string gap = Invert(Hole);
            const string a = "#../.#./...", b = "..#/.#./#..";

            return
            [
                Q("Turning shapes 1: the top tile makes a quarter turn clockwise. Which tile shows it now?",
                    Study("The capital letter F, and four answer tiles A to D showing the F turned or flipped in different ways",
                        [f], [Turn(f, 180), Turn(f, 90), Turn(f, 270), Mirror(f)]), 1,
                    "A quarter turn clockwise is the way a clock hand moves from 12 to 3. The top of the F ends up pointing to the right, as in B."),
                Q("Turning shapes 2: the top tile makes a half turn. Which tile shows it now?",
                    Study("The capital letter P, and four answer tiles A to D showing the P turned or flipped in different ways",
                        [p], [Mirror(p), Turn(p, 90), FlipUp(p), Turn(p, 180)]), 3,
                    "A half turn puts the shape upside down AND swaps left and right. The loop of the P ends up at the bottom left, as in D. Tile C is only flipped top to bottom."),
                Q("Mirror puzzle 1: which tile shows the letter's reflection in the red dashed mirror line?",
                    Reflection("The capital letter R next to a dashed mirror line, and four answer tiles A to D showing the R turned or flipped in different ways",
                        r, [Mirror(r), Turn(r, 180), r, FlipUp(r)]), 0,
                    "A mirror at the side swaps left and right but keeps the shape the right way up. The R faces backwards, as in A."),
                Q("Mirror puzzle 2: which tile shows the grid's reflection in the red dashed mirror line?",
                    Reflection("A 3 by 3 grid with three black squares in the top-left corner next to a dashed mirror line, and four answer grids A to D",
                        Grid(Step), [Grid(Step), Grid(FlipV(Step)), Grid(FlipH(Step)), Grid(Half(Step))]), 2,
                    "In a mirror at the side, squares on the left jump to the right but stay on the same row. The black squares move to the top-right corner, as in C."),
                Q("Turned or flipped 1: three of these tiles are the same shape turned round. One has been flipped over. Which one?",
                    Choices("Four tiles A to D, each showing an L shape made of four squares facing a different way",
                        [Grid(Tall), Grid(FlipH(Tall)), Grid(Half(Tall)), Grid(Cw(Tall))]), 1,
                    "A, C and D are the same L turned round. B is a mirror image: however you turn it, its foot points the other way."),
                Q("Turning shapes 3: the top grid makes a quarter turn clockwise. Which tile shows it now?",
                    Study("A 3 by 3 grid with four black squares making an L shape, and four answer grids A to D",
                        [Grid(Hook)], [Grid(Ccw(Hook)), Grid(FlipH(Hook)), Grid(Half(Hook)), Grid(Cw(Hook))]), 3,
                    "In a quarter turn clockwise the top row becomes the right-hand column. The long side of the L moves from the left to the top, as in D."),
                Q("Fit the gap 1: which grey piece fits the white gap exactly, without being turned, to finish the black square?",
                    Study("A black 3 by 3 square with three white squares missing, and four grey pieces A to D each made of three squares",
                        [Grid(Hole)], [Net(FlipH(gap), 14, Grey), Net(gap, 14, Grey), Net(FlipV(gap), 14, Grey), Net(Half(gap), 14, Grey)]), 1,
                    "The gap is the middle square, the square to its right and the square below it. Only piece B has its squares in exactly those places."),
                Q("Folding paper 1: a square of paper is folded in half along the dashed line, left side over right. A hole is punched where the dot is, through both layers. Which tile shows the paper opened out?",
                    Study("A square of paper with a dashed fold line down the middle and a dot near the top right, and four answer squares A to D with one or two holes",
                        [Paper((12, -10)) + Line(0, -23, 0, 23, dashed: true)],
                        [Paper((12, -10)), Paper((12, -10), (12, 10)), Paper((12, -10), (-12, -10)), Paper((12, -10), (-12, 10))]), 2,
                    "The punch goes through two layers, so there are two holes. The fold line works like a mirror: the second hole is straight across from the first, at the same height, as in C."),
                Q("Cube nets 1: which flat shape can be folded up to make a closed cube?",
                    Choices("Four flat shapes A to D, each made of squares joined edge to edge",
                        [Net("###/###", 12), Net("#####/..#..", 12), Net(".#../####/.#..", 12), Net("####/##..", 12)]), 2,
                    "A cube has 6 faces. The cross in C wraps round to make four sides, with one square for the top and one for the bottom. In A and D squares would land on top of each other, and B has five squares in a line, one too many to wrap round."),
                Q("Turning shapes 4: the arrow and its dot turn together a quarter turn anticlockwise. Which tile shows them now?",
                    Study("An arrow pointing up with a dot at its top right, and four answer tiles A to D showing the arrow and dot in different positions",
                        [pointer], [Turn(pointer, 90), Turn(pointer, 180), Turn(pointer, -90), FlipUp(Turn(pointer, -90))]), 2,
                    "Anticlockwise is the opposite way to a clock's hands, so the arrow swings from up to left. The dot turns with it and stays on the arrow's right-hand side, ending at the top left, as in C."),
                Q("Mirror puzzle 3: which tile shows the letter's reflection in the red dashed mirror line?",
                    Reflection("The capital letter J next to a dashed mirror line, and four answer tiles A to D showing the J turned or flipped in different ways",
                        j, [Turn(j, 180), FlipUp(j), Turn(j, 90), Mirror(j)]), 3,
                    "The mirror swaps left and right only. The J stays the right way up but its hook points the other way, as in D."),
                Q("Stacking grids 1: the two top grids are see-through and are placed exactly on top of each other. Which tile shows what you see?",
                    Study("Two 3 by 3 grids, each with a few black squares, and four answer grids A to D",
                        [Grid(a), Grid(b)], [Grid(Or(a, b)), Grid(Xor(a, b)), Grid(And(a, b)), Grid(Or(a, FlipH(b)))]), 0,
                    "Every square that is black in either grid shows as black. The middle square is black in both, so it stays black. That gives four black squares, as in A."),
            ];
        }
    }
}
