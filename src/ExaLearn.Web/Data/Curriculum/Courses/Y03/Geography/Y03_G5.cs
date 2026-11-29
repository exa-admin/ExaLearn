namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 3 Geography · Map symbols, OS maps and local fieldwork.</summary>
public static class Y03_G5
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG",
        YearGroup: 3,
        Code: "Y3-G5",
        Title: "Map Symbols, OS Maps and Local Fieldwork",
        DisplayOrder: 5,
        Lessons:
        [
            new LessonSpec(
                Code: "5.1",
                Title: "Bird's-Eye Views, Plans and Map Keys",
                SpecRef: "National Curriculum KS2 · Geographical skills: plans, symbols, keys and 8 compass points",
                ConceptSummary: """
                    There are different ways to look at a place. A side view shows a building from the front, the way you see it from the pavement. An aerial photograph is taken from a plane or drone high above, so it shows roofs, treetops and even cars. A plan, or bird's-eye view, is a drawing of what a bird would see looking straight down: a table becomes a rectangle and a tree becomes a circle.

                    Maps are plans. Instead of pictures, a map uses symbols: simple shapes, letters or colours that stand for real things. Symbols are small, so the map stays clear. The key explains every symbol, and a north arrow shows which way is north. When you draw a plan of your classroom or playground, give each thing a simple symbol and add a key and a north arrow.

                    To say where things are, use the 8 compass points: north, north-east, east, south-east, south, south-west, west and north-west. With north at the top, south-east is down and to the right. Start from the place you describe from: the pond is south-east of the school.

                    Key words: plan (a view from directly above), aerial view (a view from high in the air), symbol (a simple sign for a real thing), key (the list that explains each symbol).
                    """,
                DiagramSvg: PlanAndKeyDiagram,
                DiagramCaption: "Top: the school building from the side, from directly above, and as a symbol in a key. Bottom: a plan of school grounds with a key and a north arrow. The pond is south-east of the school and the trees are north-west.",
                KeyRuleLabel: "Describing position with compass points",
                KeyRuleFormula: "Start at the place you describe FROM, then name the direction: N, NE, E, SE, S, SW, W, NW",
                KeyRuleNote: "Every map needs symbols, a key and a north arrow. North or south is always said first: south-east, never east-south.",
                ExamplePrompt: "Look at the plan of the school grounds. North is at the top. Describe where the pond and the trees are from the school, then say where the school is from the pond.",
                Steps:
                [
                    new("Step 1 · Find north", "Arrow points up: N up, S down, E right, W left"),
                    new("Step 2 · Start at the school", "We describe FROM the school, so start there"),
                    new("Step 3 · Find the pond", "Down and right: south + east = south-east"),
                    new("Step 4 · Find the trees", "Up and left: north + west = north-west"),
                    new("Step 5 · Turn it round", "From the pond, the school is north-west")
                ],
                CommonPitfall: "Reading the direction the wrong way round. 'The pond is south-east of the school' means you stand at the school and look south-east to find the pond. From the pond, the school is the opposite way: north-west. Also say north or south first: north-east, never east-north.",
                Questions:
                [
                    new("What is a plan?",
                        ["A drawing of a place seen from directly above", "A drawing of a building seen from the front", "A photograph of a place taken from the ground", "A list of the symbols used on a map"], 0,
                        "A plan is a bird's-eye view: what you would see looking straight down. A drawing from the front is a side view, and a list of symbols is a key."),
                    new("Why do maps use symbols and a key instead of drawing pictures of everything?",
                        ["Symbols are small and simple, so the map stays clear, and the key explains them", "Symbols look exactly like the real things, so you never need a key", "Pictures cannot be printed, so mapmakers have to use symbols", "The key is only decoration and the symbols are chosen at random"], 0,
                        "Simple symbols take up little space and keep the map easy to read. They do not look exactly like the real things, which is why every map needs a key."),
                    new("Jay's playground plan has a title, symbols and a key, but no north arrow. What problem does this cause?",
                        ["Nobody can be sure which way is north, so directions like south-east cannot be used", "The symbols will not make sense, because the north arrow explains them", "The plan will turn into a side view instead of a bird's-eye view", "Nothing, because the key already shows which way is north"], 0,
                        "The north arrow shows which way is north, and every other compass direction is worked out from it. It is the key, not the north arrow, that explains the symbols."),
                    new("Which compass point is exactly halfway between north and east?",
                        ["North-east", "East-north", "South-east", "North-west"], 0,
                        "Halfway between north and east is north-east. North or south is always said first, so 'east-north' is not a compass point."),
                    new("On a plan with north at the top, the car park is down and to the right of the hall. In which direction is the car park from the hall?",
                        ["South-east", "North-east", "South-west", "North-west"], 0,
                        "Down the page is south and right is east, so down and to the right is south-east. North-east would be up and to the right."),
                    new("Sam draws a plan of his classroom. He draws each chair from the side, showing its back and four legs. What has he done wrong?",
                        ["He drew a side view; from above, a chair seat looks like a small square", "Nothing; a plan should show the back and legs of every chair", "He should have drawn the chairs much bigger than the tables", "He should have taken a photograph of the chairs instead"], 0,
                        "A plan shows the view from directly above, where a chair seat looks like a small square. The back and legs are what you see from the side."),
                    new("What is one difference between an aerial photograph and a plan of the same school?",
                        ["The photo shows everything, even cars and shadows; the plan shows chosen things as symbols", "The plan shows everything, even cars and shadows; the photo shows only symbols", "The photo is taken from the side; the plan is drawn standing on the ground", "The photo always comes with a key; a plan never needs one"], 0,
                        "A camera records everything it sees from above, including cars and shadows. A plan is drawn, so the mapmaker chooses what to show and explains the symbols in a key."),
                    new("The hall is 50 metres west of the gym. The library is 50 metres north of the hall. In which direction is the library from the gym?",
                        ["North-west", "North-east", "South-west", "North"], 0,
                        "From the gym, go west to the hall, then north to the library. West and north together make north-west. North-east comes from mixing up east and west."),
                    new("The bench is south-west of the slide. In which direction is the slide from the bench?",
                        ["North-east", "South-west", "North-west", "South-east"], 0,
                        "Swapping the starting place gives the opposite direction, and the opposite of south-west is north-east. Answering south-west forgets that you now start at the bench."),
                    new("Mia stands at the school gate facing north. She walks forward, then makes a quarter turn to her right. Which direction is she walking now?",
                        ["East", "West", "South", "North-east"], 0,
                        "When you face north, your right hand points east, so a quarter turn right sends her east. West would be a turn to the left, and north-east is only half of a quarter turn."),
                ]),

            new LessonSpec(
                Code: "5.2",
                Title: "Reading Ordnance Survey Map Symbols",
                SpecRef: "National Curriculum KS2 · Geographical skills: Ordnance Survey symbols and keys",
                ConceptSummary: """
                    The Ordnance Survey, or OS, is Great Britain's national mapping agency. It makes detailed maps of the whole country. OS maps use a standard set of symbols, so once you learn them you can read OS maps of anywhere in Great Britain. The key at the side of the map lists them all.

                    Colours help first. Blue shows water, such as rivers, lakes and the sea. Green patches with small tree shapes show woodland. Main roads are thick coloured lines, and a railway is a black line. Letters are short for words: a blue P is a car park, PH is a pub (public house) and a blue i is tourist information. A church with a tower is a black square with a cross on top, and a church with a spire is a black circle with a cross on top.

                    Some symbols look alike, so check carefully. A blue P means parking, but a black P means a post office. PH is a pub, but PC means public toilets. To read a route, find the start symbol, use the north arrow to find the direction, then name each symbol you pass in order.
                    """,
                DiagramSvg: MillbrookOsMap,
                DiagramCaption: "Follow the dashed route east from the church with a tower: you pass the pub (PH) and tourist information (i), then reach the car park (blue P) beside the river. The black P south of the road is a post office.",
                KeyRuleLabel: "Reading OS map symbols",
                KeyRuleFormula: "Check the key → find the start → face the direction → name each symbol in order",
                KeyRuleNote: "Look at colour and shape: blue P = parking, black P = post office; square + cross = church with a tower, circle + cross = church with a spire.",
                ExamplePrompt: "On the map of Millbrook, start at the church with a tower and walk east until you reach the river. Which symbols do you pass, and where do you finish?",
                Steps:
                [
                    new("Step 1 · Find the start", "Black square + cross on top = church with a tower"),
                    new("Step 2 · Find east", "North arrow points up, so east is to the right"),
                    new("Step 3 · First symbol", "PH = public house (a pub)"),
                    new("Step 4 · Next symbol", "Blue i = tourist information"),
                    new("Step 5 · The finish", "Blue P beside the blue river = car park"),
                    new("Step 6 · Avoid the trap", "Black P south of the road = post office")
                ],
                CommonPitfall: "Mixing up symbols that look alike. A blue P is a car park but a black P is a post office; PH is a pub but PC is public toilets; a square with a cross is a church with a tower but a circle with a cross is a church with a spire. Check the colour and the shape against the key before you name a symbol.",
                Questions:
                [
                    new("What is the Ordnance Survey?",
                        ["Great Britain's national mapping agency, which makes official maps", "A weather service that forecasts rain for Great Britain", "A company that makes globes of the whole world", "A group that counts how many people live in each town"], 0,
                        "The Ordnance Survey (OS) maps the whole of Great Britain and uses a standard set of symbols on its maps. It does not forecast the weather or count people."),
                    new("On an OS map, which colour is used for water such as rivers, lakes and the sea?",
                        ["Blue", "Green", "Black", "Brown"], 0,
                        "Water is always blue on an OS map. Green is used for woodland, so a green patch is trees, not a lake."),
                    new("What does the symbol PH stand for on an OS map?",
                        ["A pub (public house)", "Public toilets", "A police station", "A pharmacy"], 0,
                        "PH stands for public house, which is a pub. Public toilets are PC (public convenience), a symbol that looks very similar."),
                    new("Which symbol shows a church with a tower on an OS map?",
                        ["A black square with a cross on top", "A black circle with a cross on top", "A blue square with the letter T", "A green square with a tree on top"], 0,
                        "A church with a tower is a black square topped with a cross. A black circle with a cross on top is a church with a spire, which is easy to confuse."),
                    new("Kim spots a black circle with a cross on top on an OS map. What does it show?",
                        ["A church with a spire", "A church with a tower", "A post office", "Tourist information"], 0,
                        "A black circle topped with a cross is a church with a spire. A black square with a cross would be a church with a tower, so look carefully at the shape."),
                    new("On an OS map, a blue P means a car park. What does a black P mean?",
                        ["A post office", "A car park for buses", "A park with a playground", "A police station"], 0,
                        "A black P is a post office. Colour matters on OS maps: only the blue P shows parking, so a black P is not somewhere to leave a car."),
                    new("An OS map shows a green patch covered in small tree shapes. What does it show?",
                        ["Woodland", "A lake", "A car park", "A railway station"], 0,
                        "Green with tree shapes is woodland. A lake would be blue, because OS maps always show water in blue."),
                    new("On an OS map you walk north from a blue i. You pass a black P, then stop at a black square with a cross on top, next to a wiggly blue line. Where have you arrived?",
                        ["At a church with a tower beside a river", "At a church with a spire beside a river", "At a post office beside a river", "At a church with a tower beside a railway"], 0,
                        "A black square with a cross on top is a church with a tower, and a wiggly blue line is a river. The black P was a post office you passed, and a railway is a black line, not a blue one."),
                    new("Leo sees 'PC' on an OS map and says, 'That is a pub, so we can get lunch there.' What is his mistake?",
                        ["PC means public toilets; a pub is shown by PH", "PC means a police station; a pub is shown by P", "PC means a post office; a pub is shown by PO", "PC means a car park; a pub is shown by a blue P"], 0,
                        "PC stands for public convenience, which means public toilets. A pub is PH. Changing one letter changes the meaning, so always check the key."),
                    new("Directions say: 'From the tourist information centre, walk west past the pub to the church with a spire.' Which symbols should you find, in order?",
                        ["Blue i, then PH, then a black circle with a cross", "Blue i, then PH, then a black square with a cross", "Blue P, then PH, then a black circle with a cross", "Blue i, then PC, then a black circle with a cross"], 0,
                        "Tourist information is a blue i, a pub is PH and a church with a spire is a black circle with a cross. A square with a cross would be a church with a tower."),
                ]),

            new LessonSpec(
                Code: "5.3",
                Title: "Fieldwork: Surveying Our Local Street",
                SpecRef: "National Curriculum KS2 · Geographical skills and fieldwork: observing and recording the local area",
                ConceptSummary: """
                    Fieldwork means finding out about a place by going there and collecting your own information. A fieldwork enquiry follows steps. First, ask a geographical question, such as: How busy is our high street at different times of day? Then collect data, present it, and write a conclusion that answers the question.

                    Three useful ways to collect data in a street are a tally chart, a land-use survey and a sketch map. A tally chart counts things as they pass: draw one line for each vehicle and cross every four lines with a fifth, so each bundle is 5. A land-use survey records what each building or space is used for, such as shops, houses or a park. A sketch map is a simple plan of the street with a key and a north arrow. You can also take photographs on a tablet to record what you see.

                    Turn your tallies into totals and draw a bar chart. In 10 minutes outside Oakfield School, a class counted 24 cars, 3 buses, 7 bikes and 5 lorries: 39 vehicles in all. For a fair test, count for the same length of time at every spot. Stay safe: keep to the pavement, stand back from the kerb and work with an adult.
                    """,
                DiagramSvg: TrafficSurveyChart,
                DiagramCaption: "The tally chart shows each bundle of five as four lines crossed by a fifth. The bar chart shows the same totals: cars were the tallest bar with 24 of the 39 vehicles, and buses the shortest with 3.",
                KeyRuleLabel: "The fieldwork enquiry steps",
                KeyRuleFormula: "Ask a question → collect data → present it → conclude using the numbers",
                KeyRuleNote: "For a fair test, count for the same length of time at each place or time. Always stay on the pavement, back from the kerb, with an adult.",
                ExamplePrompt: "A class asks, 'How busy is the road outside Oakfield School?' In 10 minutes at 9:30 am they count 24 cars, 3 buses, 7 bikes and 5 lorries. Find the total, present the data and write a conclusion.",
                Steps:
                [
                    new("Step 1 · Question", "How busy is the road outside Oakfield School?"),
                    new("Step 2 · Tally", "Cars: 4 bundles of 5 + 4 lines = 24"),
                    new("Step 3 · Total", "24 + 3 + 7 + 5 = 39 vehicles in 10 minutes"),
                    new("Step 4 · Present", "Bar chart: one bar for each vehicle type"),
                    new("Step 5 · Conclude", "Cars most common (24 of 39); buses fewest (3)"),
                    new("Step 6 · Fair test", "Count again at 3:15 pm for 10 minutes, same spot")
                ],
                CommonPitfall: "Comparing counts that are not fair. If one group counts for 10 minutes and another for 5 minutes, the second group will almost always count fewer, even on a busy road. Count for the same length of time at every spot, and back your conclusion with numbers, for example 'cars were 24 of the 39 vehicles'.",
                Questions:
                [
                    new("What is the first step in a fieldwork enquiry?",
                        ["Ask a geographical question to investigate", "Draw a bar chart of the results", "Write a conclusion about what you found", "Count the traffic for 10 minutes"], 0,
                        "Every enquiry starts with a question, such as 'How busy is our high street?' The question tells you what data to collect. Counting, charts and conclusions come later."),
                    new("In a tally chart, what does a bundle of four lines with a fifth line across them stand for?",
                        ["5", "4", "6", "10"], 0,
                        "Four upright lines plus the line across them makes 5 marks, so each bundle is 5. Counting only the upright lines gives 4, which is the most common slip."),
                    new("What does a land-use survey record?",
                        ["What each building or space is used for, such as shops, houses or a park", "How many cars, buses and bikes pass by in 10 minutes", "What the weather is like at different times of the day", "How old each of the buildings in the street is"], 0,
                        "Land use means what the land is used for, so you note shops, homes, offices, parks and so on. Counting vehicles is a traffic survey, not a land-use survey."),
                    new("A tally shows 3 full bundles and 2 single lines. What is the total?",
                        ["17", "14", "5", "15"], 0,
                        "Each bundle is 5, so 3 bundles make 15, and 15 + 2 = 17. 14 counts each bundle as 4, and 15 forgets the 2 single lines."),
                    new("Group A counted traffic for 10 minutes at 9 am. Group B counted for 5 minutes at 3 pm and saw fewer vehicles. Why can't they say 3 pm is quieter?",
                        ["They did not count for the same length of time, so it is not a fair test", "They should have counted only bikes, not every vehicle", "3 pm is always busier, so Group B must have made a mistake", "Group B should have drawn a sketch map instead of a tally"], 0,
                        "Counting for half as long will almost always give fewer vehicles. To compare two times fairly, count for the same length of time at the same spot."),
                    new("Which is the safest way to carry out a traffic count on a high street?",
                        ["Stand on the pavement, well back from the kerb, with an adult", "Stand at the edge of the road so you can see every car clearly", "Walk along the middle of the road, counting as you go", "Go on your own so the group does not block the pavement"], 0,
                        "Keep to the pavement, stand well back from the kerb and always work with an adult. Standing at the edge of the road puts you far too close to the traffic."),
                    new("A bar chart shows that in 10 minutes there were 18 cars, 2 buses, 9 bikes and 4 lorries. How many more cars were there than bikes?",
                        ["9", "27", "16", "18"], 0,
                        "Find the difference by subtracting: 18 − 9 = 9 more cars. 27 comes from adding the two numbers, and 16 compares cars with buses instead of bikes."),
                    new("A class counted traffic on the high street for 10 minutes at three times: 8:30 am, 31 vehicles; 11 am, 12 vehicles; 3:30 pm, 27 vehicles. Which conclusion do the numbers support?",
                        ["The street was busiest at 8:30 am and quietest at 11 am", "The street was busiest at 3:30 pm and quietest at 8:30 am", "The street was equally busy at all three times", "The street was busiest at 11 am, in the middle of the day"], 0,
                        "31 is the largest count, so 8:30 am was busiest, and 12 is the smallest, so 11 am was quietest. 3:30 pm was busy (27), but not as busy as 8:30 am."),
                    new("Which of these should a sketch map of your high street include?",
                        ["A title, a key, a north arrow and simple symbols for the main features", "A drawing of every car that was parked on the street that day", "Lots of colours and symbols but no key, to keep it tidy", "A side view of every shop, drawn from across the road"], 0,
                        "A sketch map is a simple plan: it needs a title, a north arrow, simple symbols and a key that explains them. Without a key, nobody else can read your symbols."),
                    new("In 10 minutes a class counted 20 cars, 4 buses, 6 bikes and 5 lorries. Jo writes, 'The road is busy mainly because of lorries.' Which conclusion is better backed by the numbers?",
                        ["Cars made most of the traffic: 20 of the 35 vehicles counted", "Lorries made most of the traffic: 5 of the 35 vehicles counted", "Bikes made most of the traffic: 6 of the 35 vehicles counted", "Cars made most of the traffic: 20 of the 30 vehicles counted"], 0,
                        "The total is 20 + 4 + 6 + 5 = 35, and the 20 cars are more than all the other vehicles put together (15). Lorries were only 5, and 30 is the wrong total."),
                ]),
        ]);

    private const string PlanAndKeyDiagram = """
        <svg viewBox="0 0 400 300" class="diagram-svg" role="img" aria-label="Top: the school building drawn from the side with a pointed roof, the same building from above as a rectangle with a ridge line, and the school shown as a small blue rectangle symbol in a key. Bottom: a plan of school grounds with the school in the middle, trees to the north-west, a bike shed to the north-east, a field to the west, a gate to the south and a pond to the south-east, with a key and a north arrow.">
          <text x="200" y="17" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">From side view to plan: our school grounds</text>
          <rect x="15" y="26" width="120" height="86" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="75" y="41" text-anchor="middle" fill="#64748B" font-size="11">Side view</text>
          <polygon points="45,66 75,48 105,66" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="45" y="66" width="60" height="36" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="69" y="84" width="12" height="18" fill="#FFFFFF" stroke="#2563EB"/>
          <rect x="140" y="26" width="120" height="86" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="200" y="41" text-anchor="middle" fill="#64748B" font-size="11">Plan (from above)</text>
          <rect x="170" y="54" width="60" height="44" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <line x1="170" y1="76" x2="230" y2="76" stroke="#D97706" stroke-width="1.5"/>
          <rect x="265" y="26" width="120" height="86" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="325" y="41" text-anchor="middle" fill="#64748B" font-size="11">Symbol in a key</text>
          <rect x="285" y="63" width="20" height="14" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="312" y="74" fill="#0F172A" font-size="11">= school</text>
          <rect x="15" y="122" width="250" height="170" rx="6" fill="#FFFFFF" stroke="#CBD5E1"/>
          <circle cx="55" cy="145" r="8" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <circle cx="72" cy="150" r="8" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <circle cx="60" cy="161" r="8" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <rect x="205" y="138" width="24" height="14" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="25" y="180" width="50" height="40" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <rect x="110" y="180" width="60" height="40" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="140" y="204" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">School</text>
          <ellipse cx="215" cy="262" rx="22" ry="12" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="132" y="280" width="16" height="8" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <line x1="165" y1="221" x2="196" y2="251" stroke="#D97706" stroke-width="2" stroke-dasharray="4 3"/>
          <polygon points="199,254 190,250 195,245" fill="#D97706"/>
          <text x="186" y="232" fill="#B45309" font-size="11" font-weight="700">SE</text>
          <text x="248" y="134" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">N</text>
          <polygon points="248,137 243,147 253,147" fill="#0F172A"/>
          <line x1="248" y1="147" x2="248" y2="166" stroke="#0F172A" stroke-width="2"/>
          <rect x="275" y="122" width="110" height="170" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="330" y="139" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Key</text>
          <rect x="284" y="150" width="16" height="11" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="308" y="160" fill="#0F172A" font-size="11">School</text>
          <ellipse cx="292" cy="178" rx="8" ry="5" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="308" y="182" fill="#0F172A" font-size="11">Pond</text>
          <circle cx="292" cy="200" r="6" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <text x="308" y="204" fill="#0F172A" font-size="11">Trees</text>
          <rect x="284" y="217" width="16" height="10" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <text x="308" y="226" fill="#0F172A" font-size="11">Bike shed</text>
          <rect x="284" y="239" width="16" height="10" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <text x="308" y="248" fill="#0F172A" font-size="11">Field</text>
          <rect x="285" y="262" width="14" height="7" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <text x="308" y="270" fill="#0F172A" font-size="11">Gate</text>
        </svg>
        """;

    private const string MillbrookOsMap = """
        <svg viewBox="0 0 400 260" class="diagram-svg" role="img" aria-label="An imaginary OS-style map of Millbrook. A railway runs across the north and a red main road across the middle. A blue river runs from north to south on the east side, with a north arrow beside it pointing up. A dashed route goes east from a church with a tower, past PH and a blue i, to a blue P car park beside the river. South of the road are a black P post office, PC toilets and woodland in the south-west, and a church with a spire lies east of the river. A key lists every symbol.">
          <text x="200" y="17" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Map of Millbrook (an imaginary village)</text>
          <rect x="12" y="28" width="244" height="222" fill="#FFFFFF" stroke="#CBD5E1"/>
          <line x1="12" y1="52" x2="256" y2="52" stroke="#0F172A" stroke-width="3"/>
          <rect x="18" y="178" width="86" height="64" fill="#ECFDF5" stroke="#059669"/>
          <g fill="none" stroke="#059669" stroke-width="1.5">
            <circle cx="32" cy="192" r="5"/>
            <circle cx="54" cy="200" r="5"/>
            <circle cx="78" cy="190" r="5"/>
            <circle cx="94" cy="206" r="5"/>
            <circle cx="36" cy="222" r="5"/>
            <circle cx="62" cy="228" r="5"/>
            <circle cx="88" cy="230" r="5"/>
          </g>
          <path d="M 196 28 C 206 70, 188 110, 198 150 S 192 215, 204 250" fill="none" stroke="#2563EB" stroke-width="5"/>
          <line x1="12" y1="160" x2="256" y2="160" stroke="#DC2626" stroke-width="5"/>
          <text x="52" y="113" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">start</text>
          <rect x="47" y="130" width="10" height="10" fill="#0F172A"/>
          <line x1="52" y1="130" x2="52" y2="119" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="48" y1="123" x2="56" y2="123" stroke="#0F172A" stroke-width="1.5"/>
          <text x="95" y="140" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">PH</text>
          <circle cx="135" cy="134" r="7" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="135" y="138" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">i</text>
          <rect x="166" y="127" width="14" height="14" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <text x="173" y="138" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">P</text>
          <line x1="60" y1="150" x2="156" y2="150" stroke="#D97706" stroke-width="2" stroke-dasharray="5 3"/>
          <polygon points="164,150 156,146 156,154" fill="#D97706"/>
          <text x="120" y="187" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">P</text>
          <text x="155" y="187" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">PC</text>
          <circle cx="226" cy="205" r="5" fill="#0F172A"/>
          <line x1="226" y1="200" x2="226" y2="189" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="222" y1="193" x2="230" y2="193" stroke="#0F172A" stroke-width="1.5"/>
          <text x="236" y="76" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">N</text>
          <polygon points="236,80 231,90 241,90" fill="#0F172A"/>
          <line x1="236" y1="90" x2="236" y2="108" stroke="#0F172A" stroke-width="2"/>
          <rect x="262" y="28" width="132" height="222" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="328" y="44" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Key</text>
          <rect x="272" y="60" width="8" height="8" fill="#0F172A"/>
          <line x1="276" y1="60" x2="276" y2="53" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="273" y1="56" x2="279" y2="56" stroke="#0F172A" stroke-width="1.5"/>
          <text x="290" y="68" fill="#0F172A" font-size="10.5">Church with tower</text>
          <circle cx="276" cy="81" r="4" fill="#0F172A"/>
          <line x1="276" y1="77" x2="276" y2="71" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="273" y1="74" x2="279" y2="74" stroke="#0F172A" stroke-width="1.5"/>
          <text x="290" y="85" fill="#0F172A" font-size="10.5">Church with spire</text>
          <rect x="270" y="91" width="12" height="12" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="276" y="101" text-anchor="middle" fill="#1D4ED8" font-size="10" font-weight="700">P</text>
          <text x="290" y="102" fill="#0F172A" font-size="10.5">Parking</text>
          <text x="276" y="119" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">P</text>
          <text x="290" y="119" fill="#0F172A" font-size="10.5">Post office</text>
          <text x="276" y="136" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">PH</text>
          <text x="290" y="136" fill="#0F172A" font-size="10.5">Pub</text>
          <text x="276" y="153" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">PC</text>
          <text x="290" y="153" fill="#0F172A" font-size="10.5">Public toilets</text>
          <circle cx="276" cy="166" r="6" fill="#DBEAFE" stroke="#2563EB"/>
          <text x="276" y="170" text-anchor="middle" fill="#1D4ED8" font-size="10" font-weight="700">i</text>
          <text x="290" y="170" fill="#0F172A" font-size="10.5">Tourist info</text>
          <path d="M 268 183 q 4 -4 8 0 t 8 0" fill="none" stroke="#2563EB" stroke-width="3"/>
          <text x="290" y="187" fill="#0F172A" font-size="10.5">River</text>
          <line x1="268" y1="200" x2="284" y2="200" stroke="#DC2626" stroke-width="4"/>
          <text x="290" y="204" fill="#0F172A" font-size="10.5">Main road</text>
          <line x1="268" y1="217" x2="284" y2="217" stroke="#0F172A" stroke-width="3"/>
          <text x="290" y="221" fill="#0F172A" font-size="10.5">Railway</text>
          <rect x="268" y="229" width="16" height="11" fill="#ECFDF5" stroke="#059669"/>
          <circle cx="276" cy="234.5" r="3" fill="none" stroke="#059669"/>
          <text x="290" y="238" fill="#0F172A" font-size="10.5">Woodland</text>
        </svg>
        """;

    private const string TrafficSurveyChart = """
        <svg viewBox="0 0 400 316" class="diagram-svg" role="img" aria-label="A tally chart and a bar chart of traffic counted for 10 minutes at 9:30 am outside Oakfield School: 24 cars, 3 buses, 7 bikes and 5 lorries, 39 vehicles in total. The bar for cars is by far the tallest and the bar for buses is the shortest.">
          <text x="200" y="17" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Traffic outside Oakfield School: 10 minutes at 9:30 am</text>
          <rect x="12" y="28" width="376" height="118" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="24" y="46" fill="#0F172A" font-size="11" font-weight="700">Vehicle</text>
          <text x="110" y="46" fill="#0F172A" font-size="11" font-weight="700">Tally</text>
          <text x="355" y="46" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">Total</text>
          <line x1="12" y1="52" x2="388" y2="52" stroke="#CBD5E1"/>
          <line x1="320" y1="28" x2="320" y2="128" stroke="#CBD5E1"/>
          <text x="24" y="70" fill="#0F172A" font-size="11">Cars</text>
          <text x="24" y="88" fill="#0F172A" font-size="11">Buses</text>
          <text x="24" y="106" fill="#0F172A" font-size="11">Bikes</text>
          <text x="24" y="124" fill="#0F172A" font-size="11">Lorries</text>
          <path d="M 110 59 V 71 M 114 59 V 71 M 118 59 V 71 M 122 59 V 71 M 108 68 L 124 61 M 132 59 V 71 M 136 59 V 71 M 140 59 V 71 M 144 59 V 71 M 130 68 L 146 61 M 154 59 V 71 M 158 59 V 71 M 162 59 V 71 M 166 59 V 71 M 152 68 L 168 61 M 176 59 V 71 M 180 59 V 71 M 184 59 V 71 M 188 59 V 71 M 174 68 L 190 61 M 198 59 V 71 M 202 59 V 71 M 206 59 V 71 M 210 59 V 71" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 77 V 89 M 114 77 V 89 M 118 77 V 89" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 95 V 107 M 114 95 V 107 M 118 95 V 107 M 122 95 V 107 M 108 104 L 124 97 M 132 95 V 107 M 136 95 V 107" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 113 V 125 M 114 113 V 125 M 118 113 V 125 M 122 113 V 125 M 108 122 L 124 115" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="355" y="70" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">24</text>
          <text x="355" y="88" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">3</text>
          <text x="355" y="106" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">7</text>
          <text x="355" y="124" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">5</text>
          <line x1="12" y1="128" x2="388" y2="128" stroke="#CBD5E1"/>
          <text x="200" y="141" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">Total: 24 + 3 + 7 + 5 = 39 vehicles</text>
          <text x="20" y="160" fill="#64748B" font-size="10.5">Number of vehicles</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="60" y1="264" x2="380" y2="264"/>
            <line x1="60" y1="240" x2="380" y2="240"/>
            <line x1="60" y1="216" x2="380" y2="216"/>
            <line x1="60" y1="192" x2="380" y2="192"/>
            <line x1="60" y1="168" x2="380" y2="168"/>
          </g>
          <g text-anchor="end" fill="#64748B" font-size="10.5">
            <text x="54" y="292">0</text>
            <text x="54" y="268">5</text>
            <text x="54" y="244">10</text>
            <text x="54" y="220">15</text>
            <text x="54" y="196">20</text>
            <text x="54" y="172">25</text>
          </g>
          <rect x="80" y="172.8" width="48" height="115.2" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="155" y="273.6" width="48" height="14.4" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <rect x="230" y="254.4" width="48" height="33.6" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="305" y="264" width="48" height="24" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <line x1="60" y1="288" x2="380" y2="288" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="60" y1="164" x2="60" y2="288" stroke="#0F172A" stroke-width="1.5"/>
          <g text-anchor="middle" fill="#0F172A" font-size="11">
            <text x="104" y="304">Cars (24)</text>
            <text x="179" y="304">Buses (3)</text>
            <text x="254" y="304">Bikes (7)</text>
            <text x="329" y="304">Lorries (5)</text>
          </g>
        </svg>
        """;
}
