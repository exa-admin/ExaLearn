namespace ExaLearn.Web.Data.Curriculum;

public static class HumanitiesAndComputingCurriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== GEOGRAPHY (YEARS 3 TO 11) ====================
        new("GEOG", 3, "Y3-G1", "UK Geography, Compass Points & OS Maps", 1,
        [
            new("1.1", "The Four Countries of the UK and the 8-Point Compass", "UK NC Y3-G1",
                "Imagine flying over the UK in a hot air balloon. Below you are four countries: England, Scotland, Wales and Northern Ireland. Each country has a capital city. A capital city is the most important city, where the country's leaders meet. To find your way, you can use a compass. It has 8 points, so you can say exactly which way to go.",
                LessonModels.Model("y3-uk-compass", Year3HumanitiesDiagrams.UkCountriesCompass, new { start = "map" }), "Try it: tap each country to see its name and capital city. Then press Compass treasure hunt and walk the explorer to the treasure. Press Give me one to try for a new task.",
                "The 8 points of the compass", "N · NE · E · SE · S · SW · W · NW", "North is at the top of most maps. The in-between points join two names, with north or south first. Great Britain is England, Scotland and Wales. Add Northern Ireland and you have the UK.",
                "Which compass point is halfway between south and west?",
                [new("Step 1 · Find the two points", "South points down the map and west points to the left. Find both on the compass."), new("Step 2 · Look between them", "Halfway between them is a point that goes down and to the left."), new("Step 3 · Name it", "Say north or south first, then east or west. So it is south-west, written SW.")],
                "Watch out: always say north or south first. It is north-east (NE), never east-north.",
                [
                    new("What is the capital city of Scotland?", ["Edinburgh", "Glasgow", "Cardiff", "Belfast"], 0, "Edinburgh is the capital of Scotland. Glasgow is Scotland's biggest city, but it is not the capital."),
                    new("What is the capital city of Wales?", ["Cardiff", "Swansea", "London", "Belfast"], 0, "Cardiff is the capital of Wales. Swansea is a big Welsh city too, but it is not the capital."),
                    new("Which country of the UK is on the island of Ireland?", ["Northern Ireland", "Wales", "Scotland", "England"], 0, "Northern Ireland is across the sea, on the island of Ireland. The other three countries are on Great Britain."),
                    new("Which direction is opposite north-east?", ["South-west", "North-west", "South-east", "West"], 0, "Turn all the way round. North becomes south and east becomes west, so the answer is south-west."),
                    new("Which countries make up Great Britain?", ["England, Scotland and Wales", "England, Scotland, Wales and Northern Ireland", "England and Wales only", "England and France"], 0, "Great Britain is the big island with England, Scotland and Wales on it. Add Northern Ireland and you have the UK."),
                    new("Which ocean is to the west of the UK?", ["The Atlantic Ocean", "The North Sea", "The Pacific Ocean", "The Indian Ocean"], 0, "The Atlantic Ocean is to the west of the UK. The North Sea is to the east, and it is a sea, not an ocean.")
                ]),
            new("1.2", "The Water Cycle and UK Weather", "UK NC Y3-G2",
                "Where does a puddle go on a sunny day? The Sun warms the water, and it turns into a gas called water vapour. The vapour rises into the sky, cools down and makes clouds. Then the water falls as rain and runs back to the sea. The same water goes round and round, so we call it the water cycle. Winds from the sea bring lots of this water to the UK as rain.",
                LessonModels.Model("y3-water-cycle", Year3HumanitiesDiagrams.WaterCycleSimple, new { full = 3 }), "Try it: press Turn up the Sun, then Cool the air to grow a cloud. When the cloud is full, press Make it rain. Then press Give me one to try and tap the word for the question mark.",
                "The four steps of the water cycle", "Evaporation → Condensation → Precipitation → Collection", "Evaporation: warm water rises as vapour. Condensation: the vapour cools into tiny drops that make clouds. Precipitation: rain, snow, sleet or hail falls. Collection: the water gathers in rivers and seas.",
                "Follow one drop of sea water all the way round the water cycle.",
                [new("Step 1 · Evaporation", "The Sun warms the sea. The drop turns into water vapour and floats up with the warm air."), new("Step 2 · Condensation", "High in the sky the air is cold. The vapour cools and turns back into a tiny drop. Lots of drops make a cloud."), new("Step 3 · Precipitation", "The tiny drops join up and get heavy. They are too heavy to float, so they fall as rain on the hills."), new("Step 4 · Collection", "The rain runs into streams and rivers. The rivers carry it back to the sea, and the cycle starts again.")],
                "Watch out: you cannot see water vapour, so a cloud is not vapour. A cloud is made of millions of tiny drops of water.",
                [
                    new("A puddle on the playground dries up on a sunny day. Which word names this?", ["Evaporation", "Condensation", "Precipitation", "Collection"], 0, "The Sun warms the puddle. The water turns into vapour and goes up into the air. That is evaporation."),
                    new("Which step of the water cycle makes clouds?", ["Condensation", "Evaporation", "Precipitation", "Collection"], 0, "Vapour cools high in the sky and turns into tiny drops. The drops make a cloud. That is condensation."),
                    new("Rain, snow, sleet and hail are all kinds of:", ["Precipitation", "Evaporation", "Condensation", "Collection"], 0, "Any water that falls from a cloud is called precipitation."),
                    new("What warms the sea so that its water evaporates?", ["The Sun", "The Moon", "The clouds", "The fish"], 0, "Heat from the Sun warms the water. Warm water evaporates into vapour."),
                    new("You take a cold can of drink out of the fridge. Drops of water soon appear on the outside. Which word names this?", ["Condensation", "Evaporation", "Precipitation", "Collection"], 0, "Water vapour in the air touches the cold can. It cools and turns into drops, just like in a cloud."),
                    new("Why does the UK get lots of rain?", ["Wind often brings damp air in from the Atlantic Ocean", "The UK is the hottest country in the world", "Rain comes from the Moon", "The sea around the UK is frozen"], 0, "Wind often blows in from the Atlantic Ocean. It brings damp air, which makes clouds and rain.")
                ])
        ]),
        new("GEOG", 4, "Y4-G1", "4-Figure Grid References, Latitude & Rivers", 1,
        [
            new("1.1", "4-Figure OS Map Grid References & Equator/Tropics", "UK NC Y4-G1",
                "Ordnance Survey (OS) maps locate squares using 4-figure grid references: read Eastings (along the bottom) FIRST, then Northings (up the side) — 'along the corridor and up the stairs'.",
                DiagramLibrary.LinearGraph, "Read Eastings horizontally first, then Northings vertically, to pinpoint the bottom-left corner of a square.",
                "OS Grid Rule", "Eastings (Horizontal) FIRST → Northings (Vertical) SECOND", "The Equator (0° latitude) splits Earth into Northern and Southern Hemispheres.",
                "A church sits in the grid square whose bottom-left corner is Easting 24, Northing 58. Write its 4-figure reference.",
                [new("Step 1 · Easting", "24"), new("Step 2 · Northing", "58"), new("Step 3 · Combine", "2458")],
                "Always read the BOTTOM-LEFT corner of the target grid square, never the top-right!",
                [
                    new("Which coordinate do you read FIRST in an OS grid reference?", ["Easting (horizontal bottom axis)", "Northing (vertical side axis)", "Contour height", "Scale bar"], 0, "Along the corridor (Easting), then up the stairs (Northing)."),
                    new("What is the 0° line of latitude dividing Earth into North and South?", ["The Equator", "Prime Meridian", "Tropic of Cancer", "Arctic Circle"], 0, "The Equator sits at 0° latitude."),
                    new("What do closely packed brown CONTOUR LINES on an OS map show?", ["A very steep slope", "Flat farmland", "A wide river", "A motorway"], 0, "Closer contours mean elevation rises rapidly over a short horizontal distance."),
                    new("The Prime Meridian (0° longitude) runs through which London borough?", ["Greenwich", "Westminster", "Camden", "Croydon"], 0, "Greenwich Royal Observatory defines 0° longitude (GMT).")
                ])
        ]),
        new("GEOG", 5, "Y5-G1", "Volcanoes, Earthquakes & Climate Biomes", 1,
        [
            new("1.1", "Earth’s Layers, Volcanoes & Global Biomes", "UK NC Y5-G1",
                "Earth consists of four layers: thin Crust, semi-molten Mantle, liquid Outer Core, and solid iron Inner Core. Biomes (Tropical Rainforest, Desert, Tundra, Temperate Deciduous Forest) are large ecosystems shaped mainly by latitude, rainfall, and temperature.",
                DiagramLibrary.TectonicPlates, "Plate collisions and rising magma build volcanoes along Earth's crust.",
                "Earth Layers", "Crust → Mantle → Outer Core (liquid) → Inner Core (solid)", "Tropical rainforests lie near the Equator (hot + high daily convectional rainfall).",
                "Why are deserts often found around 30° North and South of the Equator?",
                [new("Step 1 · Air sinks at 30°", "Dry sinking high-pressure air warms as it descends"), new("Step 2 · Low rainfall", "Few clouds form, creating arid desert biomes like the Sahara.")],
                "Magma is molten rock UNDERGROUND; once it erupts onto Earth's surface, it is called LAVA!",
                [
                    new("What is molten rock called while it is still UNDERGROUND?", ["Magma", "Lava", "Granite", "Basalt"], 0, "Magma underground; lava once erupted at the surface."),
                    new("Which biome has high year-round temperatures and heavy daily rainfall near the Equator?", ["Tropical Rainforest", "Tundra", "Taiga", "Hot Desert"], 0, "Equatorial low pressure drives constant heat and rain."),
                    new("Which is the thickest layer of the Earth?", ["The Mantle", "The Crust", "The Atmosphere", "The Ocean"], 0, "The mantle accounts for roughly 84% of Earth's volume."),
                    new("Which biome describes the natural climate of the UK?", ["Temperate Deciduous Forest", "Tundra", "Savannah", "Tropical Rainforest"], 0, "Mild winters, cool summers, and moderate year-round rain.")
                ])
        ]),
        new("GEOG", 6, "Y6-G1", "6-Figure Grid References, Trade & Sustainability", 1,
        [
            new("1.1", "6-Figure Grid References & Global Trade Interdependence", "UK NC Y6-G1",
                "6-figure grid references divide each OS map square into tenths (0–9) horizontally and vertically to pinpoint exact features within 100 metres. Global trade connects raw-material producers, manufacturers, and consumers across continents.",
                DiagramLibrary.LinearGraph, "Subdividing each square into tenths increases precision from 1 km down to 100 m.",
                "6-Figure Precision", "EEe NNn  (e.g. 245 583 = halfway across square 24, 3/10 up square 58)", "Fairtrade guarantees minimum prices and safer working conditions for farmers in developing countries.",
                "A train station sits halfway across Easting 31 and 7/10 up Northing 42. Write its 6-figure grid reference.",
                [new("Step 1 · Easting + tenth", "315"), new("Step 2 · Northing + tenth", "427"), new("Step 3 · Combine", "315427")],
                "Never put a decimal point inside a 6-figure grid reference (write 315427, not 31.5, 42.7).",
                [
                    new("How accurately does a 6-figure OS grid reference locate a feature?", ["Within 100 m × 100 m", "Within 10 km", "Within 1 mm", "Within 100 km"], 0, "Tenths of a 1 km square equal 100 m precision."),
                    new("Goods sold TO other countries are called:", ["Exports", "Imports", "Tariffs", "Subsidies"], 0, "Exports exit the country; imports come in."),
                    new("Which energy source is RENEWABLE?", ["Offshore wind", "Coal", "Natural gas", "Crude oil"], 0, "Wind replenishes naturally without burning finite fossil fuels."),
                    new("What does 'Fairtrade' certification aim to achieve?", ["Fairer wages and sustainable farming conditions for growers", "Zero transport costs", "Banning all imports", "Only selling UK-grown crops"], 0, "Fairtrade guarantees fair minimum prices and community investment.")
                ])
        ]),
        new("GEOG", 7, "Y7-G1", "Rivers, Flooding & Hydrographs (KS3)", 1,
        [
            new("1.1", "River Meanders, Erosion & Oxbow Lake Formation", "UK NC KS3-G1",
                "In the middle/lower course, fastest flow (thalweg) swings to the outside bend, undercutting the bank via hydraulic action and abrasion to form a river cliff. Slower flow on the inside bend deposits sediment to build a slip-off slope.",
                DiagramLibrary.RiverMeander, "Asymmetrical river meander cross-section showing outer erosion and inner deposition.",
                "Meander Processes", "Outer Bend = Fast = Erosion (River Cliff) | Inner Bend = Slow = Deposition (Slip-Off Slope)", "Over time, neck erosion narrows the loop until a flood cuts straight through, creating an oxbow lake.",
                "Explain the four processes of river erosion: hydraulic action, abrasion, attrition, and solution.",
                [new("Hydraulic Action", "Force of fast water compressing air into bank cracks"), new("Abrasion", "Rocks scraped along bed/banks like sandpaper"), new("Attrition & Solution", "Pebbles smashing together smoother; soluble rock dissolving chemically.")],
                "Attrition wears down the ROCKS themselves — NOT the river banks!",
                [
                    new("Where is the fastest water flow (thalweg) in a meander bend?", ["On the outside bend near the river cliff", "On the inside bend", "Evenly across the floodplain", "On the slip-off slope"], 0, "Centrifugal flow concentrates velocity along the outer bend."),
                    new("Which erosion process acts like 'sandpaper' scraping rocks against the river bed?", ["Abrasion", "Attrition", "Solution", "Suspension"], 0, "Abrasion scours the channel using transported sediment."),
                    new("What cuts through a narrow meander neck to form an oxbow lake?", ["A high-energy flood event", "Freezing ice", "Earthquakes", "Wind deposition"], 0, "During floods, water takes the shortest straight path across the neck."),
                    new("Which factor INCREASES flood risk in a UK drainage basin?", ["Urbanisation (impermeable tarmac/concrete)", "Afforestation (planting trees)", "Permeable chalk rock", "Gentle slopes"], 0, "Impermeable urban surfaces accelerate surface runoff into rivers.")
                ])
        ]),
        new("GEOG", 8, "Y8-G1", "Coasts, Longshore Drift & Urbanisation (KS3)", 1,
        [
            new("1.1", "Coastal Landforms: Caves, Arches, Stacks & Longshore Drift", "UK NC KS3-G2",
                "Headlands erode sequentially: Crack → Cave → Arch → Stack → Stump (e.g. Old Harry Rocks, Dorset). Prevailing winds drive waves up the beach at an angle (swash) while gravity pulls backwash straight down at 90°, transporting sand along the coast via Longshore Drift.",
                DiagramLibrary.RiverMeander, "Wave energy shapes erosional headlands and depositional spits along UK coastlines.",
                "Headland Sequence", "Crack → Cave → Arch → Stack → Stump", "Swash moves AT THE ANGLE of prevailing wind; Backwash ALWAYS returns straight downslope at 90° (gravity)!",
                "Explain how a coastal spit forms where the coastline suddenly changes direction.",
                [new("Step 1 · Longshore drift", "Zig-zag swash/backwash transports sand along the shore"), new("Step 2 · Sheltered estuary", "Waves lose energy and deposit sand extending out into calm water, with a hooked end from secondary winds.")],
                "Groynes trap sand to protect one beach — but can starve beaches further down-drift, worsening erosion there!",
                [
                    new("What is the correct sequence of headland erosion?", ["Crack → Cave → Arch → Stack → Stump", "Stack → Arch → Cave → Stump", "Spit → Bar → Lagoon → Cliff", "Cave → Stump → Arch → Crack"], 0, "Hydraulic action and abrasion enlarge cracks sequentially until the arch roof collapses."),
                    new("At what angle does BACKWASH return down a beach?", ["90° (straight down the slope due to gravity)", "At 45° sideways", "Parallel to the beach", "Upwards"], 0, "Gravity pulls backwash directly downslope at right angles to the shoreline."),
                    new("Which coastal defence is an example of SOFT engineering?", ["Beach nourishment / sand dune regeneration", "Concrete sea wall", "Rock armour rip-rap", "Steel groynes"], 0, "Soft engineering works with natural coastal processes rather than rigid concrete barriers."),
                    new("What pushes people from rural areas into growing megacities (Push Factor)?", ["Lack of jobs, poor healthcare, or drought in rural areas", "Better universities in the city", "Higher urban wages", "Modern city transport"], 0, "Push factors drive people AWAY from their origin; pull factors attract them to cities.")
                ])
        ]),
        new("GEOG", 9, "Y9-G1", "Development Indicators, Tectonics & Climate Change", 1,
        [
            new("1.1", "Development Indicators (HDI) & the Enhanced Greenhouse Effect", "UK NC KS3-G3",
                "Human Development Index (HDI, 0 to 1) combines Life Expectancy, Education (years of schooling), and GNI per capita — far more reliable than GDP alone. Burning fossil fuels emits CO₂ and methane that trap outgoing infrared radiation, warming Earth's atmosphere.",
                DiagramLibrary.TectonicPlates, "Global physical systems and human industrial activity interact closely.",
                "HDI Components", "HDI (0–1) = Life Expectancy + Education + GNI per Capita", "Distinguish MITIGATION (cutting emissions) from ADAPTATION (adjusting to climate impacts, e.g. flood barriers).",
                "Why is HDI a better measure of quality of life than GNI per capita alone?",
                [new("Step 1 · GNI limitation", "Average income hides extreme inequality and ignores public health/schooling"), new("Step 2 · HDI strength", "HDI incorporates both social (health, education) and economic data.")],
                "The greenhouse effect is NATURAL and keeps Earth habitable; human emissions cause the ENHANCED greenhouse effect!",
                [
                    new("Which three metrics combine to calculate the Human Development Index (HDI)?", ["Life expectancy, education, and GNI per capita", "Population, land area, and rainfall", "Exports, oil reserves, and military size", "Temperature, elevation, and coastline"], 0, "HDI blends health, education, and income into a 0–1 score."),
                    new("Building taller Thames flood barriers to cope with rising sea levels is:", ["Adaptation", "Mitigation", "Subduction", "Deforestation"], 0, "Adaptation prepares communities to live with climate change; mitigation cuts greenhouse gases."),
                    new("Switching coal power stations to offshore wind turbines is:", ["Mitigation", "Adaptation", "Urbanisation", "Attrition"], 0, "Mitigation reduces greenhouse gas emissions at the source."),
                    new("How do greenhouse gases warm Earth's atmosphere?", ["They let short-wave sunlight in but trap outgoing long-wave infrared heat", "They create sunlight", "They block all sunlight from reaching Earth", "They cool the oceans"], 0, "CO₂ and CH₄ absorb outgoing long-wave terrestrial radiation.")
                ])
        ]),
        new("GEOG", 10, "Y10-G1", "GCSE Tectonic Hazards & Atmospheric Circulation", 1,
        [
            new("1.1", "Destructive, Constructive & Conservative Plate Margins", "GCSE Geog 3.1.1",
                "At Destructive margins, denser oceanic crust subducts under continental crust (explosive composite volcanoes & deep earthquakes). At Constructive margins, plates diverge so magma rises (gentle shield volcanoes). At Conservative margins, plates slide past horizontally (earthquakes ONLY, no volcanoes).",
                DiagramLibrary.TectonicPlates, "Subduction of dense oceanic crust generates partial melting and explosive composite volcanoes.",
                "Plate Margin Rules", "Destructive = Subduction + Composite | Constructive = Diverge + Shield | Conservative = Quakes ONLY", "ALWAYS state WHY oceanic crust sinks: it is thinner and DENSER than continental crust!",
                "Compare primary effects vs secondary effects of an earthquake in a LIC vs HIC.",
                [new("Primary Effects", "Immediate damage caused directly by ground shaking (collapsed buildings, ruptured pipes)"), new("Secondary Effects", "Knock-on impacts hours/days later (fires, homelessness, disease, economic loss).")],
                "NEVER write that volcanoes erupt at conservative plate boundaries (like San Andreas) — NO magma rises there!",
                [
                    new("Why does oceanic crust subduct beneath continental crust at a destructive margin?", ["Oceanic crust is denser", "Oceanic crust is older and lighter", "Continental crust melts first", "Ocean waves push it down"], 0, "Basaltic oceanic crust has higher density than granitic continental crust."),
                    new("Which plate margin produces earthquakes ONLY and NO volcanoes?", ["Conservative margin", "Destructive margin", "Constructive margin", "Hotspot"], 0, "Plates grind horizontally past each other without creating or subducting crust."),
                    new("Why do HICs usually suffer fewer earthquake deaths than LICs of equal magnitude?", ["Strict earthquake-resistant building codes and rapid emergency services", "HICs never have earthquakes", "LICs have weaker gravity", "HICs have no cities on faults"], 0, "Seismic building standards, planning, and funded rescue teams drastically lower fatalities."),
                    new("Which volcano type has gentle slopes and runny basaltic lava at constructive margins?", ["Shield volcano", "Composite stratovolcano", "Caldera ash cone", "Subduction dome"], 0, "Low-viscosity basalt lava flows far before cooling, creating wide gentle shields.")
                ])
        ]),
        new("GEOG", 11, "Y11-G1", "GCSE Resource Management, UK Economy & Fieldwork", 1,
        [
            new("1.1", "Post-Industrial UK Economy, North-South Divide & Fieldwork Evaluation", "GCSE Geog Paper 2/3",
                "The UK has shifted from primary/secondary manufacturing to a post-industrial tertiary (services) and quaternary (science/tech/R&D) economy. GCSE fieldwork evaluates data reliability, sample size, random vs systematic sampling, and limitations.",
                DiagramLibrary.StatsChart, "Evaluating data collection bias and sample size is essential for GCSE Paper 3.",
                "UK Economic Sectors", "Primary (Raw) → Secondary (Factory) → Tertiary (Services) → Quaternary (Tech/R&D)", "In GCSE 9-mark 'To what extent' questions, present BOTH sides and finish with a decisive justified conclusion!",
                "Explain one strategy reducing the UK's North-South economic divide.",
                [new("Step 1 · Strategy", "Enterprise Zones and transport investment (e.g. Northern Powerhouse / rail links)"), new("Step 2 · Multiplier effect", "Lower business taxes and faster links attract tech firms, creating skilled jobs and local tax revenue.")],
                "Never describe fieldwork results without evaluating HOW anomalies or small sample sizes affect reliability!",
                [
                    new("Software engineering, AI research, and pharmaceuticals belong to which economic sector?", ["Quaternary sector", "Primary sector", "Secondary sector", "Informal sector"], 0, "Quaternary industries focus on knowledge, high-tech R&D, and information."),
                    new("Sampling river width every 2 metres systematically along a transect is:", ["Systematic sampling", "Random sampling", "Stratified sampling", "Opportunistic guessing"], 0, "Regular fixed intervals define systematic sampling."),
                    new("What is the UK's main source of renewable electricity growth in the last decade?", ["Offshore wind farms", "Coal stations", "Geothermal geysers", "Tidal dams only"], 0, "Shallow North Sea shelves and strong winds made UK a world leader in offshore wind."),
                    new("In a GCSE 9-mark 'Evaluate' question, what secures Level 3 (7–9 marks)?", ["Balanced argument with named case-study facts + clear justified judgement", "One-sided list without examples", "Repeating the question", "Only drawing a map"], 0, "Case-study precision plus reasoned judgement unlock top bands.")
                ])
        ]),

        // ==================== HISTORY (YEARS 3 TO 11) ====================
        new("HIST", 3, "Y3-H1", "Stone Age to Iron Age & Roman Britain", 1,
        [
            new("1.1", "From the Stone Age to the Romans in Britain", "UK NC Y3-H1",
                "Imagine making all your tools from stone! For thousands of years, people in Britain did just that. This long time is called the Stone Age. Then people learned to make metal: first bronze, and later stronger iron. Last of all, the Romans came and built roads and towns. Stone Age people did not write. We learn about them from things they left behind, like tools, pots and bones.",
                LessonModels.Model("y3-history-timeline", Year3HumanitiesDiagrams.StoneAgeToRomansTimeline, new { start = "order" }), "Try it: tap the cards to build the timeline, oldest first. Read what was new in each time. Then press Match the clue, read the clue and tap the right time.",
                "The order of the times", "Stone Age → Bronze Age → Iron Age → Romans", "Each of the three ages is named after what people made their tools from. The Romans invaded Britain in AD 43, about 2,000 years ago. They stayed for almost 400 years.",
                "Put these in order, oldest first: an iron sword, a Roman road, a flint axe and a bronze axe.",
                [new("Step 1 · Find the stone tool", "Flint is a kind of stone. Stone tools came first, before anyone made metal. So the flint axe is the oldest."), new("Step 2 · Then bronze", "Bronze was the first metal that lots of people in Britain used for tools. It is copper mixed with tin. So the bronze axe comes next."), new("Step 3 · Then iron", "Iron is harder than bronze, and people learned to make it later. So the iron sword is third."), new("Step 4 · The Romans last", "The Romans arrived in AD 43, after the Iron Age. So the Roman road is the newest.")],
                "Watch out: the Romans did not come first. They arrived after the Stone Age, the Bronze Age and the Iron Age.",
                [
                    new("Which of these times came first?", ["The Stone Age", "The Bronze Age", "The Iron Age", "The Romans"], 0, "The Stone Age came first. People used stone tools for a very long time before anyone made metal."),
                    new("In the Stone Age, people began to farm. What did farming change?", ["People could stay in one place and build villages", "People could drive cars", "People began to speak Latin", "People built straight roads"], 0, "Before farming, people moved around to hunt and find food. Growing crops meant they could settle down in one place."),
                    new("Bronze is made by mixing which two metals?", ["Copper and tin", "Iron and gold", "Silver and iron", "Gold and tin"], 0, "Bronze is copper mixed with tin. It was the first metal that lots of people in Britain used for tools."),
                    new("Which people invaded Britain in AD 43 and built long, straight roads?", ["The Romans", "The Vikings", "The Stone Age hunters", "The Normans"], 0, "The Romans invaded in AD 43. The Vikings and the Normans came hundreds of years later."),
                    new("Who led a big rebellion against the Romans in Britain?", ["Boudica", "Queen Victoria", "Henry VIII", "Julius Caesar"], 0, "Boudica was queen of the Iceni tribe. She led a huge fight against Roman rule."),
                    new("Why do we learn about the Stone Age from objects, not books?", ["Stone Age people did not write things down", "All their books were lost at sea", "They only wrote in Latin", "Their books are kept secret"], 0, "Nobody in Britain wrote in the Stone Age. So we study the tools, pots and bones they left behind.")
                ])
        ]),
        new("HIST", 4, "Y4-H1", "Anglo-Saxons, Vikings & Ancient Civilisations", 1,
        [
            new("1.1", "Anglo-Saxon Kingdoms, Vikings & King Alfred the Great", "UK NC Y4-H1",
                "After Rome withdrew in AD 410, Angles, Saxons, and Jutes settled Britain into kingdoms (Wessex, Mercia, Northumbria). From AD 793 (Lindisfarne), Vikings raided and settled the Danelaw until Alfred the Great defended Wessex and laid foundations for a united England.",
                DiagramLibrary.HistorySourceMatrix, "Primary sources like the Anglo-Saxon Chronicle were written by monks — check for bias!",
                "Key Turning Point", "AD 793 Lindisfarne Raid → Danelaw → Alfred defends Wessex", "Vikings were NOT only raiders — they were skilled traders, navigators, craftspeople, and farmers!",
                "Why are monk chronicles sometimes biased when describing the Vikings?",
                [new("Step 1 · Provenance", "Monasteries like Lindisfarne were the very targets raided by Vikings"), new("Step 2 · Impact on tone", "Monks portrayed Vikings purely as ruthless invaders, ignoring Viking trade and craft.")],
                "Vikings did NOT wear horned helmets in battle — that is a 19th-century myth!",
                [
                    new("Which monastery suffered the famous Viking raid in AD 793?", ["Lindisfarne", "Westminster Abbey", "Canterbury", "Stonehenge"], 0, "The AD 793 raid on Lindisfarne shocked Christian Europe."),
                    new("What was the area of northern and eastern England ruled under Viking law called?", ["The Danelaw", "Wessex", "Hadrian's Wall", "Mercia"], 0, "Treaty of Wedmore recognised Viking Danelaw alongside Alfred's Wessex."),
                    new("What archaeological burial ship in Suffolk revealed rich Anglo-Saxon craftsmanship?", ["Sutton Hoo", "Pompeii", "Skara Brae", "Tutankhamun's tomb"], 0, "Sutton Hoo yielded the iconic Anglo-Saxon helmet and gold treasures."),
                    new("Why did Alfred earn the title 'the Great'?", ["He defended Wessex, built fortified burhs, and promoted education and English law", "He conquered Rome", "He discovered America", "He built the Tower of London"], 0, "Alfred strengthened defence, literacy, and legal unity.")
                ])
        ]),
        new("HIST", 5, "Y5-H1", "Tudors, Reformation & Ancient Greece", 1,
        [
            new("1.1", "Henry VIII, the English Reformation & Elizabeth I", "UK NC Y5-H1",
                "Seeking a male heir and annulment from Catherine of Aragon, Henry VIII broke from the Catholic Pope in 1534 (Act of Supremacy), creating the Church of England and dissolving monasteries. Elizabeth I later secured England's Religious Settlement and defeated the Spanish Armada (1588).",
                DiagramLibrary.HistorySourceMatrix, "Analyse Tudor portraits as royal propaganda projecting strength and legitimacy.",
                "Tudor Monarchs", "Henry VII → Henry VIII → Edward VI → Mary I → Elizabeth I", "Elizabeth's 1559 Religious Settlement sought a 'Middle Way' between Catholics and Protestants.",
                "Give two reasons Henry VIII dissolved England's monasteries (1536–1540).",
                [new("Reason 1 · Wealth", "Seizing monastic land and gold filled the royal treasury"), new("Reason 2 · Power", "Removed loyal Catholic strongholds answering to the Pope instead of the King.")],
                "Do not think Henry VIII became a strict Protestant in beliefs — he kept many Catholic practices while replacing the Pope as Supreme Head!",
                [
                    new("What did the 1534 Act of Supremacy declare?", ["Henry VIII was Supreme Head of the Church of England", "England joined Spain", "Monasteries were protected", "Parliament was abolished"], 0, "It severed English religious authority from the Pope in Rome."),
                    new("In which year did the English fleet defeat the Spanish Armada?", ["1588", "1066", "1666", "1945"], 0, "Fireships, agile English ships, and storms scattered the 1588 Armada."),
                    new("Which Tudor monarch earned the nickname 'Bloody Mary' for restoring Catholicism harshly?", ["Mary I", "Elizabeth I", "Anne Boleyn", "Jane Grey"], 0, "Mary I burned nearly 300 Protestants during her 5-year reign."),
                    new("What political system originated in Ancient Athens?", ["Democracy (rule by citizens)", "Feudalism", "Absolute monarchy", "Communism"], 0, "Athenian citizens voted directly in the Assembly (though women & enslaved people were excluded).")
                ])
        ]),
        new("HIST", 6, "Y6-H1", "World War II & Britain Since 1945", 1,
        [
            new("1.1", "The Home Front: Evacuation, Rationing & The Blitz (1939–1945)", "UK NC Y6-H1",
                "During World War II, Britain mobilised the entire Home Front: over 1.5 million children were evacuated from cities to rural safety, rationing shared scarce food fairly as German U-boats targeted convoys, and radar + Spitfire/Hurricane pilots won the 1940 Battle of Britain.",
                DiagramLibrary.HistorySourceMatrix, "Evaluate wartime posters carefully — government propaganda aimed to boost morale.",
                "WWII Key Milestones", "1939 Outbreak → 1940 Battle of Britain & Blitz → 1944 D-Day → 1945 VE Day", "After WWII, the 1948 Welfare State founded the NHS and invited Windrush generation workers to rebuild Britain.",
                "Why was food rationing introduced in Britain in January 1940?",
                [new("Step 1 · Supply threat", "Britain imported most food by sea, and German U-boats sank merchant ships"), new("Step 2 · Fairness", "Ration books ensured rich and poor received essential nutrition fairly.")],
                "Evacuation was voluntary, and many children returned home during the quiet 'Phoney War' before the Blitz began!",
                [
                    new("Why were children evacuated from London and industrial cities in 1939?", ["To protect them from German Luftwaffe bombing raids", "For summer holidays", "Because schools closed permanently", "To join the army"], 0, "Rural countryside areas were far safer from air raids."),
                    new("Which crucial 1940 air campaign stopped a German invasion of Britain?", ["The Battle of Britain", "Battle of Hastings", "Battle of Waterloo", "Battle of the Somme"], 0, "RAF Fighter Command denied Germany air superiority over the Channel."),
                    new("What vital UK institution was founded in 1948 to provide free healthcare for all?", ["The National Health Service (NHS)", "The Magna Carta", "The League of Nations", "The Bank of England"], 0, "Aneurin Bevan launched the NHS on 5 July 1948."),
                    new("What was the 'Dig for Victory' campaign?", ["Encouraging citizens to grow vegetables in gardens and parks to boost food supply", "Digging tunnels to France", "Mining for gold", "Building castles"], 0, "Home-grown produce reduced dependence on vulnerable Atlantic shipping.")
                ])
        ]),
        new("HIST", 7, "Y7-H1", "1066 Norman Conquest, Feudal System & Magna Carta", 1,
        [
            new("1.1", "The Battle of Hastings (1066) & Norman Control of England", "UK NC KS3-H1",
                "Following Edward the Confessor's death in 1066, Harold Godwinson beat Harald Hardrada at Stamford Bridge but marched south exhausted and fell to William of Normandy's disciplined cavalry and feigned retreats at Hastings. William secured control via Motte-and-Bailey castles, the Feudal System, and the 1086 Domesday Book.",
                DiagramLibrary.HistorySourceMatrix, "Weighing multiple causal factors (leadership, tactics, luck) earns top KS3 essay marks.",
                "Norman Control Pillars", "Castles (Force) · Feudal System (Land Loyalty) · Domesday Book (Taxation)", "In 1215, rebellious barons forced King John to seal Magna Carta — establishing that even the King is NOT above the law!",
                "Explain two reasons William of Normandy won the Battle of Hastings.",
                [new("Factor 1 · Tactics & Leadership", "William used disciplined archers, cavalry, and the feigned-retreat tactic to break the Saxon shield wall"), new("Factor 2 · Saxon Exhaustion", "Harold's army had marched 250 miles south immediately after fighting Vikings at Stamford Bridge.")],
                "Avoid saying William won ONLY because Harold was shot in the eye — combine military tactics, exhaustion, and preparation!",
                [
                    new("What tactic lured Anglo-Saxon soldiers down from Senlac Hill, breaking their shield wall?", ["The Norman feigned (fake) retreat", "Catapults", "Gunpowder cannons", "Naval blockade"], 0, "Thinking William was fleeing, Saxons chased downhill and were surrounded by cavalry."),
                    new("What was the purpose of the 1086 Domesday Book?", ["To survey land ownership and wealth across England for accurate taxation", "To record recipes", "To list Roman roads", "To write church hymns"], 0, "William could tax barons accurately and prevent hidden wealth."),
                    new("Why is the 1215 Magna Carta historically significant?", ["It limited royal power and established rule of law and fair trial principles", "It ended World War I", "It crowned William I", "It abolished Parliament"], 0, "Magna Carta laid early constitutional foundations against arbitrary royal rule."),
                    new("In the Feudal System, what did knights provide to barons in return for land?", ["Military service (typically 40 days a year) and loyalty", "Free crops only", "Naval ships", "Printed books"], 0, "Land flowed downward; military loyalty and labour flowed upward.")
                ])
        ]),
        new("HIST", 8, "Y8-H1", "Industrial Revolution, Empire & Transatlantic Slave Trade", 1,
        [
            new("1.1", "The Industrial Revolution: Factories, Urbanisation & Reform", "UK NC KS3-H2",
                "Between 1750 and 1900, Britain transformed from a rural farming nation into the world's first industrial powerhouse through coal, steam engines (James Watt), cotton mills, and railways — driving rapid urbanisation, harsh child labour, cholera epidemics, and eventually Factory & Public Health Acts.",
                DiagramLibrary.HistorySourceMatrix, "Cross-reference factory inspectors' reports with mill owners' accounts to weigh reliability.",
                "Industrial Drivers", "Coal + Steam Power + Railways + Empire Trade = Mass Urbanisation", "In 1854 Dr John Snow mapped the Broad Street pump in Soho, proving cholera spread via contaminated WATER, not 'bad air' (miasma)!",
                "Evaluate how useful a 1842 Parliamentary Factory Inspector's report is for studying child labour.",
                [new("Content Value", "First-hand testimonies detail 14-hour shifts, unsafe machinery, and physical strain"), new("Provenance Check", "Official government enquiry with broad access, though some mill owners coached children beforehand.")],
                "Never call a source 'useless because it is biased' — explain WHAT the bias reveals about the writer's goals!",
                [
                    new("What did Dr John Snow prove during the 1854 London cholera outbreak?", ["Cholera spread through contaminated drinking water, not bad air (miasma)", "Cholera came from factories' noise", "Handwashing caused cholera", "Only rural farms got cholera"], 0, "Mapping cases around the Broad Street pump proved waterborne transmission."),
                    new("Which 1833 law banned children under 9 from working in textile factories?", ["The 1833 Factory Act", "Magna Carta", "Act of Supremacy", "Reform Act of 1928"], 0, "Also introduced 2 hours of daily schooling and the first factory inspectors."),
                    new("Who led the parliamentary campaign to abolish the British slave trade (abolished 1807)?", ["William Wilberforce (alongside Black abolitionists like Olaudah Equiano)", "Oliver Cromwell", "King John", "Henry VIII"], 0, "Abolition resulted from enslaved resistance, public boycotts, Equiano's writings, and Wilberforce's bills."),
                    new("How did railways transform 19th-century Britain?", ["Slashed transport costs, united national markets, created Greenwich Mean Time", "Eliminated coal use", "Stopped city growth", "Ended postal services"], 0, "Railways accelerated trade, travel, fresh food delivery, and standardised time.")
                ])
        ]),
        new("HIST", 9, "Y9-H1", "World War I, Suffragettes & Rise of Dictatorships", 1,
        [
            new("1.1", "Causes of WWI (MAIN), Trench Warfare & Women’s Suffrage", "UK NC KS3-H3",
                "Long-term tensions in Europe — Militarism, Alliances (Triple Entente vs Triple Alliance), Imperialism, and Nationalism — ignited after Archduke Franz Ferdinand's assassination in June 1914. On the Western Front, machine guns and barbed wire produced stalemate trench warfare. Meanwhile, Suffragists (NUWSS) and Suffragettes (WSPU) plus women's wartime work led to the 1918 & 1928 Voting Acts.",
                DiagramLibrary.HistorySourceMatrix, "Link long-term structural causes (MAIN) with the short-term trigger (Sarajevo 1914).",
                "WWI Causes (MAIN)", "Militarism · Alliances · Imperialism · Nationalism (+ 1914 Sarajevo Trigger)", "Distinguish peaceful SUFFRAGISTS (Millicent Fawcett) from militant SUFFRAGETTES (Emmeline Pankhurst)!",
                "Explain how the Alliance System turned a regional Balkan crisis into a World War.",
                [new("Step 1 · Trigger", "Austria-Hungary declared war on Serbia after Sarajevo"), new("Step 2 · Chain reaction", "Russia mobilised for Serbia → Germany declared war on Russia & France (invading Belgium) → Britain entered to defend Belgian neutrality.")],
                "Do NOT say women won EQUAL voting rights in 1918 — 1918 gave votes to women over 30 with property; EQUAL franchise (age 21) arrived in 1928!",
                [
                    new("What does the 'M' in the MAIN causes of WWI stand for?", ["Militarism (arms race, e.g. Dreadnought battleships)", "Monarchy", "Migration", "Medicine"], 0, "Rival empires expanded armies and navies aggressively before 1914."),
                    new("What was the key tactical difference between Suffragists (NUWSS) and Suffragettes (WSPU)?", ["Suffragists used peaceful petitions/marches; Suffragettes used militant direct action", "Suffragettes opposed voting", "Suffragists only existed in America", "There was no difference"], 0, "WSPU's motto was 'Deeds not words'."),
                    new("In which year did British women finally achieve EQUAL voting rights with men (age 21)?", ["1928", "1918", "1903", "1945"], 0, "The Equal Franchise Act 1928 granted all women over 21 the vote."),
                    new("Why did the 1919 Treaty of Versailles cause deep resentment in Germany?", ["War Guilt Clause (Art. 231), £6.6bn reparations, military limits, and land loss", "Germany gained colonies", "It was signed in Berlin", "It gave Germany a larger navy"], 0, "Germans viewed Versailles as a humiliating 'Diktat', destabilising the Weimar Republic.")
                ])
        ]),
        new("HIST", 10, "Y10-H1", "GCSE History: Medicine Through Time & Weimar/Nazi Germany", 1,
        [
            new("1.1", "Medicine Through Time (1250–Present) & Weimar/Nazi Germany (1918–39)", "GCSE History Core",
                "In GCSE Medicine, track continuity vs change: Medieval Four Humours/Church control → Renaissance Vesalius & Harvey → Industrial Germ Theory (Pasteur 1861, Koch, Lister antiseptics) → Modern Penicillin (Fleming/Florey/Chain), DNA (1953), and NHS. In Germany, the 1929 Wall Street Crash shattered Weimar stability, enabling Hitler's rise via propaganda, SA terror, and the 1933 Enabling Act.",
                DiagramLibrary.HistorySourceMatrix, "GCSE 12-mark & 16-mark essays weigh multiple factors (Science, Government, War, Individuals) with a sustained judgement.",
                "GCSE Exam Technique", "Source Utility = Content + Provenance + Own Knowledge (COP)", "Never treat the Great Depression as the ONLY reason Hitler took power — combine economic crisis, Nazi propaganda, Weimar proportional representation flaws, and elite backroom deals!",
                "Why was Louis Pasteur's 1861 Germ Theory a major turning point in medicine?",
                [new("Before 1861", "Doctors believed miasma (bad air) or spontaneous generation caused disease"), new("Breakthrough", "Pasteur proved microorganisms caused decay; Koch linked specific bacteria to specific diseases (TB, cholera), enabling targeted vaccines and antiseptics.")],
                "Alexander Fleming DISCOVERED penicillin in 1928, but Florey & Chain mass-produced it with US WWII funding in the 1940s!",
                [
                    new("Who published Germ Theory in 1861, disproving Spontaneous Generation?", ["Louis Pasteur", "Galen", "Hippocrates", "William Harvey"], 0, "Pasteur's swan-neck flask experiment proved airborne microbes cause decay."),
                    new("Which 1933 law gave Hitler power to pass laws without the Reichstag, turning Germany into a dictatorship?", ["The Enabling Act (March 1933)", "Treaty of Versailles", "Magna Carta", "Dawes Plan"], 0, "Passed after the Reichstag Fire and arrest of Communist deputies."),
                    new("Who turned Fleming's 1928 penicillin discovery into a mass-produced life-saving antibiotic?", ["Howard Florey and Ernst Chain", "Edward Jenner", "John Snow", "Robert Koch"], 0, "Florey & Chain purified penicillin and scaled production during WWII."),
                    new("What economic crisis triggered Nazi Party vote share surging from 2.6% (1928) to 37% (July 1932)?", ["The 1929 Wall Street Crash / Great Depression", "The 1924 Dawes Plan", "The 1936 Olympics", "The 1914 Sarajevo crisis"], 0, "US loan recalls sent German unemployment soaring to 6 million.")
                ])
        ]),
        new("HIST", 11, "Y11-H1", "GCSE History: Cold War (1945–91) & Exam Evaluation Mastery", 1,
        [
            new("1.1", "Cold War Crises: Berlin, Cuba (1962) & Collapse of the USSR", "GCSE History Paper 2",
                "Ideological rivalry between capitalist USA and communist USSR shaped 1945–1991: Yalta/Potsdam conferences, Truman Doctrine & Marshall Plan, Berlin Blockade (1948), Berlin Wall (1961), Cuban Missile Crisis (1962 — closest to nuclear war), Détente (SALT I), and Gorbachev's Glasnost/Perestroika leading to the 1989 fall of the Berlin Wall.",
                DiagramLibrary.HistorySourceMatrix, "Explain narrative consequences cleanly: Event A → Triggered → Consequence B → Superpower Shift.",
                "Narrative Account Key", "Link chronological steps explicitly ('As a direct result…', 'This escalated tensions because…')", "In GCSE 'Explain the importance of X for Y' (8 marks), ALWAYS tie directly to the specific consequence asked!",
                "Explain two consequences of the 1962 Cuban Missile Crisis.",
                [new("Consequence 1 · Hotline & Treaties", "Direct Moscow–Washington Hotline installed and 1963 Limited Test Ban Treaty signed to reduce nuclear miscalculation"), new("Consequence 2 · Leadership shift", "Khrushchev appeared weak to Soviet hardliners and was ousted in 1964; Kennedy's reputation rose.")],
                "Do NOT write that the Berlin Wall was built in 1948 — 1948 was the Berlin BLOCKADE/Airlift; the WALL was built in August 1961!",
                [
                    new("Why did Khrushchev construct the Berlin Wall in August 1961?", ["To stop skilled East Germans fleeing west through West Berlin (the 'brain drain')", "To stop a US tank invasion in 1945", "To celebrate Détente", "To protect the Marshall Plan"], 0, "Over 2.7 million East Germans had defected west via Berlin by 1961."),
                    new("What were Gorbachev's two 1980s reform policies that accidentally accelerated Soviet collapse?", ["Perestroika (economic restructuring) and Glasnost (political openness)", "Truman Doctrine and Marshall Plan", "Containment and Domino Theory", "SALT and NATO"], 0, "Openness exposed economic stagnation and unleashed nationalist independence movements."),
                    new("What was the US policy of 'Containment' (Truman Doctrine, 1947)?", ["Stopping the spread of communism into new countries without invading existing Soviet territory", "Invading Moscow immediately", "Leaving Europe completely", "Joining the Warsaw Pact"], 0, "Marshall Aid rebuilt Western European economies so communism wouldn't gain support."),
                    new("Which 1962 crisis brought the USA and USSR closest to nuclear war?", ["The Cuban Missile Crisis", "The Prague Spring", "The Helsinki Accords", "The Berlin Airlift"], 0, "Soviet nuclear missiles in Cuba triggered Kennedy's 13-day naval quarantine.")
                ])
        ]),

        // ==================== COMPUTING (YEARS 3 TO 11) ====================
        new("COMP", 3, "Y3-C1", "Algorithms, Sequence, Loops & Online Safety", 1,
        [
            new("1.1", "Algorithms, Bugs and Staying Safe Online", "UK NC Y3-C1",
                "Have you ever followed a recipe to make cakes? A recipe is a list of steps in the right order. In computing, a list of steps like this is called an algorithm. A computer does exactly what you tell it, one step at a time. If a step is wrong, the program has a bug. Finding and fixing the bug is called debugging.",
                LessonModels.Model("y3-robot-program", Year3HumanitiesDiagrams.RobotProgram, new { start = "write", maxSteps = 10 }), "Try it: press Forward, Turn left and Turn right to build a program, then press Run the program. In Fix the bug, run the program, then tap the wrong step to change it.",
                "Algorithm, bug and debugging", "Algorithm = steps in the right order · Bug = a mistake in the steps · Debugging = finding and fixing it", "Online, keep your full name, school, address and passwords private. If something online worries you, tell a trusted adult.",
                "The robot starts at the bottom, facing up. The star is 2 squares up and then 1 square to the right. Write a program to get there.",
                [new("Step 1 · Go up first", "The robot faces up. Forward, then forward again moves it 2 squares up."), new("Step 2 · Turn to face the star", "Turn right. The robot turns on the spot and now faces right."), new("Step 3 · Finish the trip", "Forward once more moves it 1 square right, onto the star."), new("Step 4 · Test it", "Run the program and watch. If the robot misses, find the wrong step and fix it. That is debugging.")],
                "Watch out: a turn does not move the robot. It only changes the way it faces, so you still need a forward step.",
                [
                    new("What is an algorithm?", ["A list of steps in the right order to do a job", "A kind of computer screen", "A game you play online", "A mistake in a program"], 0, "An algorithm is a set of steps, in order, like a recipe. A mistake in it is called a bug."),
                    new("Finding and fixing mistakes in a program is called:", ["Debugging", "Deleting", "Downloading", "Drawing"], 0, "A mistake is called a bug. Finding and fixing it is called debugging."),
                    new("A robot faces up. Its program is: turn right, forward. Which way does it move?", ["Right", "Up", "Left", "Down"], 0, "Turn right makes the robot face right. Then forward moves it one square that way."),
                    new("A program says: repeat 3 times: forward. How many squares does the robot move?", ["3", "1", "4", "0"], 0, "Repeat 3 times means do the step 3 times. That is 3 forward steps, so 3 squares."),
                    new("Which algorithm for getting dressed has the steps in the right order?", ["Put on socks, then put on shoes", "Put on shoes, then put on socks", "Put on shoes, then take off socks", "Put on a coat, then put on a vest"], 0, "Socks go on before shoes. If the order is wrong, the algorithm does not work."),
                    new("Someone you do not know sends you a message asking for your school's name. What should you do?", ["Do not reply, and tell a trusted adult", "Reply with your school's name", "Send them a photo in your school uniform", "Keep it a secret from everyone"], 0, "Your school's name is private. Do not reply, and tell a grown-up you trust straight away.")
                ])
        ]),
        new("COMP", 4, "Y4-C1", "Selection (IF/ELSE), Variables & How the Internet Works", 1,
        [
            new("1.1", "Variables, Selection (IF/ELSE) & Internet vs World Wide Web", "UK NC Y4-C1",
                "A variable is a named storage box in memory that holds a value which can change while a program runs (e.g. score = 0). The Internet is the global physical network of cables/routers; the World Wide Web is the collection of websites running ON TOP of the Internet.",
                DiagramLibrary.AlgorithmFlow, "Diamond decision nodes branch execution cleanly based on True/False conditions.",
                "Internet vs Web", "Internet = Global Hardware Network  |  Web (WWW) = Websites/Pages Using HTTP", "Always give variables meaningful names like `playerScore` instead of `x1`!",
                "Trace: `score = 10`, `IF score >= 10 THEN output 'Pass' ELSE output 'Retry'`.",
                [new("Step 1 · Test condition", "Is 10 >= 10? YES (True)"), new("Step 2 · Run YES branch", "Outputs 'Pass'")],
                "The Internet and the World Wide Web are NOT the same thing — email and online gaming use the Internet without being web pages!",
                [
                    new("What is a 'variable' in programming?", ["A named memory location storing a value that can change", "A permanent wire", "A picture file", "An internet browser"], 0, "Variables store and update data during execution."),
                    new("In a flowchart, which shape represents a YES/NO decision (Selection)?", ["Diamond", "Oval", "Circle", "Triangle"], 0, "Diamonds test Boolean conditions and branch True/False."),
                    new("What is the difference between the Internet and the World Wide Web?", ["The Internet is the physical network; the Web is websites accessed over it", "They are identical", "The Web is made of copper cables", "The Internet only holds PDFs"], 0, "The WWW is one service running on top of the global Internet."),
                    new("If `age = 9`, what does `IF age >= 10 THEN 'Older' ELSE 'Younger'` output?", ["Younger", "Older", "10", "Error"], 0, "9 >= 10 is False, so the ELSE branch runs.")
                ])
        ]),
        new("COMP", 5, "Y5-C1", "Decomposition, Inputs/Outputs & Search Engines", 1,
        [
            new("1.1", "Decomposition, Abstraction & How Search Engines Rank Pages", "UK NC Y5-C1",
                "Decomposition breaks a big problem into smaller, manageable sub-problems. Abstraction removes unnecessary detail to focus on what matters (like the London Underground map). Search engines crawl web pages into an index and rank results by relevance and trustworthiness — NOT always truth!",
                DiagramLibrary.AlgorithmFlow, "Breaking large tasks into logical steps makes programming and debugging far easier.",
                "Computational Thinking", "Decomposition (Break down) · Pattern Recognition · Abstraction (Hide detail) · Algorithms", "Check multiple reputable sources — top search results can include paid advertisements!",
                "How does the London Tube map use Abstraction?",
                [new("Step 1 · Kept details", "Station order, line colours, and interchange hubs"), new("Step 2 · Removed details", "Exact street curves, real-world distances, and buildings above ground.")],
                "Paid 'Sponsored' links at the top of search results are ads, not necessarily the most accurate facts.",
                [
                    new("Breaking a complex game into smaller parts (scoring, movement, sound) is:", ["Decomposition", "Encryption", "Compression", "Booting"], 0, "Decomposition splits big problems into smaller solvable pieces."),
                    new("Removing unnecessary detail to focus on key structure (like a Tube map) is:", ["Abstraction", "Debugging", "Iteration", "Phishing"], 0, "Abstraction simplifies complexity."),
                    new("Which device is an INPUT device?", ["Microphone / Keyboard", "Monitor", "Speaker", "Printer"], 0, "Input devices send data INTO the computer; monitors/speakers are outputs."),
                    new("Why should you double-check facts found on the first website in a search?", ["Anyone can publish online and top results may be sponsored or biased", "Search engines only show textbooks", "Websites never contain errors", "Older pages are always true"], 0, "Critical digital literacy verifies reliability across trusted sources.")
                ])
        ]),
        new("COMP", 6, "Y6-C1", "Spreadsheets, Formulae & Cybersecurity Basics", 1,
        [
            new("1.1", "Spreadsheet Formulae (SUM, AVERAGE) & Strong Password Security", "UK NC Y6-C1",
                "Spreadsheets organise data in cells (e.g. B4). Every formula begins with `=` and uses cell references (`=SUM(B2:B6)`) so totals update automatically whenever numbers change. Strong passwords use 3+ random words with symbols/numbers and are NEVER reused across accounts.",
                DiagramLibrary.BinaryLogic, "Structured tabular cells let computers calculate and update values automatically.",
                "Spreadsheet Golden Rule", "Always start with `=` and reference CELLS (e.g. `=B2*C2`), NOT hardcoded numbers!", "Watch for phishing emails creating fake urgency ('Act now or lose your account!') with suspicious links.",
                "Cells A1=12, A2=18, A3=20. Write a formula for their total and mean.",
                [new("Total", "=SUM(A1:A3)  →  50"), new("Mean Average", "=AVERAGE(A1:A3)  →  16.67")],
                "Typing `=12+18+20` instead of `=SUM(A1:A3)` breaks automatic recalculation when values update!",
                [
                    new("Every formula in a spreadsheet MUST begin with which symbol?", ["=", "+", "$", "#"], 0, "The equals sign tells the spreadsheet to compute a formula."),
                    new("Which formula calculates the total of cells C2 through C10?", ["=SUM(C2:C10)", "=TOTAL(C2-C10)", "SUM C2 to C10", "=ADD(C2,C10)"], 0, "Colon `:` specifies a continuous cell range."),
                    new("A fake email pretending to be a bank asking you to click a link and enter your password is:", ["Phishing", "Debugging", "Compiling", "Abstraction"], 0, "Phishing uses social engineering to steal credentials."),
                    new("Which password is strongest?", ["Purple-Badger-74!Orbit", "password123", "oliver2015", "qwerty"], 0, "Long unpredictable multi-word passphrases with numbers/symbols resist brute-force attacks.")
                ])
        ]),
        new("COMP", 7, "Y7-C1", "Binary Representation, Hardware & Python Basics (KS3)", 1,
        [
            new("1.1", "8-Bit Binary Numbers, Bits/Bytes & Computer Hardware (CPU/RAM)", "UK NC KS3-C1",
                "Computers process everything in binary (0 and 1). 8 bits = 1 Byte; 1,000 Bytes = 1 KB; 1,000 KB = 1 MB; 1,000 MB = 1 GB. Inside hardware, the CPU fetches & executes instructions, RAM stores currently running programs (volatile), and SSD/HDD stores files permanently (non-volatile).",
                DiagramLibrary.BinaryLogic, "8-bit binary place values (128, 64, 32, 16, 8, 4, 2, 1) convert 00101101₂ → 45.",
                "Binary & Storage", "1 Byte = 8 bits | RAM = Volatile (lost on power-off) | SSD = Non-volatile", "Start binary column headers at 1 on the far RIGHT, doubling leftwards to 128!",
                "Convert binary 00101101₂ to denary, and explain why RAM needs an SSD.",
                [new("Binary → Denary", "32 + 8 + 4 + 1 = 45"), new("RAM vs SSD", "RAM is ultra-fast for active apps but wipes when power turns off; SSD preserves files permanently.")],
                "Max value of 8 unsigned bits (11111111₂) is 255 (NOT 256 — there are 256 values from 0 to 255!).",
                [
                    new("Convert 8-bit binary 00010101₂ to denary.", ["21", "19", "25", "13"], 0, "16 + 4 + 1 = 21."),
                    new("How many bits make 1 Byte?", ["8 bits", "4 bits", "16 bits", "1,000 bits"], 0, "1 nibble = 4 bits; 1 byte = 8 bits."),
                    new("What happens to data stored in RAM when the computer loses power?", ["It is erased (RAM is volatile)", "It stays saved forever", "It prints automatically", "It turns into ROM"], 0, "RAM requires continuous electrical power to hold data."),
                    new("Convert denary 13 into 4-bit binary.", ["1101", "1011", "1110", "1001"], 0, "8 + 4 + 0 + 1 = 13 → 1101₂.")
                ])
        ]),
        new("COMP", 8, "Y8-C1", "Boolean Logic Gates, Hexadecimal & Python Loops", 1,
        [
            new("1.1", "Logic Gates (AND, OR, NOT), Truth Tables & Python Iteration", "UK NC KS3-C2",
                "CPU circuits compute using Boolean logic gates: AND outputs 1 only when BOTH inputs are 1; OR outputs 1 when AT LEAST ONE input is 1; NOT inverts 0↔1. In Python, `for` loops perform count-controlled iteration while `while` loops run condition-controlled iteration.",
                DiagramLibrary.AlgorithmFlow, "Boolean logic controls both hardware silicon circuits and software IF/WHILE conditions.",
                "Logic Gate Rules", "AND: Both 1 → 1  |  OR: Either 1 → 1  |  NOT: Flip 0 ↔ 1", "Remember Python `range(5)` generates 0, 1, 2, 3, 4 (five values starting at 0, stopping BEFORE 5!).",
                "Evaluate `(A AND B) OR (NOT C)` when A = 1, B = 0, C = 0.",
                [new("Step 1 · A AND B", "1 AND 0 = 0"), new("Step 2 · NOT C", "NOT 0 = 1"), new("Step 3 · Combine with OR", "0 OR 1 = 1 (True)")],
                "In Python, `=` assigns a variable (`x = 5`), whereas `==` compares equality (`if x == 5:`)!",
                [
                    new("What is the output of `1 AND 0`?", ["0", "1", "2", "True"], 0, "AND requires BOTH inputs to be 1."),
                    new("What is the output of `NOT (0 OR 1)`?", ["0", "1", "True", "Error"], 0, "0 OR 1 = 1; NOT 1 = 0."),
                    new("Which Python loop is best when you know the EXACT number of repetitions (e.g. 10 times)?", ["for loop (count-controlled)", "while loop", "if statement", "import"], 0, "`for i in range(10):` runs cleanly for a fixed count."),
                    new("What does `==` mean in Python?", ["Checks whether two values are equal", "Assigns a variable", "Divides two numbers", "Starts a comment"], 0, "`==` is the equality comparison operator.")
                ])
        ]),
        new("COMP", 9, "Y9-C1", "Networks, Packets, Cybersecurity & Hexadecimal", 1,
        [
            new("1.1", "LAN vs WAN, Packet Switching, Protocols & Hexadecimal", "UK NC KS3-C3",
                "A LAN covers one local site (home/school) using owned hardware; a WAN connects distant sites across rented telecom links (e.g. the Internet). Data travels split into numbered PACKETS routed independently. Hexadecimal (base 16: 0–9, A–F) compresses 4 binary bits into 1 clean hex digit (e.g. CSS colours `#2563EB`).",
                DiagramLibrary.BinaryLogic, "Each Hex digit maps cleanly to exactly 4 binary bits (1 nibble).",
                "Hex Values", "A=10 · B=11 · C=12 · D=13 · E=14 · F=15  (e.g. 2F₁₆ = 2×16 + 15 = 47)", "HTTPS encrypts web traffic using TLS so eavesdroppers on public Wi-Fi cannot read passwords!",
                "Convert hexadecimal `3A` into denary.",
                [new("Step 1 · 16s column", "3 × 16 = 48"), new("Step 2 · 1s column (A = 10)", "48 + 10 = 58")],
                "Never say computers 'run on hexadecimal' — computers ONLY run on binary; humans use hex because it is shorter and less error-prone to read!",
                [
                    new("What is the denary value of hexadecimal digit `C`?", ["12", "10", "13", "15"], 0, "A=10, B=11, C=12."),
                    new("Convert hexadecimal `1F` to denary.", ["31", "16", "25", "15"], 0, "(1 × 16) + 15 = 31."),
                    new("Why do developers use hexadecimal for colour codes and MAC addresses?", ["It is far shorter and easier for humans to read than long binary strings", "CPUs understand hex directly without binary", "It uses fewer bits in RAM", "It encrypts files"], 0, "1 hex digit neatly represents 4 binary bits."),
                    new("What does DNS (Domain Name System) do?", ["Translates human-readable domain names into numerical IP addresses", "Blocks viruses", "Compresses MP3 files", "Stores RAM"], 0, "DNS acts as the Internet's phonebook mapping domains → IP addresses.")
                ])
        ]),
        new("COMP", 10, "Y10-C1", "GCSE Computer Science: Von Neumann CPU & Searching/Sorting", 1,
        [
            new("1.1", "Von Neumann Architecture (FDE Cycle) & Binary vs Linear Search", "GCSE CS Paper 1/2",
                "In Von Neumann architecture, program instructions AND data share RAM and execute via the Fetch-Decode-Execute cycle (PC → MAR → MDR → CIR → ALU/ACC). Binary Search halves a SORTED list on every step (O(log n)), far outperforming Linear Search (O(n)) on large datasets.",
                DiagramLibrary.AlgorithmFlow, "Binary search checks the midpoint and discards half the list on every comparison.",
                "CPU Registers & Search", "MAR (Address) · MDR (Data) · PC (Next Instruction) · ACC (ALU Result)", "Binary Search ONLY works if the list is ALREADY SORTED!",
                "Compare the worst-case comparisons on a sorted list of 1,000 items: Linear vs Binary Search.",
                [new("Linear Search", "Up to 1,000 comparisons (checks one by one)"), new("Binary Search", "At most 10 comparisons (since 2¹⁰ = 1,024)!")],
                "Remember: Merge Sort is O(n log n) and fast on large lists; Bubble Sort is O(n²) and slow on large lists.",
                [
                    new("What is the ESSENTIAL prerequisite before running a Binary Search on a list?", ["The list must already be sorted in order", "The list must have fewer than 10 items", "All items must be even numbers", "The list must contain strings only"], 0, "Binary search compares against the midpoint to discard half — impossible on unsorted data."),
                    new("Which CPU register holds the memory address of the NEXT instruction to be fetched?", ["Program Counter (PC)", "Accumulator (ACC)", "ALU", "Cache"], 0, "The PC increments each Fetch-Decode-Execute cycle."),
                    new("Which sorting algorithm uses 'divide and conquer' by splitting lists in half and merging them back in order?", ["Merge Sort", "Bubble Sort", "Linear Sort", "Insertion Swap"], 0, "Merge Sort splits recursively down to single elements then merges sorted sublists."),
                    new("Increasing CPU Cache size improves performance mainly because:", ["Frequently used instructions/data are fetched far faster than from main RAM", "It increases hard drive capacity", "It cools the monitor", "It improves Wi-Fi range"], 0, "On-chip cache has much lower latency than external RAM.")
                ])
        ]),
        new("COMP", 11, "Y11-C1", "GCSE CS: SQL Databases, Defensive Design & Ethics", 1,
        [
            new("1.1", "SQL Queries (SELECT/WHERE), Validation & Cyber Threat Defence", "GCSE CS Paper 2",
                "Relational databases store structured tables linked by Primary Keys (unique ID) and Foreign Keys. SQL retrieves filtered rows via `SELECT columns FROM table WHERE condition`. Defensive design combines input validation (range/type/length checks), SQL injection prevention (parameterised queries), and boundary testing.",
                DiagramLibrary.AlgorithmFlow, "Testing Normal, Boundary, and Erroneous/Invalid inputs verifies software reliability.",
                "SQL Syntax", "SELECT Name, Year FROM Students WHERE Year >= 9 ORDER BY Name ASC", "Always validate user input AND use parameterised queries to prevent SQL injection attacks!",
                "Identify Normal, Boundary, and Invalid test data for UK school years (valid range: 3 to 11).",
                [new("Normal data", "7 (valid mid-range)"), new("Boundary data", "3 and 11 (valid edges) + 2 and 12 (just outside edges)"), new("Erroneous/Invalid data", "'YearSeven' or -5")],
                "Validation checks data is REASONABLE (format/range); Verification checks data was copied ACCURATELY (e.g. typing a password twice)!",
                [
                    new("Which SQL keyword filters rows to return only records matching a condition?", ["WHERE", "FROM", "SELECT", "SORT"], 0, "WHERE filters records according to Boolean criteria."),
                    new("What does `SELECT * FROM Lessons WHERE Points > 70` return?", ["All columns for lessons with more than 70 points", "Only the Points column", "Lessons with exactly 70 points", "Deletes lessons over 70 points"], 0, "`*` selects every column; `>` is strictly greater than 70."),
                    new("For valid ages 11 to 16 inclusive, which test values are BOUNDARY data?", ["10, 11, 16, 17", "13 and 14", "'hello'", "100"], 0, "Boundary testing checks exact edge limits and values 1 step beyond them."),
                    new("How do developers prevent SQL Injection attacks in production web apps?", ["Use parameterised queries / ORM bindings instead of string concatenation", "Use a brighter font", "Disable HTTPS", "Turn off Primary Keys"], 0, "Parameterised queries treat user input strictly as data, never executable SQL.")
                ])
        ])
    ];
}
