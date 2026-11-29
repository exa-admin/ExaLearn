using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace ExaLearn.Web.Data.Grammar;

public sealed record TopicMatch(string Key, int[] Pages);
public sealed record CalculationPattern(string Operation, int Left, int Right, int Page);
public sealed record PaperMap(int PageCount, TopicMatch[] Matches, CalculationPattern[] Calculations, int[]? ScanPages = null);

public static class GrammarPdf
{
    public const int MaxBytes = 12 * 1024 * 1024;
    public static PaperMap Inspect(byte[] bytes, string school)
    {
        if (bytes.Length > MaxBytes || !bytes.AsSpan().StartsWith("%PDF-"u8))
            throw new InvalidDataException("Choose a PDF file of up to 12 MB.");
        using var pdf = PdfDocument.Open(bytes);
        if (pdf.NumberOfPages is < 1 or > 120) throw new InvalidDataException("Choose a paper with 1–120 pages.");
        var map = new PaperMap(pdf.NumberOfPages, [], [], []);
        var scan = new List<int>();
        for (int i = 1; i <= pdf.NumberOfPages; i++)
        {
            var text = ContentOrderTextExtractor.GetText(pdf.GetPage(i));
            if (text.Count(char.IsLetterOrDigit) < 35) scan.Add(i);
            map = AddText(map, school, i, text);
        }
        return map with { ScanPages = scan.ToArray() };
    }

    public static PaperMap AddText(PaperMap map, string school, int page, string text)
    {
        text = text[..Math.Min(text.Length, 60000)];
        var matches = map.Matches.ToDictionary(h => h.Key, h => h.Pages.ToHashSet());
        foreach (var t in GrammarStudio.For(school))
        {
            if (!t.Signals.Any(s => Regex.IsMatch(text, s, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))) continue;
            if (!matches.TryGetValue(t.Key, out var pages)) matches[t.Key] = pages = [];
            pages.Add(page);
        }
        var calculations = map.Calculations.ToList();
        foreach (Match m in Regex.Matches(text, @"(?<![\d.,/])\b(\d{1,3})\s*([+×÷−]|\s[xX*\-]\s)\s*(\d{1,3})\b(?![.,/]\d)"))
        {
            var left = int.Parse(m.Groups[1].Value);
            var right = int.Parse(m.Groups[3].Value);
            var op = m.Groups[2].Value.Trim() switch { "x" or "X" or "*" => "×", "-" => "−", var o => o };
            if (left > 0 && right > 0 && calculations.Count < 100) calculations.Add(new(op,left,right,page));
        }
        return map with { Matches = matches.Select(h => new TopicMatch(h.Key,h.Value.Order().ToArray())).ToArray(), Calculations = calculations.Distinct().ToArray() };
    }

    public static GrammarItem Variant(CalculationPattern source, int year, Random random)
    {
        int spread = year + 2;
        int left = Math.Max(2, source.Left + random.Next(-spread, spread+1));
        int right = Math.Max(2, source.Right + random.Next(-spread, spread+1));
        if (source.Operation == "−" && left < right) (left,right)=(right,left);
        if (source.Operation == "÷")
        {
            right=Math.Clamp(right,2,year*3);
            left=right*Math.Clamp((int)Math.Round((double)source.Left/source.Right)+random.Next(1,spread),2,100);
        }
        int answer = source.Operation switch { "+" => left+right, "−" => left-right, "×" => left*right, _ => left/right };
        var explanation = source.Operation switch
        {
            "+" => $"Check by subtraction: {answer} − {right} = {left}.",
            "−" => $"Check by adding back: {answer} + {right} = {left}.",
            "×" => $"Split {right} into {right-1} and 1. Add {left*(right-1)} and {left} to get {answer}.",
            _ => $"Check by multiplication: {answer} × {right} = {left}."
        };
        var options = new[] { answer,answer+1,answer+right,answer+right+1,answer+right+2 }.Select(v => v.ToString()).ToArray();
        random.Shuffle(options);
        return new("MAT",$"Calculate {left} {source.Operation} {right}.","",options,[answer.ToString()],explanation);
    }
}
