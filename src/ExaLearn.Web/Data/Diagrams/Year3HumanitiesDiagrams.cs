namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 geography, history and computing lessons. Each is shown until its
/// working model (wwwroot/js/models/y3-humanities.js) takes its place, or when the model is unavailable.
/// </summary>
public static class Year3HumanitiesDiagrams
{
    public const string UkCountriesCompass = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="Map of the four countries of the United Kingdom with their capital cities, and an 8-point compass">
          <rect x="4" y="4" width="248" height="262" rx="8" fill="#DBEAFE" opacity="0.45"/>
          <polygon points="70,112 58,124 66,136 86,142 92,160 88,190 70,210 40,214 22,196 30,170 20,150 36,130 44,112 60,100" fill="#E2E8F0" stroke="#CBD5E1"/>
          <text x="56" y="180" text-anchor="middle" fill="#64748B" font-size="11">Ireland</text>
          <polygon points="128,22 160,14 176,22 158,44 186,48 190,70 172,92 182,104 150,116 138,104 144,88 122,84 130,60 116,50 132,40" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.4" stroke-linejoin="round"/>
          <polygon points="182,104 196,130 204,156 222,176 232,188 226,206 214,214 232,222 218,232 180,236 150,240 118,252 128,238 148,226 160,214 156,196 158,176 162,160 158,138 148,128 150,116" fill="#FEF3C7" stroke="#D97706" stroke-width="1.4" stroke-linejoin="round"/>
          <polygon points="158,176 156,196 160,214 146,218 126,216 112,212 126,200 130,188 120,178 136,170" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.4" stroke-linejoin="round"/>
          <polygon points="70,112 96,104 108,116 104,136 86,142 66,136 58,124" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.4" stroke-linejoin="round"/>
          <g fill="#DC2626" stroke="#FFFFFF" stroke-width="1.2">
            <circle cx="166" cy="99" r="4"/><circle cx="204" cy="217" r="4"/><circle cx="150" cy="212" r="4"/><circle cx="100" cy="124" r="4"/>
          </g>
          <g font-size="11" font-weight="700">
            <text x="152" y="68" text-anchor="middle" fill="#1D4ED8">Scotland</text>
            <text x="192" y="184" text-anchor="middle" fill="#B45309">England</text>
            <text x="137" y="205" text-anchor="middle" fill="#0F766E">Wales</text>
            <text x="84" y="96" text-anchor="middle" fill="#6D28D9">Northern Ireland</text>
          </g>
          <g font-size="11" fill="#0F172A">
            <text x="176" y="96">Edinburgh</text>
            <text x="212" y="250">London</text>
            <text x="112" y="232" text-anchor="end">Cardiff</text>
            <text x="110" y="156">Belfast</text>
          </g>
          <line x1="204" y1="222" x2="218" y2="240" stroke="#64748B"/>
          <line x1="146" y1="215" x2="114" y2="228" stroke="#64748B"/>
          <line x1="102" y1="128" x2="114" y2="146" stroke="#64748B"/>
          <rect x="262" y="4" width="134" height="262" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="329" y="28" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">8-point compass</text>
          <g stroke="#2563EB" stroke-width="1.6">
            <line x1="329" y1="72" x2="329" y2="168"/><line x1="281" y1="120" x2="377" y2="120"/>
            <line x1="297" y1="88" x2="361" y2="152" stroke-width="1"/><line x1="361" y1="88" x2="297" y2="152" stroke-width="1"/>
          </g>
          <polygon points="329,66 335,82 323,82" fill="#2563EB"/>
          <g font-size="12" font-weight="700" fill="#1D4ED8" text-anchor="middle">
            <text x="329" y="60">N</text><text x="329" y="186">S</text><text x="387" y="124">E</text><text x="272" y="124">W</text>
          </g>
          <g font-size="11" font-weight="700" fill="#0F766E" text-anchor="middle">
            <text x="370" y="84">NE</text><text x="370" y="166">SE</text><text x="288" y="166">SW</text><text x="288" y="84">NW</text>
          </g>
          <circle cx="278" cy="226" r="4" fill="#DC2626"/>
          <text x="288" y="230" fill="#64748B" font-size="11">= a capital city</text>
          <text x="329" y="252" text-anchor="middle" fill="#64748B" font-size="11">North is up the map</text>
        </svg>
        """;

    public const string WaterCycleSimple = """
        <svg viewBox="0 0 400 230" class="diagram-svg" role="img" aria-label="The water cycle: evaporation from the sea, condensation into a cloud, precipitation as rain and collection in a river">
          <rect x="0" y="0" width="400" height="214" rx="8" fill="#DBEAFE" opacity="0.5"/>
          <rect x="0" y="172" width="200" height="42" fill="#2563EB" opacity="0.45"/>
          <path d="M 176 214 L 216 152 L 300 84 L 400 132 L 400 214 Z" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <path d="M 298 92 Q 286 126 256 140 T 204 180" fill="none" stroke="#2563EB" stroke-width="4" stroke-linecap="round" opacity="0.8"/>
          <circle cx="46" cy="42" r="18" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
          <g stroke="#D97706" stroke-width="2.5" stroke-linecap="round">
            <line x1="46" y1="16" x2="46" y2="10"/><line x1="46" y1="68" x2="46" y2="74"/><line x1="20" y1="42" x2="14" y2="42"/><line x1="72" y1="42" x2="78" y2="42"/>
            <line x1="28" y1="24" x2="23" y2="19"/><line x1="64" y1="24" x2="69" y2="19"/><line x1="28" y1="60" x2="23" y2="65"/><line x1="64" y1="60" x2="69" y2="65"/>
          </g>
          <g fill="none" stroke="#2563EB" stroke-width="2" stroke-dasharray="5 4" stroke-linecap="round">
            <path d="M 100 166 q 8 -12 0 -24 q -8 -12 0 -24 q 8 -12 0 -24 M 94 102 L 100 92 L 106 102"/>
            <path d="M 136 166 q 8 -12 0 -24 q -8 -12 0 -24 q 8 -12 0 -24 M 130 102 L 136 92 L 142 102"/>
          </g>
          <ellipse cx="274" cy="46" rx="24" ry="15" fill="#FFFFFF" stroke="#64748B"/>
          <ellipse cx="326" cy="46" rx="24" ry="15" fill="#FFFFFF" stroke="#64748B"/>
          <ellipse cx="300" cy="38" rx="30" ry="18" fill="#FFFFFF" stroke="#64748B"/>
          <ellipse cx="300" cy="50" rx="34" ry="14" fill="#FFFFFF" stroke="#64748B"/>
          <g stroke="#2563EB" stroke-width="2.5" stroke-linecap="round">
            <line x1="286" y1="70" x2="282" y2="80"/><line x1="300" y1="72" x2="296" y2="82"/><line x1="314" y1="70" x2="310" y2="80"/><line x1="328" y1="74" x2="324" y2="84"/>
          </g>
          <g font-size="11" font-weight="700">
            <text x="150" y="126" fill="#1D4ED8">1 Evaporation</text>
            <text x="244" y="28" text-anchor="end" fill="#0F172A">2 Condensation</text>
            <text x="394" y="112" text-anchor="end" fill="#1D4ED8">3 Precipitation</text>
            <text x="262" y="166" fill="#047857">4 Collection</text>
            <text x="50" y="200" text-anchor="middle" fill="#1D4ED8" font-size="12">Sea</text>
          </g>
          <text x="200" y="227" text-anchor="middle" fill="#64748B" font-size="11">The same water goes round and round.</text>
        </svg>
        """;

    public const string StoneAgeToRomansTimeline = """
        <svg viewBox="0 0 400 160" class="diagram-svg" role="img" aria-label="Timeline of Britain: Stone Age, Bronze Age, Iron Age, then the Romans">
          <path d="M 60 18 L 338 18 M 330 12 L 340 18 L 330 24" fill="none" stroke="#64748B" stroke-width="1.6"/>
          <text x="6" y="22" fill="#64748B" font-size="12" font-weight="700">Oldest</text>
          <text x="394" y="22" text-anchor="end" fill="#64748B" font-size="12" font-weight="700">Newest</text>
          <g text-anchor="middle" font-size="11" fill="#0F172A">
            <rect x="6" y="34" width="94" height="108" rx="6" fill="#E2E8F0" stroke="#64748B" stroke-width="1.5"/>
            <text x="53" y="54" font-size="13" font-weight="700">Stone Age</text>
            <text x="53" y="74">the longest</text><text x="53" y="89">age of all</text>
            <text x="53" y="112" font-weight="700">stone tools</text><text x="53" y="127" font-weight="700">first farms</text>
            <rect x="104" y="34" width="94" height="108" rx="6" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
            <text x="151" y="54" font-size="13" font-weight="700" fill="#B45309">Bronze Age</text>
            <text x="151" y="74">about 4,500</text><text x="151" y="89">years ago</text>
            <text x="151" y="112" font-weight="700">first metal</text><text x="151" y="127" font-weight="700">bronze axes</text>
            <rect x="202" y="34" width="94" height="108" rx="6" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
            <text x="249" y="54" font-size="13" font-weight="700" fill="#1D4ED8">Iron Age</text>
            <text x="249" y="74">about 2,800</text><text x="249" y="89">years ago</text>
            <text x="249" y="112" font-weight="700">iron tools</text><text x="249" y="127" font-weight="700">hill forts</text>
            <rect x="300" y="34" width="94" height="108" rx="6" fill="#FEE2E2" stroke="#DC2626" stroke-width="1.5"/>
            <text x="347" y="54" font-size="13" font-weight="700" fill="#DC2626">Romans</text>
            <text x="347" y="74">about 2,000</text><text x="347" y="89">years ago</text>
            <text x="347" y="112" font-weight="700">straight roads</text><text x="347" y="127" font-weight="700">towns, baths</text>
          </g>
        </svg>
        """;

    public const string RobotProgram = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A robot on a grid follows a program of four steps to reach a star: forward, forward, turn right, forward">
          <g stroke="#CBD5E1">
            <rect x="14" y="10" width="36" height="36" fill="#DBEAFE"/><rect x="50" y="10" width="36" height="36" fill="#FFFFFF"/><rect x="86" y="10" width="36" height="36" fill="#DBEAFE"/>
            <rect x="14" y="46" width="36" height="36" fill="#FFFFFF"/><rect x="50" y="46" width="36" height="36" fill="#DBEAFE"/><rect x="86" y="46" width="36" height="36" fill="#FFFFFF"/>
            <rect x="14" y="82" width="36" height="36" fill="#DBEAFE"/><rect x="50" y="82" width="36" height="36" fill="#FFFFFF"/><rect x="86" y="82" width="36" height="36" fill="#DBEAFE"/>
          </g>
          <path d="M 32 100 L 32 28 L 60 28" fill="none" stroke="#0D9488" stroke-width="3" stroke-dasharray="5 4" stroke-linecap="round"/>
          <polygon points="68,15 71.5,23.1 80.4,24 73.7,29.9 75.6,38.5 68,34 60.4,38.5 62.3,29.9 55.6,24 64.5,23.1" fill="#D97706" stroke="#B45309"/>
          <rect x="20" y="91" width="24" height="21" rx="5" fill="#0D9488" stroke="#0F766E" stroke-width="1.5"/>
          <polygon points="32,83 26,92 38,92" fill="#0F766E"/>
          <circle cx="27" cy="99" r="2.4" fill="#FFFFFF"/><circle cx="37" cy="99" r="2.4" fill="#FFFFFF"/>
          <text x="262" y="24" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">The program (an algorithm)</text>
          <g font-size="12" fill="#0F172A">
            <rect x="150" y="34" width="224" height="26" rx="6" fill="#FFFFFF" stroke="#2563EB"/><text x="162" y="52">Step 1: forward 1 square</text>
            <rect x="150" y="64" width="224" height="26" rx="6" fill="#FFFFFF" stroke="#2563EB"/><text x="162" y="82">Step 2: forward 1 square</text>
            <rect x="150" y="94" width="224" height="26" rx="6" fill="#FFFFFF" stroke="#2563EB"/><text x="162" y="112">Step 3: turn right</text>
            <rect x="150" y="124" width="224" height="26" rx="6" fill="#FFFFFF" stroke="#2563EB"/><text x="162" y="142">Step 4: forward 1 square</text>
          </g>
          <rect x="14" y="162" width="372" height="28" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="181" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">The robot does the steps in order, one at a time.</text>
        </svg>
        """;
}
