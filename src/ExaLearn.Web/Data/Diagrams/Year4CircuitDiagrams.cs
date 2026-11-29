namespace ExaLearn.Web.Data;

public static class Year4CircuitDiagrams
{
    public const string ConductorTester = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A cell and bulb tester has two clips with a space for a sample. A bare copper bridge conducts when it touches both clips.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Bridge both clips with one sample</text>
          <path d="M176 142H70V62H145 M253 62H289 M331 62H350V142H206" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="bridge">
            <rect x="162" y="52" width="74" height="20" rx="4" fill="#FEF3C7" stroke="#B45309" stroke-width="2" data-part="strip"/>
          </g>
          <circle cx="310" cy="62" r="20" fill="#FFFFFF" stroke="#0F172A" stroke-width="2" data-part="lamp"/>
          <path d="M297 49l26 26m0-26l-26 26" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="310" y="107" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Bulb</text>
          <text x="196" y="101" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="gap-label">Test sample</text>
          <path d="M176 121v42 M188 132v20" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M188 142H206" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="160" y="163" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">+</text>
          <text x="202" y="164" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">−</text>
          <text x="187" y="186" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Cell</text>
          <circle cx="145" cy="62" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <circle cx="253" cy="62" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <text x="70" y="42" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">Clip lead</text>
          <text x="350" y="42" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">Bulb lead</text>
        </svg>
        """;
}
