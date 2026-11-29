namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Direct and inverse proportion.</summary>
public static class Y08_M6
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M6",
        Title: "Direct and Inverse Proportion",
        DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Direct Proportion: The Unitary Method and Best Buys",
                SpecRef: "National Curriculum KS3 · Ratio, proportion and rates of change: direct proportion",
                ConceptSummary: """
                    Two quantities are in direct proportion when they are always in the same ratio, so they grow or shrink by the same multiplier: if one doubles, the other doubles; if one is divided by 3, so is the other. The cost of petrol and the number of litres you buy are in direct proportion, and so are the amounts in a recipe and the number of people it serves.

                    The unitary method solves any direct-proportion problem: first find the value of one unit by dividing, then multiply up to the amount you need. A recipe for 4 people uses 300 g of flour, so 1 person needs 300 ÷ 4 = 75 g and 6 people need 6 × 75 = 450 g. A scale factor gives the same answer in one step: 6 ÷ 4 = 1.5, and 300 × 1.5 = 450 g.

                    To find the best buy, put every offer into the same compound unit, such as pence per 100 g. A 500 g pack for £1.35 costs 135 ÷ 5 = 27p per 100 g; a 750 g pack for £1.95 costs 195 ÷ 7.5 = 26p per 100 g. The lower price per unit is the better value, so the larger pack wins here.
                    """,
                DiagramSvg: UnitaryMethodAndBestBuy,
                DiagramCaption: "Left: divide to find one unit, then multiply, so 300 g for 4 people is 75 g each and 450 g for 6. Right: both packs are turned into pence per 100 g, and the lower price, 26p, is the better buy.",
                KeyRuleLabel: "The unitary method",
                KeyRuleFormula: "value of 1 unit = total ÷ number of units, then × the number you need",
                KeyRuleNote: "Use it when the quantities are in direct proportion. For a best buy, convert every offer to the same unit (such as pence per 100 g): the lowest price per unit is the best value.",
                ExamplePrompt: "Rice is sold in a 500 g bag for £1.35 and a 750 g bag for £1.95. Which bag is better value? Show your working.",
                Steps:
                [
                    new("Step 1 · Pick a common unit", "Compare pence per 100 g"),
                    new("Step 2 · 500 g bag", "135p ÷ 5 = 27p per 100 g"),
                    new("Step 3 · 750 g bag", "195p ÷ 7.5 = 26p per 100 g"),
                    new("Step 4 · Compare", "26p < 27p, so the 750 g bag is better value"),
                    new("Step 5 · Check another way", "1500 g: 3 × £1.35 = £4.05, 2 × £1.95 = £3.90 ✓")
                ],
                CommonPitfall: "Dividing the wrong way round and then picking the wrong pack. 135 ÷ 5 gives pence per 100 g, where smaller is better; 500 ÷ 135 gives grams per penny, where bigger is better. Write the unit on every answer so you know which way to compare, and never judge by the total price alone: a cheaper pack often holds less.",
                Questions:
                [
                    new("Which pair of quantities is in direct proportion?",
                        ["The number of 40p stamps bought and their total cost", "A person's age and their height", "The number of people sharing a pizza and the size of each share", "The miles travelled in a taxi charging £3 plus £2 per mile and the fare"], 0,
                        "Stamps at 40p each: 2 cost 80p and 4 cost £1.60, so doubling one doubles the other. Sharing a pizza is inverse (more people, smaller shares), age and height do not grow at a fixed rate, and the taxi's £3 starting charge stops the fare being proportional."),
                    new("5 pens cost £3.50. What does 1 pen cost?",
                        ["£1.43", "70p", "£17.50", "7p"], 1,
                        "Divide the cost by the number of pens: £3.50 ÷ 5 = £0.70 = 70p. £1.43 comes from dividing the wrong way (5 ÷ 3.50), £17.50 multiplies instead of dividing, and 7p is a place-value slip."),
                    new("A recipe for 4 people is being made for 10 people. What single number should every amount be multiplied by?",
                        ["6", "0.4", "2.5", "10"], 2,
                        "The scale factor is new ÷ old = 10 ÷ 4 = 2.5. Choosing 6 comes from adding 6 people, which is additive thinking; 0.4 is the division the wrong way up and would shrink the recipe."),
                    new("12 biscuits need 180 g of butter. How much butter is needed for 20 biscuits?",
                        ["188 g", "108 g", "3600 g", "300 g"], 3,
                        "One biscuit needs 180 ÷ 12 = 15 g, so 20 biscuits need 20 × 15 = 300 g. 188 g adds the 8 extra biscuits on as grams, and 108 g uses the scale factor upside down (180 × 12 ÷ 20)."),
                    new("The exchange rate is £1 = €1.15. How many euros do you get for £60?",
                        ["€69.00", "€52.17", "€61.15", "€6.90"], 0,
                        "Each pound buys €1.15, so £60 buys 60 × 1.15 = €69.00. €52.17 divides by the rate instead of multiplying; you should get more euros than pounds, because each pound is worth more than one euro."),
                    new("A souvenir in Spain costs €46. The exchange rate is £1 = €1.15. What is its price in pounds?",
                        ["£52.90", "£44.85", "£40.00", "£4.00"], 2,
                        "Euros to pounds means dividing by the rate: 46 ÷ 1.15 = £40.00 (check: 40 × 1.15 = 46). £52.90 multiplies by the rate, giving more pounds than euros, which cannot be right; £44.85 just subtracts 1.15."),
                    new("A car uses 6 litres of petrol to travel 75 km. At the same rate, how much petrol does it need for 200 km?",
                        ["16 litres", "2.25 litres", "2500 litres", "131 litres"], 0,
                        "One kilometre uses 6 ÷ 75 = 0.08 litres, so 200 km uses 200 × 0.08 = 16 litres (check: 75 ÷ 6 = 12.5 km per litre and 200 ÷ 12.5 = 16). 2500 litres multiplies 200 by 12.5 instead of dividing; 2.25 litres uses the scale factor upside down."),
                    new("Orange juice comes in a 1.5 litre bottle for £1.80 or a 2 litre bottle for £2.30. Which is better value?",
                        ["The 1.5 litre bottle, because it is 50p cheaper", "The 2 litre bottle: £1.15 per litre against £1.20", "The 1.5 litre bottle: £1.20 per litre against £1.15", "Neither: both work out at £1.20 per litre"], 1,
                        "Price per litre: £1.80 ÷ 1.5 = £1.20 and £2.30 ÷ 2 = £1.15. The lower price per litre is better value, so the 2 litre bottle wins. Comparing the total prices ignores that the bottles hold different amounts."),
                    new("Cereal is sold in four sizes: 375 g for £2.25, 500 g for £2.80, 750 g for £4.35 and 1 kg for £5.90. Which is the best buy?",
                        ["375 g for £2.25", "750 g for £4.35", "1 kg for £5.90", "500 g for £2.80"], 3,
                        "In pence per 100 g: 225 ÷ 3.75 = 60p, 280 ÷ 5 = 56p, 435 ÷ 7.5 = 58p and 590 ÷ 10 = 59p. The 500 g box is cheapest per 100 g. The biggest pack is not automatically the best buy, and neither is the lowest price."),
                    new("A car travels 14 km on 1 litre of petrol, and petrol costs £1.45 per litre. How much does the petrol cost for a 238 km journey?",
                        ["£345.10", "£24.65", "£11.72", "£20.30"], 1,
                        "Litres needed: 238 ÷ 14 = 17 litres. Cost: 17 × £1.45 = £24.65. £345.10 multiplies the kilometres by the price per litre, skipping the litres step; £11.72 divides 17 by the price instead of multiplying."),
                ]),

            new LessonSpec(
                Code: "6.2",
                Title: "Graphs of Direct Proportion and Conversion Graphs",
                SpecRef: "National Curriculum KS3 · Ratio, proportion and rates of change: graphs of direct proportion",
                ConceptSummary: """
                    When y is directly proportional to x, y = kx for a fixed number k, called the constant of proportionality. Plotting the pairs always gives a straight line through the origin, (0, 0): no x means no y. To find k, divide y by x at any point on the line. Using 5 miles ≈ 8 km, k = 8 ÷ 5 = 1.6, so kilometres = 1.6 × miles.

                    A conversion graph is a direct-proportion graph used to change one unit into another, such as miles into kilometres or pounds into euros. Go from the value you know to the line, then across to the other axis: from 15 miles, go up to the line and across to read 24 km. Check what one grid square is worth before you read a value.

                    Not every straight line shows proportion. A taxi charging £3 plus £2 per mile has the graph y = 2x + 3, which crosses the y-axis at 3, not at the origin. A 2-mile trip costs £7 but a 4-mile trip costs £11, not double, so the fare is not proportional to the distance.
                    """,
                DiagramSvg: ProportionGraphs,
                DiagramCaption: "Left: the miles-to-kilometres line passes through (0, 0), and the dashed lines read 15 miles as 24 km. Right: the taxi line is straight but starts at £3, so the fare is not proportional to the distance.",
                KeyRuleLabel: "Graph of direct proportion",
                KeyRuleFormula: "y = kx   k = y ÷ x   (a straight line through (0, 0))",
                KeyRuleNote: "Both tests are needed: the graph is a straight line and it passes through the origin. A straight line with a y-intercept, such as y = 2x + 3, is linear but not proportional.",
                ExamplePrompt: "Distance in kilometres, y, is directly proportional to distance in miles, x, and 5 miles ≈ 8 km. Find the formula linking y and x, then convert 35 miles to kilometres and 60 km to miles.",
                Steps:
                [
                    new("Step 1 · Find k from one point", "k = y ÷ x = 8 ÷ 5 = 1.6"),
                    new("Step 2 · Write the formula", "y = 1.6x"),
                    new("Step 3 · Miles to km", "y = 1.6 × 35 = 56 km"),
                    new("Step 4 · Km to miles", "60 = 1.6x, so x = 60 ÷ 1.6 = 37.5 miles"),
                    new("Step 5 · Check with the ratio", "35 ÷ 5 = 7 and 7 × 8 = 56 ✓")
                ],
                CommonPitfall: "Calling every straight line proportional. The taxi graph y = 2x + 3 is straight, but it starts at £3, so doubling the miles does not double the fare. Check that the line passes through (0, 0), or that y ÷ x gives the same value for every point. When reading any graph, work out what one small square is worth first.",
                Questions:
                [
                    new("Which description fits the graph of two quantities in direct proportion?",
                        ["A straight line that crosses the y-axis at 3", "A straight line through the origin, (0, 0)", "A curve that gets less steep as x increases", "A horizontal straight line"], 1,
                        "Direct proportion means y = kx, so when x = 0, y = 0 and the graph is a straight line through the origin. A straight line crossing the y-axis at 3 is linear but not proportional; the flattening curve is the shape of inverse proportion."),
                    new("y is directly proportional to x, and y = 12 when x = 4. What is the constant of proportionality, k?",
                        ["3", "48", "⅓", "8"], 0,
                        "k = y ÷ x = 12 ÷ 4 = 3, so y = 3x. 48 multiplies instead of dividing, ⅓ divides the wrong way (x ÷ y), and 8 is the difference 12 − 4, which is not a multiplier."),
                    new("Which equation shows that y is directly proportional to x?",
                        ["y = 7x + 1", "y = x + 7", "y = 7x", "y = 7 ÷ x"], 2,
                        "Direct proportion has the form y = kx with nothing added, so y = 7x passes through (0, 0). y = 7x + 1 and y = x + 7 are straight lines that miss the origin, and y = 7 ÷ x is inverse proportion."),
                    new("y is directly proportional to x, and y = 18 when x = 6. Find y when x = 10.",
                        ["22", "10.8", "30", "180"], 2,
                        "k = 18 ÷ 6 = 3, so y = 3 × 10 = 30. 22 adds 4 to y because x went up by 4, which is additive thinking; 10.8 uses the scale factor upside down (18 × 6 ÷ 10)."),
                    new("A conversion graph is a straight line through (0, 0) and (50, 60), with pounds (£) across and euros (€) up. How many euros is £35?",
                        ["€42", "€29.17", "€45", "€35"], 0,
                        "The point (50, 60) gives a rate of 60 ÷ 50 = 1.2 euros per pound, so £35 = 35 × 1.2 = €42. €29.17 divides by the rate, and €45 adds 10 because 60 is 10 more than 50, treating the line as y = x + 10."),
                    new("A table shows x = 2, 5, 8 with y = 7, 17.5, 28. Which statement gives the right conclusion for the right reason?",
                        ["y is proportional to x, because y goes up by 10.5 each time", "y is not proportional to x, because the y-values are not whole numbers", "y is proportional to x, because y ÷ x = 3.5 for every pair", "y is not proportional to x, because 7 is not a multiple of 2"], 2,
                        "7 ÷ 2 = 3.5, 17.5 ÷ 5 = 3.5 and 28 ÷ 8 = 3.5, so y = 3.5x. Equal steps in y only show a straight line: y = 2x + 3 also rises in equal steps but is not proportional. The real test is a constant y ÷ x."),
                    new("A taxi charges £3 plus £2 per mile. Which statement is true?",
                        ["The fare is proportional to the distance, because the graph is a straight line", "A 4-mile trip costs twice as much as a 2-mile trip", "The formula for the fare is C = 3m + 2", "The graph is a straight line that does not pass through (0, 0)"], 3,
                        "C = 2m + 3: a 2-mile trip costs £7 and a 4-mile trip costs £11, not double, and the line meets the C-axis at £3. Being straight is not enough for proportion. C = 3m + 2 swaps the fixed charge and the rate."),
                    new("Litres are directly proportional to gallons, and 1 gallon ≈ 4.5 litres. A petrol tank holds 63 litres. Roughly how many gallons is that?",
                        ["283.5 gallons", "14 gallons", "58.5 gallons", "1.4 gallons"], 1,
                        "Litres = 4.5 × gallons, so gallons = 63 ÷ 4.5 = 14 (check: 14 × 4.5 = 63). 283.5 multiplies by 4.5, converting the wrong way: a gallon is bigger than a litre, so the number of gallons must be smaller. 58.5 just subtracts 4.5."),
                    new("The cost of fabric is directly proportional to its length, and 4 metres cost £18. Sam buys 8 metres for curtains and 2.5 metres for cushions. What is the total cost?",
                        ["£36.00", "£11.25", "£45.00", "£47.25"], 3,
                        "k = 18 ÷ 4 = £4.50 per metre. The total length is 8 + 2.5 = 10.5 m, so the cost is 10.5 × £4.50 = £47.25. £36.00 is only the curtain fabric, £11.25 is only the cushion fabric, and £45.00 rounds the length to 10 m."),
                    new("A plumber charges a fixed call-out fee plus an hourly rate. A 2-hour job costs £110 and a 5-hour job costs £200. Which statement is correct?",
                        ["Proportional: £55 per hour", "Not proportional: £50 call-out fee plus £30 per hour", "Proportional: £40 per hour", "Not proportional: £30 call-out fee plus £40 per hour"], 1,
                        "If it were proportional, 110 ÷ 2 and 200 ÷ 5 would match, but they give £55 and £40. The extra 3 hours cost £90, so the rate is £30 per hour and the fee is 110 − 60 = £50 (check: 50 + 5 × 30 = £200). Its graph starts at £50, not (0, 0)."),
                ]),

            new LessonSpec(
                Code: "6.3",
                Title: "Inverse Proportion",
                SpecRef: "National Curriculum KS3 · Ratio, proportion and rates of change: inverse proportion",
                ConceptSummary: """
                    Two quantities are in inverse proportion when multiplying one by a number divides the other by the same number: if one doubles, the other halves; if one is multiplied by 3, the other is divided by 3. Their product never changes, so x × y = k, which can also be written y = k ÷ x.

                    To solve a problem, find the constant product first, then divide. Six workers take 10 days to build a wall, so the job is 6 × 10 = 60 worker-days, and four workers need 60 ÷ 4 = 15 days. A 120 km journey works the same way: speed × time = 120, so it takes 2 hours at 60 km/h and 3 hours at 40 km/h.

                    To decide the type from a table, test both: if y ÷ x is always the same it is direct, if x × y is always the same it is inverse, and if neither is constant it is neither. Something that simply goes down is not automatically inverse. The graph of y = k ÷ x is a curve that falls steeply and then levels off, never touching either axis.
                    """,
                DiagramSvg: InverseProportionCurve,
                DiagramCaption: "Every point on the curve multiplies to 60, such as 4 workers × 15 days and 6 workers × 10 days. The two dashed rectangles have the same area, 60, which is why the curve gets closer to the axes but never touches them.",
                KeyRuleLabel: "Inverse proportion",
                KeyRuleFormula: "x × y = k   so   y = k ÷ x",
                KeyRuleNote: "Use it when doubling one quantity halves the other: workers and time for the same job, or speed and time for the same distance. Test a table by multiplying each pair: the same product every time means inverse.",
                ExamplePrompt: "Six workers take 10 days to build a wall. Working at the same rate, how long would four workers take?",
                Steps:
                [
                    new("Step 1 · Decide the type", "Fewer workers → more days: inverse"),
                    new("Step 2 · Find the constant", "6 × 10 = 60 worker-days"),
                    new("Step 3 · Divide by the new number", "60 ÷ 4 = 15 days"),
                    new("Step 4 · Check", "4 × 15 = 60 ✓ and fewer workers take longer ✓")
                ],
                CommonPitfall: "Treating inverse proportion as direct: scaling 10 days by 4 ÷ 6 gives about 6.7 days, which says fewer workers finish sooner. Before calculating, ask whether the answer should be bigger or smaller. Then find the constant product (6 × 10 = 60) and divide it by the new value.",
                Questions:
                [
                    new("Which pair of quantities is in inverse proportion?",
                        ["The number of tickets bought and their total cost", "The speed of a car and the time it takes to drive a fixed 90 km", "The side length of a square and its perimeter", "A child's age and their shoe size"], 1,
                        "For a fixed 90 km, speed × time = 90, so doubling the speed halves the time. Tickets and cost, and side length and perimeter, are in direct proportion; age and shoe size are not linked by a fixed rule."),
                    new("x and y are in inverse proportion. If x is multiplied by 3, what happens to y?",
                        ["y is multiplied by 3", "y decreases by 3", "y stays the same", "y is divided by 3"], 3,
                        "The product x × y must stay the same, so if x is 3 times bigger, y must be 3 times smaller: divided by 3. Subtracting 3 is additive thinking, and multiplying by 3 is what happens in direct proportion."),
                    new("A table shows x = 2, 4, 8 with y = 20, 10, 5. What type of relationship is this?",
                        ["Inverse, because x × y = 40 every time", "Direct, because both values change by a factor of 2", "Neither, because y goes down by different amounts", "Direct, because y ÷ x is always the same"], 0,
                        "2 × 20 = 40, 4 × 10 = 40 and 8 × 5 = 40, so the product is constant: inverse proportion. y ÷ x gives 10, 2.5 and 0.625, which are not equal, so it is not direct. Unequal drops in y are normal for inverse proportion."),
                    new("Three painters take 8 hours to paint a hall. How long would 2 painters take, working at the same rate?",
                        ["5 hours 20 minutes", "9 hours", "12 hours", "16 hours"], 2,
                        "The job is 3 × 8 = 24 painter-hours, so 2 painters take 24 ÷ 2 = 12 hours. 5 hours 20 minutes treats it as direct proportion (8 × 2 ÷ 3), but fewer painters must take longer, not less time."),
                    new("A train journey takes 3 hours at 80 km/h. How long would the same journey take at 120 km/h?",
                        ["4.5 hours", "2 hours", "2 hours 20 minutes", "1.5 hours"], 1,
                        "The distance is 80 × 3 = 240 km, so at 120 km/h the time is 240 ÷ 120 = 2 hours. 4.5 hours scales the time up with the speed, which is direct thinking: a faster train must take less time, not more."),
                    new("y is inversely proportional to x, and y = 9 when x = 4. Find y when x = 6.",
                        ["13.5", "6", "7", "54"], 1,
                        "k = x × y = 4 × 9 = 36, so y = 36 ÷ 6 = 6. 13.5 treats it as direct proportion (9 × 6 ÷ 4), and 7 subtracts 2 from y because x went up by 2."),
                    new("Which description fits the graph of y = 24 ÷ x for positive values of x?",
                        ["A straight line through the origin sloping upwards", "A straight line sloping downwards that crosses both axes", "A curve that falls steeply then levels off, never touching either axis", "A curve that starts at the point (0, 24)"], 2,
                        "As x grows, 24 ÷ x gets smaller but never reaches 0, and you cannot divide by 0, so the curve never meets either axis. A rising line through the origin is direct proportion, and a falling straight line is linear, not inverse."),
                    new("Which table shows y inversely proportional to x?",
                        ["x = 2, 3, 5 and y = 6, 9, 15", "x = 2, 3, 5 and y = 10, 9, 7", "x = 2, 3, 5 and y = 15, 10, 6", "x = 2, 3, 5 and y = 12, 8, 6"], 2,
                        "2 × 15 = 30, 3 × 10 = 30 and 5 × 6 = 30, so the product is constant. 12, 8, 6 gives products 24, 24 and 30, so it is not inverse even though y falls; 10, 9, 7 also falls but is neither; 6, 9, 15 is direct, y = 3x."),
                    new("Some food will feed 12 rabbits for 15 days. After 5 days, 2 of the rabbits go to a new home. How many more days will the remaining food last?",
                        ["10 days", "18 days", "13 days", "12 days"], 3,
                        "Total food = 12 × 15 = 180 rabbit-days. After 5 days, 12 × 5 = 60 have been eaten, leaving 120 for 10 rabbits: 120 ÷ 10 = 12 days. 18 days forgets the food already eaten, and 10 days ignores that fewer rabbits make the food last longer."),
                    new("5 machines take 18 minutes to fill a batch of bottles. The batch must be filled in 12 minutes or less, and all machines work at the same rate. What is the smallest number of machines needed?",
                        ["7 machines", "8 machines", "4 machines", "11 machines"], 1,
                        "The job is 5 × 18 = 90 machine-minutes, and 90 ÷ 12 = 7.5. You cannot use half a machine, so round up to 8: 7 machines would take 90 ÷ 7 ≈ 12.9 minutes, too long. 4 machines comes from treating it as direct proportion (5 × 12 ÷ 18 ≈ 3.3)."),
                ]),
        ]);

    private const string UnitaryMethodAndBestBuy = """
        <svg viewBox="0 0 400 250" class="diagram-svg" role="img" aria-label="Left: a recipe ratio table showing 4 people need 300 g of flour, divide by 4 to get 75 g for 1 person, then multiply by 6 to get 450 g for 6 people. Right: a 500 g pack for £1.35 works out at 27p per 100 g and a 750 g pack for £1.95 at 26p per 100 g, so the 750 g pack is better value.">
          <defs>
            <marker id="arrM61" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 z" fill="#0F172A"/>
            </marker>
          </defs>
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">The unitary method and best buys</text>
          <rect x="30" y="40" width="140" height="36" rx="6" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="100" y="63" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">4 people · 300 g</text>
          <line x1="100" y1="78" x2="100" y2="106" stroke="#0F172A" stroke-width="1.5" marker-end="url(#arrM61)"/>
          <text x="110" y="96" fill="#0F172A" font-size="11.5" font-weight="700">÷ 4</text>
          <rect x="30" y="110" width="140" height="36" rx="6" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <text x="100" y="133" text-anchor="middle" fill="#B45309" font-size="12" font-weight="700">1 person · 75 g</text>
          <line x1="100" y1="148" x2="100" y2="176" stroke="#0F172A" stroke-width="1.5" marker-end="url(#arrM61)"/>
          <text x="110" y="166" fill="#0F172A" font-size="11.5" font-weight="700">× 6</text>
          <rect x="30" y="180" width="140" height="36" rx="6" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <text x="100" y="203" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">6 people · 450 g</text>
          <text x="100" y="236" text-anchor="middle" fill="#64748B" font-size="10.5">or: 300 g × 1.5 = 450 g</text>
          <rect x="206" y="36" width="186" height="202" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="222" y="72" width="66" height="56" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="255" y="96" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">500 g</text>
          <text x="255" y="114" text-anchor="middle" fill="#0F172A" font-size="12">£1.35</text>
          <rect x="304" y="62" width="78" height="66" rx="4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <text x="343" y="92" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">750 g</text>
          <text x="343" y="110" text-anchor="middle" fill="#0F172A" font-size="12">£1.95</text>
          <text x="299" y="52" text-anchor="middle" fill="#64748B" font-size="10.5">Compare pence per 100 g</text>
          <text x="255" y="150" text-anchor="middle" fill="#0F172A" font-size="10.5">135p ÷ 5</text>
          <text x="343" y="150" text-anchor="middle" fill="#0F172A" font-size="10.5">195p ÷ 7.5</text>
          <text x="255" y="170" text-anchor="middle" fill="#B91C1C" font-size="13" font-weight="700">27p</text>
          <text x="343" y="170" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">26p</text>
          <text x="255" y="186" text-anchor="middle" fill="#64748B" font-size="10.5">per 100 g</text>
          <text x="343" y="186" text-anchor="middle" fill="#64748B" font-size="10.5">per 100 g</text>
          <rect x="216" y="198" width="166" height="28" rx="6" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <text x="299" y="217" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">750 g is better value</text>
        </svg>
        """;

    private const string ProportionGraphs = """
        <svg viewBox="0 0 400 260" class="diagram-svg" role="img" aria-label="Two graphs. Left: kilometres against miles, a straight line through the origin and the point 25 miles, 40 km, with dashed lines reading 15 miles as 24 km, labelled y = 1.6x. Right: taxi fare in pounds against miles, a straight line starting at £3 when the distance is 0 and passing through (2, 7) and (4, 11), labelled y = 2x + 3.">
          <text x="200" y="18" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Proportional or not?</text>
          <text x="115" y="38" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">Miles → km: y = 1.6x</text>
          <text x="315" y="38" text-anchor="middle" fill="#B45309" font-size="11" font-weight="700">Taxi fare: y = 2x + 3</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="70" y1="60" x2="70" y2="220"/>
            <line x1="100" y1="60" x2="100" y2="220"/>
            <line x1="130" y1="60" x2="130" y2="220"/>
            <line x1="160" y1="60" x2="160" y2="220"/>
            <line x1="190" y1="60" x2="190" y2="220"/>
            <line x1="40" y1="188" x2="190" y2="188"/>
            <line x1="40" y1="156" x2="190" y2="156"/>
            <line x1="40" y1="124" x2="190" y2="124"/>
            <line x1="40" y1="92" x2="190" y2="92"/>
            <line x1="40" y1="60" x2="190" y2="60"/>
            <line x1="270" y1="60" x2="270" y2="220"/>
            <line x1="300" y1="60" x2="300" y2="220"/>
            <line x1="330" y1="60" x2="330" y2="220"/>
            <line x1="360" y1="60" x2="360" y2="220"/>
            <line x1="390" y1="60" x2="390" y2="220"/>
            <line x1="240" y1="180" x2="390" y2="180"/>
            <line x1="240" y1="140" x2="390" y2="140"/>
            <line x1="240" y1="100" x2="390" y2="100"/>
            <line x1="240" y1="60" x2="390" y2="60"/>
          </g>
          <g stroke="#0F172A" stroke-width="1.5">
            <line x1="40" y1="220" x2="190" y2="220"/>
            <line x1="40" y1="220" x2="40" y2="60"/>
            <line x1="240" y1="220" x2="390" y2="220"/>
            <line x1="240" y1="220" x2="240" y2="60"/>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="40" y="233">0</text>
            <text x="70" y="233">5</text>
            <text x="100" y="233">10</text>
            <text x="130" y="233">15</text>
            <text x="160" y="233">20</text>
            <text x="190" y="233">25</text>
            <text x="240" y="233">0</text>
            <text x="270" y="233">1</text>
            <text x="300" y="233">2</text>
            <text x="330" y="233">3</text>
            <text x="360" y="233">4</text>
            <text x="390" y="233">5</text>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="34" y="192">8</text>
            <text x="34" y="160">16</text>
            <text x="34" y="128">24</text>
            <text x="34" y="96">32</text>
            <text x="34" y="64">40</text>
            <text x="234" y="184">4</text>
            <text x="234" y="144">8</text>
            <text x="234" y="104">12</text>
            <text x="234" y="64">16</text>
          </g>
          <text x="40" y="54" text-anchor="middle" fill="#64748B" font-size="10.5">km</text>
          <text x="115" y="250" text-anchor="middle" fill="#64748B" font-size="10.5">miles</text>
          <text x="240" y="54" text-anchor="middle" fill="#64748B" font-size="10.5">£</text>
          <text x="315" y="250" text-anchor="middle" fill="#64748B" font-size="10.5">miles</text>
          <line x1="40" y1="220" x2="190" y2="60" stroke="#2563EB" stroke-width="2.5"/>
          <line x1="130" y1="220" x2="130" y2="124" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <line x1="130" y1="124" x2="40" y2="124" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <circle cx="130" cy="124" r="3.5" fill="#D97706"/>
          <circle cx="40" cy="220" r="3.5" fill="#059669"/>
          <text x="46" y="112" fill="#B45309" font-size="10.5" font-weight="700">15 miles → 24 km</text>
          <line x1="240" y1="190" x2="390" y2="90" stroke="#D97706" stroke-width="2.5"/>
          <circle cx="240" cy="190" r="3.5" fill="#DC2626"/>
          <circle cx="300" cy="150" r="3" fill="#B45309"/>
          <circle cx="360" cy="110" r="3" fill="#B45309"/>
          <text x="294" y="140" text-anchor="end" fill="#0F172A" font-size="10">(2, 7)</text>
          <text x="354" y="100" text-anchor="end" fill="#0F172A" font-size="10">(4, 11)</text>
          <text x="248" y="207" fill="#B91C1C" font-size="10.5" font-weight="700">starts at £3</text>
        </svg>
        """;

    private const string InverseProportionCurve = """
        <svg viewBox="0 0 400 272" class="diagram-svg" role="img" aria-label="Graph of days against number of workers for a job of 60 worker-days. The curve falls steeply from 2 workers and 30 days, through 4 workers and 15 days and 6 workers and 10 days, then levels off towards 12 workers and 5 days. Dashed rectangles under the points (4, 15) and (6, 10) both have area 60.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Inverse proportion: workers × days = 60</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="100" y1="80" x2="100" y2="230"/>
            <line x1="150" y1="80" x2="150" y2="230"/>
            <line x1="200" y1="80" x2="200" y2="230"/>
            <line x1="250" y1="80" x2="250" y2="230"/>
            <line x1="300" y1="80" x2="300" y2="230"/>
            <line x1="350" y1="80" x2="350" y2="230"/>
            <line x1="50" y1="180" x2="350" y2="180"/>
            <line x1="50" y1="130" x2="350" y2="130"/>
            <line x1="50" y1="80" x2="350" y2="80"/>
          </g>
          <rect x="50" y="180" width="150" height="50" fill="#FEF3C7" fill-opacity="0.7" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <rect x="50" y="155" width="100" height="75" fill="#DBEAFE" fill-opacity="0.6" stroke="#2563EB" stroke-width="1.5" stroke-dasharray="4 3"/>
          <g stroke="#0F172A" stroke-width="1.5">
            <line x1="50" y1="230" x2="355" y2="230"/>
            <line x1="50" y1="230" x2="50" y2="72"/>
          </g>
          <polyline points="100,80 106.25,96.7 112.5,110 125,130 137.5,144.3 150,155 175,170 200,180 225,187.1 250,192.5 275,196.7 300,200 325,202.7 350,205" fill="none" stroke="#7C3AED" stroke-width="2.5"/>
          <circle cx="100" cy="80" r="3" fill="#7C3AED"/>
          <circle cx="125" cy="130" r="3" fill="#7C3AED"/>
          <circle cx="175" cy="170" r="3" fill="#7C3AED"/>
          <circle cx="300" cy="200" r="3" fill="#7C3AED"/>
          <circle cx="350" cy="205" r="3" fill="#7C3AED"/>
          <circle cx="150" cy="155" r="4" fill="#2563EB"/>
          <circle cx="200" cy="180" r="4" fill="#D97706"/>
          <text x="158" y="148" fill="#1D4ED8" font-size="11" font-weight="700">4 × 15 = 60</text>
          <text x="208" y="174" fill="#B45309" font-size="11" font-weight="700">6 × 10 = 60</text>
          <rect x="240" y="38" width="150" height="56" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="315" y="61" text-anchor="middle" fill="#6D28D9" font-size="12" font-weight="700">x × y = 60</text>
          <text x="315" y="83" text-anchor="middle" fill="#6D28D9" font-size="12" font-weight="700">y = 60 ÷ x</text>
          <g fill="#64748B" font-size="10" text-anchor="middle">
            <text x="50" y="244">0</text>
            <text x="100" y="244">2</text>
            <text x="150" y="244">4</text>
            <text x="200" y="244">6</text>
            <text x="250" y="244">8</text>
            <text x="300" y="244">10</text>
            <text x="350" y="244">12</text>
          </g>
          <g fill="#64748B" font-size="10" text-anchor="end">
            <text x="44" y="184">10</text>
            <text x="44" y="134">20</text>
            <text x="44" y="84">30</text>
          </g>
          <text x="56" y="70" fill="#64748B" font-size="10.5">days (y)</text>
          <text x="200" y="262" text-anchor="middle" fill="#64748B" font-size="10.5">number of workers (x)</text>
        </svg>
        """;
}
