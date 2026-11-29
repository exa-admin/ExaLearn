using System.Net;
using System.Text.Json;

namespace ExaLearn.Web.Data;

/// <summary>
/// Wraps a lesson's static diagram in a working model: a small interactive diagram a child can play
/// with (wwwroot/js/exalearn-models.js and wwwroot/js/models). The static SVG stays inside as the
/// picture shown when the model is unavailable, so a lesson's diagram is never empty.
/// </summary>
public static class LessonModels
{
    /// <param name="key">The name the model is registered under in JavaScript.</param>
    /// <param name="fallbackSvg">The static diagram, shown until (or instead of) the model.</param>
    /// <param name="config">Settings for the model, sent as JSON (an anonymous object).</param>
    public static string Model(string key, string fallbackSvg, object? config = null)
    {
        var json = config is null ? "{}" : JsonSerializer.Serialize(config);
        return $"<div class=\"lesson-model\" data-model=\"{WebUtility.HtmlEncode(key)}\" data-config=\"{WebUtility.HtmlEncode(json)}\">{fallbackSvg}</div>";
    }
}
