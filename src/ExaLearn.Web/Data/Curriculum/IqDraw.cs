using System.Globalization;
using System.Text;

namespace ExaLearn.Web.Data.Curriculum;

/// <summary>
/// Draws the pictures for NonVerbal and Spatial IQ questions. A picture is a row or grid of 70-unit tiles
/// with four answer tiles labelled A to D underneath. What goes inside a tile is a "glyph": SVG drawn around
/// the tile's centre (0,0), built with the shape methods here and joined with <c>+</c>.
/// Grid patterns are strings such as <c>"#../##./..#"</c> (rows split by <c>/</c>; # black, + grey, . white),
/// and the pattern methods turn, flip and combine them so that the right answer is worked out, not hand-drawn.
/// </summary>
public static class IqDraw
{
    public const string White = "#FFFFFF", Grey = "#94A3B8", Black = "#1E293B";
    public static readonly string[] Tiles = ["Tile A", "Tile B", "Tile C", "Tile D"];

    // Markers that can be placed in the top row of a picture instead of a tile.
    public const string Missing = "\u0001missing", Then = "\u0001then", As = "\u0001as", MirrorLine = "\u0001mirror";

    private const string Ink = "#1E293B";
    private const double Tile = 70;

    private static string N(double v) => Math.Round(v, 1).ToString(CultureInfo.InvariantCulture);

    // ---------- shapes ----------

    public static string Circle(string fill = White, double r = 20, double x = 0, double y = 0) =>
        $"<circle cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"{N(r)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"2\"/>";

    public static string Box(string fill = White, double w = 38, double h = 38, double x = 0, double y = 0) =>
        $"<rect x=\"{N(x - w / 2)}\" y=\"{N(y - h / 2)}\" width=\"{N(w)}\" height=\"{N(h)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"2\"/>";

    public static string Square(string fill = White, double side = 38, double x = 0, double y = 0) => Box(fill, side, side, x, y);

    /// <summary>A regular polygon with one corner pointing up, then turned clockwise by <paramref name="turn"/> degrees.</summary>
    public static string Polygon(int sides, string fill = White, double r = 23, double x = 0, double y = 0, double turn = 0)
    {
        var points = Enumerable.Range(0, sides).Select(i =>
        {
            double a = (turn - 90 + i * 360.0 / sides) * Math.PI / 180;
            return $"{N(x + r * Math.Cos(a))},{N(y + r * Math.Sin(a))}";
        });
        return $"<polygon points=\"{string.Join(' ', points)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"2\" stroke-linejoin=\"round\"/>";
    }

    public static string Triangle(string fill = White, double r = 24, double x = 0, double y = 0, double turn = 0) =>
        Polygon(3, fill, r, x, y, turn);

    public static string Diamond(string fill = White, double r = 22, double x = 0, double y = 0) => Polygon(4, fill, r, x, y);

    /// <summary>A block arrow pointing up, turned clockwise by <paramref name="turn"/> degrees.</summary>
    public static string Arrow(double turn = 0, string fill = Black) =>
        $"<polygon points=\"-4,22 4,22 4,-10 10,-10 0,-22 -10,-10 -4,-10\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"1.5\" stroke-linejoin=\"round\" transform=\"rotate({N(turn)})\"/>";

    public static string Dot(double x, double y, string fill = Black, double r = 5) =>
        $"<circle cx=\"{N(x)}\" cy=\"{N(y)}\" r=\"{N(r)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"1.5\"/>";

    public static string Line(double x1, double y1, double x2, double y2, bool dashed = false) =>
        $"<line x1=\"{N(x1)}\" y1=\"{N(y1)}\" x2=\"{N(x2)}\" y2=\"{N(y2)}\" stroke=\"{Ink}\" stroke-width=\"2.5\" stroke-linecap=\"round\"{(dashed ? " stroke-dasharray=\"4 4\"" : "")}/>";

    /// <summary>A bold capital letter or digit, useful for turning and mirror puzzles.</summary>
    public static string Letter(string text, double size = 34) =>
        $"<text x=\"0\" y=\"{N(size * 0.36)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"{N(size)}\" font-weight=\"bold\" fill=\"{Ink}\">{text}</text>";

    /// <summary>Lays out 1 to 6 copies of a small shape; the function is given each copy's centre.</summary>
    public static string Spread(int count, Func<double, double, string> shape)
    {
        (double X, double Y)[] at = count switch
        {
            1 => [(0, 0)],
            2 => [(-13, 0), (13, 0)],
            3 => [(-19, 0), (0, 0), (19, 0)],
            4 => [(-12, -12), (12, -12), (-12, 12), (12, 12)],
            5 => [(-15, -15), (15, -15), (0, 0), (-15, 15), (15, 15)],
            6 => [(-19, -11), (0, -11), (19, -11), (-19, 11), (0, 11), (19, 11)],
            _ => throw new ArgumentOutOfRangeException(nameof(count), "Spread draws 1 to 6 shapes.")
        };
        return string.Concat(at.Select(p => shape(p.X, p.Y)));
    }

    // ---------- moving a glyph ----------

    /// <summary>Turns a glyph clockwise about the tile centre.</summary>
    public static string Turn(string glyph, double degrees) => $"<g transform=\"rotate({N(degrees)})\">{glyph}</g>";

    /// <summary>Mirror image in a vertical mirror: left and right swap.</summary>
    public static string Mirror(string glyph) => $"<g transform=\"scale(-1 1)\">{glyph}</g>";

    /// <summary>Mirror image in a horizontal mirror: top and bottom swap.</summary>
    public static string FlipUp(string glyph) => $"<g transform=\"scale(1 -1)\">{glyph}</g>";

    public static string Scale(string glyph, double factor, double x = 0, double y = 0) =>
        $"<g transform=\"translate({N(x)} {N(y)}) scale({N(factor)})\">{glyph}</g>";

    // ---------- grid patterns ----------

    private static char[][] Rows(string pattern) => pattern.Split('/').Select(r => r.ToCharArray()).ToArray();
    private static string Join(char[][] rows) => string.Join('/', rows.Select(r => new string(r)));

    private static string Map(string p, int height, int width, Func<char[][], int, int, char> cell)
    {
        var src = Rows(p);
        return Join(Enumerable.Range(0, height).Select(r => Enumerable.Range(0, width).Select(c => cell(src, r, c)).ToArray()).ToArray());
    }

    private static (int H, int W) Size(string p) { var rows = Rows(p); return (rows.Length, rows[0].Length); }

    /// <summary>Quarter turn clockwise.</summary>
    public static string Cw(string p) { var (h, w) = Size(p); return Map(p, w, h, (s, r, c) => s[h - 1 - c][r]); }
    /// <summary>Quarter turn anticlockwise.</summary>
    public static string Ccw(string p) => Cw(Cw(Cw(p)));
    /// <summary>Half turn.</summary>
    public static string Half(string p) => Cw(Cw(p));
    /// <summary>Mirror image, left and right swapped.</summary>
    public static string FlipH(string p) { var (h, w) = Size(p); return Map(p, h, w, (s, r, c) => s[r][w - 1 - c]); }
    /// <summary>Mirror image, top and bottom swapped.</summary>
    public static string FlipV(string p) { var (h, w) = Size(p); return Map(p, h, w, (s, r, c) => s[h - 1 - r][c]); }
    /// <summary>Black and white cells swap.</summary>
    public static string Invert(string p) { var (h, w) = Size(p); return Map(p, h, w, (s, r, c) => s[r][c] == '.' ? '#' : '.'); }

    private static string Combine(string a, string b, Func<bool, bool, bool> rule)
    {
        var other = Rows(b); var (h, w) = Size(a);
        return Map(a, h, w, (s, r, c) => rule(s[r][c] != '.', other[r][c] != '.') ? '#' : '.');
    }

    /// <summary>One grid laid on top of the other: a cell is black if it is black in either.</summary>
    public static string Or(string a, string b) => Combine(a, b, (x, y) => x || y);
    /// <summary>Only cells that are black in both grids stay black.</summary>
    public static string And(string a, string b) => Combine(a, b, (x, y) => x && y);
    /// <summary>Cells that are black in exactly one of the grids stay black; shared cells cancel out.</summary>
    public static string Xor(string a, string b) => Combine(a, b, (x, y) => x != y);

    /// <summary>Draws a pattern as a grid of cells: # black, + grey, . white.</summary>
    public static string Grid(string pattern, double size = 48)
    {
        var rows = Rows(pattern);
        int n = Math.Max(rows.Length, rows[0].Length);
        double cell = size / n, left = -cell * rows[0].Length / 2, top = -cell * rows.Length / 2;
        var sb = new StringBuilder();
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < rows[r].Length; c++)
            {
                string fill = rows[r][c] switch { '#' => Black, '+' => Grey, _ => White };
                sb.Append($"<rect x=\"{N(left + c * cell)}\" y=\"{N(top + r * cell)}\" width=\"{N(cell)}\" height=\"{N(cell)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"1\"/>");
            }
        return sb.ToString();
    }

    /// <summary>
    /// Draws only the cells that are not '.', as a flat shape made of squares (a cube net or a jigsaw piece).
    /// A letter or digit in the pattern is written on its square; # leaves the square plain.
    /// </summary>
    public static string Net(string pattern, double cell = 14, string fill = White)
    {
        var rows = Rows(pattern);
        double left = -cell * rows[0].Length / 2, top = -cell * rows.Length / 2;
        var sb = new StringBuilder();
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0; c < rows[r].Length; c++)
            {
                char ch = rows[r][c];
                if (ch == '.') continue;
                double x = left + c * cell, y = top + r * cell;
                sb.Append($"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"{N(cell)}\" height=\"{N(cell)}\" fill=\"{fill}\" stroke=\"{Ink}\" stroke-width=\"1.5\"/>");
                if (char.IsLetterOrDigit(ch))
                    sb.Append($"<text x=\"{N(x + cell / 2)}\" y=\"{N(y + cell * 0.72)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"{N(cell * 0.62)}\" font-weight=\"bold\" fill=\"{Ink}\">{ch}</text>");
            }
        return sb.ToString();
    }

    // ---------- pictures ----------

    /// <summary>A line of tiles that follows a rule, ending in the missing tile.</summary>
    public static string Series(string label, string[] shown, string[] answers) => Picture(label, [[.. shown, Missing]], answers);

    /// <summary>A 3×3 grid (give 8 tiles) or a 2×2 grid (give 3 tiles) with the last tile missing.</summary>
    public static string Matrix(string label, string[] cells, string[] answers)
    {
        int n = cells.Length switch { 8 => 3, 3 => 2, _ => throw new ArgumentException("A matrix needs 8 tiles (3×3) or 3 tiles (2×2).") };
        string[] all = [.. cells, Missing];
        return Picture(label, all.Chunk(n).ToArray(), answers);
    }

    /// <summary>"The first tile changes into the second. The third changes in the same way into…".</summary>
    public static string Analogy(string label, string first, string second, string third, string[] answers) =>
        Picture(label, [[first, Then, second, As, third, Then, Missing]], answers);

    /// <summary>A shape, a dashed mirror line and the missing reflection.</summary>
    public static string Reflection(string label, string shape, string[] answers) => Picture(label, [[shape, MirrorLine, Missing]], answers);

    /// <summary>One or more tiles to study, with the four answers underneath.</summary>
    public static string Study(string label, string[] shown, string[] answers) => Picture(label, [shown], answers);

    /// <summary>Just the four labelled tiles, for "which is the odd one out?".</summary>
    public static string Choices(string label, string[] answers) => Picture(label, [], answers);

    /// <summary>One large drawing with no answer tiles, for questions whose answers are written out (such as cube nets with lettered faces).</summary>
    public static string Figure(string label, string glyph, double scale = 2.2) =>
        Svg(label, 170, $"<g transform=\"translate(210 85) scale({N(scale)})\">{glyph}</g>");

    private static string Svg(string label, double height, string body)
    {
        string safeLabel = label.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("<", "&lt;");
        return $"<svg viewBox=\"0 0 420 {N(height)}\" class=\"diagram-svg\" role=\"img\" aria-label=\"{safeLabel}\">{body}</svg>";
    }

    private static string Picture(string label, string[][] rows, string[] answers)
    {
        if (answers.Length != 4) throw new ArgumentException($"'{label}' needs exactly four answer tiles.");
        if (answers.Distinct().Count() != 4) throw new ArgumentException($"'{label}' has two answer tiles that look the same.");

        var sb = new StringBuilder();
        double y = 10;
        foreach (var row in rows)
        {
            double[] widths = row.Select(Width).ToArray();
            double gap = row.Length > 1 ? Math.Min(10, (400 - widths.Sum()) / (row.Length - 1)) : 0;
            double x = (420 - widths.Sum() - gap * (row.Length - 1)) / 2;
            for (int i = 0; i < row.Length; i++)
            {
                sb.Append(Item(row[i], x, y));
                x += widths[i] + gap;
            }
            y += Tile + 10;
        }

        if (rows.Length > 0)
        {
            y += 6;
            sb.Append($"<line x1=\"20\" y1=\"{N(y)}\" x2=\"400\" y2=\"{N(y)}\" stroke=\"#CBD5E1\" stroke-width=\"1\" stroke-dasharray=\"4 4\"/>");
            sb.Append($"<text x=\"210\" y=\"{N(y + 4)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"11\" fill=\"#64748B\" stroke=\"#FFFFFF\" stroke-width=\"6\" paint-order=\"stroke\">answers</text>");
            y += 16;
        }

        for (int i = 0; i < 4; i++)
        {
            double x = 43 + 88 * i;
            sb.Append(Frame(x, y)).Append(Place(answers[i], x, y));
            sb.Append($"<text x=\"{N(x + Tile / 2)}\" y=\"{N(y + Tile + 18)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"15\" font-weight=\"bold\" fill=\"#334155\">{(char)('A' + i)}</text>");
        }

        return Svg(label, y + Tile + 28, sb.ToString());
    }

    private static double Width(string item) => item switch { Then => 26, As => 30, MirrorLine => 14, _ => Tile };

    private static string Item(string item, double x, double y)
    {
        double mid = y + Tile / 2;
        return item switch
        {
            Missing => $"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"70\" height=\"70\" rx=\"6\" fill=\"#EFF6FF\" stroke=\"#2563EB\" stroke-width=\"2\" stroke-dasharray=\"5 3\"/>"
                       + $"<text x=\"{N(x + 35)}\" y=\"{N(y + 45)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"28\" font-weight=\"bold\" fill=\"#2563EB\">?</text>",
            Then => $"<line x1=\"{N(x + 2)}\" y1=\"{N(mid)}\" x2=\"{N(x + 18)}\" y2=\"{N(mid)}\" stroke=\"#334155\" stroke-width=\"2.5\"/>"
                    + $"<polygon points=\"{N(x + 24)},{N(mid)} {N(x + 16)},{N(mid - 5)} {N(x + 16)},{N(mid + 5)}\" fill=\"#334155\"/>",
            As => $"<text x=\"{N(x + 15)}\" y=\"{N(mid + 5)}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"14\" font-style=\"italic\" fill=\"#334155\">as</text>",
            MirrorLine => $"<line x1=\"{N(x + 7)}\" y1=\"{N(y - 4)}\" x2=\"{N(x + 7)}\" y2=\"{N(y + Tile + 4)}\" stroke=\"#DC2626\" stroke-width=\"2\" stroke-dasharray=\"6 4\"/>",
            _ => Frame(x, y) + Place(item, x, y)
        };
    }

    private static string Frame(double x, double y) =>
        $"<rect x=\"{N(x)}\" y=\"{N(y)}\" width=\"70\" height=\"70\" rx=\"6\" fill=\"#FFFFFF\" stroke=\"#CBD5E1\" stroke-width=\"1.5\"/>";

    private static string Place(string glyph, double x, double y) =>
        $"<g transform=\"translate({N(x + Tile / 2)} {N(y + Tile / 2)})\">{glyph}</g>";
}
