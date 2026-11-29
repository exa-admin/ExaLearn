namespace ExaLearn.Web.Data;

public record LabResultRow(string Trial, string Input, string Measurement, string Observation);

public record ScienceExperimentItem(
    string Id,
    string Title,
    string Discipline, // Biology, Chemistry, Physics
    string KeyStage,   // KS2, KS3, GCSE
    string Aim,
    string SafetyNote,
    string[] Apparatus,
    string IndependentVar,
    string DependentVar,
    string[] ControlVars,
    string[] MethodSteps,
    string DiagramSvg,
    string HypothesisPrompt,
    string[] HypothesisOptions,
    int BestHypothesisIndex,
    LabResultRow[] ResultsTable,
    string ScientificExplanation,
    string AnalysisQuestion,
    string[] AnalysisOptions,
    int CorrectAnalysisIndex,
    string AnalysisAnswerNote);

public static class ScienceExperimentsCatalog
{
    public static List<ScienceExperimentItem> GetAll() =>
    [
        new(
            "exp-celery",
            "Water Transport in Plants (Celery & Food Dye)",
            "Biology", "KS2",
            "Investigate how water travels upward from the base of a plant stem to the leaves.",
            "Wash hands after handling food colouring; ask an adult before slicing celery stems.",
            ["Fresh celery stalk with leaves", "Clear beaker of water", "Blue or red food colouring", "Ruler & stopwatch", "Magnifying glass"],
            "Time left in coloured water (hours)",
            "Height (cm) reached by dye inside stem xylem tubes",
            ["Same room temperature", "Same amount of water (150 ml)", "Freshly cut stem base"],
            [
                "Fill a clear glass beaker with 150 ml of water and stir in 10 drops of dark blue food colouring.",
                "Trim 2 cm cleanly off the bottom of a fresh celery stalk so transport tubes are open.",
                "Stand the celery upright in the dyed water in a warm, bright spot.",
                "Record dye height along the stem at 1, 3, and 6 hours, then slice across the stem to inspect coloured dots."
            ],
            """
            <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Celery water transport beaker setup">
              <rect x="82" y="74" width="106" height="92" rx="6" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
              <rect x="84" y="108" width="102" height="56" fill="#3B82F6" fill-opacity="0.45"/>
              <rect x="122" y="28" width="26" height="122" rx="4" fill="#86EFAC" stroke="#059669" stroke-width="1.8"/>
              <line x1="130" y1="146" x2="130" y2="42" stroke="#1D4ED8" stroke-width="2.5" stroke-dasharray="5 3"/>
              <line x1="140" y1="146" x2="140" y2="46" stroke="#1D4ED8" stroke-width="2.5" stroke-dasharray="5 3"/>
              <ellipse cx="118" cy="24" rx="18" ry="9" fill="#22C55E" stroke="#15803D"/>
              <ellipse cx="152" cy="24" rx="18" ry="9" fill="#22C55E" stroke="#15803D"/>
              <rect x="218" y="34" width="164" height="126" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
              <text x="230" y="58" fill="#0F172A" font-size="11" font-weight="700">Stem Cross-Section</text>
              <circle cx="300" cy="104" r="32" fill="#DCFCE7" stroke="#059669" stroke-width="1.8"/>
              <circle cx="286" cy="116" r="4" fill="#1D4ED8"/><circle cx="300" cy="122" r="4" fill="#1D4ED8"/>
              <circle cx="314" cy="116" r="4" fill="#1D4ED8"/><circle cx="300" cy="88" r="4" fill="#1D4ED8"/>
              <text x="300" y="150" text-anchor="middle" fill="#1D4ED8" font-size="9.5" font-weight="700">Blue dots = Xylem vessels</text>
            </svg>
            """,
            "What will happen when you slice the celery stem across after 6 hours?",
            [
                "Tiny blue dots (xylem tubes) appear in a ring and the leaf veins tint blue",
                "Only the outside skin turns blue while the inside stays completely dry",
                "The dye sinks to the bottom and never climbs above the waterline"
            ], 0,
            [
                new("1 hour", "150 ml blue water", "4.5 cm dye height", "Faint blue streaks visible at stem base"),
                new("3 hours", "150 ml blue water", "11.0 cm dye height", "Blue dye reaches upper stem"),
                new("6 hours", "150 ml blue water", "18.5 cm dye height", "Leaf edges & cross-section xylem dots bright blue")
            ],
            "Water evaporates through tiny leaf pores (transpiration), pulling a continuous column of water upward through hollow microscopic xylem vessels inside the stem.",
            "Why did water travel UPWARD against gravity inside the celery stalk?",
            ["Evaporation from leaves pulls water up through xylem tubes (transpiration pull)", "Gravity pushes blue dye upward", "Roots pumped air bubbles", "Food dye dissolves celery cells"], 0,
            "Transpiration evaporation at the leaves creates suction pulling water up xylem vessels."
        ),

        new(
            "exp-parachute",
            "Parachute Surface Area & Air Resistance Drop",
            "Physics", "KS2",
            "Investigate how changing the surface area of a parachute affects its fall time.",
            "Drop parachutes safely from a fixed standing height; keep the drop zone clear.",
            ["3 square plastic canopies (10×10, 20×20, 30×30 cm)", "Equal lengths of string (25 cm)", "Identical 20 g modelling clay mass", "Stopwatch & metre ruler"],
            "Surface area of the parachute canopy (cm²)",
            "Time taken to fall 2.0 metres (seconds)",
            ["Same drop height (2.0 m)", "Same hanging mass (20 g)", "Same string length & canopy material"],
            [
                "Construct three parachutes of area 100 cm², 400 cm², and 900 cm² using identical string and a 20 g clay weight.",
                "Hold the 100 cm² parachute at exactly 2.0 m height and release cleanly without pushing downward.",
                "Time the fall with a stopwatch; repeat 3 times and calculate the mean fall time.",
                "Repeat with the 400 cm² and 900 cm² canopies and compare mean fall times."
            ],
            DiagramLibrary.ForcesDiagram,
            "Which parachute canopy will take the LONGEST time to hit the floor?",
            [
                "The 900 cm² canopy — largest surface area catches the most air resistance",
                "The 100 cm² canopy — smallest canopy is lightest",
                "All three will land at the exact same time because the mass is 20 g"
            ], 0,
            [
                new("Small (10×10 cm)", "100 cm²", "0.85 s (mean)", "Fell rapidly; little air resistance"),
                new("Medium (20×20 cm)", "400 cm²", "1.62 s (mean)", "Noticeable slowing; steady descent"),
                new("Large (30×30 cm)", "900 cm²", "2.74 s (mean)", "Slowest, gentlest landing; maximum upward drag")
            ],
            "All three canopies experience the same downward gravitational weight, but the larger surface area collides with far more air particles per second, producing greater upward air resistance (drag) and a lower terminal velocity.",
            "Why must the clay mass stay at 20 g for all three canopies?",
            ["So it is a fair test — only surface area (independent variable) should change", "Because heavier clay disappears", "To make the stopwatch run faster", "Because gravity only pulls 20 g objects"], 0,
            "Keeping mass constant ensures any change in fall time is caused strictly by surface area."
        ),

        new(
            "exp-mixture",
            "Separating Sand, Salt & Iron Filings",
            "Chemistry", "KS2",
            "Design a multi-stage separation sequence to recover pure iron, sand, and salt crystals from one mixture.",
            "Wear safety goggles during heating/evaporation and never touch hot evaporating basins.",
            ["Mixture of sand, salt & iron filings", "Bar magnet in plastic bag", "Beaker of warm water & stirring rod", "Filter funnel & filter paper", "Evaporating dish & heat source"],
            "Separation physical technique used at each stage",
            "Pure substance isolated at each stage",
            ["Same original dry mixture mass (30 g)", "Clean filter paper for filtration"],
            [
                "Pass a magnet (wrapped in a thin bag) through the dry mixture to lift out magnetic iron filings.",
                "Add warm water to the remaining sand + salt and stir thoroughly so soluble salt dissolves.",
                "Pour the mixture through filter paper in a funnel: insoluble sand stays as residue; salty water passes through as filtrate.",
                "Gently heat the salty filtrate in an evaporating basin until water evaporates, leaving solid white salt crystals."
            ],
            """
            <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Filtration funnel separating sand from salty water">
              <polygon points="105,36 185,36 153,96 137,96" fill="#FEF3C7" stroke="#0F172A" stroke-width="1.8"/>
              <line x1="145" y1="96" x2="145" y2="118" stroke="#0F172A" stroke-width="3"/>
              <circle cx="145" cy="126" r="2.5" fill="#2563EB"/><circle cx="145" cy="136" r="2.5" fill="#2563EB"/>
              <rect x="108" y="122" width="74" height="50" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.8"/>
              <text x="145" y="60" text-anchor="middle" fill="#92400E" font-size="9.5" font-weight="700">Sand (Residue)</text>
              <text x="145" y="154" text-anchor="middle" fill="#1D4ED8" font-size="9.5" font-weight="700">Salt Filtrate</text>
              <rect x="215" y="34" width="168" height="134" rx="8" fill="#FFFFFF" stroke="#CBD5E1"/>
              <text x="226" y="58" fill="#0F172A" font-size="11" font-weight="700">3-Step Pipeline</text>
              <text x="226" y="84" fill="#7C3AED" font-size="10" font-weight="700">1. Magnet → Iron filings</text>
              <text x="226" y="110" fill="#D97706" font-size="10" font-weight="700">2. Filter → Insoluble sand</text>
              <text x="226" y="136" fill="#059669" font-size="10" font-weight="700">3. Evaporate → Salt crystals</text>
              <text x="226" y="156" fill="#64748B" font-size="9">All 3 physical changes are reversible!</text>
            </svg>
            """,
            "Why must you use the magnet BEFORE adding water?",
            [
                "Dry iron filings pull out cleanly; wet iron clumps with sand and starts rusting",
                "Magnets stop working near glass beakers",
                "Salt becomes magnetic when wet"
            ], 0,
            [
                new("Stage 1", "Magnet sweep", "9.8 g iron", "Grey metallic filings pulled out cleanly"),
                new("Stage 2", "Dissolve + Filter", "10.1 g sand", "Insoluble sand trapped on filter paper"),
                new("Stage 3", "Evaporate filtrate", "9.9 g salt", "White cubic salt crystals left in dish")
            ],
            "Each substance has a distinct physical property: iron is magnetic, sand is insoluble in water, and salt is soluble with a much higher boiling point than water — enabling complete physical separation.",
            "In filtration, why does salt pass through the filter paper while sand stays trapped?",
            ["Dissolved salt particles are tiny enough to fit through filter paper pores; sand grains are too large", "Salt melts the filter paper", "Sand is magnetic", "Water pushes sand upward"], 0,
            "Microscopic dissolved ions pass freely with water molecules through filter pores."
        ),

        new(
            "exp-cabbage-ph",
            "Red Cabbage Natural pH Indicator (Acids & Alkalis)",
            "Chemistry", "KS3",
            "Extract a natural pH indicator from red cabbage to classify household solutions as acidic, neutral, or alkaline.",
            "Wear safety goggles; do not taste any test solutions.",
            ["Chopped red cabbage & hot water", "Sieve & 5 clear test tubes", "Lemon juice & vinegar", "Pure distilled water", "Baking soda solution & soap solution"],
            "Type of household liquid tested",
            "Final indicator colour (Red/Pink = Acid, Purple = Neutral, Blue/Green/Yellow = Alkali)",
            ["Same volume of indicator (5 ml)", "Same volume of test liquid (10 ml)", "Clean dropper for each liquid"],
            [
                "Steep chopped red cabbage leaves in hot water for 10 minutes, then strain to collect deep purple anthocyanin indicator.",
                "Pour 10 ml of each test liquid into 5 labelled test tubes.",
                "Add 5 ml of purple cabbage indicator to each tube and swirl gently.",
                "Record the resulting colour and estimate each solution's pH value (1–14)."
            ],
            """
            <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="pH colour scale test tubes">
              <text x="200" y="24" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Red Cabbage Indicator pH Spectrum</text>
              <g text-anchor="middle" font-size="10" font-weight="700">
                <rect x="38" y="44" width="48" height="84" rx="18" fill="#EF4444" stroke="#991B1B" stroke-width="1.6"/>
                <text x="62" y="146" fill="#B91C1C">Lemon</text><text x="62" y="160" fill="#64748B" font-size="9">pH 2 (Acid)</text>
                <rect x="108" y="44" width="48" height="84" rx="18" fill="#F472B6" stroke="#BE185D" stroke-width="1.6"/>
                <text x="132" y="146" fill="#BE185D">Vinegar</text><text x="132" y="160" fill="#64748B" font-size="9">pH 3 (Acid)</text>
                <rect x="178" y="44" width="48" height="84" rx="18" fill="#7C3AED" stroke="#4C1D95" stroke-width="1.6"/>
                <text x="202" y="146" fill="#5B21B6">Water</text><text x="202" y="160" fill="#64748B" font-size="9">pH 7 (Neutral)</text>
                <rect x="248" y="44" width="48" height="84" rx="18" fill="#0D9488" stroke="#115E59" stroke-width="1.6"/>
                <text x="272" y="146" fill="#0F766E">Bicarb</text><text x="272" y="160" fill="#64748B" font-size="9">pH 9 (Alkali)</text>
                <rect x="318" y="44" width="48" height="84" rx="18" fill="#EAB308" stroke="#A16207" stroke-width="1.6"/>
                <text x="342" y="146" fill="#A16207">Soap</text><text x="342" y="160" fill="#64748B" font-size="9">pH 11 (Alkali)</text>
              </g>
            </svg>
            """,
            "What colour will purple cabbage indicator turn when mixed with acidic lemon juice?",
            [
                "Bright red / pink (acidic pH 2–3)",
                "Dark green / yellow (alkaline)",
                "It stays unchanged dark purple"
            ], 0,
            [
                new("Tube 1", "Lemon juice", "Bright Red", "Strong weak-organic acid (~pH 2)"),
                new("Tube 2", "Vinegar", "Pink-Red", "Ethanoic acid (~pH 3)"),
                new("Tube 3", "Distilled water", "Purple", "Neutral reference (pH 7)"),
                new("Tube 4", "Baking soda", "Blue-Green", "Weak alkali (~pH 9)")
            ],
            "Red cabbage contains anthocyanin pigment molecules that change shape and absorb different wavelengths of light depending on the concentration of H⁺ (acid) vs OH⁻ (alkali) ions.",
            "What happens to the pH if you slowly add alkaline baking soda into acidic vinegar?",
            ["Neutralisation occurs — pH rises toward 7 and CO₂ bubbles fizz", "pH drops to 0", "Nothing reacts", "The water freezes"], 0,
            "Acid + Carbonate neutralises the acid, raising pH toward 7 and releasing carbon dioxide gas."
        ),

        new(
            "exp-chromatography",
            "Paper Chromatography: Separating Ink Pigments",
            "Chemistry", "KS3",
            "Use paper chromatography to separate black felt-tip ink into its hidden component dyes and compute Rf values.",
            "Do not submerge the pencil baseline below the solvent surface.",
            ["Chromatography paper strip", "Black water-soluble pen & PENCIL", "Beaker with 1 cm water (solvent)", "Ruler & wooden splint"],
            "Type of ink pigment tested",
            "Distance travelled by each coloured spot (Rf value)",
            ["Same solvent (water)", "Same chromatography paper", "Baseline drawn in PENCIL (insoluble)"],
            [
                "Draw a horizontal baseline 2 cm from the bottom of the paper in PENCIL (never ink!).",
                "Place a small dark dot of black ink cleanly on the pencil baseline.",
                "Suspend the strip in a beaker containing 1 cm of water so the water sits BELOW the pencil line.",
                "Remove paper before water reaches the top, mark the solvent front, and measure Rf = (dye distance ÷ solvent distance)."
            ],
            """
            <svg viewBox="0 0 400 185" class="diagram-svg" role="img" aria-label="Paper chromatography strip and Rf formula">
              <rect x="64" y="18" width="104" height="150" rx="6" fill="#F8FAFC" stroke="#64748B" stroke-width="1.8"/>
              <rect x="66" y="138" width="100" height="28" fill="#DBEAFE"/>
              <rect x="92" y="24" width="48" height="130" fill="#FFFFFF" stroke="#CBD5E1"/>
              <line x1="92" y1="126" x2="140" y2="126" stroke="#475569" stroke-width="1.2"/>
              <line x1="92" y1="40" x2="140" y2="40" stroke="#2563EB" stroke-width="1.2" stroke-dasharray="3 2"/>
              <circle cx="116" cy="96" r="6" fill="#EAB308"/>
              <circle cx="116" cy="74" r="6" fill="#EC4899"/>
              <circle cx="116" cy="54" r="6" fill="#2563EB"/>
              <text x="176" y="44" fill="#1D4ED8" font-size="9.5" font-weight="700">← Solvent front (8.0 cm)</text>
              <text x="176" y="58" fill="#2563EB" font-size="9.5">Blue dye (6.4 cm → Rf = 0.80)</text>
              <text x="176" y="78" fill="#BE185D" font-size="9.5">Pink dye (4.8 cm → Rf = 0.60)</text>
              <text x="176" y="100" fill="#A16207" font-size="9.5">Yellow dye (2.4 cm → Rf = 0.30)</text>
              <text x="176" y="130" fill="#475569" font-size="9.5" font-weight="700">← Pencil baseline (0 cm)</text>
            </svg>
            """,
            "Why MUST the baseline be drawn in pencil rather than pen ink?",
            [
                "Pencil graphite is insoluble in water so it will not dissolve and smudge the chromatogram",
                "Pencil is darker than pen",
                "Pen ink evaporates in air"
            ], 0,
            [
                new("Yellow spot", "2.4 cm / 8.0 cm", "Rf = 0.30", "Least soluble / strongest attraction to paper"),
                new("Pink spot", "4.8 cm / 8.0 cm", "Rf = 0.60", "Medium solubility in water"),
                new("Blue spot", "6.4 cm / 8.0 cm", "Rf = 0.80", "Most soluble — travels furthest up paper")
            ],
            "Chromatography separates mixtures based on solubility in the mobile phase (solvent) vs attraction to the stationary phase (paper). More soluble dyes travel further and have higher Rf values (always between 0 and 1).",
            "A dye travels 5.0 cm while the solvent front travels 10.0 cm. What is its Rf value?",
            ["0.50", "2.0", "5.0", "15.0"], 0,
            "Rf = Distance moved by substance ÷ Distance moved by solvent = 5.0 ÷ 10.0 = 0.50."
        ),

        new(
            "exp-osmosis-gcse",
            "GCSE Required Practical: Osmosis in Potato Cylinders",
            "Biology", "GCSE",
            "Measure percentage mass change of potato cylinders in varying sugar concentrations to determine internal cell concentration.",
            "Take care using cork borers and scalpels on a cutting tile.",
            ["Fresh potato & cork borer", "5 boiling tubes (0.0, 0.2, 0.4, 0.6, 0.8 M sucrose)", "Electronic balance (0.01 g)", "Paper towels & ruler"],
            "Concentration of sucrose solution (mol/dm³)",
            "Percentage change in mass of potato cylinder (%)",
            ["Same cylinder length (30 mm) & diameter", "Same time submerged (40 min)", "Same temperature & gently blot dry before weighing"],
            [
                "Cut 5 uniform potato cylinders (30 mm long) with zero skin attached and record each exact initial mass.",
                "Place one cylinder into each sucrose concentration (0.0 M pure water up to 0.8 M concentrated sucrose) for 40 minutes.",
                "Remove each cylinder, gently pat surface water dry with a paper towel, and record final mass.",
                "Calculate % mass change = ((Final - Initial) ÷ Initial) × 100 and plot against sucrose concentration."
            ],
            DiagramLibrary.PlantCell,
            "What will happen to the potato cylinder placed in 0.0 M (pure distilled water)?",
            [
                "It GAINS mass and feels firm/turgid as water enters cells by osmosis",
                "It loses mass and shrivels",
                "Its mass stays exactly unchanged"
            ], 0,
            [
                new("0.0 M (Water)", "2.00 g → 2.30 g", "+15.0%", "Firm & turgid — net water entry by osmosis"),
                new("0.2 M Sucrose", "2.00 g → 2.08 g", "+4.0%", "Slight water entry"),
                new("0.4 M Sucrose", "2.00 g → 1.88 g", "-6.0%", "Net water exit — slightly soft"),
                new("0.8 M Sucrose", "2.00 g → 1.64 g", "-18.0%", "Flaccid — strong water loss by osmosis")
            ],
            "Where the plotted line crosses 0% mass change (~0.28 M), there is zero net osmosis — revealing the exact internal solute concentration inside the potato cells!",
            "Why do we calculate PERCENTAGE change in mass instead of raw grams changed?",
            ["Potato cylinders have slightly different starting masses, so percentage allows fair comparison", "Percentage is always positive", "Grams cannot be measured", "Osmosis only works in percentages"], 0,
            "Normalising against initial mass removes starting-size differences."
        ),

        new(
            "exp-rates-gcse",
            "GCSE Required Practical: Rates of Reaction (Surface Area & Acid)",
            "Chemistry", "GCSE",
            "Investigate how changing surface area of marble chips (CaCO₃) affects the rate of CO₂ gas production in hydrochloric acid.",
            "Wear safety goggles; handle dilute 1.0 M HCl safely.",
            ["Conical flask & delivery tube", "Gas syringe (100 cm³)", "Large marble chips vs crushed marble powder (5 g)", "25 cm³ of 1.0 M HCl", "Stopwatch"],
            "Surface area of calcium carbonate (large chips vs small chips vs powder)",
            "Volume of CO₂ gas collected every 10 seconds (cm³)",
            ["Same mass of CaCO₃ (5.0 g)", "Same acid volume (25 cm³) & concentration (1.0 M)", "Same starting temperature"],
            [
                "Measure 25 cm³ of 1.0 M hydrochloric acid into a conical flask connected to a gas syringe.",
                "Add 5.0 g of LARGE marble chips, insert the bung immediately, and start the stopwatch.",
                "Record total CO₂ gas volume in the syringe every 10 seconds until the reaction finishes.",
                "Repeat with 5.0 g of SMALL chips/powder and compare initial graph steepness."
            ],
            DiagramLibrary.StatsChart,
            "How does crushing marble into smaller chips change the gas volume–time curve?",
            [
                "Steeper initial gradient (faster rate), reaching the SAME final total volume of CO₂",
                "Higher final total volume of CO₂ gas",
                "Slower reaction with less gas"
            ], 0,
            [
                new("Large chips", "5.0 g CaCO₃", "18 cm³ at 30 s → 60 cm³ final", "Gentle slope — fewer exposed particles"),
                new("Small chips", "5.0 g CaCO₃", "42 cm³ at 30 s → 60 cm³ final", "Steeper slope — faster collision frequency"),
                new("Powder", "5.0 g CaCO₃", "59 cm³ at 30 s → 60 cm³ final", "Very rapid fizzing; identical 60 cm³ total")
            ],
            "Collision Theory: Crushing marble exposes far more surface particles to acid molecules, increasing the FREQUENCY of successful collisions per second — speeding the rate while total reactant mass keeps final CO₂ volume identical.",
            "According to Collision Theory, why does higher surface area speed up a chemical reaction?",
            ["More exposed particles increase the frequency of successful collisions per second", "Particles become heavier", "Activation energy drops to zero", "More acid is created"], 0,
            "Higher collision frequency per unit time produces a steeper initial rate of reaction."
        )
    ];
}
