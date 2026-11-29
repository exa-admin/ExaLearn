namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_M5
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 4, Code: "Y4-M5",
        Title: "Garden plans on squared paper", DisplayOrder: 5,
        Lessons:
    [
        new LessonSpec(
            Code: "5.1",
            Title: "Cover a garden with square tiles",
            SpecRef: "National Curriculum KS2 · Year 4 · Measurement",
            ConceptSummary: """
                To measure the area of a flat shape, count how many equal squares cover it without gaps or overlaps. Each square in this garden plan stands for a tile one metre long and one metre wide. Its area is one square metre, written 1 m².

                A rectangular patio has three rows with four tiles in every row. You could count all twelve squares. You could also add 4 + 4 + 4 or multiply 3 × 4. All three methods measure the same covered space. Change the number of rows or columns and see which tiles are added.
                """,
            DiagramSvg: TiledPatio,
            DiagramCaption: "Change the rows and columns of the patio. Count the tiles in a new row before reading the total area.",
            KeyRuleLabel: "Rectangular area",
            KeyRuleFormula: "Number of rows × squares in each row = total squares",
            KeyRuleNote: "Use square metres for area when each tile is 1 m by 1 m.",
            ExamplePrompt: "A patio with 3 rows of 4 tiles gains one whole row. How much area does the new row add?",
            Steps:
            [
                new("Step 1 · Count the old patio", "3 × 4 = 12 m²."),
                new("Step 2 · Count the added row", "One row contains 4 tiles, covering 4 m²."),
                new("Step 3 · Check the new patio", "4 × 4 = 16 m². The increase is 4 m².")
            ],
            CommonPitfall: "Counting just the outside edges measures the boundary. For area, include every square inside the boundary.",
            Questions:
            [
                new("What does area measure?", ["The surface covered", "The distance around the outside", "The time to build", "The height of a fence"], 0,
                    "Area measures the amount of flat surface a shape covers."),
                new("Which unit measures area?", ["Metres", "Square metres", "Seconds", "Litres"], 1,
                    "A square metre is the area of a 1 m by 1 m square."),
                new("A single row has 6 square-metre tiles. What area does it cover?", ["12 m²", "1 m²", "6 m²", "36 m²"], 2,
                    "Each of the six tiles contributes one square metre."),
                new("Two rows each contain 5 tiles. How many tiles are there?", ["7", "12", "25", "10"], 3,
                    "Two groups of five make 2 × 5 = 10 tiles."),
                new("Which arrangement covers 15 m² with square-metre tiles?", ["3 rows of 5", "3 rows of 4", "5 rows of 5", "2 rows of 7"], 0,
                    "Three equal rows of five tiles cover fifteen square metres."),
                new("A pupil counts 4 rows of 6 tiles as 10. Which operation is needed?", ["6 − 4", "4 × 6", "4 + 6", "6 ÷ 4"], 1,
                    "Each row contains six tiles, so six is counted four times."),
                new("A garden has 5 rows of 3 tiles. One more row is added. What area is added?", ["5 m²", "8 m²", "3 m²", "15 m²"], 2,
                    "Each complete row contains three one-square-metre tiles."),
                new("A plan has 18 squares in 3 equal rows. How many are in each row?", ["9", "15", "21", "6"], 3,
                    "Share the 18 squares equally among three rows to get six per row."),
                new("Can 2 rows of 6 and 3 rows of 4 have the same area?", ["Yes, both cover 12 squares", "No, the longer row always wins", "No, more rows always wins", "Yes, both cover 10 squares"], 0,
                    "Multiplying the number of rows by the row length gives twelve for each."),
                new("A 4 by 5 tiled rectangle has one tile missing. How many squares are covered?", ["20", "19", "18", "9"], 1,
                    "A full rectangle would cover 20 squares. Subtract the missing tile.")
            ],
            ModelKey: "y4-garden-area"),
        new LessonSpec(
            Code: "5.2",
            Title: "Build two gardens with the same fence",
            SpecRef: "National Curriculum KS2 · Year 4 · Measurement",
            ConceptSummary: """
                Perimeter is the distance all the way around a shape. Imagine laying twelve fence panels, each one metre long, around a rectangular vegetable patch. A rectangle with sides 4 m and 2 m uses 4 + 2 + 4 + 2 = 12 m of fence.

                Could the same panels make a different garden? A square with sides of 3 m also uses 12 m. Count the square-metre planting spaces inside both gardens. The first has eight and the square has nine. Keeping the perimeter fixed can still change the area.
                """,
            DiagramSvg: GardenFence,
            DiagramCaption: "Rearrange twelve fixed fence panels into three rectangles. Compare the number of planting squares inside.",
            KeyRuleLabel: "Rectangular perimeter",
            KeyRuleFormula: "Two lengths + two widths = perimeter",
            KeyRuleNote: "Perimeter uses metres. Area uses square metres.",
            ExamplePrompt: "A gardener has twelve 1 m panels. Can the gardener enclose more than 8 m²?",
            Steps:
            [
                new("Step 1 · Try a square", "Use 3 m for each side."),
                new("Step 2 · Check the panels", "3 + 3 + 3 + 3 = 12 m."),
                new("Step 3 · Count the space", "3 × 3 = 9 m², one more than 8 m².")
            ],
            CommonPitfall: "Counting along just one length and one width gives half the perimeter. Follow the fence back to where you started.",
            Questions:
            [
                new("What is the perimeter of a garden?", ["The number of plants", "The distance around its boundary", "The surface covered", "The longest side only"], 1,
                    "The perimeter follows the complete outside boundary."),
                new("Which unit suits the length of a garden fence?", ["Square metres", "Litres", "Metres", "Grams"], 2,
                    "Fence length is a distance, measured in units such as metres."),
                new("A square has sides of 5 m. What is its perimeter?", ["25 m", "10 m", "5 m", "20 m"], 3,
                    "Add four equal sides, giving 4 × 5 = 20 m."),
                new("A garden is 6 m long and 2 m wide. What is its perimeter?", ["16 m", "12 m", "8 m", "24 m"], 0,
                    "There are two lengths and two widths, so 6 + 2 + 6 + 2 = 16."),
                new("Which rectangle also has a 16 m perimeter?", ["5 m by 2 m", "5 m by 3 m", "6 m by 3 m", "4 m by 3 m"], 1,
                    "Two lots of 5 + 3 give 16 metres of boundary."),
                new("A 1 m by 5 m rectangle uses 12 m of fence. What area is inside?", ["12 m²", "6 m²", "5 m²", "10 m²"], 2,
                    "One row of five square-metre spaces covers five square metres."),
                new("A square uses 24 one-metre panels. What is one side?", ["12 m", "4 m", "8 m", "6 m"], 3,
                    "Divide the total fence length by the four equal sides."),
                new("A rectangle has perimeter 18 m and length 6 m. How wide is it?", ["3 m", "6 m", "12 m", "9 m"], 0,
                    "Two lengths use 12 m, leaving 6 m for two widths of 3 m."),
                new("A 2 by 6 and a 3 by 5 garden both use 16 m of fence. Which has more area?", ["The 2 by 6 garden", "The 3 by 5 garden", "Both have equal area", "Neither has an area"], 1,
                    "Three times five is 15 m², compared with 12 m² for two times six."),
                new("Why can two rectangular gardens with the same fence length hold different amounts of turf?", ["Turf is measured only in metres", "The number of corners must change", "Their side lengths can give different areas", "A rectangle has only two sides"], 2,
                    "Equal sums of length and width can have different products.")
            ],
            ModelKey: "y4-garden-fence")
    ]);

    private const string TiledPatio = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A rectangular patio shows three rows of four equal square-metre tiles, twelve square metres altogether.">
          <text x="200" y="21" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">One tile covers 1 m²</text>
          <g data-part="tiles">
            <rect x="148" y="48" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="174" y="48" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="200" y="48" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="226" y="48" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="148" y="74" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="174" y="74" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="200" y="74" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="226" y="74" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="148" y="100" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="174" y="100" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="200" y="100" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="226" y="100" width="26" height="26" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
          </g>
          <text x="200" y="184" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">3 rows of 4 = 12 m²</text>
        </svg>
        """;

    private const string GardenFence = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A four-metre by two-metre rectangle encloses eight square metres with a twelve-metre fence.">
          <text x="200" y="23" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Twelve one-metre fence panels</text>
          <g data-part="tiles">
            <rect x="140" y="61" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="170" y="61" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="200" y="61" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="230" y="61" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="140" y="91" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="170" y="91" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="200" y="91" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
            <rect x="230" y="91" width="30" height="30" rx="0" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
          </g>
          <rect x="140" y="61" width="120" height="60" rx="0" fill="none" stroke="#B45309" stroke-width="2" data-part="fence"/>
          <text x="200" y="169" text-anchor="middle" font-size="13" font-weight="600" fill="#B45309" data-part="out">4 + 2 + 4 + 2 = 12 m</text>
          <text x="200" y="191" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="area">8 planting squares</text>
        </svg>
        """;
}
