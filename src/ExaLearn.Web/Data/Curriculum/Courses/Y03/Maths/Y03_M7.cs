namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_M7
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 3, Code: "Y3-M7",
        Title: "Measuring in the kitchen", DisplayOrder: 7,
        Lessons:
    [
        new LessonSpec(
            Code: "7.1",
            Title: "Read a measuring jug",
            SpecRef: "National Curriculum KS2 · Year 3 · Measurement",
            ConceptSummary: """
                A recipe asks for 350 millilitres of water. Stand the measuring jug on a flat surface and look across at the water level. Find two labelled marks and count the equal spaces between them. On this jug the gap from 0 to 100 ml has two equal spaces, so each small step is 50 ml.

                Pour to 300 ml and then fill one more small step. The same scale helps you find how much more will fit. If the jug holds 500 ml and contains 350 ml, the space left is 150 ml. One litre is 1,000 ml.
                """,
            DiagramSvg: MeasuringJug,
            DiagramCaption: "Pour or remove 50 ml at a time. Read the level and work out how much more the 500 ml jug can hold.",
            KeyRuleLabel: "Reading scales",
            KeyRuleFormula: "Value of one step = change between labels ÷ number of spaces",
            KeyRuleNote: "Use the water surface to read across to the scale.",
            ExamplePrompt: "A jug holds 200 ml. How many 50 ml pours will bring it to 350 ml?",
            Steps:
            [
                new("Step 1 · Find the increase", "350 − 200 = 150 ml."),
                new("Step 2 · Count the pours", "50 + 50 + 50 = 150 ml."),
                new("Step 3 · Check the level", "200 → 250 → 300 → 350 ml.")
            ],
            CommonPitfall: "Count the spaces between marks. Three marks from 0 through 50 to 100 make two equal spaces.",
            Questions:
            [
                new("Which unit is suitable for a spoonful of water?", ["Millilitres", "Kilometres", "Kilograms", "Centimetres"], 0,
                    "Millilitres measure small amounts of liquid."),
                new("How many millilitres are in a litre?", ["100", "1,000", "10", "500"], 1,
                    "One litre contains one thousand millilitres."),
                new("Where should your eye be when reading the jug?", ["High above it", "Looking up from the floor", "Level with the water surface", "Facing away from the scale"], 2,
                    "Looking straight across reduces reading errors from an angle."),
                new("From 100 to 200 ml there are two equal spaces. What is each space?", ["100 ml", "25 ml", "200 ml", "50 ml"], 3,
                    "The 100 ml difference is divided into two 50 ml steps."),
                new("A jug holds 250 ml. Add 50 ml. What is the new reading?", ["300 ml", "200 ml", "350 ml", "255 ml"], 0,
                    "Adding one 50 ml step to 250 reaches 300 ml."),
                new("The water is halfway between 400 and 500 ml. What is the reading?", ["425 ml", "450 ml", "550 ml", "405 ml"], 1,
                    "Half of the 100 ml interval is 50 ml, so add 50 to 400."),
                new("A 500 ml jug contains 150 ml. How much empty capacity remains?", ["650 ml", "150 ml", "350 ml", "250 ml"], 2,
                    "Subtract the water already in the jug from its full capacity."),
                new("Two full 500 ml jugs make how many litres?", ["2 litres", "½ litre", "10 litres", "1 litre"], 3,
                    "500 ml + 500 ml = 1,000 ml, which is one litre."),
                new("A jug starts with 450 ml. You pour out 100 ml twice. What remains?", ["250 ml", "350 ml", "200 ml", "550 ml"], 0,
                    "Two 100 ml pours remove 200 ml, so 450 − 200 = 250 ml."),
                new("A scale goes from 200 to 300 ml in five equal spaces. What is the next mark after 200?", ["250 ml", "220 ml", "205 ml", "240 ml"], 1,
                    "Each space is 100 ÷ 5 = 20 ml, so the next mark is 220 ml.")
            ],
            ModelKey: "y3-measuring-jug"),
        new LessonSpec(
            Code: "7.2",
            Title: "Weigh a parcel and subtract the tray",
            SpecRef: "National Curriculum KS2 · Year 3 · Measurement",
            ConceptSummary: """
                A kitchen scale measures mass. Grams are useful for small parcels and ingredients. One kilogram is 1,000 grams. An empty tray on a scale has mass of its own. With the parcel on top, the reading includes both the parcel and the tray.

                Here the tray is 100 g. Add a 250 g parcel and the scale reads 350 g. If you need the parcel mass alone, subtract the tray mass. A scale with a zero button can do this for you if you press it while just the empty tray is on the scale.
                """,
            DiagramSvg: ParcelScale,
            DiagramCaption: "Remove the parcel, zero the empty tray, then add the parcel again. Compare the two readings.",
            KeyRuleLabel: "Mass of the contents",
            KeyRuleFormula: "Parcel mass = total reading − empty tray mass",
            KeyRuleNote: "Zero an empty tray before adding the item you want to weigh.",
            ExamplePrompt: "A parcel and tray together read 600 g. The empty tray is 100 g. What is the parcel mass?",
            Steps:
            [
                new("Step 1 · Read the total", "Tray + parcel = 600 g."),
                new("Step 2 · Remove the tray mass", "600 − 100 = 500 g."),
                new("Step 3 · Check by adding", "500 g + 100 g = 600 g.")
            ],
            CommonPitfall: "A zero reading after you zero the tray does not mean the tray has lost mass. The scale is subtracting that starting amount.",
            Questions:
            [
                new("Which unit measures mass?", ["Millilitres", "Grams", "Seconds", "Centimetres"], 1,
                    "Grams are a unit of mass, useful for small objects."),
                new("How many grams equal one kilogram?", ["100", "10", "1,000", "500"], 2,
                    "One kilogram is the same mass as one thousand grams."),
                new("A 50 g bowl is empty on an ordinary scale. What should it read before zeroing?", ["0 g", "100 g", "500 g", "50 g"], 3,
                    "The empty bowl still has its own mass of 50 grams."),
                new("A 200 g box sits on a 50 g tray. What is the combined mass?", ["250 g", "150 g", "200 g", "50 g"], 0,
                    "Add the two masses to find the total on the scale."),
                new("A bowl and flour weigh 450 g. The bowl is 150 g. How much flour is there?", ["600 g", "300 g", "450 g", "150 g"], 1,
                    "Subtracting the bowl gives 450 − 150 = 300 g of flour."),
                new("When should you zero a tray to weigh its contents alone?", ["After adding the contents", "While lifting the scale", "With the empty tray on the scale", "Only after writing down a guess"], 2,
                    "Zeroing with the empty tray on discounts that tray’s mass."),
                new("Which is heavier, 1 kg or 850 g?", ["850 g by 150 g", "1 kg by 850 g", "They are equal", "1 kg by 150 g"], 3,
                    "Convert 1 kg to 1,000 g, then subtract 850 g."),
                new("A zeroed bowl receives 125 g of rice and 75 g more. What will the display show?", ["200 g", "50 g", "125 g", "75 g"], 0,
                    "The zeroed bowl adds nothing to the reading, so add the two rice masses."),
                new("A tray and fruit read 720 g. After removing 200 g of fruit, what does the scale read?", ["920 g", "520 g", "200 g", "720 g"], 1,
                    "The tray stays on the scale while 200 g is taken away."),
                new("A 100 g tray and a bag together read 1 kg. What is the bag mass?", ["1,100 g", "100 g", "900 g", "990 g"], 2,
                    "One kilogram is 1,000 g. Subtract the 100 g tray to get 900 g.")
            ],
            ModelKey: "y3-parcel-scale")
    ]);

    private const string MeasuringJug = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A 500 ml jug marked every 50 ml contains 300 ml. The horizontal surface lines up with the 300 ml mark.">
          <text x="200" y="21" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Measuring jug</text>
          <rect x="136" y="92" width="124" height="72" rx="0" fill="#DBEAFE" stroke="none" stroke-width="2" data-part="water"/>
          <path d="M115 36l18 8v121h130V43h-18 M264 50h24q20 0 14 24t-39 19" fill="none" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g>
            <path d="M245 164h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="168" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">0</text>
          </g>
          <g>
            <path d="M245 152h12" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g>
            <path d="M245 140h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="144" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">100</text>
          </g>
          <g>
            <path d="M245 128h12" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g>
            <path d="M245 116h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="120" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">200</text>
          </g>
          <g>
            <path d="M245 104h12" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g>
            <path d="M245 92h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="96" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">300</text>
          </g>
          <g>
            <path d="M245 80h12" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g>
            <path d="M245 68h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="72" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">400</text>
          </g>
          <g>
            <path d="M245 56h12" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g>
            <path d="M245 44h18" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="104" y="48" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">500</text>
          </g>
          <text x="104" y="28" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">ml</text>
          <text x="200" y="192" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">300 ml of water</text>
        </svg>
        """;

    private const string ParcelScale = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A parcel rests on a 100 g tray on a digital scale. The parcel weighs 250 g and the display reads 350 g.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">The packing table</text>
          <rect x="152" y="44" width="96" height="48" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="2" data-part="parcel"/>
          <text x="200" y="73" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="tag">Parcel</text>
          <rect x="121" y="94" width="158" height="10" rx="3" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="316" y="105" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">100 g tray</text>
          <rect x="139" y="107" width="122" height="48" rx="7" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <rect x="155" y="117" width="90" height="26" rx="3" fill="#FFFFFF" stroke="#64748B" stroke-width="2"/>
          <text x="200" y="136" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="reading">350 g</text>
          <text x="200" y="182" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Scale includes the tray</text>
        </svg>
        """;
}
