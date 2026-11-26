namespace ExaLearn.Web.Data;

/// <summary>
/// Academic SVG diagram library covering Maths, Science, Geography, English, History, Computing, and CAT4 IQ visual tasks.
/// </summary>
public static class DiagramLibrary
{
    public const string PlaceValueGrid = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Place value grid">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Place Value Chart: Partitioning 4,372</text>
          <g text-anchor="middle" font-size="11" font-weight="700">
            <rect x="28" y="38" width="84" height="32" fill="#DBEAFE" stroke="#2563EB"/><text x="70" y="59" fill="#1D4ED8">Thousands</text>
            <rect x="112" y="38" width="84" height="32" fill="#CCFBF1" stroke="#0D9488"/><text x="154" y="59" fill="#0F766E">Hundreds</text>
            <rect x="196" y="38" width="84" height="32" fill="#FEF3C7" stroke="#D97706"/><text x="238" y="59" fill="#B45309">Tens</text>
            <rect x="280" y="38" width="84" height="32" fill="#EDE9FE" stroke="#7C3AED"/><text x="322" y="59" fill="#6D28D9">Ones</text>
            <rect x="28" y="70" width="84" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="70" y="99" fill="#0F172A" font-size="18">4</text>
            <rect x="112" y="70" width="84" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="154" y="99" fill="#0F172A" font-size="18">3</text>
            <rect x="196" y="70" width="84" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="238" y="99" fill="#0F172A" font-size="18">7</text>
            <rect x="280" y="70" width="84" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="322" y="99" fill="#0F172A" font-size="18">2</text>
            <text x="70" y="132" fill="#1D4ED8" font-size="10">4,000</text>
            <text x="154" y="132" fill="#0F766E" font-size="10">300</text>
            <text x="238" y="132" fill="#B45309" font-size="10">70</text>
            <text x="322" y="132" fill="#6D28D9" font-size="10">2</text>
          </g>
          <rect x="44" y="144" width="312" height="28" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="162" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">4,372 = 4,000 + 300 + 70 + 2  (Each column left is ×10)</text>
        </svg>
        """;

    public const string NumberLineRounding = """
        <svg viewBox="0 0 400 175" class="diagram-svg" role="img" aria-label="Number line showing midpoint rounding">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Rounding to the Nearest 100 Using the Midpoint</text>
          <line x1="36" y1="96" x2="364" y2="96" stroke="#0F172A" stroke-width="2"/>
          <line x1="56" y1="84" x2="56" y2="108" stroke="#0F172A" stroke-width="2"/>
          <line x1="200" y1="84" x2="200" y2="108" stroke="#D97706" stroke-width="2" stroke-dasharray="3 2"/>
          <line x1="344" y1="84" x2="344" y2="108" stroke="#0F172A" stroke-width="2"/>
          <text x="56" y="126" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">300</text>
          <text x="200" y="126" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">350 (Midpoint)</text>
          <text x="344" y="126" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">400</text>
          <circle cx="246" cy="96" r="6" fill="#2563EB"/>
          <text x="246" y="74" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">366</text>
          <path d="M 252 84 Q 298 56 340 82" fill="none" stroke="#059669" stroke-width="2"/>
          <text x="298" y="56" text-anchor="middle" fill="#059669" font-size="10" font-weight="700">Rounds UP → 400</text>
          <text x="128" y="156" text-anchor="middle" fill="#64748B" font-size="10">0–4 tens: Round down</text>
          <text x="274" y="156" text-anchor="middle" fill="#047857" font-size="10" font-weight="600">5–9 tens: Round up</text>
        </svg>
        """;

    public const string ColumnArithmetic = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Column addition with regrouping">
          <rect x="30" y="18" width="160" height="154" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="110" y="38" text-anchor="middle" fill="#1D4ED8" font-size="10.5" font-weight="700">Column Addition</text>
          <g font-family="monospace" font-size="16" font-weight="700" text-anchor="end">
            <text x="148" y="68" fill="#0F172A">  3 6 8</text>
            <text x="148" y="94" fill="#0F172A">+ 2 5 7</text>
            <line x1="56" y1="104" x2="156" y2="104" stroke="#0F172A" stroke-width="2"/>
            <text x="148" y="128" fill="#059669">  6 2 5</text>
            <text x="128" y="146" fill="#DC2626" font-size="11">1  1</text>
          </g>
          <text x="110" y="162" text-anchor="middle" fill="#64748B" font-size="9.5">Carry 1 ten &amp; 1 hundred</text>
          <rect x="210" y="18" width="162" height="154" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="291" y="38" text-anchor="middle" fill="#7C3AED" font-size="10.5" font-weight="700">Partition Check</text>
          <text x="224" y="68" fill="#334155" font-size="10.5">300 + 200 = 500</text>
          <text x="224" y="90" fill="#334155" font-size="10.5"> 60 +  50 = 110</text>
          <text x="224" y="112" fill="#334155" font-size="10.5">  8 +   7 =  15</text>
          <line x1="224" y1="124" x2="352" y2="124" stroke="#CBD5E1" stroke-width="1.5"/>
          <text x="224" y="146" fill="#059669" font-size="11.5" font-weight="700">Total = 625 ✓</text>
        </svg>
        """;

    public const string MultiplicationArray = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Area model for multiplication">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Area / Grid Model: 24 × 6 = (20 × 6) + (4 × 6)</text>
          <rect x="76" y="48" width="180" height="76" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.6"/>
          <rect x="256" y="48" width="76" height="76" rx="4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.6"/>
          <text x="166" y="40" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">20</text>
          <text x="294" y="40" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">4</text>
          <text x="60" y="90" text-anchor="end" fill="#0F172A" font-size="12" font-weight="700">6</text>
          <text x="166" y="90" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">20 × 6 = 120</text>
          <text x="294" y="90" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">4×6 = 24</text>
          <rect x="92" y="140" width="216" height="30" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="159" text-anchor="middle" fill="#047857" font-size="11.5" font-weight="700">120 + 24 = 144</text>
        </svg>
        """;

    public const string FractionBarModel = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Equivalent fraction bar model">
          <text x="20" y="26" fill="#0F172A" font-size="11" font-weight="700">1/2  =  2/4  =  4/8  (Same proportion of the whole)</text>
          <rect x="20" y="38" width="170" height="32" rx="4" fill="#2563EB"/>
          <rect x="190" y="38" width="170" height="32" rx="4" fill="#F1F5F9" stroke="#CBD5E1"/>
          <text x="105" y="58" text-anchor="middle" fill="#FFFFFF" font-size="11" font-weight="700">1/2</text>
          <text x="275" y="58" text-anchor="middle" fill="#64748B" font-size="11">1/2</text>
          <rect x="20" y="84" width="85" height="32" rx="3" fill="#0D9488" stroke="#FFFFFF"/>
          <rect x="105" y="84" width="85" height="32" rx="3" fill="#0D9488" stroke="#FFFFFF"/>
          <rect x="190" y="84" width="85" height="32" rx="3" fill="#F1F5F9" stroke="#CBD5E1"/>
          <rect x="275" y="84" width="85" height="32" rx="3" fill="#F1F5F9" stroke="#CBD5E1"/>
          <text x="62" y="104" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">1/4</text>
          <text x="147" y="104" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">1/4</text>
          <rect x="20" y="130" width="42.5" height="32" rx="2" fill="#7C3AED" stroke="#FFFFFF"/>
          <rect x="62.5" y="130" width="42.5" height="32" rx="2" fill="#7C3AED" stroke="#FFFFFF"/>
          <rect x="105" y="130" width="42.5" height="32" rx="2" fill="#7C3AED" stroke="#FFFFFF"/>
          <rect x="147.5" y="130" width="42.5" height="32" rx="2" fill="#7C3AED" stroke="#FFFFFF"/>
          <rect x="190" y="130" width="170" height="32" rx="2" fill="#F1F5F9" stroke="#CBD5E1"/>
          <text x="105" y="150" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">4/8 shaded</text>
          <line x1="190" y1="32" x2="190" y2="170" stroke="#DC2626" stroke-width="1.6" stroke-dasharray="4 3"/>
          <text x="196" y="176" fill="#DC2626" font-size="9.5" font-weight="700">Exact equivalence line (0.5)</text>
        </svg>
        """;

    public const string RatioBarModel = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Ratio bar model sharing">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Sharing £45 in the Ratio 2 : 3  (5 Equal Parts)</text>
          <text x="26" y="64" fill="#1D4ED8" font-size="11" font-weight="700">Part A (2)</text>
          <rect x="100" y="44" width="76" height="32" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="180" y="44" width="76" height="32" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="138" y="64" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">£9</text>
          <text x="218" y="64" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">£9</text>
          <text x="272" y="64" fill="#0F172A" font-size="11" font-weight="700">= £18</text>
          <text x="26" y="114" fill="#0F766E" font-size="11" font-weight="700">Part B (3)</text>
          <rect x="100" y="94" width="76" height="32" rx="4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <rect x="180" y="94" width="76" height="32" rx="4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <rect x="260" y="94" width="76" height="32" rx="4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <text x="138" y="114" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">£9</text>
          <text x="218" y="114" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">£9</text>
          <text x="298" y="114" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">£9</text>
          <text x="348" y="114" fill="#0F172A" font-size="11" font-weight="700">= £27</text>
          <rect x="52" y="142" width="296" height="28" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="160" text-anchor="middle" fill="#047857" font-size="10.5" font-weight="700">1 part = £45 ÷ (2 + 3) = £9   →   Check: £18 + £27 = £45 ✓</text>
        </svg>
        """;

    public const string AreaPerimeter = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Area and perimeter rectangle diagram">
          <rect x="70" y="42" width="180" height="96" rx="3" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <line x1="115" y1="42" x2="115" y2="138" stroke="#93C5FD" stroke-dasharray="3 3"/>
          <line x1="160" y1="42" x2="160" y2="138" stroke="#93C5FD" stroke-dasharray="3 3"/>
          <line x1="205" y1="42" x2="205" y2="138" stroke="#93C5FD" stroke-dasharray="3 3"/>
          <line x1="70" y1="74" x2="250" y2="74" stroke="#93C5FD" stroke-dasharray="3 3"/>
          <line x1="70" y1="106" x2="250" y2="106" stroke="#93C5FD" stroke-dasharray="3 3"/>
          <text x="160" y="33" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Length = 8 cm</text>
          <text x="58" y="94" text-anchor="end" fill="#0F172A" font-size="11" font-weight="700">5 cm</text>
          <text x="160" y="94" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="800">Area = 40 cm²</text>
          <rect x="268" y="44" width="118" height="92" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="278" y="66" fill="#1D4ED8" font-size="10.5" font-weight="700">Area (Inside)</text>
          <text x="278" y="82" fill="#334155" font-size="10">8 × 5 = 40 cm²</text>
          <text x="278" y="108" fill="#059669" font-size="10.5" font-weight="700">Perimeter (Edge)</text>
          <text x="278" y="124" fill="#334155" font-size="10">2(8 + 5) = 26 cm</text>
        </svg>
        """;

    public const string AnglesParallel = """
        <svg viewBox="0 0 400 195" class="diagram-svg" role="img" aria-label="Angles on parallel lines">
          <line x1="40" y1="62" x2="330" y2="62" stroke="#0F172A" stroke-width="2"/>
          <line x1="40" y1="138" x2="330" y2="138" stroke="#0F172A" stroke-width="2"/>
          <polygon points="300,57 310,62 300,67" fill="#0F172A"/>
          <polygon points="300,133 310,138 300,143" fill="#0F172A"/>
          <line x1="125" y1="22" x2="235" y2="176" stroke="#2563EB" stroke-width="2.2"/>
          <path d="M 154 62 A 20 20 0 0 1 165 78" fill="none" stroke="#DC2626" stroke-width="2.5"/>
          <text x="174" y="79" fill="#DC2626" font-size="11" font-weight="700">a = 65°</text>
          <path d="M 196 138 A 20 20 0 0 1 185 122" fill="none" stroke="#DC2626" stroke-width="2.5"/>
          <text x="130" y="131" fill="#DC2626" font-size="11" font-weight="700">b = 65°</text>
          <text x="218" y="131" fill="#059669" font-size="11" font-weight="700">c = 115°</text>
          <rect x="256" y="76" width="134" height="50" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="266" y="95" fill="#DC2626" font-size="9.5" font-weight="700">Alternate (Z): a = b</text>
          <text x="266" y="112" fill="#059669" font-size="9.5" font-weight="700">Co-interior (C): a+c = 180°</text>
        </svg>
        """;

    public const string PythagorasSquares = """
        <svg viewBox="0 0 400 220" class="diagram-svg" role="img" aria-label="Pythagoras visual square proof">
          <rect x="64" y="84" width="60" height="60" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.6"/>
          <text x="94" y="111" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">a² = 36</text>
          <text x="94" y="125" text-anchor="middle" fill="#475569" font-size="9">6 × 6</text>
          <rect x="124" y="144" width="80" height="64" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.6"/>
          <text x="164" y="174" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">b² = 64</text>
          <text x="164" y="188" text-anchor="middle" fill="#475569" font-size="9">8 × 8</text>
          <polygon points="124,84 204,144 264,64 184,4" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.6"/>
          <text x="194" y="72" text-anchor="middle" fill="#6D28D9" font-size="12" font-weight="700">c² = 100</text>
          <text x="194" y="86" text-anchor="middle" fill="#475569" font-size="9">c = 10 cm</text>
          <polygon points="124,84 124,144 204,144" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <polyline points="124,132 136,132 136,144" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="115" y="118" text-anchor="end" fill="#0F172A" font-size="11" font-weight="700">a = 6</text>
          <text x="164" y="159" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">b = 8</text>
          <text x="174" y="110" text-anchor="middle" fill="#6D28D9" font-size="11" font-weight="700">c = ?</text>
          <rect x="274" y="146" width="114" height="60" rx="6" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="284" y="164" fill="#0F172A" font-size="10" font-weight="700">Area Balance</text>
          <text x="284" y="180" fill="#475569" font-size="10">36 + 64 = 100</text>
          <text x="284" y="195" fill="#059669" font-size="10" font-weight="700">c = √100 = 10 cm</text>
        </svg>
        """;

    public const string TrigRightTriangle = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Right triangle SOHCAHTOA">
          <polygon points="64,162 248,162 248,48" fill="#EFF6FF" stroke="#0F172A" stroke-width="2"/>
          <polyline points="234,162 234,148 248,148" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 102 162 A 38 38 0 0 0 96 142" fill="none" stroke="#DC2626" stroke-width="2"/>
          <text x="112" y="154" fill="#DC2626" font-size="11.5" font-weight="700">θ = 30°</text>
          <text x="148" y="96" fill="#6D28D9" font-size="11" font-weight="700" transform="rotate(-31 148 96)">Hypotenuse (H)</text>
          <text x="260" y="110" fill="#059669" font-size="11" font-weight="700">Opposite (O)</text>
          <text x="156" y="180" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">Adjacent (A)</text>
          <rect x="268" y="20" width="120" height="72" rx="6" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="278" y="39" fill="#059669" font-size="10" font-weight="700">sin θ = O / H</text>
          <text x="278" y="57" fill="#1D4ED8" font-size="10" font-weight="700">cos θ = A / H</text>
          <text x="278" y="75" fill="#6D28D9" font-size="10" font-weight="700">tan θ = O / A</text>
        </svg>
        """;

    public const string CircleTheorem = """
        <svg viewBox="0 0 400 205" class="diagram-svg" role="img" aria-label="Circle theorem angle at centre is twice circumference">
          <circle cx="150" cy="105" r="76" fill="#F8FAFC" stroke="#0F172A" stroke-width="2"/>
          <circle cx="150" cy="105" r="3.5" fill="#DC2626"/>
          <polyline points="86,146 150,29 214,146" fill="none" stroke="#2563EB" stroke-width="2"/>
          <polyline points="86,146 150,105 214,146" fill="none" stroke="#DC2626" stroke-width="2"/>
          <text x="150" y="64" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">x = 55°</text>
          <text x="150" y="132" text-anchor="middle" fill="#DC2626" font-size="11.5" font-weight="700">2x = 110°</text>
          <rect x="246" y="54" width="142" height="92" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="256" y="76" fill="#0F172A" font-size="10.5" font-weight="700">Circle Theorem 1</text>
          <text x="256" y="96" fill="#475569" font-size="9.5">Angle at the centre</text>
          <text x="256" y="111" fill="#475569" font-size="9.5">is TWICE the angle</text>
          <text x="256" y="126" fill="#475569" font-size="9.5">at the circumference.</text>
        </svg>
        """;

    public const string LinearGraph = """
        <svg viewBox="0 0 400 210" class="diagram-svg" role="img" aria-label="Coordinate graph showing y = 2x + 1">
          <line x1="60" y1="20" x2="60" y2="184" stroke="#94A3B8" stroke-width="1.5"/>
          <line x1="40" y1="164" x2="360" y2="164" stroke="#94A3B8" stroke-width="1.5"/>
          <line x1="60" y1="124" x2="350" y2="124" stroke="#E2E8F0" stroke-dasharray="3 3"/>
          <line x1="60" y1="84" x2="350" y2="84" stroke="#E2E8F0" stroke-dasharray="3 3"/>
          <line x1="60" y1="44" x2="350" y2="44" stroke="#E2E8F0" stroke-dasharray="3 3"/>
          <line x1="60" y1="144" x2="300" y2="24" stroke="#2563EB" stroke-width="2.5"/>
          <circle cx="60" cy="144" r="5" fill="#DC2626"/>
          <text x="68" y="152" fill="#DC2626" font-size="10" font-weight="700">y-intercept c = (0, 1)</text>
          <polyline points="140,104 220,104 220,64" fill="none" stroke="#059669" stroke-width="1.8" stroke-dasharray="4 2"/>
          <text x="180" y="118" text-anchor="middle" fill="#059669" font-size="10" font-weight="700">Run = +1</text>
          <text x="228" y="88" fill="#059669" font-size="10" font-weight="700">Rise = +2</text>
          <rect x="242" y="126" width="138" height="52" rx="6" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="252" y="144" fill="#0F172A" font-size="11" font-weight="700">y = 2x + 1</text>
          <text x="252" y="160" fill="#475569" font-size="9.5">Gradient m = Rise / Run = 2</text>
          <text x="252" y="172" fill="#475569" font-size="9.5">Intercept c = +1</text>
        </svg>
        """;

    public const string QuadraticCurve = """
        <svg viewBox="0 0 400 210" class="diagram-svg" role="img" aria-label="Quadratic parabola showing turning point and roots">
          <line x1="175" y1="15" x2="175" y2="195" stroke="#94A3B8" stroke-width="1.4"/>
          <line x1="35" y1="125" x2="365" y2="125" stroke="#94A3B8" stroke-width="1.4"/>
          <path d="M 75 25 Q 205 265 335 25" fill="none" stroke="#2563EB" stroke-width="2.5"/>
          <circle cx="136" cy="125" r="4.5" fill="#0D9488"/>
          <circle cx="274" cy="125" r="4.5" fill="#0D9488"/>
          <circle cx="205" cy="145" r="5" fill="#DC2626"/>
          <line x1="205" y1="22" x2="205" y2="190" stroke="#7C3AED" stroke-width="1.2" stroke-dasharray="4 3"/>
          <text x="118" y="114" fill="#0F766E" font-size="10" font-weight="700">Root (-1, 0)</text>
          <text x="278" y="114" fill="#0F766E" font-size="10" font-weight="700">Root (3, 0)</text>
          <text x="214" y="164" fill="#DC2626" font-size="10" font-weight="700">Turning Point (1, -4)</text>
          <text x="212" y="34" fill="#6D28D9" font-size="9.5" font-weight="600">Symmetry x = 1</text>
        </svg>
        """;

    public const string StatsChart = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Statistics bar chart and mean line">
          <line x1="48" y1="24" x2="48" y2="152" stroke="#64748B" stroke-width="1.6"/>
          <line x1="48" y1="152" x2="366" y2="152" stroke="#64748B" stroke-width="1.6"/>
          <rect x="74" y="92" width="44" height="60" rx="3" fill="#2563EB"/>
          <rect x="142" y="52" width="44" height="100" rx="3" fill="#0D9488"/>
          <rect x="210" y="72" width="44" height="80" rx="3" fill="#7C3AED"/>
          <rect x="278" y="36" width="44" height="116" rx="3" fill="#D97706"/>
          <line x1="48" y1="63" x2="360" y2="63" stroke="#DC2626" stroke-width="1.6" stroke-dasharray="5 3"/>
          <text x="358" y="57" text-anchor="end" fill="#DC2626" font-size="10" font-weight="700">Mean = 8.9</text>
          <g text-anchor="middle" font-size="10" fill="#475569" font-weight="600">
            <text x="96" y="168">Mon (6)</text>
            <text x="164" y="168">Tue (10)</text>
            <text x="232" y="168">Wed (8)</text>
            <text x="300" y="168">Thu (11.6)</text>
          </g>
        </svg>
        """;

    public const string ProbabilityVenn = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Venn diagram probability">
          <rect x="28" y="16" width="344" height="156" rx="10" fill="#F8FAFC" stroke="#94A3B8" stroke-width="1.5"/>
          <text x="42" y="36" fill="#475569" font-size="11" font-weight="700">ξ = 30 students</text>
          <circle cx="164" cy="98" r="56" fill="#DBEAFE" fill-opacity="0.7" stroke="#2563EB" stroke-width="1.8"/>
          <circle cx="236" cy="98" r="56" fill="#CCFBF1" fill-opacity="0.7" stroke="#0D9488" stroke-width="1.8"/>
          <text x="132" y="102" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">11</text>
          <text x="200" y="102" text-anchor="middle" fill="#0F172A" font-size="13" font-weight="800">7</text>
          <text x="268" y="102" text-anchor="middle" fill="#0F766E" font-size="13" font-weight="700">8</text>
          <text x="340" y="156" text-anchor="end" fill="#64748B" font-size="11" font-weight="700">Outside: 4</text>
          <text x="128" y="38" fill="#1D4ED8" font-size="10.5" font-weight="700">Maths (18)</text>
          <text x="232" y="38" fill="#0F766E" font-size="10.5" font-weight="700">Science (15)</text>
        </svg>
        """;

    public const string RiverMeander = """
        <svg viewBox="0 0 400 205" class="diagram-svg" role="img" aria-label="River meander cross-section diagram">
          <defs>
            <marker id="meanderArrow" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
              <path d="M 0 1 L 10 5 L 0 9 z" fill="#DC2626"/>
            </marker>
          </defs>
          <path d="M 45 96 L 335 96 L 335 148 C 305 168, 255 165, 205 144 C 150 120, 95 112, 45 96 Z" fill="#DBEAFE"/>
          <line x1="45" y1="96" x2="335" y2="96" stroke="#2563EB" stroke-width="2" stroke-dasharray="6 3"/>
          <path d="M 10 76 L 55 76 C 102 108, 160 124, 215 148 C 265 168, 315 168, 334 146 L 340 74 L 390 74 L 390 195 L 10 195 Z" fill="#FEF3C7" stroke="#0F172A" stroke-width="1.8"/>
          <path d="M 278 130 L 324 130" stroke="#DC2626" stroke-width="2" marker-end="url(#meanderArrow)"/>
          <text x="255" y="121" fill="#DC2626" font-size="9.5" font-weight="700">Fast Flow (Thalweg)</text>
          <text x="20" y="54" fill="#059669" font-size="11" font-weight="700">Inside Bend</text>
          <text x="20" y="67" fill="#475569" font-size="9.5">Slow flow → Deposition</text>
          <text x="64" y="150" fill="#0F172A" font-size="10" font-weight="600">Slip-off slope</text>
          <text x="268" y="50" fill="#DC2626" font-size="11" font-weight="700">Outside Bend</text>
          <text x="268" y="63" fill="#475569" font-size="9.5">Undercut River Cliff</text>
        </svg>
        """;

    public const string WaterCycle = """
        <svg viewBox="0 0 400 195" class="diagram-svg" role="img" aria-label="Hydrological water cycle diagram">
          <rect x="10" y="136" width="210" height="48" fill="#DBEAFE"/>
          <path d="M 205 184 L 240 120 L 312 64 L 390 112 L 390 184 Z" fill="#DCFCE7" stroke="#059669" stroke-width="1.6"/>
          <ellipse cx="148" cy="48" rx="44" ry="18" fill="#E2E8F0" stroke="#64748B"/>
          <ellipse cx="292" cy="42" rx="46" ry="18" fill="#CBD5E1" stroke="#475569"/>
          <text x="148" y="52" text-anchor="middle" fill="#334155" font-size="9.5" font-weight="700">Condensation</text>
          <text x="292" y="46" text-anchor="middle" fill="#0F172A" font-size="9.5" font-weight="700">Precipitation</text>
          <line x1="88" y1="130" x2="88" y2="76" stroke="#2563EB" stroke-width="2" stroke-dasharray="4 3"/>
          <text x="95" y="106" fill="#1D4ED8" font-size="10" font-weight="700">Evaporation ↑</text>
          <text x="295" y="138" fill="#047857" font-size="10" font-weight="700">Surface Runoff ↙</text>
          <text x="90" y="164" fill="#1D4ED8" font-size="11" font-weight="700">Ocean Store</text>
        </svg>
        """;

    public const string TectonicPlates = """
        <svg viewBox="0 0 400 205" class="diagram-svg" role="img" aria-label="Destructive tectonic plate boundary">
          <rect x="10" y="128" width="380" height="68" fill="#FEE2E2"/>
          <text x="200" y="182" text-anchor="middle" fill="#B91C1C" font-size="10.5" font-weight="700">Mantle Convection Currents</text>
          <path d="M 10 92 L 185 92 L 250 158 L 235 170 L 175 112 L 10 112 Z" fill="#CBD5E1" stroke="#334155" stroke-width="1.6"/>
          <path d="M 185 92 L 245 78 L 278 44 L 310 78 L 390 78 L 390 128 L 210 128 Z" fill="#E2E8F0" stroke="#0F172A" stroke-width="1.6"/>
          <path d="M 278 44 L 272 135 L 284 135 Z" fill="#EF4444" opacity="0.8"/>
          <text x="24" y="84" fill="#1D4ED8" font-size="10" font-weight="700">Oceanic Crust (Denser)</text>
          <text x="228" y="34" fill="#DC2626" font-size="10.5" font-weight="700">Composite Volcano</text>
          <text x="304" y="106" fill="#0F172A" font-size="10" font-weight="700">Continental Crust</text>
          <text x="118" y="152" fill="#475569" font-size="9.5" font-weight="600">Subduction Zone →</text>
        </svg>
        """;

    public const string PlantCell = """
        <svg viewBox="0 0 400 210" class="diagram-svg" role="img" aria-label="Labelled plant cell">
          <rect x="72" y="20" width="212" height="162" rx="18" fill="#DCFCE7" stroke="#059669" stroke-width="3"/>
          <rect x="82" y="30" width="192" height="142" rx="12" fill="#FFFFFF" stroke="#334155" stroke-width="1.3" stroke-dasharray="4 2"/>
          <rect x="136" y="52" width="114" height="78" rx="22" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.4"/>
          <text x="193" y="95" text-anchor="middle" fill="#1D4ED8" font-size="10" font-weight="700">Permanent Vacuole</text>
          <circle cx="110" cy="74" r="18" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.6"/>
          <circle cx="110" cy="74" r="6" fill="#7C3AED"/>
          <ellipse cx="116" cy="144" rx="16" ry="8" fill="#BBF7D0" stroke="#059669" stroke-width="1.4"/>
          <ellipse cx="228" cy="150" rx="16" ry="8" fill="#BBF7D0" stroke="#059669" stroke-width="1.4"/>
          <ellipse cx="172" cy="152" rx="14" ry="7" fill="#FEF3C7" stroke="#D97706" stroke-width="1.4"/>
          <text x="296" y="45" fill="#059669" font-size="10" font-weight="700">Cell Wall</text>
          <text x="296" y="77" fill="#0F172A" font-size="10" font-weight="600">Membrane</text>
          <text x="58" y="77" text-anchor="end" fill="#6D28D9" font-size="10" font-weight="700">Nucleus</text>
          <text x="296" y="153" fill="#059669" font-size="10" font-weight="700">Chloroplast</text>
          <text x="172" y="202" text-anchor="middle" fill="#B45309" font-size="10" font-weight="700">Mitochondrion (Respiration)</text>
        </svg>
        """;

    public const string AtomStructure = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Atomic structure Bohr diagram">
          <circle cx="160" cy="100" r="68" fill="none" stroke="#94A3B8" stroke-width="1.4" stroke-dasharray="4 3"/>
          <circle cx="160" cy="100" r="38" fill="none" stroke="#94A3B8" stroke-width="1.4"/>
          <circle cx="160" cy="100" r="18" fill="#FEE2E2" stroke="#DC2626" stroke-width="1.8"/>
          <text x="160" y="104" text-anchor="middle" fill="#B91C1C" font-size="9.5" font-weight="700">6p+ 6n</text>
          <circle cx="160" cy="62" r="5" fill="#2563EB"/>
          <circle cx="160" cy="138" r="5" fill="#2563EB"/>
          <circle cx="92" cy="100" r="5" fill="#2563EB"/>
          <circle cx="228" cy="100" r="5" fill="#2563EB"/>
          <circle cx="160" cy="32" r="5" fill="#2563EB"/>
          <circle cx="160" cy="168" r="5" fill="#2563EB"/>
          <rect x="252" y="40" width="134" height="118" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <text x="262" y="62" fill="#0F172A" font-size="11" font-weight="700">Carbon Atom (2,4)</text>
          <text x="262" y="84" fill="#DC2626" font-size="10">Protons: +1 (mass 1)</text>
          <text x="262" y="104" fill="#475569" font-size="10">Neutrons: 0 (mass 1)</text>
          <text x="262" y="124" fill="#2563EB" font-size="10">Electrons: -1 (shells)</text>
          <text x="262" y="146" fill="#059669" font-size="9.5" font-weight="700">Atomic No. = 6</text>
        </svg>
        """;

    public const string ElectricCircuit = """
        <svg viewBox="0 0 400 195" class="diagram-svg" role="img" aria-label="Series circuit diagram with Ohm's Law">
          <rect x="65" y="40" width="270" height="116" rx="6" fill="none" stroke="#0F172A" stroke-width="2"/>
          <rect x="178" y="28" width="44" height="24" fill="#FFFFFF"/>
          <line x1="194" y1="24" x2="194" y2="56" stroke="#0F172A" stroke-width="3"/>
          <line x1="206" y1="32" x2="206" y2="48" stroke="#0F172A" stroke-width="1.8"/>
          <text x="200" y="18" text-anchor="middle" fill="#2563EB" font-size="10.5" font-weight="700">12V Cell</text>
          <rect x="165" y="144" width="70" height="24" rx="3" fill="#FEF3C7" stroke="#D97706" stroke-width="1.8"/>
          <text x="200" y="160" text-anchor="middle" fill="#92400E" font-size="10" font-weight="700">R = 4 Ω</text>
          <circle cx="65" cy="98" r="16" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.8"/>
          <text x="65" y="102" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">A</text>
          <text x="24" y="102" fill="#1D4ED8" font-size="9.5" font-weight="700">3.0 A</text>
          <rect x="122" y="78" width="156" height="40" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="200" y="95" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">V = I × R</text>
          <text x="200" y="110" text-anchor="middle" fill="#059669" font-size="9.5" font-weight="600">I = 12 V ÷ 4 Ω = 3 A</text>
        </svg>
        """;

    public const string ForcesDiagram = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Balanced and resultant forces free-body diagram">
          <rect x="155" y="64" width="90" height="54" rx="6" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="200" y="95" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">Mass 5 kg</text>
          <line x1="245" y1="91" x2="345" y2="91" stroke="#059669" stroke-width="3"/>
          <polygon points="345,85 357,91 345,97" fill="#059669"/>
          <text x="300" y="80" text-anchor="middle" fill="#047857" font-size="10.5" font-weight="700">Thrust = 30 N</text>
          <line x1="155" y1="91" x2="88" y2="91" stroke="#DC2626" stroke-width="3"/>
          <polygon points="88,85 76,91 88,97" fill="#DC2626"/>
          <text x="115" y="80" text-anchor="middle" fill="#B91C1C" font-size="10.5" font-weight="700">Drag = 10 N</text>
          <rect x="66" y="138" width="268" height="32" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="158" text-anchor="middle" fill="#047857" font-size="10.5" font-weight="700">Resultant F = 30 - 10 = 20 N → a = F ÷ m = 4 m/s²</text>
        </svg>
        """;

    public const string RhetoricalStructure = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="PEE and Rhetorical Analysis Architecture">
          <rect x="20" y="26" width="108" height="114" rx="8" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="74" y="52" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">1. POINT</text>
          <text x="74" y="74" text-anchor="middle" fill="#334155" font-size="9.5">Clear argument</text>
          <text x="74" y="90" text-anchor="middle" fill="#334155" font-size="9.5">answering the</text>
          <text x="74" y="106" text-anchor="middle" fill="#334155" font-size="9.5">exam question</text>
          <text x="138" y="88" fill="#64748B" font-size="14" font-weight="700">→</text>
          <rect x="148" y="26" width="108" height="114" rx="8" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <text x="202" y="52" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">2. EVIDENCE</text>
          <text x="202" y="74" text-anchor="middle" fill="#334155" font-size="9.5">Short embedded</text>
          <text x="202" y="90" text-anchor="middle" fill="#334155" font-size="9.5">quotation with</text>
          <text x="202" y="106" text-anchor="middle" fill="#334155" font-size="9.5">method named</text>
          <text x="266" y="88" fill="#64748B" font-size="14" font-weight="700">→</text>
          <rect x="276" y="26" width="108" height="114" rx="8" fill="#DCFCE7" stroke="#059669" stroke-width="1.5"/>
          <text x="330" y="52" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">3. EXPLAIN</text>
          <text x="330" y="74" text-anchor="middle" fill="#334155" font-size="9.5">Zoom in on</text>
          <text x="330" y="90" text-anchor="middle" fill="#334155" font-size="9.5">word effect on</text>
          <text x="330" y="106" text-anchor="middle" fill="#334155" font-size="9.5">the reader</text>
          <text x="200" y="170" text-anchor="middle" fill="#475569" font-size="10" font-weight="600">Top-band UK English answers always link writer’s method → reader impact</text>
        </svg>
        """;

    public const string GrammarClauseTree = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Complex sentence clause structure">
          <rect x="24" y="34" width="158" height="58" rx="8" fill="#FEF3C7" stroke="#D97706" stroke-width="1.6"/>
          <text x="103" y="56" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">Subordinate Clause</text>
          <text x="103" y="76" text-anchor="middle" fill="#334155" font-size="10">"Although it rained,"</text>
          <text x="196" y="68" text-anchor="middle" fill="#0F172A" font-size="14" font-weight="800">+</text>
          <rect x="210" y="34" width="166" height="58" rx="8" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.6"/>
          <text x="293" y="56" text-anchor="middle" fill="#1D4ED8" font-size="10.5" font-weight="700">Main Clause</text>
          <text x="293" y="76" text-anchor="middle" fill="#334155" font-size="10">"the match continued."</text>
          <rect x="44" y="118" width="312" height="44" rx="8" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="138" text-anchor="middle" fill="#047857" font-size="10.5" font-weight="700">Comma Rule: Fronted subordinate clause → comma required</text>
          <text x="200" y="153" text-anchor="middle" fill="#334155" font-size="9.5">Main clause makes complete sense on its own; subordinate clause depends on it.</text>
        </svg>
        """;

    public const string HistorySourceMatrix = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Historical source analysis framework">
          <rect x="24" y="20" width="166" height="68" rx="8" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <text x="107" y="44" text-anchor="middle" fill="#6D28D9" font-size="11" font-weight="700">PROVENANCE</text>
          <text x="107" y="63" text-anchor="middle" fill="#334155" font-size="9.5">Who wrote it? When? Why?</text>
          <rect x="210" y="20" width="166" height="68" rx="8" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="293" y="44" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">CONTENT</text>
          <text x="293" y="63" text-anchor="middle" fill="#334155" font-size="9.5">What does the source claim?</text>
          <rect x="24" y="104" width="166" height="68" rx="8" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <text x="107" y="128" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">CONTEXT</text>
          <text x="107" y="147" text-anchor="middle" fill="#334155" font-size="9.5">Does it match own knowledge?</text>
          <rect x="210" y="104" width="166" height="68" rx="8" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <text x="293" y="128" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">UTILITY JUDGEMENT</text>
          <text x="293" y="147" text-anchor="middle" fill="#334155" font-size="9.5">How useful for this enquiry?</text>
        </svg>
        """;

    public const string BinaryLogic = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="8-bit binary place value chart">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">8-Bit Binary Place Value Table (00101101₂ → 45)</text>
          <g font-size="10" font-weight="700" text-anchor="middle">
            <rect x="24" y="40" width="44" height="30" fill="#F1F5F9" stroke="#CBD5E1"/><text x="46" y="59" fill="#475569">128</text>
            <rect x="68" y="40" width="44" height="30" fill="#F1F5F9" stroke="#CBD5E1"/><text x="90" y="59" fill="#475569">64</text>
            <rect x="112" y="40" width="44" height="30" fill="#DBEAFE" stroke="#2563EB"/><text x="134" y="59" fill="#1D4ED8">32</text>
            <rect x="156" y="40" width="44" height="30" fill="#F1F5F9" stroke="#CBD5E1"/><text x="178" y="59" fill="#475569">16</text>
            <rect x="200" y="40" width="44" height="30" fill="#DBEAFE" stroke="#2563EB"/><text x="222" y="59" fill="#1D4ED8">8</text>
            <rect x="244" y="40" width="44" height="30" fill="#DBEAFE" stroke="#2563EB"/><text x="266" y="59" fill="#1D4ED8">4</text>
            <rect x="288" y="40" width="44" height="30" fill="#F1F5F9" stroke="#CBD5E1"/><text x="310" y="59" fill="#475569">2</text>
            <rect x="332" y="40" width="44" height="30" fill="#DBEAFE" stroke="#2563EB"/><text x="354" y="59" fill="#1D4ED8">1</text>
            <rect x="24" y="70" width="44" height="32" fill="#FFFFFF" stroke="#CBD5E1"/><text x="46" y="90" fill="#94A3B8">0</text>
            <rect x="68" y="70" width="44" height="32" fill="#FFFFFF" stroke="#CBD5E1"/><text x="90" y="90" fill="#94A3B8">0</text>
            <rect x="112" y="70" width="44" height="32" fill="#2563EB" stroke="#2563EB"/><text x="134" y="90" fill="#FFFFFF">1</text>
            <rect x="156" y="70" width="44" height="32" fill="#FFFFFF" stroke="#CBD5E1"/><text x="178" y="90" fill="#94A3B8">0</text>
            <rect x="200" y="70" width="44" height="32" fill="#2563EB" stroke="#2563EB"/><text x="222" y="90" fill="#FFFFFF">1</text>
            <rect x="244" y="70" width="44" height="32" fill="#2563EB" stroke="#2563EB"/><text x="266" y="90" fill="#FFFFFF">1</text>
            <rect x="288" y="70" width="44" height="32" fill="#FFFFFF" stroke="#CBD5E1"/><text x="310" y="90" fill="#94A3B8">0</text>
            <rect x="332" y="70" width="44" height="32" fill="#2563EB" stroke="#2563EB"/><text x="354" y="90" fill="#FFFFFF">1</text>
          </g>
          <rect x="86" y="122" width="228" height="38" rx="8" fill="#DCFCE7" stroke="#059669"/>
          <text x="200" y="146" text-anchor="middle" fill="#047857" font-size="11.5" font-weight="700">32 + 8 + 4 + 1  =  45 (Denary)</text>
        </svg>
        """;

    public const string AlgorithmFlow = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Algorithm selection and loop flowchart">
          <rect x="140" y="14" width="120" height="30" rx="15" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.6"/>
          <text x="200" y="33" text-anchor="middle" fill="#1D4ED8" font-size="10.5" font-weight="700">START / INPUT x</text>
          <line x1="200" y1="44" x2="200" y2="62" stroke="#475569" stroke-width="1.6"/>
          <polygon points="200,62 276,94 200,126 124,94" fill="#FEF3C7" stroke="#D97706" stroke-width="1.6"/>
          <text x="200" y="98" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">Is x ≥ 50?</text>
          <line x1="124" y1="94" x2="66" y2="94" stroke="#DC2626" stroke-width="1.6"/>
          <line x1="66" y1="94" x2="66" y2="140" stroke="#DC2626" stroke-width="1.6"/>
          <rect x="20" y="140" width="96" height="30" rx="6" fill="#FEE2E2" stroke="#DC2626"/>
          <text x="68" y="159" text-anchor="middle" fill="#991B1B" font-size="10" font-weight="700">NO → Retry</text>
          <line x1="276" y1="94" x2="334" y2="94" stroke="#059669" stroke-width="1.6"/>
          <line x1="334" y1="94" x2="334" y2="140" stroke="#059669" stroke-width="1.6"/>
          <rect x="284" y="140" width="96" height="30" rx="6" fill="#DCFCE7" stroke="#059669"/>
          <text x="332" y="159" text-anchor="middle" fill="#047857" font-size="10" font-weight="700">YES → Pass</text>
        </svg>
        """;

    public const string IqMatrixShapes = """
        <svg viewBox="0 0 360 215" class="diagram-svg" role="img" aria-label="3x3 Non-Verbal Reasoning Matrix">
          <g stroke="#CBD5E1" stroke-width="1.2" fill="#FFFFFF">
            <rect x="20" y="10" width="95" height="58" rx="6"/>
            <rect x="132" y="10" width="95" height="58" rx="6"/>
            <rect x="244" y="10" width="95" height="58" rx="6"/>
            <rect x="20" y="78" width="95" height="58" rx="6"/>
            <rect x="132" y="78" width="95" height="58" rx="6"/>
            <rect x="244" y="78" width="95" height="58" rx="6"/>
            <rect x="20" y="146" width="95" height="58" rx="6"/>
            <rect x="132" y="146" width="95" height="58" rx="6"/>
            <rect x="244" y="146" width="95" height="58" rx="6" stroke="#2563EB" stroke-dasharray="5 3" stroke-width="1.8"/>
          </g>
          <circle cx="67" cy="39" r="10" fill="#2563EB"/>
          <circle cx="166" cy="39" r="9" fill="#2563EB"/>
          <circle cx="193" cy="39" r="9" fill="none" stroke="#2563EB" stroke-width="2"/>
          <circle cx="268" cy="39" r="8" fill="#2563EB"/>
          <circle cx="291" cy="39" r="8" fill="none" stroke="#2563EB" stroke-width="2"/>
          <circle cx="314" cy="39" r="8" fill="#2563EB"/>
          <rect x="57" y="97" width="20" height="20" fill="#0D9488"/>
          <rect x="157" y="98" width="18" height="18" fill="#0D9488"/>
          <rect x="184" y="98" width="18" height="18" fill="none" stroke="#0D9488" stroke-width="2"/>
          <rect x="260" y="99" width="16" height="16" fill="#0D9488"/>
          <rect x="283" y="99" width="16" height="16" fill="none" stroke="#0D9488" stroke-width="2"/>
          <rect x="306" y="99" width="16" height="16" fill="#0D9488"/>
          <polygon points="67,163 55,187 79,187" fill="#7C3AED"/>
          <polygon points="166,164 156,186 176,186" fill="#7C3AED"/>
          <polygon points="193,164 183,186 203,186" fill="none" stroke="#7C3AED" stroke-width="2"/>
          <text x="291" y="183" text-anchor="middle" fill="#2563EB" font-size="24" font-weight="700">?</text>
        </svg>
        """;

    public const string IqRotationSpatial = """
        <svg viewBox="0 0 360 135" class="diagram-svg" role="img" aria-label="Spatial 90-degree clockwise rotation sequence">
          <g stroke="#CBD5E1" stroke-width="1.2" fill="#FFFFFF">
            <rect x="16" y="20" width="72" height="72" rx="8"/>
            <rect x="102" y="20" width="72" height="72" rx="8"/>
            <rect x="188" y="20" width="72" height="72" rx="8"/>
            <rect x="274" y="20" width="72" height="72" rx="8" stroke="#2563EB" stroke-dasharray="5 3" stroke-width="1.8"/>
          </g>
          <polygon points="52,34 42,58 62,58" fill="#2563EB"/>
          <circle cx="32" cy="36" r="5" fill="#D97706"/>
          <polygon points="154,56 130,46 130,66" fill="#2563EB"/>
          <circle cx="158" cy="36" r="5" fill="#D97706"/>
          <polygon points="224,78 214,54 234,54" fill="#2563EB"/>
          <circle cx="244" cy="76" r="5" fill="#D97706"/>
          <text x="310" y="64" text-anchor="middle" fill="#2563EB" font-size="24" font-weight="700">?</text>
          <text x="180" y="116" text-anchor="middle" fill="#475569" font-size="10">Observe both triangle rotation and amber corner position</text>
        </svg>
        """;
}
