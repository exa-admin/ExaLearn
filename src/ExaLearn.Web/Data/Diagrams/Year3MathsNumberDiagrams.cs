namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 number lessons (place value, counting, column methods, times tables
/// and division). Each is the picture shown when a lesson's working model is unavailable.
/// </summary>
public static class Year3MathsNumberDiagrams
{
    public const string PlaceValueHundredsTensOnes = """
        <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Place value chart showing 748 as 7 hundreds, 4 tens and 8 ones">
          <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">748 in a place value chart</text>
          <g text-anchor="middle" font-size="12" font-weight="700">
            <rect x="62" y="38" width="92" height="30" fill="#CCFBF1" stroke="#0D9488"/><text x="108" y="58" fill="#0F766E">Hundreds</text>
            <rect x="154" y="38" width="92" height="30" fill="#FEF3C7" stroke="#D97706"/><text x="200" y="58" fill="#B45309">Tens</text>
            <rect x="246" y="38" width="92" height="30" fill="#EDE9FE" stroke="#7C3AED"/><text x="292" y="58" fill="#6D28D9">Ones</text>
            <rect x="62" y="68" width="92" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="108" y="98" fill="#0F172A" font-size="22">7</text>
            <rect x="154" y="68" width="92" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="200" y="98" fill="#0F172A" font-size="22">4</text>
            <rect x="246" y="68" width="92" height="44" fill="#FFFFFF" stroke="#CBD5E1"/><text x="292" y="98" fill="#0F172A" font-size="22">8</text>
            <text x="108" y="130" fill="#0F766E">700</text>
            <text x="200" y="130" fill="#B45309">40</text>
            <text x="292" y="130" fill="#6D28D9">8</text>
          </g>
          <rect x="74" y="144" width="252" height="28" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="163" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">748 = 700 + 40 + 8</text>
        </svg>
        """;

    public const string NumberLineCountingInEights = """
        <svg viewBox="0 0 400 170" class="diagram-svg" role="img" aria-label="Number line from 0 to 40 with jumps of 8, and 485 is greater than 458">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Counting in 8s along a number line</text>
          <line x1="30" y1="92" x2="370" y2="92" stroke="#0F172A" stroke-width="2"/>
          <g stroke="#0F172A" stroke-width="2">
            <line x1="40" y1="85" x2="40" y2="99"/><line x1="104" y1="85" x2="104" y2="99"/><line x1="168" y1="85" x2="168" y2="99"/>
            <line x1="232" y1="85" x2="232" y2="99"/><line x1="296" y1="85" x2="296" y2="99"/><line x1="360" y1="85" x2="360" y2="99"/>
          </g>
          <g fill="none" stroke="#0D9488" stroke-width="2">
            <path d="M 40 84 Q 72 46 104 84"/><path d="M 104 84 Q 136 46 168 84"/><path d="M 168 84 Q 200 46 232 84"/>
            <path d="M 232 84 Q 264 46 296 84"/><path d="M 296 84 Q 328 46 360 84"/>
          </g>
          <g text-anchor="middle" font-size="11" font-weight="700" fill="#0F766E">
            <text x="72" y="56">+8</text><text x="136" y="56">+8</text><text x="200" y="56">+8</text><text x="264" y="56">+8</text><text x="328" y="56">+8</text>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#0F172A">
            <text x="40" y="116">0</text><text x="104" y="116">8</text><text x="168" y="116">16</text><text x="232" y="116">24</text><text x="296" y="116">32</text><text x="360" y="116">40</text>
          </g>
          <rect x="74" y="130" width="252" height="28" rx="6" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="200" y="149" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">485 &gt; 458 because 8 tens beat 5 tens</text>
        </svg>
        """;

    public const string ColumnAdditionRegrouping = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Column addition of 368 and 257 with regrouping, answer 625">
          <rect x="30" y="14" width="160" height="162" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="12" font-weight="700">
            <text x="80" y="36" fill="#0F766E">H</text><text x="110" y="36" fill="#B45309">T</text><text x="140" y="36" fill="#6D28D9">O</text>
          </g>
          <g text-anchor="middle" font-size="20" font-weight="700" fill="#0F172A">
            <text x="80" y="66">3</text><text x="110" y="66">6</text><text x="140" y="66">8</text>
            <text x="52" y="96">+</text><text x="80" y="96">2</text><text x="110" y="96">5</text><text x="140" y="96">7</text>
          </g>
          <line x1="44" y1="106" x2="160" y2="106" stroke="#0F172A" stroke-width="2"/>
          <g text-anchor="middle" font-size="20" font-weight="700" fill="#059669">
            <text x="80" y="134">6</text><text x="110" y="134">2</text><text x="140" y="134">5</text>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#DC2626">
            <text x="80" y="154">1</text><text x="110" y="154">1</text>
          </g>
          <text x="110" y="170" text-anchor="middle" fill="#64748B" font-size="11">carried 1s</text>
          <rect x="210" y="14" width="162" height="162" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="291" y="36" text-anchor="middle" fill="#7C3AED" font-size="12" font-weight="700">Ones first</text>
          <text x="222" y="62" fill="#334155" font-size="11">8 + 7 = 15 ones</text>
          <text x="222" y="80" fill="#334155" font-size="11">write 5, carry 1 ten</text>
          <text x="222" y="106" fill="#334155" font-size="11">6 + 5 + 1 = 12 tens</text>
          <text x="222" y="124" fill="#334155" font-size="11">write 2, carry 1 hundred</text>
          <text x="222" y="150" fill="#334155" font-size="11">3 + 2 + 1 = 6 hundreds</text>
          <text x="222" y="168" fill="#059669" font-size="11.5" font-weight="700">368 + 257 = 625</text>
        </svg>
        """;

    public const string ColumnSubtractionExchange = """
        <svg viewBox="0 0 400 190" class="diagram-svg" role="img" aria-label="Column subtraction of 542 take away 167 with exchanging, answer 375">
          <rect x="30" y="14" width="160" height="162" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="110" y="34" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">542 − 167</text>
          <g text-anchor="middle" font-size="12" font-weight="700" fill="#DC2626">
            <text x="80" y="56">4</text><text x="110" y="56">13</text><text x="140" y="56">12</text>
          </g>
          <g text-anchor="middle" font-size="20" font-weight="700" fill="#0F172A">
            <text x="80" y="82">5</text><text x="110" y="82">4</text><text x="140" y="82">2</text>
            <text x="52" y="112">−</text><text x="80" y="112">1</text><text x="110" y="112">6</text><text x="140" y="112">7</text>
          </g>
          <g stroke="#DC2626" stroke-width="2">
            <line x1="72" y1="88" x2="88" y2="66"/><line x1="102" y1="88" x2="118" y2="66"/><line x1="132" y1="88" x2="148" y2="66"/>
          </g>
          <line x1="44" y1="122" x2="160" y2="122" stroke="#0F172A" stroke-width="2"/>
          <g text-anchor="middle" font-size="20" font-weight="700" fill="#059669">
            <text x="80" y="150">3</text><text x="110" y="150">7</text><text x="140" y="150">5</text>
          </g>
          <rect x="210" y="14" width="162" height="162" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="291" y="34" text-anchor="middle" fill="#7C3AED" font-size="12" font-weight="700">Exchanging</text>
          <text x="222" y="62" fill="#334155" font-size="11">1 ten = 10 ones</text>
          <text x="222" y="82" fill="#334155" font-size="11">12 − 7 = 5 ones</text>
          <text x="222" y="108" fill="#334155" font-size="11">1 hundred = 10 tens</text>
          <text x="222" y="128" fill="#334155" font-size="11">13 − 6 = 7 tens</text>
          <text x="222" y="158" fill="#059669" font-size="11.5" font-weight="700">Check: 375 + 167 = 542</text>
        </svg>
        """;

    public const string TimesTableArray = """
        <svg viewBox="0 0 400 180" class="diagram-svg" role="img" aria-label="Array of 3 rows of 8 dots, split into two lots of 3 rows of 4">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">3 rows of 8 is double 3 rows of 4</text>
          <g fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5">
            <circle cx="70" cy="56" r="9"/><circle cx="96" cy="56" r="9"/><circle cx="122" cy="56" r="9"/><circle cx="148" cy="56" r="9"/>
            <circle cx="70" cy="82" r="9"/><circle cx="96" cy="82" r="9"/><circle cx="122" cy="82" r="9"/><circle cx="148" cy="82" r="9"/>
            <circle cx="70" cy="108" r="9"/><circle cx="96" cy="108" r="9"/><circle cx="122" cy="108" r="9"/><circle cx="148" cy="108" r="9"/>
          </g>
          <line x1="166" y1="42" x2="166" y2="122" stroke="#CBD5E1" stroke-dasharray="3 3"/>
          <g fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5">
            <circle cx="184" cy="56" r="9"/><circle cx="210" cy="56" r="9"/><circle cx="236" cy="56" r="9"/><circle cx="262" cy="56" r="9"/>
            <circle cx="184" cy="82" r="9"/><circle cx="210" cy="82" r="9"/><circle cx="236" cy="82" r="9"/><circle cx="262" cy="82" r="9"/>
            <circle cx="184" cy="108" r="9"/><circle cx="210" cy="108" r="9"/><circle cx="236" cy="108" r="9"/><circle cx="262" cy="108" r="9"/>
          </g>
          <g font-size="12" font-weight="700" fill="#64748B">
            <text x="284" y="60">8</text><text x="284" y="86">16</text><text x="284" y="112">24</text>
          </g>
          <text x="109" y="140" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">3 × 4 = 12</text>
          <text x="223" y="140" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">3 × 4 = 12</text>
          <rect x="74" y="148" width="252" height="26" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="166" text-anchor="middle" fill="#047857" font-size="12.5" font-weight="700">3 × 8 = 12 + 12 = 24</text>
        </svg>
        """;

    public const string SweetsInBagsRemainder = """
        <svg viewBox="0 0 400 180" class="diagram-svg" role="img" aria-label="14 sweets put into 3 bags of 4 with 2 sweets left over">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">14 sweets into bags of 4</text>
          <g fill="#E2E8F0" stroke="#64748B">
            <rect x="34" y="44" width="72" height="64" rx="10"/><rect x="122" y="44" width="72" height="64" rx="10"/><rect x="210" y="44" width="72" height="64" rx="10"/>
          </g>
          <g fill="#FEF3C7" stroke="#D97706" stroke-width="1.5">
            <circle cx="56" cy="64" r="8"/><circle cx="84" cy="64" r="8"/><circle cx="56" cy="88" r="8"/><circle cx="84" cy="88" r="8"/>
            <circle cx="144" cy="64" r="8"/><circle cx="172" cy="64" r="8"/><circle cx="144" cy="88" r="8"/><circle cx="172" cy="88" r="8"/>
            <circle cx="232" cy="64" r="8"/><circle cx="260" cy="64" r="8"/><circle cx="232" cy="88" r="8"/><circle cx="260" cy="88" r="8"/>
          </g>
          <rect x="302" y="44" width="68" height="64" rx="10" fill="#FFFFFF" stroke="#D97706" stroke-dasharray="4 3"/>
          <g fill="#FEE2E2" stroke="#DC2626" stroke-width="1.5">
            <circle cx="322" cy="76" r="8"/><circle cx="350" cy="76" r="8"/>
          </g>
          <g text-anchor="middle" font-size="12" font-weight="700">
            <text x="70" y="126" fill="#0F172A">4</text><text x="158" y="126" fill="#0F172A">8</text><text x="246" y="126" fill="#0F172A">12</text>
            <text x="336" y="126" fill="#B45309">2 left over</text>
          </g>
          <rect x="74" y="142" width="252" height="28" rx="6" fill="#ECFDF5" stroke="#059669"/>
          <text x="200" y="161" text-anchor="middle" fill="#047857" font-size="12.5" font-weight="700">14 ÷ 4 = 3 remainder 2</text>
        </svg>
        """;
}
