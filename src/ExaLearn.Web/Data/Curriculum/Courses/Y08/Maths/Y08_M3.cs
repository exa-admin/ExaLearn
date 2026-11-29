namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Reverse percentages, interest and density.</summary>
public static class Y08_M3
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M3",
        Title: "Reverse Percentages, Interest & Density",
        DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Reverse Percentages: Finding the Original Amount",
                SpecRef: "National Curriculum KS3 · Ratio, proportion and rates of change: original value problems",
                ConceptSummary: """
                    A reverse percentage question gives you the amount after a percentage change and asks for the original amount. The key fact is that the original is always 100%. After 20% off, a sale price is 80% of the original, so the multiplier is 0.8. After a 10% rise, a salary is 110% of the old salary, so the multiplier is 1.1.

                    In Year 7 you multiplied to make a change: original × multiplier = new amount. To go backwards, undo the multiplication by dividing: original = new amount ÷ multiplier. A coat costing £64 after 20% off was £64 ÷ 0.8 = £80. A salary of £33,000 after a 10% rise was £33,000 ÷ 1.1 = £30,000. A price of £90 including 20% VAT was £90 ÷ 1.2 = £75 before VAT.

                    The bar model shows why you cannot just add 20% back on. £64 fills 4 of the 5 parts of the original bar, so each 20% part is £64 ÷ 4 = £16 and the whole bar is 5 × £16 = £80. Adding 20% of £64 gives only £76.80, because 20% of £64 is a smaller piece than 20% of £80.

                    Key words: multiplier (the number you multiply by to make a percentage change), original amount (the value before the change).
                    """,
                DiagramSvg: ReverseBarModel,
                DiagramCaption: "The sale price £64 fills 4 of the 5 equal parts of the original price, so each part is £16 and the original is £80. Adding 20% of £64 back on gives the wrong answer, £76.80.",
                KeyRuleLabel: "Reverse percentages",
                KeyRuleFormula: "Original amount = new amount ÷ multiplier",
                KeyRuleNote: "The original is always 100%. A decrease of r% has multiplier (100 − r) ÷ 100; an increase of r% has multiplier (100 + r) ÷ 100. Check by multiplying your answer by the multiplier.",
                ExamplePrompt: "In a sale, a coat is reduced by 20%. It now costs £64. Find the original price of the coat.",
                Steps:
                [
                    new("Step 1 · Percentage left", "100% − 20% = 80% of the original"),
                    new("Step 2 · Write the multiplier", "80% = 0.8"),
                    new("Step 3 · Set up the equation", "original × 0.8 = £64"),
                    new("Step 4 · Divide to reverse", "original = £64 ÷ 0.8 = £80"),
                    new("Step 5 · Check", "£80 × 0.8 = £64 ✓")
                ],
                CommonPitfall: "Finding 20% of the sale price and adding it back on: £64 + £12.80 = £76.80. The 20% was taken off the original £80, not off £64, so the two pieces are different sizes. Decide what percentage the new amount is of the original, turn it into a multiplier and divide. Then check by multiplying back.",
                Questions:
                [
                    new("A pair of trainers is reduced by 30% in a sale. What percentage of the original price is the sale price?",
                        ["70%", "130%", "30%", "100%"], 0,
                        "The original is 100%, and taking off 30% leaves 100% − 30% = 70%. 30% is the amount removed, not the amount left, and 130% would be a 30% increase."),
                    new("A price has increased by 15%. Which calculation finds the original price from the new price?",
                        ["New price × 1.15", "New price ÷ 0.85", "New price ÷ 1.15", "New price × 0.85"], 2,
                        "After a 15% increase the new price is 115% of the original, so original × 1.15 = new price. Undo it by dividing by 1.15. Multiplying by 1.15 applies the increase a second time, and 0.85 is the multiplier for a decrease."),
                    new("Which statement about reverse percentage problems is correct?",
                        ["The new amount always represents 100%", "You add the percentage back onto the new amount", "You divide by the percentage itself, such as 20", "The original amount always represents 100%"], 3,
                        "Percentage changes are worked out from the original, so the original is 100% and the new amount is 80%, 115% or whatever the change makes it. Adding the percentage back on wrongly treats the new amount as 100%."),
                    new("After a 25% discount, a bike costs £180. What was its original price?",
                        ["£225", "£240", "£135", "£720"], 1,
                        "£180 is 75% of the original, so £180 ÷ 0.75 = £240 (check: £240 × 0.75 = £180). £225 comes from adding 25% of £180 back on; £720 comes from dividing by 0.25."),
                    new("A house is worth £276,000 after its value rose by 15%. What was it worth before the rise?",
                        ["£234,600", "£317,400", "£240,000", "£41,400"], 2,
                        "The new value is 115% of the original, so £276,000 ÷ 1.15 = £240,000 (check: £240,000 × 1.15 = £276,000). Taking 15% off £276,000 gives £234,600, which wrongly uses the new value as 100%."),
                    new("A TV costs £420 including VAT at 20%. What is its price before VAT?",
                        ["£504", "£336", "£400", "£350"], 3,
                        "The price including VAT is 120% of the price before VAT, so £420 ÷ 1.2 = £350. Taking 20% off £420 gives £336, but the VAT was worked out on £350, not on £420."),
                    new("Sam says: \"A jacket costs £54 after 40% off, so the original price was £54 × 1.4 = £75.60.\" What is the correct original price?",
                        ["£90", "£75.60", "£135", "£32.40"], 0,
                        "After 40% off, £54 is 60% of the original, so £54 ÷ 0.6 = £90 (check: £90 × 0.6 = £54). Sam added 40% of the sale price instead. £135 comes from dividing by 0.4, which treats £54 as the 40% that was taken off."),
                    new("The number of pupils at a school rose by 8% to 1,215. How many new pupils joined?",
                        ["97", "1,125", "90", "1,312"], 2,
                        "The original number was 1,215 ÷ 1.08 = 1,125, so 1,215 − 1,125 = 90 pupils joined. 1,125 is the original roll, not the number who joined; 97 is 8% of 1,215 (97.2) rounded, which uses the new total as 100%."),
                    new("In a sale, every item is reduced by 35%. A lamp now costs £39. How much money has been taken off the lamp's price?",
                        ["£13.65", "£21", "£60", "£111.43"], 1,
                        "£39 is 65% of the original, so the original was £39 ÷ 0.65 = £60 and the reduction is £60 − £39 = £21. £13.65 is 35% of £39, which wrongly treats the sale price as 100%; £60 is the original price, not the reduction."),
                    new("Shop A sells a phone for £272 after a 20% reduction. Shop B sells the same phone for £300 after a 25% reduction. Which shop had the higher original price, and by how much?",
                        ["Shop B, by £48.60", "Shop B, by £28", "Shop A, by £60", "Shop B, by £60"], 3,
                        "Shop A: £272 ÷ 0.8 = £340. Shop B: £300 ÷ 0.75 = £400. So Shop B's original price was £60 higher. £48.60 comes from adding the percentages back onto the sale prices (£326.40 and £375).")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Density, Mass and Volume",
                SpecRef: "National Curriculum KS3 · Ratio, proportion and rates of change: compound units (density)",
                ConceptSummary: """
                    Density tells you how much mass is packed into each unit of volume. A density of 2.7 g/cm³ means every cubic centimetre of the material has a mass of 2.7 grams. It is a compound unit, like speed in km/h, and the unit tells you the calculation: grams divided by cubic centimetres.

                    The formula is D = M ÷ V, which rearranges to M = D × V and V = M ÷ D. In the formula triangle, M sits on top with D and V side by side underneath. Cover the value you want: two letters side by side means multiply, one above the other means divide. The units must match, so if the density is in g/cm³, convert kilograms to grams first (1 kg = 1,000 g).

                    An aluminium block measures 5 cm by 4 cm by 2 cm and has a mass of 108 g. Its volume is 5 × 4 × 2 = 40 cm³, so its density is 108 ÷ 40 = 2.7 g/cm³. Water has a density of 1 g/cm³. A solid object denser than water sinks and one less dense floats, so this block sinks.

                    Key words: density (mass per unit volume), compound unit (a unit made from two others, such as g/cm³).
                    """,
                DiagramSvg: AluminiumBlockDensity,
                DiagramCaption: "Find the volume of the block first, then divide the mass by it. In the triangle, M is above D and V, so D = M ÷ V. 2.7 g/cm³ is more than water's 1 g/cm³, so the block sinks.",
                KeyRuleLabel: "Density, mass and volume",
                KeyRuleFormula: "D = M ÷ V    M = D × V    V = M ÷ D",
                KeyRuleNote: "Units must match: grams with cm³ gives g/cm³, kilograms with m³ gives kg/m³. Water has a density of 1 g/cm³ (1,000 kg/m³); a solid denser than water sinks.",
                ExamplePrompt: "An aluminium block measures 5 cm by 4 cm by 2 cm and has a mass of 108 g. Find its density, and decide whether it floats in water (density 1 g/cm³).",
                Steps:
                [
                    new("Step 1 · Find the volume", "V = 5 × 4 × 2 = 40 cm³"),
                    new("Step 2 · Choose the formula", "D = M ÷ V"),
                    new("Step 3 · Substitute and divide", "D = 108 ÷ 40 = 2.7 g/cm³"),
                    new("Step 4 · Compare with water", "2.7 > 1, so the block sinks")
                ],
                CommonPitfall: "Dividing the wrong way round: 40 ÷ 108 = 0.37 would wrongly suggest the block floats. Mass goes on top, just as grams come first in g/cm³. Also make the units match before dividing: a mass of 1.5 kg with a volume in cm³ must become 1,500 g first.",
                Questions:
                [
                    new("What does a density of 8 g/cm³ mean?",
                        ["Each cubic centimetre has a mass of 8 g", "Each gram takes up 8 cm³", "The object has a mass of 8 g", "The object has a volume of 8 cm³"], 0,
                        "Density is mass per unit volume, so 8 g/cm³ means 8 grams in every cm³. On its own it tells you nothing about the total mass or volume, and 'each gram takes up 8 cm³' has the division upside down."),
                    new("Which formula gives the volume of an object from its mass and density?",
                        ["V = D × M", "V = D ÷ M", "V = M ÷ D", "V = M − D"], 2,
                        "Cover V in the triangle: M is above D, so V = M ÷ D. Check with units: g ÷ g/cm³ = cm³. V = D ÷ M has the division upside down, and V = D × M would give units of g²/cm³."),
                    new("Which of these is a correct unit for density?",
                        ["cm³/g", "kg/m³", "kg × m³", "g/cm²"], 1,
                        "Density is mass ÷ volume, so its unit is a mass unit over a volume unit, such as kg/m³ or g/cm³. cm³/g is volume ÷ mass, and g/cm² uses an area unit instead of a volume unit."),
                    new("A block has a mass of 156 g and a volume of 20 cm³. What is its density?",
                        ["0.128 g/cm³", "3,120 g/cm³", "136 g/cm³", "7.8 g/cm³"], 3,
                        "D = M ÷ V = 156 ÷ 20 = 7.8 g/cm³. 0.128 comes from dividing the volume by the mass, 3,120 from multiplying, and 136 from subtracting."),
                    new("Copper has a density of 8.96 g/cm³. What is the mass of 25 cm³ of copper?",
                        ["224 g", "2.79 g", "0.358 g", "33.96 g"], 0,
                        "M = D × V = 8.96 × 25 = 224 g. 2.79 g comes from dividing 25 by 8.96 instead of multiplying, 0.358 g from dividing 8.96 by 25, and 33.96 g from adding."),
                    new("Olive oil has a density of 0.92 g/cm³. What volume does 460 g of olive oil take up?",
                        ["423.2 cm³", "500 cm³", "0.002 cm³", "459.08 cm³"], 1,
                        "V = M ÷ D = 460 ÷ 0.92 = 500 cm³. 423.2 cm³ comes from multiplying instead. Because the density is less than 1, the volume in cm³ must be bigger than the mass in grams."),
                    new("A metal statue has a mass of 2.4 kg and a volume of 300 cm³. What is its density in g/cm³?",
                        ["0.008 g/cm³", "125 g/cm³", "8 g/cm³", "720 g/cm³"], 2,
                        "Convert first: 2.4 kg = 2,400 g. Then D = 2,400 ÷ 300 = 8 g/cm³. 0.008 comes from dividing 2.4 by 300 without converting kilograms to grams; 125 is 300 ÷ 2.4, the wrong way up."),
                    new("A solid cube has sides of 10 cm and a mass of 700 g. Will it float in water, which has a density of 1 g/cm³?",
                        ["No, its density is 70 g/cm³", "Yes, its density is 0.7 g/cm³", "No, its density is 7 g/cm³", "No, its density is 1.43 g/cm³"], 1,
                        "Volume = 10 × 10 × 10 = 1,000 cm³, so D = 700 ÷ 1,000 = 0.7 g/cm³. That is less than 1, so it floats. 70 and 7 come from dividing by the side length or by the area of one face instead of the volume."),
                    new("Object A has a mass of 450 g and a volume of 150 cm³. Object B has a mass of 600 g and a volume of 250 cm³. Which statement is correct?",
                        ["B is denser because it has more mass", "A is denser: 3 g/cm³ against 2.4 g/cm³", "B is denser: 0.42 against 0.33", "A is less dense because it is smaller"], 1,
                        "A: 450 ÷ 150 = 3 g/cm³. B: 600 ÷ 250 = 2.4 g/cm³. So A is denser. More mass does not mean more dense, because you must divide by the volume; 0.42 and 0.33 are volume ÷ mass, the wrong way up."),
                    new("A gold bar is a cuboid measuring 12 cm by 5 cm by 2 cm. Gold has a density of 19.3 g/cm³. What is the mass of the bar in kilograms?",
                        ["2,316 kg", "6.22 kg", "0.37 kg", "2.316 kg"], 3,
                        "Volume = 12 × 5 × 2 = 120 cm³. Mass = 19.3 × 120 = 2,316 g, and 2,316 ÷ 1,000 = 2.316 kg. 2,316 kg forgets to convert grams to kilograms; 0.37 kg comes from adding the edges (19 cm) instead of multiplying them.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Simple Interest, Compound Interest and Depreciation",
                SpecRef: "National Curriculum KS3 · Percentage change: simple interest, extended to compound growth and decay",
                ConceptSummary: """
                    Simple interest adds the same amount every year, always worked out on the amount first invested, called the principal. £500 at 4% simple interest earns 4% of £500 = £20 a year, so after 3 years it has earned £60 and is worth £560.

                    Compound interest adds interest on the interest. Each year the percentage is taken of the new, larger balance, so you multiply by the same multiplier again and again. For 4% the multiplier is 1.04, and a year-by-year table gives £500, £520, £540.80, then 562.432 on the calculator. The power shortcut does every year at once: amount = P × (1 + r/100)ⁿ, where P is the principal, r is the percentage rate and n is the number of years. So 500 × 1.04³ = 562.432, which is £562.43. Keep the full value in your calculator and round to the nearest penny only at the end.

                    Depreciation is the same idea for a value that falls, so the multiplier is less than 1. A £12,000 car that loses 15% of its value each year has multiplier 0.85, so after 2 years it is worth 12,000 × 0.85² = £8,670.

                    Key words: principal (the starting amount), depreciation (a loss in value over time).
                    """,
                DiagramSvg: SimpleVersusCompound,
                DiagramCaption: "Read down each column. Simple interest adds the same £20 every year; compound interest multiplies by 1.04 every year, so each year's interest is a little bigger and the total reaches £562.43 instead of £560.",
                KeyRuleLabel: "Compound growth and depreciation",
                KeyRuleFormula: "Amount = P × (1 + r/100)ⁿ    Depreciation: P × (1 − r/100)ⁿ",
                KeyRuleNote: "Simple interest adds P × r/100 every year, the same amount each time. Compound interest and depreciation multiply by the multiplier n times. Round money to the nearest penny only at the end.",
                ExamplePrompt: "£500 is invested for 3 years at 4% per year. Find the total value with simple interest and with compound interest.",
                Steps:
                [
                    new("Step 1 · Simple interest per year", "4% of £500 = 0.04 × 500 = £20"),
                    new("Step 2 · Simple total", "£500 + 3 × £20 = £560"),
                    new("Step 3 · Compound multiplier", "100% + 4% = 104% → 1.04"),
                    new("Step 4 · Year by year", "500 → 520 → 540.80 → 562.432"),
                    new("Step 5 · Power shortcut", "500 × 1.04³ = 562.432"),
                    new("Step 6 · Round at the end", "£562.43, which is £2.43 more")
                ],
                CommonPitfall: "Treating compound interest like simple interest: 3 × 4% = 12%, so £500 × 1.12 = £560. That ignores the interest earned on interest. Use the power, 1.04³, not 1.12. For depreciation the multiplier is less than 1, such as 0.85, never 0.15. Do not round each year's value; round only the final answer.",
                Questions:
                [
                    new("£800 is invested at 5% simple interest per year. How much interest is earned each year?",
                        ["£840", "£40", "£160", "£8"], 1,
                        "5% of £800 = 0.05 × 800 = £40, and with simple interest this is the same every year. £840 is the total after one year, not the interest; £160 comes from dividing by 5 instead of finding 5%; £8 is only 1%."),
                    new("What is the multiplier for a decrease of 6% per year?",
                        ["1.06", "0.06", "0.94", "0.6"], 2,
                        "A 6% decrease leaves 100% − 6% = 94%, so the multiplier is 0.94. 1.06 is for a 6% increase, 0.06 finds just the 6% that is lost, and 0.6 is 60%."),
                    new("Which statement describes compound interest?",
                        ["The same amount of interest is added every year", "Interest is only added at the end of the whole period", "The rate goes up by the same amount each year", "Each year's interest is worked out on the new balance, so it grows"], 3,
                        "With compound interest, each year's percentage is taken of the balance including earlier interest, so the interest grows each year even though the rate stays the same. Adding the same amount every year describes simple interest."),
                    new("£2,000 is invested at 3% simple interest per year for 5 years. What is the total value at the end?",
                        ["£2,300", "£2,318.55", "£2,060", "£300"], 0,
                        "Interest each year = 3% of £2,000 = £60, so 5 years give 5 × £60 = £300 and a total of £2,300. £300 is the interest only, £2,060 is after one year, and £2,318.55 is the compound interest answer."),
                    new("£1,500 is saved at 2% compound interest per year. What is it worth after 2 years?",
                        ["£1,560.00", "£2,160.00", "£1,560.60", "£1,530.00"], 2,
                        "The multiplier is 1.02, so 1,500 × 1.02² = 1,500 × 1.0404 = £1,560.60. £1,560 is the simple interest answer, and £2,160 uses 1.2, which is the multiplier for 20%, not 2%."),
                    new("A laptop bought for £900 loses 20% of its value each year. What is it worth after 3 years?",
                        ["£360.00", "£460.80", "£7.20", "£576.00"], 1,
                        "The multiplier is 0.8, so 900 × 0.8³ = 900 × 0.512 = £460.80. £360 takes 20% of the original price off every year, as if it were simple; £7.20 uses 0.2, which keeps only 20% each year; £576 is after 2 years."),
                    new("Priya wants the value of £2,500 after 2 years at 3.5% compound interest. Which calculation is correct?",
                        ["2,500 × 1.035²", "2,500 × 1.35²", "2,500 × 1.07", "2,500 × 0.035 × 2"], 0,
                        "3.5% gives the multiplier 1 + 3.5 ÷ 100 = 1.035, applied twice: 2,500 × 1.035². 1.35 is the multiplier for 35%; 2,500 × 1.07 adds 3.5% twice as simple interest; 2,500 × 0.035 × 2 is the simple interest alone."),
                    new("Account A pays 5% simple interest. Account B pays 4.5% compound interest. Kai invests £4,000 for 4 years. Which account gives more, and by how much?",
                        ["Account B, by £29.93", "Account A, by £80.00", "Account A, by £29.93", "Account B, by £770.07"], 2,
                        "A: 5% of £4,000 = £200 a year, so £4,000 + 4 × £200 = £4,800. B: 4,000 × 1.045⁴ = £4,770.07. A gives £29.93 more: compound interest is not always better when its rate is lower. £80 compares the rates as if both were simple."),
                    new("A van is worth £18,000. Its value falls by 12% each year. What is it worth after 3 years, to the nearest penny?",
                        ["£11,520.00", "£25,288.70", "£5,733.50", "£12,266.50"], 3,
                        "The multiplier is 0.88, so 18,000 × 0.88³ = 18,000 × 0.681472 = 12,266.496, which rounds to £12,266.50. £11,520 takes 12% of £18,000 off every year; £5,733.50 is the value lost; £25,288.70 uses 1.12, an increase."),
                    new("£6,000 is invested at 8% compound interest per year. After how many whole years will it first be worth more than £8,000?",
                        ["5 years", "3 years", "4.17 years", "4 years"], 3,
                        "Multiply by 1.08 each year: £6,480, £6,998.40, £7,558.27, £8,162.93. It first passes £8,000 after 4 years. 5 years is the simple interest answer (£480 a year), 4.17 is £2,000 ÷ £480, which is not a whole number of years, and after 3 years it has only reached £7,558.27.")
                ]),
        ]);

    private const string ReverseBarModel = """
        <svg viewBox="0 0 400 260" class="diagram-svg" role="img" aria-label="Bar model: the original price is a bar of five 20% parts; the sale price of £64 fills four parts of £16 each, so the original is £80. A warning box shows that adding 20% of £64 back on gives the wrong answer, £76.80.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Reverse percentage: £64 after 20% off</text>
          <text x="40" y="46" fill="#64748B" font-size="11">Original price = 100% = ?</text>
          <g fill="#FFFFFF" stroke="#2563EB" stroke-width="1.5">
            <rect x="40" y="54" width="64" height="28"/>
            <rect x="104" y="54" width="64" height="28"/>
            <rect x="168" y="54" width="64" height="28"/>
            <rect x="232" y="54" width="64" height="28"/>
            <rect x="296" y="54" width="64" height="28"/>
          </g>
          <g text-anchor="middle" fill="#1D4ED8" font-size="11">
            <text x="72" y="73">20%</text>
            <text x="136" y="73">20%</text>
            <text x="200" y="73">20%</text>
            <text x="264" y="73">20%</text>
            <text x="328" y="73">20%</text>
          </g>
          <text x="40" y="104" fill="#64748B" font-size="11">Sale price = 80% = £64</text>
          <rect x="40" y="112" width="256" height="28" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <g stroke="#2563EB" stroke-width="1.5">
            <line x1="104" y1="112" x2="104" y2="140"/>
            <line x1="168" y1="112" x2="168" y2="140"/>
            <line x1="232" y1="112" x2="232" y2="140"/>
          </g>
          <g text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">
            <text x="72" y="131">£16</text>
            <text x="136" y="131">£16</text>
            <text x="200" y="131">£16</text>
            <text x="264" y="131">£16</text>
          </g>
          <rect x="296" y="112" width="64" height="28" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <text x="328" y="131" text-anchor="middle" fill="#B45309" font-size="10.5">20% off</text>
          <rect x="20" y="156" width="178" height="92" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="109" y="175">80% = £64</text>
            <text x="109" y="195">20% = £64 ÷ 4 = £16</text>
            <text x="109" y="215">100% = 5 × £16 = £80</text>
          </g>
          <text x="109" y="237" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">£64 ÷ 0.8 = £80 ✓</text>
          <rect x="206" y="156" width="174" height="92" rx="8" fill="#FEF2F2" stroke="#DC2626"/>
          <g text-anchor="middle" fill="#B91C1C" font-size="11">
            <text x="293" y="175" font-weight="700">Trap: adding 20% back</text>
            <text x="293" y="195">£64 + £12.80 = £76.80 ✗</text>
            <text x="293" y="215">20% of £64 is smaller</text>
            <text x="293" y="235">than 20% of the original</text>
          </g>
        </svg>
        """;

    private const string AluminiumBlockDensity = """
        <svg viewBox="0 0 400 250" class="diagram-svg" role="img" aria-label="An aluminium cuboid 5 cm long, 4 cm deep and 2 cm high with mass 108 g, beside a density formula triangle with M on top and D and V below. Working: volume 5 × 4 × 2 = 40 cm³, density 108 ÷ 40 = 2.7 g/cm³, which is more than water's 1 g/cm³, so the block sinks.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Density of an aluminium block</text>
          <polygon points="40,90 190,90 232,48 82,48" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <polygon points="190,90 232,48 232,108 190,150" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <rect x="40" y="90" width="150" height="60" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="115" y="113" text-anchor="middle" fill="#0F172A" font-size="11">aluminium</text>
          <text x="115" y="134" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">mass 108 g</text>
          <text x="115" y="168" text-anchor="middle" fill="#0F172A" font-size="11">5 cm</text>
          <text x="34" y="124" text-anchor="end" fill="#0F172A" font-size="11">2 cm</text>
          <text x="214" y="144" fill="#0F172A" font-size="11">4 cm</text>
          <polygon points="318,44 258,140 378,140" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <line x1="283" y1="100" x2="353" y2="100" stroke="#D97706" stroke-width="1.5"/>
          <line x1="318" y1="100" x2="318" y2="140" stroke="#D97706" stroke-width="1.5"/>
          <g text-anchor="middle" fill="#B45309" font-size="15" font-weight="700">
            <text x="318" y="88">M</text>
            <text x="297" y="127">D</text>
            <text x="339" y="127">V</text>
          </g>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="318" y="158">D = M ÷ V</text>
            <text x="318" y="174">M = D × V</text>
            <text x="318" y="190">V = M ÷ D</text>
          </g>
          <rect x="20" y="202" width="360" height="42" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="200" y="219" text-anchor="middle" fill="#0F172A" font-size="11">V = 5 × 4 × 2 = 40 cm³     D = 108 ÷ 40 = 2.7 g/cm³</text>
          <text x="200" y="237" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">2.7 g/cm³ &gt; 1 g/cm³ (water), so the block sinks</text>
        </svg>
        """;

    private const string SimpleVersusCompound = """
        <svg viewBox="0 0 400 260" class="diagram-svg" role="img" aria-label="Table of £500 at 4% for 3 years. Simple interest adds £20 each year: £500, £520, £540, £560. Compound interest multiplies by 1.04 each year: £500, £520, £540.80, £562.43. Compound gives 500 × 1.04³ = £562.43, which is £2.43 more.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">£500 at 4% for 3 years: simple vs compound</text>
          <rect x="20" y="38" width="360" height="24" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="20" y="62" width="360" height="84" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="20" y="146" width="360" height="28" fill="#ECFDF5" stroke="#CBD5E1"/>
          <g stroke="#CBD5E1">
            <line x1="20" y1="90" x2="380" y2="90"/>
            <line x1="20" y1="118" x2="380" y2="118"/>
            <line x1="90" y1="38" x2="90" y2="174"/>
            <line x1="235" y1="38" x2="235" y2="174"/>
          </g>
          <g text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">
            <text x="55" y="55">Year</text>
            <text x="162" y="55">Simple interest</text>
            <text x="307" y="55">Compound interest</text>
          </g>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="55" y="81">0</text>
            <text x="55" y="109">1</text>
            <text x="55" y="137">2</text>
            <text x="55" y="165">3</text>
            <text x="145" y="81">£500.00</text>
            <text x="145" y="109">£520.00</text>
            <text x="145" y="137">£540.00</text>
            <text x="145" y="165" fill="#047857" font-weight="700">£560.00</text>
            <text x="290" y="81">£500.00</text>
            <text x="290" y="109">£520.00</text>
            <text x="290" y="137">£540.80</text>
            <text x="290" y="165" fill="#047857" font-weight="700">£562.43</text>
          </g>
          <g text-anchor="end" fill="#0F766E" font-size="10.5">
            <text x="226" y="109">+£20</text>
            <text x="226" y="137">+£20</text>
            <text x="226" y="165">+£20</text>
          </g>
          <g text-anchor="end" fill="#B45309" font-size="10.5">
            <text x="372" y="109">×1.04</text>
            <text x="372" y="137">×1.04</text>
            <text x="372" y="165">×1.04</text>
          </g>
          <rect x="20" y="186" width="360" height="66" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="200" y="205" text-anchor="middle" fill="#0F766E" font-size="11">Simple: 4% of £500 = £20 a year, so £500 + £60 = £560</text>
          <text x="200" y="224" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">Compound: 500 × 1.04³ = 562.432 → £562.43</text>
          <text x="200" y="243" text-anchor="middle" fill="#64748B" font-size="10.5">Compound earns £2.43 more, because interest earns interest</text>
        </svg>
        """;
}
