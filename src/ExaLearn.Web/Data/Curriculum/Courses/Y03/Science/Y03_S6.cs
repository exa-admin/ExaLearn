namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_S6
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 3, Code: "Y3-S6",
        Title: "Watching plants change", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Measure shoot growth",
                SpecRef: "ExaLearn · Year 3 Science · Measuring plant growth",
                ConceptSummary: "A plant's height tells you how tall it is right now, while its growth tells you how much taller it became between two dates. To measure shoot growth accurately, place the 0 mm mark of your ruler at the exact same starting point — such as the flat soil surface — every time, use the same unit (millimetres), and write down the date. Then subtract the earlier height from the later height!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Bean shoot measured against a millimetre ruler on Day 1 at 20 mm and Day 4 at 29 mm showing 9 mm of growth">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Measuring Bean Shoot Growth: 29 mm − 20 mm = 9 mm</text>
                    <g transform="translate(55,44)">
                      <text x="64" y="14" text-anchor="middle" fill="#475569" font-size="12" font-weight="700">Day 1: 20 mm</text>
                      <polygon points="34,132 94,132 86,164 42,164" fill="#D97706" stroke="#92400E" stroke-width="1.8"/>
                      <rect x="34" y="126" width="60" height="8" rx="2" fill="#78350F"/>
                      <line x1="64" y1="126" x2="64" y2="76" stroke="#16A34A" stroke-width="4" stroke-linecap="round"/>
                      <ellipse cx="54" cy="78" rx="11" ry="5" fill="#22C55E"/><ellipse cx="74" cy="78" rx="11" ry="5" fill="#22C55E"/>
                      <rect x="104" y="42" width="22" height="86" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="1.3"/>
                      <line x1="104" y1="126" x2="114" y2="126" stroke="#78350F" stroke-width="1.5"/><text x="129" y="130" fill="#475569" font-size="10">0 mm</text>
                      <line x1="104" y1="76" x2="116" y2="76" stroke="#2563EB" stroke-width="2"/><text x="129" y="80" fill="#1D4ED8" font-size="10.5" font-weight="700">20 mm</text>
                      <line x1="64" y1="76" x2="104" y2="76" stroke="#2563EB" stroke-width="1.4" stroke-dasharray="4 3"/>
                    </g>
                    <g transform="translate(260,44)">
                      <text x="64" y="14" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">Day 4: 29 mm</text>
                      <polygon points="34,132 94,132 86,164 42,164" fill="#D97706" stroke="#92400E" stroke-width="1.8"/>
                      <rect x="34" y="126" width="60" height="8" rx="2" fill="#78350F"/>
                      <line x1="64" y1="126" x2="64" y2="53" stroke="#16A34A" stroke-width="4" stroke-linecap="round"/>
                      <ellipse cx="52" cy="56" rx="13" ry="6" fill="#22C55E"/><ellipse cx="76" cy="56" rx="13" ry="6" fill="#22C55E"/>
                      <rect x="104" y="42" width="22" height="86" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="1.3"/>
                      <line x1="104" y1="126" x2="114" y2="126" stroke="#78350F" stroke-width="1.5"/><text x="129" y="130" fill="#475569" font-size="10">0 mm</text>
                      <line x1="104" y1="76" x2="114" y2="76" stroke="#94A3B8" stroke-width="1.5"/>
                      <line x1="104" y1="53" x2="116" y2="53" stroke="#059669" stroke-width="2"/><text x="129" y="57" fill="#047857" font-size="10.5" font-weight="700">29 mm</text>
                      <line x1="64" y1="53" x2="104" y2="53" stroke="#059669" stroke-width="1.4" stroke-dasharray="4 3"/>
                      <rect x="172" y="50" width="94" height="68" rx="8" fill="#ECFDF5" stroke="#34D399" stroke-width="1.5"/>
                      <text x="219" y="73" text-anchor="middle" fill="#065F46" font-size="11.5" font-weight="700">New growth</text>
                      <text x="219" y="94" text-anchor="middle" fill="#047857" font-size="14" font-weight="800">+9 mm</text>
                      <text x="219" y="110" text-anchor="middle" fill="#475569" font-size="10">(29 − 20)</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Start the ruler at the soil surface (0 mm) on both days: 29 mm minus 20 mm shows 9 mm of new shoot growth.",
                KeyRuleLabel: "Calculating shoot growth",
                KeyRuleFormula: "growth = later height − earlier height",
                KeyRuleNote: "A taller plant did not automatically grow more — always check how much taller it grew since the start.",
                ExamplePrompt: "A bean shoot measures 20 mm on Monday and 29 mm on Thursday. How many millimetres did it grow?",
                Steps:
                [
                    new("Check both measurements use the same start point", "Both heights were measured in millimetres from the flat soil surface to the tip of the stem."),
                    new("Subtract the earlier height from the later height", "29 mm − 20 mm = 9 mm."),
                    new("Interpret the result", "The shoot grew by 9 mm between Monday and Thursday.")
                ],
                CommonPitfall: "Looking only at which plant is tallest at the end misses how tall each plant was at the beginning!",
                Questions:
                [
                    new("Where should you place the 0 mm mark of your ruler each time you measure a shoot?",
                        ["At the exact same marked reference point, such as the soil surface", "At whichever leaf looks longest", "Halfway down the outside of the pot", "Anywhere near the stem"], 0,
                        "Using the same fixed starting point every day ensures you are measuring real plant growth, not ruler movement."),
                    new("A bean shoot grows from 30 mm on Day 1 to 36 mm on Day 3. How many mm did it grow?",
                        ["66 mm", "36 mm", "6 mm", "30 mm"], 2,
                        "Subtract the starting height from the later height: 36 mm − 30 mm = 6 mm of growth."),
                    new("A sunflower shoot grows from 32 mm to 50 mm in one week. What is its growth in mm?",
                        ["18 mm", "22 mm", "82 mm", "28 mm"], 0,
                        "Take 32 mm away from 50 mm: 50 − 32 = 18 mm of growth."),
                    new("Plant A started at 40 mm and finished at 45 mm. Plant B started at 15 mm and finished at 28 mm. Which plant grew MORE?",
                        ["Plant A because 45 mm is taller", "Plant B because it grew 13 mm while Plant A grew only 5 mm", "Both grew the same amount", "You cannot tell from height measurements"], 1,
                        "Plant A grew 45 − 40 = 5 mm, while Plant B grew 28 − 15 = 13 mm, so Plant B grew more even though Plant A is taller."),
                    new("A cress shoot starts at 12 mm and grows another 6 mm over two days. How tall is it now?",
                        ["6 mm", "16 mm", "18 mm", "24 mm"], 2,
                        "Add the 6 mm of new growth to the starting height: 12 mm + 6 mm = 18 mm."),
                    new("A shoot measures 18 mm on Tuesday and still measures 18 mm on Wednesday. How much did it grow?",
                        ["36 mm", "18 mm", "1 mm", "0 mm"], 3,
                        "Subtracting 18 mm − 18 mm gives 0 mm — no measurable height increase occurred that day."),
                    new("Why do scientists measure the same shoot on several different days instead of just once?",
                        ["To see the pattern of how growth speeds up or slows down over time", "To make every plant grow to the exact same height", "To check the width of the plastic pot", "Because rulers only work twice"], 0,
                        "Taking regular readings over several days reveals growth patterns that a single measurement cannot show."),
                    new("A runner bean starts at 35 mm and grows 8 mm. What is its new height in mm?",
                        ["27 mm", "43 mm", "45 mm", "42 mm"], 1,
                        "Add the growth to the starting height: 35 mm + 8 mm = 43 mm."),
                    new("A shoot grows from 15 mm to 42 mm over ten days. How many millimetres did it increase by?",
                        ["37 mm", "57 mm", "27 mm", "33 mm"], 2,
                        "Subtract 15 mm from 42 mm: 42 − 15 = 27 mm of new growth."),
                    new("What three details belong together in a neat plant growth diary?",
                        ["Date, height number, and unit (mm)", "Pot colour, gardener's name, and favourite season", "Only the number without any unit", "Only a guess made before planting"], 0,
                        "Recording the date, the measurement, and the unit (mm) lets anyone read and compare your growth diary accurately.")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Plan a fair investigation into plant growth",
                SpecRef: "ExaLearn · Year 3 Science · Planning a fair test",
                ConceptSummary: "When scientists want to test whether light helps bean plants grow taller, they set up a fair test. In a fair test, you change ONLY ONE thing (the amount of light), measure the exact same outcome in every pot (stem height in mm), and keep everything else the same — same type of seed, same pot size, same soil, and the same measured water! Growing several plants in each group also protects your test in case one seed happens to be unusually weak.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Fair test comparing five bean pots on a sunny windowsill with five identical pots in a shady corner with the same water and soil">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Fair Test: Change ONLY Light — Keep Everything Else the Same!</text>
                    <rect x="22" y="42" width="236" height="132" rx="10" fill="#FEFCE8" stroke="#FACC15" stroke-width="2"/>
                    <circle cx="56" cy="70" r="14" fill="#F59E0B"/>
                    <text x="148" y="64" text-anchor="middle" fill="#92400E" font-size="12.5" font-weight="800">Group A: Bright Windowsill</text>
                    <text x="148" y="80" text-anchor="middle" fill="#B45309" font-size="10.5">5 bean pots · 20 ml water each</text>
                    <g transform="translate(46,120)">
                      <polygon points="0,18 26,18 22,42 4,42" fill="#D97706"/><line x1="13" y1="18" x2="13" y2="-4" stroke="#16A34A" stroke-width="3"/><circle cx="8" cy="-4" r="5" fill="#22C55E"/><circle cx="18" cy="-4" r="5" fill="#22C55E"/>
                      <polygon points="40,18 66,18 62,42 44,42" fill="#D97706"/><line x1="53" y1="18" x2="53" y2="-8" stroke="#16A34A" stroke-width="3"/><circle cx="48" cy="-8" r="5" fill="#22C55E"/><circle cx="58" cy="-8" r="5" fill="#22C55E"/>
                      <polygon points="80,18 106,18 102,42 84,42" fill="#D97706"/><line x1="93" y1="18" x2="93" y2="-5" stroke="#16A34A" stroke-width="3"/><circle cx="88" cy="-5" r="5" fill="#22C55E"/><circle cx="98" cy="-5" r="5" fill="#22C55E"/>
                      <polygon points="120,18 146,18 142,42 124,42" fill="#D97706"/><line x1="133" y1="18" x2="133" y2="-6" stroke="#16A34A" stroke-width="3"/><circle cx="128" cy="-6" r="5" fill="#22C55E"/><circle cx="138" cy="-6" r="5" fill="#22C55E"/>
                      <polygon points="160,18 186,18 182,42 164,42" fill="#D97706"/><line x1="173" y1="18" x2="173" y2="-3" stroke="#16A34A" stroke-width="3"/><circle cx="168" cy="-3" r="5" fill="#22C55E"/><circle cx="178" cy="-3" r="5" fill="#22C55E"/>
                    </g>
                    <rect x="282" y="42" width="236" height="132" rx="10" fill="#EFF6FF" stroke="#94A3B8" stroke-width="2"/>
                    <path d="M 304 74 Q 306 58 322 60 Q 332 52 342 62 Q 350 66 346 76 Z" fill="#94A3B8"/>
                    <text x="414" y="64" text-anchor="middle" fill="#1E293B" font-size="12.5" font-weight="800">Group B: Shady Corner</text>
                    <text x="414" y="80" text-anchor="middle" fill="#475569" font-size="10.5">5 bean pots · 20 ml water each</text>
                    <g transform="translate(306,120)">
                      <polygon points="0,18 26,18 22,42 4,42" fill="#D97706"/><line x1="13" y1="18" x2="13" y2="6" stroke="#84CC16" stroke-width="3"/>
                      <polygon points="40,18 66,18 62,42 44,42" fill="#D97706"/><line x1="53" y1="18" x2="53" y2="4" stroke="#84CC16" stroke-width="3"/>
                      <polygon points="80,18 106,18 102,42 84,42" fill="#D97706"/><line x1="93" y1="18" x2="93" y2="8" stroke="#84CC16" stroke-width="3"/>
                      <polygon points="120,18 146,18 142,42 124,42" fill="#D97706"/><line x1="133" y1="18" x2="133" y2="5" stroke="#84CC16" stroke-width="3"/>
                      <polygon points="160,18 186,18 182,42 164,42" fill="#D97706"/><line x1="173" y1="18" x2="173" y2="7" stroke="#84CC16" stroke-width="3"/>
                    </g>
                    <rect x="22" y="184" width="496" height="28" rx="7" fill="#ECFDF5" stroke="#6EE7B7"/>
                    <text x="270" y="202" text-anchor="middle" fill="#065F46" font-size="11.5" font-weight="700">KEEP SAME: seed variety · pot size · soil · 20 ml water · ruler measured from soil surface</text>
                    </svg>
                    """,
                DiagramCaption: "A fair test compares 5 bright-light plants against 5 shady plants while keeping seeds, soil, pots, and water identical.",
                KeyRuleLabel: "The fair test rule",
                KeyRuleFormula: "Change ONE thing · Measure ONE outcome · Keep everything else the SAME.",
                KeyRuleNote: "Testing several plants in each group shows normal variation so one unusual plant cannot mislead you.",
                ExamplePrompt: "A Year 3 class asks: 'Does brighter light help bean shoots grow stronger over two weeks?' How should they design a fair test?",
                Steps:
                [
                    new("Choose what to change (1 thing)", "Place Group A on a bright windowsill and Group B in a dim, shady corner."),
                    new("Keep all other conditions the same", "Use the exact same kind of bean seed, same pot size, same compost, and give every pot 20 ml of water."),
                    new("Measure fairly and repeat", "Grow 5 plants in each group and measure every stem from the soil surface to the tip after two weeks.")
                ],
                CommonPitfall: "Giving the sunny plants extra water ruins the fair test — you would not know whether the light or the extra water caused any difference!",
                Questions:
                [
                    new("A class asks whether brighter light helps bean plants grow. What is the ONE thing they should deliberately change?",
                        ["The amount of light each group receives", "The colour of the watering can", "The type of soil in each pot", "The size of the pots"], 0,
                        "To answer a question about light, light must be the one condition that differs between the two groups."),
                    new("Why must every pot in both groups receive the exact same measured amount of water?",
                        ["So the pots look tidy on the windowsill", "Because water is cheaper than light", "So extra water cannot be another reason why one group grew differently", "Because bean plants do not need water in shade"], 2,
                        "Keeping water identical ensures any difference in growth is due to light, not extra water."),
                    new("Why is it smarter to test FIVE bean plants in each group instead of only ONE?",
                        ["Because five pots are heavier", "Because one single seed might be unusually slow or damaged, while five show the true pattern", "Because plants refuse to grow alone", "So you can skip measuring half of them"], 1,
                        "Individual living things vary naturally; testing several plants makes your results much more reliable."),
                    new("Mia measures Group A from the soil surface, but measures Group B from the classroom table. Why is this unfair?",
                        ["Tables are made of wood", "Including the height of the pot makes Group B look artificially taller", "Soil is darker than wood", "Rulers bend on classroom tables"], 1,
                        "Measuring from the table adds the pot's height to Group B, making the comparison completely unfair."),
                    new("Why should the class record the starting heights of every shoot on Day 1?",
                        ["So they can compare how much each shoot actually grew during the two weeks", "So they never have to measure again", "To choose the tallest plant as the winner on Day 1", "To change the amount of sunlight"], 0,
                        "Knowing both starting and ending heights lets you calculate real growth during the investigation."),
                    new("Leo puts Group A in bright sun AND gives it plant food, while Group B gets shade and plain water. What is wrong with Leo's test?",
                        ["Nothing — two changes make it faster", "He changed two things at once, so he cannot tell whether light or plant food caused the result", "He used too many pots", "Bean plants cannot use plant food"], 1,
                        "Changing two variables together makes it impossible to know which change caused the difference."),
                    new("Which observation gives a clear number to compare Group A and Group B?",
                        ["Writing 'looks nice' on a sticky note", "Measuring each stem from soil surface to stem tip in millimetres", "Guessing which group smells fresher", "Counting how many windows are in the room"], 1,
                        "Measuring stem height in millimetres from the same starting point gives exact, comparable evidence."),
                    new("Which list contains ONLY things that should be kept the SAME in the light investigation?",
                        ["Seed variety, pot size, soil type, and measured water", "Amount of light, pot size, and soil type", "Amount of light and watering amount", "Sunlight hours and stem height"], 0,
                        "Seed variety, pot size, soil, and water are all control variables that must stay the same."),
                    new("In Group A, four shoots grew around 30 mm and one seed never sprouted at all. What helped the class spot that one seed was unusual?",
                        ["Using different soil in every pot", "Growing several plants in the group instead of only one", "Stopping the test on Day 2", "Changing the water halfway through"], 1,
                        "Having five plants in the group showed that four grew strongly and only one individual seed failed to sprout."),
                    new("Before starting any fair science investigation, what three decisions should you write in your plan?",
                        ["What to change, what to measure, and what to keep the same", "Only your favourite guess", "The price of the pots and the school timetable", "How to decorate the poster afterwards"], 0,
                        "Every clear fair-test plan names the one thing changed, the measurement taken, and the conditions kept the same.")
                ])
        ]);
}
