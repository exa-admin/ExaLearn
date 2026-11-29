namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_S2
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 9, Code: "Y9-S2",
        Title: "Mass and volume", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Use density to compare samples",
                SpecRef: "ExaLearn · Year 9 Science · Density",
                ConceptSummary: "Density measures how much mass is packed into each unit of volume. Samples of the same uniform material can have different masses but the same density. Choose a consistent pair of units, and compare results under similar physical conditions. A result in g/cm³ gives the mass of one cubic centimetre of the sample on average. Dividing mass 54 g by volume 6 cm³ gives density 9 g/cm³.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Dividing mass 54 g by volume 6 cm³ gives density 9 g/cm³.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">density = mass ÷ volume</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Dividing mass 54 g by volume 6 cm³ gives</text>
                    <text x="178" y="132" fill="#182845" font-size="13">density 9 g/cm³.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">9</text>
                    </svg>
                    """,
                DiagramCaption: "Dividing mass 54 g by volume 6 cm³ gives density 9 g/cm³.",
                KeyRuleLabel: "Density",
                KeyRuleFormula: "density = mass ÷ volume",
                KeyRuleNote: "A result in g/cm³ gives the mass of one cubic centimetre of the sample on average.",
                ExamplePrompt: "A sample has mass 54 g and volume 6 cm³. What is its density in g/cm³?",
                Steps:
                [
                    new("Identify the quantities", "A sample has mass 54 g and volume 6 cm³. What is its density in g/cm³?"),
                    new("Choose a rule", "density = mass ÷ volume. A result in g/cm³ gives the mass of one cubic centimetre of the sample on average."),
                    new("Calculate and interpret", "Dividing mass 54 g by volume 6 cm³ gives density 9 g/cm³.")
                ],
                CommonPitfall: "A heavier sample can be less dense if its volume is sufficiently larger.",
                Questions:
                [
                    new("Which instrument directly measures mass?",
                        ["Thermometer", "Stopwatch", "Balance", "Measuring cylinder"], 2,
                        "A balance gives mass, while volume requires a separate measurement."),
                    new("A sample has mass 120 g and volume 15 cm³. What is its density in g/cm³?",
                        ["9", "8", "120", "15"], 1,
                        "Dividing mass 120 g by volume 15 cm³ gives density 8 g/cm³."),
                    new("A sample has mass 63 g and volume 9 cm³. What is its density in g/cm³?",
                        ["7", "54", "72", "567"], 0,
                        "Dividing mass 63 g by volume 9 cm³ gives density 7 g/cm³."),
                    new("Cut a uniform block in half. What happens to its density?",
                        ["It doubles", "It halves", "It becomes zero", "It stays the same"], 3,
                        "Both mass and volume halve so their ratio is unchanged."),
                    new("A uniform material has density 3 g/cm³ and volume 20 cm³. What is its mass in grams?",
                        ["20", "61", "60", "3"], 2,
                        "At 3 grams per cubic centimetre, 20 cubic centimetres have mass 60 grams."),
                    new("A sample has mass 48 g and volume 16 cm³. What is its density in g/cm³?",
                        ["768", "3", "32", "64"], 1,
                        "Dividing mass 48 g by volume 16 cm³ gives density 3 g/cm³."),
                    new("Which units describe density?",
                        ["kg/m³", "kg × m³", "m/s", "N/m"], 0,
                        "Density is mass per unit volume, such as kilograms per cubic metre."),
                    new("A uniform material has density 8 g/cm³ and volume 7 cm³. What is its mass in grams?",
                        ["8", "7", "57", "56"], 3,
                        "At 8 grams per cubic centimetre, 7 cubic centimetres have mass 56 grams."),
                    new("A sample has mass 96 g and volume 12 cm³. What is its density in g/cm³?",
                        ["108", "1152", "8", "84"], 2,
                        "Dividing mass 96 g by volume 12 cm³ gives density 8 g/cm³."),
                    new("A uniform material has density 5 g/cm³ and volume 12 cm³. What is its mass in grams?",
                        ["12", "60", "17", "5"], 1,
                        "At 5 grams per cubic centimetre, 12 cubic centimetres have mass 60 grams.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Measure the density of an irregular solid",
                SpecRef: "ExaLearn · Year 9 Science · Evidence and reasoning",
                ConceptSummary: "Density calculations require a mass and a volume for the same object. For an irregular waterproof solid, measure the volume displaced when it is fully submerged. Record both cylinder readings with units and subtract the first from the second. A waterproof pebble has a mass of 54 g. Water in a measuring cylinder rises from 30 to 50 mL when the pebble is submerged. Work out its density and consider possible measurement errors.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Use displacement for volume and divide mass by that volume.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Mass</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The balance reads 54 g.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Initial volume</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Water stands at 30 mL before the pebble</text>
                    <text x="178" y="132" fill="#182845" font-size="13">is added.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Displaced volume</text>
                    <text x="178" y="166" fill="#182845" font-size="13">The level rises by 20 mL, equal to 20</text>
                    <text x="178" y="183" fill="#182845" font-size="13">cm³.</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Density</text>
                    <text x="178" y="217" fill="#182845" font-size="13">54 g divided by 20 cm³ gives 2.7 g/cm³.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Use displacement for volume and divide mass by that volume.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Use displacement for volume and divide mass by that volume.",
                KeyRuleNote: "A waterproof pebble has a mass of 54 g. Water in a measuring cylinder rises from 30 to 50 mL when the pebble is submerged. Work out its density and consider possible measurement errors.",
                ExamplePrompt: "A waterproof pebble has a mass of 54 g. Water in a measuring cylinder rises from 30 to 50 mL when the pebble is submerged. Work out its density and consider possible measurement errors.",
                Steps:
                [
                    new("Mass", "The balance reads 54 g. The balance measures mass and the value is recorded in grams."),
                    new("Initial volume", "Water stands at 30 mL before the pebble is added. The initial reading gives the volume of water without the pebble."),
                    new("Displaced volume", "The level rises by 20 mL, equal to 20 cm³. The increase in water level corresponds to the volume displaced."),
                    new("Density", "54 g divided by 20 cm³ gives 2.7 g/cm³. Density is the mass per unit volume of the sample.")
                ],
                CommonPitfall: "Using the final water reading as the pebble’s volume includes the original water.",
                Questions:
                [
                    new("A balance is zeroed before the stone is placed on it. Which measurement step fits?",
                        ["Density", "Mass", "Initial volume", "Displaced volume"], 1,
                        "The balance measures mass and the value is recorded in grams."),
                    new("A reading is taken before immersion. Which measurement step fits?",
                        ["Mass", "Initial volume", "Displaced volume", "Density"], 1,
                        "The initial reading gives the volume of water without the pebble."),
                    new("The final reading minus the starting reading is calculated. Which measurement step fits?",
                        ["Initial volume", "Displaced volume", "Density", "Mass"], 1,
                        "The increase in water level corresponds to the volume displaced."),
                    new("Mass is divided by the displaced volume. Which measurement step fits?",
                        ["Displaced volume", "Density", "Mass", "Initial volume"], 1,
                        "Density is the mass per unit volume of the sample."),
                    new("An air bubble sticks to the pebble. How will its measured density change?",
                        ["It becomes zero", "It will be underestimated", "It will be overestimated", "It must double"], 1,
                        "Extra displaced water increases the apparent volume and lowers the calculated density."),
                    new("Which case note supplies the numerator of the density calculation?",
                        ["The balance reads 54 g.", "Water stands at 30 mL before the pebble is added.", "The level rises by 20 mL, equal to 20 cm³.", "54 g divided by 20 cm³ gives 2.7 g/cm³."], 0,
                        "The balance measures mass and the value is recorded in grams. The balance reads 54 g."),
                    new("Which case note sets the baseline for displacement?",
                        ["Water stands at 30 mL before the pebble is added.", "The level rises by 20 mL, equal to 20 cm³.", "54 g divided by 20 cm³ gives 2.7 g/cm³.", "The balance reads 54 g."], 0,
                        "The initial reading gives the volume of water without the pebble. Water stands at 30 mL before the pebble is added."),
                    new("Which case note gives the submerged object’s volume?",
                        ["The level rises by 20 mL, equal to 20 cm³.", "54 g divided by 20 cm³ gives 2.7 g/cm³.", "The balance reads 54 g.", "Water stands at 30 mL before the pebble is added."], 0,
                        "The increase in water level corresponds to the volume displaced. The level rises by 20 mL, equal to 20 cm³."),
                    new("Which case note combines mass and volume into one material property?",
                        ["54 g divided by 20 cm³ gives 2.7 g/cm³.", "The balance reads 54 g.", "Water stands at 30 mL before the pebble is added.", "The level rises by 20 mL, equal to 20 cm³."], 0,
                        "Density is the mass per unit volume of the sample. 54 g divided by 20 cm³ gives 2.7 g/cm³."),
                    new("Why avoid a sample that dissolves in the water?",
                        ["Its original solid volume cannot be measured reliably this way", "All soluble samples have zero mass", "The scale changes units", "Water stops being a liquid"], 0,
                        "Dissolving changes the object whose displacement should be measured.")
                ])
        ]);
}
