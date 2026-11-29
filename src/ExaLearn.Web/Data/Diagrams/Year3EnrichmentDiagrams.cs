namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 enrichment lessons (story, prefixes, world map, celery experiment).
/// Each is the picture shown when the lesson's working model (wwwroot/js/models/y3-enrichment.js) is unavailable.
/// </summary>
public static class Year3EnrichmentDiagrams
{
    /// <summary>The story map of The Clockmaker’s Lighthouse: beginning, problem, solution and ending in order.</summary>
    public const string StoryMap = """
        <svg viewBox="0 0 400 140" class="diagram-svg" role="img" aria-label="Story map: beginning, problem, solution and ending of The Clockmaker’s Lighthouse">
          <rect x="8" y="6" width="84" height="28" rx="5" fill="#DBEAFE" stroke="#2563EB">
          </rect>
          <text x="50" y="24" text-anchor="middle" font-size="12" font-weight="700" fill="#1D4ED8">Beginning</text>
          <rect x="96" y="6" width="296" height="28" rx="5" fill="#DBEAFE" stroke="#2563EB">
          </rect>
          <text x="244" y="24" text-anchor="middle" font-size="11" fill="#0F172A">Clockmaker Thomas looks after the lighthouse.</text>
          <rect x="8" y="39" width="84" height="28" rx="5" fill="#FEF3C7" stroke="#D97706">
          </rect>
          <text x="50" y="57" text-anchor="middle" font-size="12" font-weight="700" fill="#B45309">Problem</text>
          <rect x="96" y="39" width="296" height="28" rx="5" fill="#FEF3C7" stroke="#D97706">
          </rect>
          <text x="244" y="57" text-anchor="middle" font-size="11" fill="#0F172A">A storm snaps the gear and the light stops.</text>
          <rect x="8" y="72" width="84" height="28" rx="5" fill="#CCFBF1" stroke="#0D9488">
          </rect>
          <text x="50" y="90" text-anchor="middle" font-size="12" font-weight="700" fill="#0F766E">Solution</text>
          <rect x="96" y="72" width="296" height="28" rx="5" fill="#CCFBF1" stroke="#0D9488">
          </rect>
          <text x="244" y="90" text-anchor="middle" font-size="11" fill="#0F172A">Thomas mends it with a spare cog.</text>
          <rect x="8" y="105" width="84" height="28" rx="5" fill="#EDE9FE" stroke="#7C3AED">
          </rect>
          <text x="50" y="123" text-anchor="middle" font-size="12" font-weight="700" fill="#6D28D9">Ending</text>
          <rect x="96" y="105" width="296" height="28" rx="5" fill="#EDE9FE" stroke="#7C3AED">
          </rect>
          <text x="244" y="123" text-anchor="middle" font-size="11" fill="#0F172A">The light shines and the boat gets home safe.</text>
        </svg>
        """;

    /// <summary>A prefix joined to a root word: mis + spell = misspell.</summary>
    public const string PrefixMachine = """
        <svg viewBox="0 0 400 252" class="diagram-svg" role="img" aria-label="Prefix machine: mis plus spell makes misspell">
          <text x="14" y="15" font-size="11.5" font-weight="700" fill="#64748B">1. Pick a prefix</text>
          <text x="14" y="81" font-size="11.5" font-weight="700" fill="#64748B">2. Pick a root word</text>
          <g>
          <rect x="14" y="22" width="86" height="42" rx="8" fill="#DBEAFE" stroke="#2563EB" stroke-width="1">
          </rect>
          <text x="57" y="41" text-anchor="middle" font-size="16" font-weight="700" fill="#1D4ED8">un-</text>
          <text x="57" y="57" text-anchor="middle" font-size="11" fill="#1D4ED8">not or undo</text>
          </g>
          <g>
          <rect x="108" y="22" width="86" height="42" rx="8" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1">
          </rect>
          <text x="151" y="41" text-anchor="middle" font-size="16" font-weight="700" fill="#6D28D9">dis-</text>
          <text x="151" y="57" text-anchor="middle" font-size="11" fill="#6D28D9">not</text>
          </g>
          <g>
          <rect x="202" y="22" width="86" height="42" rx="8" fill="#FEF3C7" stroke="#0F172A" stroke-width="2.5">
          </rect>
          <text x="245" y="41" text-anchor="middle" font-size="16" font-weight="700" fill="#B45309">mis-</text>
          <text x="245" y="57" text-anchor="middle" font-size="11" fill="#B45309">wrongly</text>
          </g>
          <g>
          <rect x="296" y="22" width="86" height="42" rx="8" fill="#CCFBF1" stroke="#0D9488" stroke-width="1">
          </rect>
          <text x="339" y="41" text-anchor="middle" font-size="16" font-weight="700" fill="#0F766E">re-</text>
          <text x="339" y="57" text-anchor="middle" font-size="11" fill="#0F766E">again</text>
          </g>
          <g>
          <rect x="14" y="88" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="57" y="105" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">happy</text>
          </g>
          <g>
          <rect x="108" y="88" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="151" y="105" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">fair</text>
          </g>
          <g>
          <rect x="202" y="88" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="245" y="105" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">pack</text>
          </g>
          <g>
          <rect x="296" y="88" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="339" y="105" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">agree</text>
          </g>
          <g>
          <rect x="14" y="119" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="57" y="136" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">appear</text>
          </g>
          <g>
          <rect x="108" y="119" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="151" y="136" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">obey</text>
          </g>
          <g>
          <rect x="202" y="119" width="86" height="26" rx="6" fill="#ECFDF5" stroke="#0F172A" stroke-width="2.5">
          </rect>
          <text x="245" y="136" text-anchor="middle" font-size="12" font-weight="700" fill="#0F172A">spell</text>
          </g>
          <g>
          <rect x="296" y="119" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="339" y="136" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">behave</text>
          </g>
          <g>
          <rect x="14" y="150" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="57" y="167" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">understand</text>
          </g>
          <g>
          <rect x="108" y="150" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="151" y="167" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">build</text>
          </g>
          <g>
          <rect x="202" y="150" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="245" y="167" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">write</text>
          </g>
          <g>
          <rect x="296" y="150" width="86" height="26" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1">
          </rect>
          <text x="339" y="167" text-anchor="middle" font-size="12" font-weight="400" fill="#0F172A">fill</text>
          </g>
          <rect x="14" y="186" width="372" height="58" rx="8" fill="#ECFDF5" stroke="#059669">
          </rect>
          <text x="200" y="211" text-anchor="middle" font-size="17" font-weight="700" fill="#047857">mis + spell = misspell</text>
          <text x="200" y="232" text-anchor="middle" font-size="12" fill="#047857">It means: spell a word wrongly. Keep both letters: ss.</text>
        </svg>
        """;

    /// <summary>The seven continents, the five oceans and the Alps on a flat map of the world.</summary>
    public const string WorldMap = """
        <svg viewBox="0 0 400 224" class="diagram-svg" role="img" aria-label="Map of the world with seven continents, five oceans and the Alps named">
          <rect x="1" y="1" width="398" height="222" rx="8" fill="#DBEAFE" stroke="#CBD5E1">
          </rect>
          <g>
          <polygon points="13.3,34 26.7,27.9 66.7,29.1 94.4,25.4 113.3,25.4 128.9,41.3 138.9,51 126.7,60.8 115.6,71.8 110,84 100,77.9 92.2,82.8 94.4,92.5 107.8,103.5 113.3,104.7 102.2,97.4 83.3,90.1 75.6,77.9 62.2,65.7 61.1,54.7 50,43.7 31.1,43.7 16.7,41.3" fill="#CCFBF1" stroke="#0D9488" stroke-width="1" stroke-linejoin="round">
          </polygon>
          <polygon points="150,41.3 175.6,29.1 177.8,15.7 138.9,13.2 120,19.3 138.9,31.5" fill="#CCFBF1" stroke="#0D9488" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="113.3,104.7 131.1,102.3 144.4,114.5 161.1,121.8 156.7,136.4 146.7,147.4 135.6,160.8 126.7,170.6 124.4,180.4 117.8,175.5 120,157.2 122.2,136.4 111.1,120.6" fill="#ECFDF5" stroke="#059669" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="193.3,71.8 211.1,69.3 222.2,75.4 236.7,76.7 242.2,90.1 247.8,101.1 256.7,101.1 246.7,116.9 244.4,132.8 238.9,143.8 231.1,154.7 221.1,156 214.4,136.4 213.3,120.6 210,109.6 194.4,108.4 186.7,105.9 181.1,96.2 182.2,87.6 188.9,77.9" fill="#FEF3C7" stroke="#D97706" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="266.7,30.3 283.3,25.4 316.7,20.5 355.6,25.4 388.9,30.3 400,34 391.1,40.1 377.8,49.8 357.8,48.6 355.6,58.4 344.4,63.2 335.6,68.1 335.6,77.9 327.8,87.6 320,90.1 320,101.1 314.4,112 308.9,104.7 306.7,93.7 300,87.6 288.9,97.4 285.6,104.7 280,90.1 273.3,84 263.3,82.8 265.6,87.6 257.8,95 248.9,99.8 243.3,90.1 237.8,80.3 240,70.6 231.1,69.3 231.1,64.5 244.4,64.5 244.4,58.4 255.6,58.4 266.7,53.5" fill="#FEE2E2" stroke="#DC2626" stroke-width="1" stroke-linejoin="round">
          </polygon>
          <polygon points="344.4,75.4 356.7,70.6 357.8,60.8 354.4,65.7 347.8,71.8" fill="#FEE2E2" stroke="#DC2626" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="188.9,70.6 190,62 197.8,60.8 195.6,55.9 202.2,52.3 208.9,48.6 211.1,43.7 205.6,41.3 213.3,34 227.8,27.9 244.4,31.5 266.7,30.3 266.7,53.5 255.6,58.4 244.4,58.4 244.4,64.5 231.1,64.5 225.6,70.6 220,65.7 213.3,68.1 208.9,60.8 203.3,62 198.9,69.3" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-linejoin="round">
          </polygon>
          <polygon points="194.4,53.5 201.1,52.3 200,48.6 197.8,43.7 193.3,44.9 195.6,48.6" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="326.7,141.3 335.6,135.2 345.6,129.1 352.2,129.1 357.8,127.9 362.2,137.7 370,147.4 366.7,159.6 355.6,160.8 350,156 338.9,154.7 327.8,156" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-linejoin="round">
          </polygon>
          <polygon points="392.2,157.2 397.8,160.8 388.9,170.6 385.6,169.4" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-linejoin="round">
          </polygon>
          <polygon points="346.7,116.9 356.7,118.1 366.7,123 362.2,125.5 353.3,124.2" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <polygon points="0,209.6 33.3,207.2 88.9,202.3 133.3,192.6 138.9,202.3 188.9,199.9 244.4,196.2 300,195 355.6,195 388.9,201.1 400,209.6 400,217 0,217" fill="#FFFFFF" stroke="#64748B" stroke-width="1" stroke-linejoin="round">
          </polygon>
          </g>
          <g>
          <circle cx="44.4" cy="112" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="44.4" y="117" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          <circle cx="377.8" cy="84" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="377.8" y="89" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          </g>
          <g>
          <circle cx="175.6" cy="136.4" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="175.6" y="141.4" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          </g>
          <g>
          <circle cx="286.7" cy="145" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="286.7" y="150" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          </g>
          <g>
          <circle cx="222.2" cy="184" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="222.2" y="189" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          </g>
          <g>
          <circle cx="205.6" cy="19.3" r="13" fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
          </circle>
          <text x="205.6" y="24.3" text-anchor="middle" font-size="15" font-weight="700" fill="#1D4ED8">≈</text>
          </g>
          <g>
          <rect x="199.1" y="44.4" width="24" height="24" fill="#FFFFFF" fill-opacity="0.01">
          </rect>
          <polygon points="202.1,64.4 209.1,50.4 213.1,56.4 216.1,52.4 221.1,64.4" fill="#FFFFFF" stroke="#6D28D9" stroke-width="1.3" stroke-linejoin="round">
          </polygon>
          </g>
          <circle cx="197.8" cy="48.6" r="2.6" fill="#DC2626" pointer-events="none">
          </circle>
          <text x="191.1" y="52.6" text-anchor="end" font-size="11" font-weight="700" fill="#DC2626" pointer-events="none">UK</text>
          <text x="86.7" y="62.4" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">North America</text>
          <text x="135.6" y="135.6" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">South America</text>
          <text x="222.2" y="111.2" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Africa</text>
          <text x="305.6" y="61.1" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Asia</text>
          <text x="237.8" y="50.2" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Europe</text>
          <text x="348.9" y="149" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Oceania</text>
          <text x="200" y="213.6" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Antarctica</text>
          <text x="44.4" y="137" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Pacific Ocean</text>
          <text x="373.8" y="109" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Pacific</text>
          <text x="175.6" y="161.4" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Atlantic Ocean</text>
          <text x="286.7" y="170" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Indian Ocean</text>
          <text x="282.2" y="188" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Southern Ocean</text>
          <text x="257.6" y="23.3" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">Arctic Ocean</text>
          <text x="215.1" y="76.4" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A" stroke="#FFFFFF" stroke-width="3" paint-order="stroke" pointer-events="none">The Alps</text>
        </svg>
        """;

    /// <summary>Two celery sticks in coloured water after three hours, one with leaves and one without.</summary>
    public const string CeleryLab = """
        <svg viewBox="0 0 400 262" class="diagram-svg" role="img" aria-label="Two celery sticks in blue water after 3 hours: 9 cm with leaves, 3 cm with no leaves">
          <text x="12" y="20" font-size="13" font-weight="700" fill="#0F172A">Time: 3 hours</text>
          <text x="200" y="14" text-anchor="middle" font-size="11" fill="#64748B">Inside a cut stem</text>
          <path d="M174 24 Q200 70 226 24 Q200 44 174 24 Z" fill="#ECFDF5" stroke="#059669">
          </path>
          <circle cx="186" cy="38" r="2.6" fill="#2563EB">
          </circle>
          <circle cx="193" cy="43" r="2.6" fill="#2563EB">
          </circle>
          <circle cx="200" cy="45" r="2.6" fill="#2563EB">
          </circle>
          <circle cx="207" cy="43" r="2.6" fill="#2563EB">
          </circle>
          <circle cx="214" cy="38" r="2.6" fill="#2563EB">
          </circle>
          <line x1="200" y1="222" x2="200" y2="78" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="200" y="238" text-anchor="middle" font-size="11" fill="#64748B">cm</text>
          <line x1="194" y1="222" x2="206" y2="222" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="226" font-size="11" fill="#64748B">0</text>
          <line x1="194" y1="198" x2="206" y2="198" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="202" font-size="11" fill="#64748B">3</text>
          <line x1="194" y1="174" x2="206" y2="174" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="178" font-size="11" fill="#64748B">6</text>
          <line x1="194" y1="150" x2="206" y2="150" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="154" font-size="11" fill="#64748B">9</text>
          <line x1="194" y1="126" x2="206" y2="126" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="130" font-size="11" fill="#64748B">12</text>
          <line x1="194" y1="102" x2="206" y2="102" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="106" font-size="11" fill="#64748B">15</text>
          <line x1="194" y1="78" x2="206" y2="78" stroke="#64748B" stroke-width="1.5">
          </line>
          <text x="212" y="82" font-size="11" fill="#64748B">18</text>
          <ellipse cx="78" cy="62" rx="11" ry="20" transform="rotate(-35 78 62)" fill="#ECFDF5" stroke="#059669" stroke-width="1">
          </ellipse>
          <ellipse cx="100" cy="52" rx="11" ry="20" transform="rotate(0 100 52)" fill="#ECFDF5" stroke="#059669" stroke-width="1">
          </ellipse>
          <ellipse cx="122" cy="62" rx="11" ry="20" transform="rotate(35 122 62)" fill="#ECFDF5" stroke="#059669" stroke-width="1">
          </ellipse>
          <rect x="66" y="190" width="68" height="38" fill="#DBEAFE" stroke="none">
          </rect>
          <rect x="87" y="78" width="26" height="144" rx="3" fill="#ECFDF5" stroke="#059669">
          </rect>
          <line x1="93" y1="222" x2="93" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="100" y1="222" x2="100" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="107" y1="222" x2="107" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="93" y1="222" x2="93" y2="150" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <line x1="100" y1="222" x2="100" y2="150" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <line x1="107" y1="222" x2="107" y2="150" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <path d="M66 176 V228 H134 V176" fill="none" stroke="#64748B" stroke-width="2">
          </path>
          <text x="122" y="154" text-anchor="start" font-size="12" font-weight="700" fill="#0F172A">9 cm</text>
          <text x="100" y="250" text-anchor="middle" font-size="12" font-weight="700" fill="#0F172A">With leaves</text>
          <rect x="266" y="190" width="68" height="38" fill="#DBEAFE" stroke="none">
          </rect>
          <rect x="287" y="78" width="26" height="144" rx="3" fill="#ECFDF5" stroke="#059669">
          </rect>
          <line x1="293" y1="222" x2="293" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="300" y1="222" x2="300" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="307" y1="222" x2="307" y2="78" stroke="#CBD5E1" stroke-width="2">
          </line>
          <line x1="293" y1="222" x2="293" y2="198" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <line x1="300" y1="222" x2="300" y2="198" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <line x1="307" y1="222" x2="307" y2="198" stroke="#2563EB" stroke-width="3" stroke-linecap="round">
          </line>
          <path d="M266 176 V228 H334 V176" fill="none" stroke="#64748B" stroke-width="2">
          </path>
          <text x="278" y="202" text-anchor="end" font-size="12" font-weight="700" fill="#0F172A">3 cm</text>
          <text x="300" y="250" text-anchor="middle" font-size="12" font-weight="700" fill="#0F172A">No leaves</text>
        </svg>
        """;
}
