using System.Net;

namespace ExaLearn.Web.Data.Curriculum;

public static class SpellingDiagram
{
    public static string WordParts(string left, string right, string result, string caption) => $"""
        <svg viewBox="0 0 400 150" class="diagram-svg" role="img" aria-label="{WebUtility.HtmlEncode(caption)}">
          <rect x="18" y="12" width="160" height="46" rx="8" fill="#DBEAFE"/>
          <rect x="222" y="12" width="160" height="46" rx="8" fill="#CCFBF1"/>
          <path d="M98 58 V73 H302 V58 M200 73 V91" fill="none" stroke="#64748B" stroke-width="2"/>
          <rect x="58" y="91" width="284" height="46" rx="8" fill="#ECFDF5" stroke="#059669"/>
          <g text-anchor="middle" font-size="18" font-weight="700">
            <text x="98" y="41" fill="#1D4ED8">{WebUtility.HtmlEncode(left)}</text>
            <text x="302" y="41" fill="#0F766E">{WebUtility.HtmlEncode(right)}</text>
            <text x="200" y="121" fill="#047857">{WebUtility.HtmlEncode(result)}</text>
          </g>
        </svg>
        """;
}
