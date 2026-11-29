namespace ExaLearn.Web.Data;

/// <summary>
/// Static pictures for the Year 3 science lessons. Each is shown until its working model
/// (wwwroot/js/models/y3-science.js) takes its place, or when the model is unavailable.
/// </summary>
public static class Year3ScienceDiagrams
{
    public const string FloweringPlantParts = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="A flowering plant with its roots, stem, leaves and flower labelled, and water travelling up from the soil">
          <rect x="0" y="0" width="400" height="190" fill="#DBEAFE"/>
          <rect x="0" y="190" width="400" height="80" fill="#FEF3C7" stroke="#B45309"/>
          <circle cx="345" cy="42" r="24" fill="#FEF3C7" stroke="#D97706" stroke-width="3"/>
          <text x="345" y="84" text-anchor="middle" font-size="12" font-weight="700" fill="#B45309">Sunlight</text>
          <g stroke="#B45309" stroke-linecap="round">
            <line x1="200" y1="190" x2="158" y2="236" stroke-width="4"/><line x1="200" y1="190" x2="200" y2="254" stroke-width="4"/>
            <line x1="200" y1="190" x2="242" y2="236" stroke-width="4"/><line x1="186" y1="206" x2="172" y2="216" stroke-width="2.5"/>
            <line x1="214" y1="206" x2="228" y2="216" stroke-width="2.5"/>
          </g>
          <line x1="200" y1="190" x2="200" y2="70" stroke="#047857" stroke-width="7" stroke-linecap="round"/>
          <ellipse cx="172" cy="130" rx="28" ry="11" fill="#059669" stroke="#047857" stroke-width="2" transform="rotate(20 200 130)"/>
          <ellipse cx="228" cy="130" rx="28" ry="11" fill="#059669" stroke="#047857" stroke-width="2" transform="rotate(-20 200 130)"/>
          <g fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5">
            <circle cx="200" cy="57" r="9"/><circle cx="212.4" cy="66" r="9"/><circle cx="207.6" cy="80.5" r="9"/>
            <circle cx="192.4" cy="80.5" r="9"/><circle cx="187.6" cy="66" r="9"/>
          </g>
          <circle cx="200" cy="70" r="7" fill="#D97706"/>
          <g fill="#2563EB" stroke="#FFFFFF">
            <circle cx="160" cy="232" r="4"/><circle cx="200" cy="248" r="4"/><circle cx="240" cy="232" r="4"/>
            <circle cx="200" cy="200" r="4"/><circle cx="200" cy="172" r="4"/>
          </g>
          <g font-size="12" font-weight="700" fill="#0F172A">
            <text x="20" y="64">Flower: makes seeds</text>
            <line x1="150" y1="60" x2="184" y2="64" stroke="#64748B"/>
            <text x="20" y="128">Leaves: make food</text>
            <line x1="132" y1="124" x2="148" y2="120" stroke="#64748B"/>
            <text x="236" y="166">Stem: carries water up</text>
            <line x1="232" y1="162" x2="206" y2="162" stroke="#64748B"/>
            <text x="252" y="226">Roots: drink water</text>
            <line x1="248" y1="222" x2="236" y2="226" stroke="#64748B"/>
          </g>
          <text x="70" y="250" text-anchor="middle" font-size="12" font-weight="700" fill="#1D4ED8">Water travels up</text>
        </svg>
        """;

    public const string SkeletonAndArmMuscles = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="A skeleton with the skull, ribs, backbone, arm and leg bones labelled, and an arm showing the biceps and triceps muscles">
          <g stroke="#64748B" stroke-linecap="round" fill="none">
            <circle cx="100" cy="40" r="22" fill="#FFFFFF" stroke-width="4"/>
            <line x1="100" y1="62" x2="100" y2="178" stroke-width="7"/>
            <ellipse cx="100" cy="90" rx="28" ry="5" stroke-width="3.5"/><ellipse cx="100" cy="101.5" rx="33" ry="5" stroke-width="3.5"/>
            <ellipse cx="100" cy="113" rx="35" ry="5" stroke-width="3.5"/><ellipse cx="100" cy="124.5" rx="32" ry="5" stroke-width="3.5"/>
            <line x1="66" y1="76" x2="46" y2="126" stroke-width="6"/><line x1="46" y1="126" x2="38" y2="172" stroke-width="6"/>
            <line x1="134" y1="76" x2="154" y2="126" stroke-width="6"/><line x1="154" y1="126" x2="162" y2="172" stroke-width="6"/>
            <line x1="82" y1="184" x2="118" y2="184" stroke-width="6"/>
            <line x1="82" y1="184" x2="78" y2="224" stroke-width="6"/><line x1="78" y1="224" x2="78" y2="262" stroke-width="6"/>
            <line x1="118" y1="184" x2="122" y2="224" stroke-width="6"/><line x1="122" y1="224" x2="122" y2="262" stroke-width="6"/>
          </g>
          <g font-size="11" fill="#0F172A">
            <text x="128" y="26">Skull: protects your brain</text>
            <text x="168" y="62">Backbone: holds you up</text>
            <text x="168" y="102">Ribs: protect heart and lungs</text>
            <text x="168" y="126">Joints, like the elbow, bend</text>
          </g>
          <g stroke="#64748B" stroke-width="1">
            <line x1="104" y1="70" x2="164" y2="58"/><line x1="136" y1="106" x2="164" y2="98"/><line x1="158" y1="124" x2="164" y2="122"/>
          </g>
          <rect x="214" y="132" width="180" height="132" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
          <line x1="236" y1="200" x2="320" y2="200" stroke="#CBD5E1" stroke-width="11" stroke-linecap="round"/>
          <line x1="320" y1="200" x2="350" y2="148" stroke="#CBD5E1" stroke-width="9" stroke-linecap="round"/>
          <circle cx="352" cy="146" r="9" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
          <ellipse cx="276" cy="185" rx="34" ry="13" fill="#DC2626" stroke="#DC2626" stroke-width="2"/>
          <ellipse cx="276" cy="212" rx="36" ry="6" fill="#FEE2E2" stroke="#DC2626" stroke-width="2"/>
          <circle cx="320" cy="200" r="6" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <text x="304" y="150" text-anchor="middle" font-size="11" font-weight="700" fill="#DC2626">Biceps pulls</text>
          <text x="304" y="234" text-anchor="middle" font-size="11" font-weight="700" fill="#64748B">Triceps relaxes</text>
          <text x="304" y="254" text-anchor="middle" font-size="11" fill="#0F172A">Muscles work in pairs</text>
        </svg>
        """;

    public const string ShadowsRocksMagnets = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="A torch shining on a card puppet makes a shadow on a screen; three groups of rock; and two magnets attracting">
          <polygon points="40,80 250,12 250,148" fill="#FEF3C7"/>
          <rect x="6" y="69" width="26" height="22" rx="4" fill="#D97706" stroke="#B45309"/>
          <polygon points="32,71 42,65 42,95 32,89" fill="#B45309"/>
          <text x="24" y="110" text-anchor="middle" font-size="11" font-weight="700" fill="#B45309">torch</text>
          <rect x="104" y="64" width="10" height="32" rx="3" fill="#7C3AED"/>
          <polygon points="114,64 250,34 250,126 114,96" fill="#64748B" opacity="0.5"/>
          <rect x="250" y="12" width="10" height="136" fill="#FFFFFF" stroke="#64748B"/>
          <rect x="250" y="34" width="10" height="92" fill="#0F172A"/>
          <text x="109" y="116" text-anchor="middle" font-size="11" fill="#6D28D9">card puppet</text>
          <text x="150" y="146" text-anchor="middle" font-size="11" fill="#0F172A">Light goes in straight lines.</text>
          <text x="300" y="80" text-anchor="middle" font-size="11" font-weight="700" fill="#0F172A">shadow</text>
          <rect x="276" y="168" width="54" height="26" fill="#DC2626" stroke="#0F172A"/>
          <rect x="330" y="168" width="54" height="26" fill="#2563EB" stroke="#0F172A"/>
          <text x="303" y="186" text-anchor="middle" font-size="13" font-weight="700" fill="#FFFFFF">N</text>
          <text x="357" y="186" text-anchor="middle" font-size="13" font-weight="700" fill="#FFFFFF">S</text>
          <text x="330" y="212" text-anchor="middle" font-size="11" fill="#0F172A">N and S attract</text>
          <g font-size="11" text-anchor="middle">
            <rect x="8" y="166" width="82" height="96" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="49" y="186" font-weight="700" fill="#1D4ED8">Igneous</text>
            <text x="49" y="220" fill="#0F172A">melted rock</text><text x="49" y="236" fill="#0F172A">that cooled</text>
            <rect x="96" y="166" width="82" height="96" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="137" y="186" font-weight="700" fill="#1D4ED8">Sedimentary</text>
            <text x="137" y="220" fill="#0F172A">layers pressed</text><text x="137" y="236" fill="#0F172A">(fossils here)</text>
            <rect x="184" y="166" width="82" height="96" rx="8" fill="#DBEAFE" stroke="#2563EB"/>
            <text x="225" y="186" font-weight="700" fill="#1D4ED8">Metamorphic</text>
            <text x="225" y="220" fill="#0F172A">heat and</text><text x="225" y="236" fill="#0F172A">squeezing</text>
          </g>
          <g stroke="#B45309" stroke-width="1.5">
            <line x1="114" y1="198" x2="160" y2="198"/><line x1="114" y1="204" x2="160" y2="204"/>
          </g>
        </svg>
        """;
}
