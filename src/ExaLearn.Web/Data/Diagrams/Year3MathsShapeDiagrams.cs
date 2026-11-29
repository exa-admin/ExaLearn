namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 fractions, measures, time, angles and charts lessons (topics Y3-M4 to
/// Y3-M6). Each is the picture shown when a lesson's working model is unavailable.
/// </summary>
public static class Year3MathsShapeDiagrams
{
    public const string FractionWallHalvesQuartersEighths = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Three bars the same length: 1 half, 2 quarters and 4 eighths are shaded up to the same line">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">1/2 = 2/4 = 4/8: the same amount is shaded</text>
          <g stroke="#1D4ED8" stroke-width="1.5">
            <rect x="20" y="32" width="150" height="36" fill="#2563EB"/><rect x="170" y="32" width="150" height="36" fill="#FFFFFF"/>
          </g>
          <g stroke="#0F766E" stroke-width="1.5">
            <rect x="20" y="86" width="75" height="36" fill="#0D9488"/><rect x="95" y="86" width="75" height="36" fill="#0D9488"/>
            <rect x="170" y="86" width="75" height="36" fill="#FFFFFF"/><rect x="245" y="86" width="75" height="36" fill="#FFFFFF"/>
          </g>
          <g stroke="#6D28D9" stroke-width="1.5">
            <rect x="20" y="140" width="37.5" height="36" fill="#7C3AED"/><rect x="57.5" y="140" width="37.5" height="36" fill="#7C3AED"/>
            <rect x="95" y="140" width="37.5" height="36" fill="#7C3AED"/><rect x="132.5" y="140" width="37.5" height="36" fill="#7C3AED"/>
            <rect x="170" y="140" width="37.5" height="36" fill="#FFFFFF"/><rect x="207.5" y="140" width="37.5" height="36" fill="#FFFFFF"/>
            <rect x="245" y="140" width="37.5" height="36" fill="#FFFFFF"/><rect x="282.5" y="140" width="37.5" height="36" fill="#FFFFFF"/>
          </g>
          <line x1="170" y1="26" x2="170" y2="184" stroke="#DC2626" stroke-width="2" stroke-dasharray="4 3"/>
          <g font-size="16" font-weight="700">
            <text x="340" y="56" fill="#1D4ED8">1/2</text>
            <text x="340" y="110" fill="#0F766E">2/4</text>
            <text x="340" y="164" fill="#6D28D9">4/8</text>
          </g>
          <text x="200" y="197" text-anchor="middle" fill="#64748B" font-size="11">More pieces, but each piece is smaller.</text>
        </svg>
        """;

    public const string ChocolateBarAddingEighths = """
        <svg viewBox="0 0 400 170" class="diagram-svg" role="img" aria-label="A chocolate bar of 8 pieces: 3 blue eighths and 2 orange eighths make 5 eighths">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="13" font-weight="700">A chocolate bar cut into 8 equal pieces: eighths</text>
          <g stroke="#FFFFFF" stroke-width="2">
            <rect x="20" y="30" width="45" height="54" rx="4" fill="#2563EB"/><rect x="65" y="30" width="45" height="54" rx="4" fill="#2563EB"/>
            <rect x="110" y="30" width="45" height="54" rx="4" fill="#2563EB"/><rect x="155" y="30" width="45" height="54" rx="4" fill="#D97706"/>
            <rect x="200" y="30" width="45" height="54" rx="4" fill="#D97706"/><rect x="245" y="30" width="45" height="54" rx="4" fill="#E2E8F0"/>
            <rect x="290" y="30" width="45" height="54" rx="4" fill="#E2E8F0"/><rect x="335" y="30" width="45" height="54" rx="4" fill="#E2E8F0"/>
          </g>
          <g text-anchor="middle" font-size="22" font-weight="700">
            <text x="200" y="124" fill="#0F172A"><tspan fill="#1D4ED8">3/8</tspan>  +  <tspan fill="#B45309">2/8</tspan>  =  <tspan fill="#047857">5/8</tspan></text>
          </g>
          <text x="200" y="156" text-anchor="middle" fill="#64748B" font-size="12.5">3 eighths + 2 eighths = 5 eighths. The bottom number stays 8.</text>
        </svg>
        """;

    public const string FencePerimeterRectangle = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A field 5 cm long and 3 cm wide. Its fence is 5 + 3 + 5 + 3 = 16 cm">
          <g fill="#ECFDF5" stroke="#E2E8F0">
            <rect x="40" y="34" width="24" height="24"/><rect x="64" y="34" width="24" height="24"/><rect x="88" y="34" width="24" height="24"/><rect x="112" y="34" width="24" height="24"/><rect x="136" y="34" width="24" height="24"/>
            <rect x="40" y="58" width="24" height="24"/><rect x="64" y="58" width="24" height="24"/><rect x="88" y="58" width="24" height="24"/><rect x="112" y="58" width="24" height="24"/><rect x="136" y="58" width="24" height="24"/>
            <rect x="40" y="82" width="24" height="24"/><rect x="64" y="82" width="24" height="24"/><rect x="88" y="82" width="24" height="24"/><rect x="112" y="82" width="24" height="24"/><rect x="136" y="82" width="24" height="24"/>
          </g>
          <rect x="40" y="34" width="120" height="72" fill="none" stroke="#B45309" stroke-width="3"/>
          <text x="100" y="26" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">5 cm</text>
          <text x="34" y="74" text-anchor="end" fill="#0F172A" font-size="12" font-weight="700">3 cm</text>
          <text x="100" y="124" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">5 cm</text>
          <text x="166" y="74" fill="#0F172A" font-size="12" font-weight="700">3 cm</text>
          <g fill="#0F172A" font-size="12">
            <text x="220" y="48" font-weight="700">Units of length</text>
            <text x="220" y="70">10 mm = 1 cm</text>
            <text x="220" y="90">100 cm = 1 m</text>
          </g>
          <rect x="20" y="146" width="360" height="34" rx="7" fill="#FEF3C7" stroke="#D97706"/>
          <text x="200" y="168" text-anchor="middle" fill="#B45309" font-size="14" font-weight="700">Perimeter: 5 + 3 + 5 + 3 = 16 cm</text>
        </svg>
        """;

    public const string ClockTwentyFivePastFour = """
        <svg viewBox="0 0 400 220" class="diagram-svg" role="img" aria-label="A clock showing 25 minutes past 4. In the afternoon that is 4:25 pm, or 16:25 on the 24-hour clock">
          <circle cx="110" cy="110" r="85" fill="#FFFFFF" stroke="#0F172A" stroke-width="3"/>
          <g text-anchor="middle" fill="#0F172A" font-size="14" font-weight="700">
            <text x="110" y="49">12</text><text x="143" y="58">1</text><text x="167" y="82">2</text><text x="176" y="115">3</text>
            <text x="167" y="148">4</text><text x="143" y="172">5</text><text x="110" y="181">6</text><text x="77" y="172">7</text>
            <text x="53" y="148">8</text><text x="44" y="115">9</text><text x="53" y="82">10</text><text x="77" y="58">11</text>
          </g>
          <line x1="110" y1="110" x2="143" y2="140" stroke="#0F172A" stroke-width="6" stroke-linecap="round"/>
          <line x1="110" y1="110" x2="145" y2="171" stroke="#2563EB" stroke-width="3.5" stroke-linecap="round"/>
          <circle cx="110" cy="110" r="5" fill="#0F172A"/>
          <rect x="236" y="20" width="152" height="56" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="312" y="37" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="700">12-hour clock</text>
          <text x="312" y="65" text-anchor="middle" fill="#0F172A" font-size="24" font-weight="700">4:25 pm</text>
          <rect x="236" y="86" width="152" height="56" rx="8" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="312" y="103" text-anchor="middle" fill="#6D28D9" font-size="11.5" font-weight="700">24-hour clock</text>
          <text x="312" y="131" text-anchor="middle" fill="#0F172A" font-size="24" font-weight="700">16:25</text>
          <text x="312" y="168" text-anchor="middle" fill="#0F172A" font-size="13" font-weight="700">25 minutes past 4</text>
          <text x="312" y="186" text-anchor="middle" fill="#64748B" font-size="12">in the afternoon</text>
        </svg>
        """;

    public const string AnglesAndLines = """
        <svg viewBox="0 0 400 236" class="diagram-svg" role="img" aria-label="An acute angle, a right angle and an obtuse angle, with a pair of parallel lines and a pair of perpendicular lines">
          <g stroke-width="3.5" stroke-linecap="round">
            <line x1="20" y1="100" x2="110" y2="100" stroke="#0F172A"/><line x1="20" y1="100" x2="85" y2="50" stroke="#2563EB"/>
            <line x1="150" y1="100" x2="240" y2="100" stroke="#0F172A"/><line x1="150" y1="100" x2="150" y2="20" stroke="#2563EB"/>
            <line x1="300" y1="100" x2="390" y2="100" stroke="#0F172A"/><line x1="300" y1="100" x2="250" y2="40" stroke="#2563EB"/>
          </g>
          <path d="M 50 100 A 30 30 0 0 0 44 82" fill="none" stroke="#DC2626" stroke-width="2.5"/>
          <path d="M 166 100 L 166 84 L 150 84" fill="none" stroke="#DC2626" stroke-width="2.5"/>
          <path d="M 330 100 A 30 30 0 0 0 281 77" fill="none" stroke="#DC2626" stroke-width="2.5"/>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#047857">
            <text x="65" y="120">Acute</text><text x="195" y="120">Right angle</text><text x="335" y="120">Obtuse</text>
          </g>
          <g text-anchor="middle" font-size="11" fill="#64748B">
            <text x="65" y="135">smaller than</text><text x="65" y="148">a right angle</text><text x="195" y="135">a square corner</text><text x="335" y="135">bigger than</text><text x="335" y="148">a right angle</text>
          </g>
          <g stroke-width="3.5" stroke-linecap="round">
            <line x1="40" y1="160" x2="170" y2="160" stroke="#2563EB"/><line x1="40" y1="186" x2="170" y2="186" stroke="#7C3AED"/>
            <line x1="250" y1="190" x2="350" y2="190" stroke="#2563EB"/><line x1="300" y1="190" x2="300" y2="152" stroke="#7C3AED"/>
          </g>
          <path d="M 310 190 L 310 180 L 300 180" fill="none" stroke="#DC2626" stroke-width="2"/>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#0F172A">
            <text x="105" y="210">Parallel lines</text><text x="300" y="210">Perpendicular lines</text>
          </g>
          <g text-anchor="middle" font-size="11" fill="#64748B">
            <text x="105" y="226">never meet</text><text x="300" y="226">meet at a right angle</text>
          </g>
        </svg>
        """;

    public const string PetPictogramAndBarChart = """
        <svg viewBox="0 0 400 220" class="diagram-svg" role="img" aria-label="A pictogram and a bar chart of favourite pets: dogs 6, cats 4, fish 3, rabbits 5">
          <text x="12" y="20" fill="#0F172A" font-size="13" font-weight="700">Pictogram</text>
          <g font-size="12" font-weight="700">
            <text x="12" y="50" fill="#1D4ED8">Dogs</text><text x="12" y="88" fill="#B45309">Cats</text>
            <text x="12" y="126" fill="#0F766E">Fish</text><text x="12" y="164" fill="#6D28D9">Rabbits</text>
          </g>
          <g fill="#2563EB"><circle cx="82" cy="46" r="9"/><circle cx="104" cy="46" r="9"/><circle cx="126" cy="46" r="9"/></g>
          <g fill="#D97706"><circle cx="82" cy="84" r="9"/><circle cx="104" cy="84" r="9"/></g>
          <g fill="#0D9488"><circle cx="82" cy="122" r="9"/><path d="M 104 113 A 9 9 0 0 0 104 131 Z"/></g>
          <g fill="#7C3AED"><circle cx="82" cy="160" r="9"/><circle cx="104" cy="160" r="9"/><path d="M 126 151 A 9 9 0 0 0 126 169 Z"/></g>
          <circle cx="20" cy="200" r="8" fill="#64748B"/><text x="34" y="204" fill="#0F172A" font-size="12">= 2 pets</text>
          <path d="M 100 192 A 8 8 0 0 0 100 208 Z" fill="#64748B"/><text x="110" y="204" fill="#0F172A" font-size="12">= 1 pet</text>
          <text x="226" y="20" fill="#0F172A" font-size="13" font-weight="700">Bar chart (votes)</text>
          <g stroke="#E2E8F0">
            <line x1="226" y1="148" x2="392" y2="148"/><line x1="226" y1="124" x2="392" y2="124"/><line x1="226" y1="100" x2="392" y2="100"/><line x1="226" y1="76" x2="392" y2="76"/>
          </g>
          <line x1="226" y1="40" x2="226" y2="172" stroke="#0F172A" stroke-width="2"/>
          <line x1="226" y1="172" x2="392" y2="172" stroke="#0F172A" stroke-width="2"/>
          <g text-anchor="end" font-size="11" fill="#64748B">
            <text x="220" y="176">0</text><text x="220" y="152">2</text><text x="220" y="128">4</text><text x="220" y="104">6</text><text x="220" y="80">8</text>
          </g>
          <rect x="236" y="100" width="28" height="72" fill="#2563EB"/>
          <rect x="276" y="124" width="28" height="48" fill="#D97706"/>
          <rect x="316" y="136" width="28" height="36" fill="#0D9488"/>
          <rect x="356" y="112" width="28" height="60" fill="#7C3AED"/>
          <g text-anchor="middle" font-size="11" font-weight="700">
            <text x="250" y="188" fill="#1D4ED8">Dogs</text><text x="290" y="188" fill="#B45309">Cats</text>
            <text x="330" y="188" fill="#0F766E">Fish</text><text x="370" y="188" fill="#6D28D9">Rabbits</text>
          </g>
        </svg>
        """;
}
