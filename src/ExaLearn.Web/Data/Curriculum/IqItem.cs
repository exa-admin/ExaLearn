using System.Text.Json;
using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum;

/// <summary>Builds one reasoning question for the IQ bank.</summary>
public static class IqItem
{
    public static readonly string[] KeyStages = ["KS2", "KS3", "KS4"];
    public static readonly string[] Batteries = ["Verbal", "Quantitative", "NonVerbal", "Spatial"];

    /// <param name="keyStage">"KS2" (Years 3–6), "KS3" (Years 7–9) or "KS4" (Years 10–11).</param>
    /// <param name="battery">"Verbal", "Quantitative", "NonVerbal" or "Spatial".</param>
    /// <param name="prompt">The question, unique within its key stage.</param>
    /// <param name="diagramSvg">The puzzle picture; required for NonVerbal and Spatial questions.</param>
    /// <param name="options">Exactly four answers, shown in this order.</param>
    /// <param name="correctIndex">Index of the right answer in <paramref name="options"/>.</param>
    /// <param name="explanation">The rule that leads to the answer, shown after the test.</param>
    public static IqQuestion Q(string keyStage, string battery, string prompt, string? diagramSvg,
        string[] options, int correctIndex, string explanation) =>
        new()
        {
            KeyStage = keyStage,
            Battery = battery,
            Prompt = prompt,
            DiagramSvg = diagramSvg,
            OptionsJson = JsonSerializer.Serialize(options),
            CorrectIndex = correctIndex,
            Explanation = explanation
        };
}
