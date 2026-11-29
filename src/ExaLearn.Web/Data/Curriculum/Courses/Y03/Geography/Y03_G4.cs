namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 3 Geography · Settlements and land use.</summary>
public static class Y03_G4
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG",
        YearGroup: 3,
        Code: "Y3-G4",
        Title: "Settlements and Land Use",
        DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Why Settlements Grow Where They Do",
                SpecRef: "National Curriculum KS2 · Human geography: types of settlement",
                ConceptSummary: """
                    A settlement is any place where people live, from a few farmhouses to a huge city. Long ago, settlers did not build just anywhere. They chose a good site, which is the piece of land a settlement is built on.

                    You can work out why a site was chosen. Settlers wanted fresh water from a river or spring, flat land for farming, and woods for building and fuel. A shallow place to cross a river helped people travel and trade. A hill gave defence, because from the top you could see enemies coming. A river bend helped too, as water protected the land on three sides.

                    Place names are clues. -ford means a river crossing, as in Oxford, where oxen crossed the Thames. -chester and -caster come from Roman forts, as in Manchester and Lancaster. -ham and -ton meant an Anglo-Saxon farm or homestead, as in Birmingham and Brighton.

                    Key words: settlement, site, settler (a person who makes a new home in a place), defence (protection from attack).
                    """,
                DiagramSvg: VillageSiteMap,
                DiagramCaption: "Each number on the map matches a reason in the box: fresh water, a river bend with water on three sides, a hill for defence, a ford to cross, wood, and flat land for fields.",
                KeyRuleLabel: "What makes a good settlement site",
                KeyRuleFormula: "Good site = fresh water + flat farmland + wood + a river crossing or defence",
                KeyRuleNote: "Place-name clues: -ford = river crossing, -chester or -caster = Roman fort, -ham or -ton = Anglo-Saxon farm or homestead.",
                ExamplePrompt: "A village grew up beside a bend in a river, at the foot of a hill with woods on its slopes. Give reasons why early settlers chose this site.",
                Steps:
                [
                    new("Step 1 · Look at the river", "Fresh water to drink and wash; fish to eat"),
                    new("Step 2 · Look at the bend", "Water on three sides protects the village"),
                    new("Step 3 · Look at the hill", "A lookout to see enemies; shelter from wind"),
                    new("Step 4 · Look at the woods", "Wood for building houses and for fuel"),
                    new("Step 5 · Look at the land", "Flat land by the river for growing crops"),
                    new("Step 6 · Sum it up", "The site gave water, food, wood and safety")
                ],
                CommonPitfall: "Giving modern reasons. Early settlers did not choose a site because of a supermarket, a motorway or a train station; those came much later. Think about what people needed to survive long ago: water, food, wood, safety and a way to travel. Read place names carefully too: -ford is a river crossing, not a forest.",
                Questions:
                [
                    new("What is a settlement?",
                        ["A place where people live", "A place where two rivers meet", "A piece of land used for farming", "A road between two towns"], 0,
                        "A settlement is any place where people live, from a hamlet to a city. Farmland and roads are found near settlements, but they are not settlements themselves."),
                    new("In geography, what does the word 'site' mean?",
                        ["The land a settlement is built on", "The number of people in a place", "The view from the top of a hill", "A person who starts a new village"], 0,
                        "The site is the actual piece of land a settlement stands on. A person who comes to live in a new place is a settler, not a site."),
                    new("Why did early settlers want to live near fresh water?",
                        ["To drink, cook, wash and water their animals", "Because land next to rivers never floods", "So that they would not need to grow food", "Because river water kept their houses warm"], 0,
                        "People and animals need water every day, so settlers built near rivers and springs. Rivers do flood, which is why settlers often chose slightly higher, drier ground close by."),
                    new("Stratford, Bradford and Oxford all end in -ford. What does this ending tell you about how each place began?",
                        ["There was a shallow place to cross a river", "There was a large forest nearby", "There was a Roman fort there", "There was an Anglo-Saxon farm there"], 0,
                        "-ford means a shallow place where people could cross a river, like the spot where oxen crossed the Thames at Oxford. 'Ford' sounds a bit like 'forest', but a ford is about water, not trees."),
                    new("Which place name suggests the settlement grew around a Roman fort?",
                        ["Lancaster", "Bradford", "Birmingham", "Brighton"], 0,
                        "-caster, like -chester, comes from the word for a Roman fort, so Lancaster began as a fort. Bradford ends in -ford (a crossing), and Birmingham and Brighton end in -ham and -ton (farms)."),
                    new("Why was a hill a good site for defence?",
                        ["People could see enemies coming from far away", "Hills have the best soil for growing crops", "Hills are warmer than the valleys below", "It was easier to fetch water at the top"], 0,
                        "From high ground you can spot danger early and attackers must climb up to reach you. Hilltops are usually colder, windier and further from water, so settlers liked a hill close to a river."),
                    new("A village sits in a tight bend of a river, with water on three sides. How did the bend help the first settlers?",
                        ["Attackers could reach it from one side only", "The river could never flood the village", "Boats could never reach the village", "The water kept the village warm in winter"], 0,
                        "Water on three sides makes a natural wall, so only one side needs guarding. Durham's castle and cathedral stand in a loop of the River Wear for this reason. Bends do not stop floods."),
                    new("Which pair of place names both suggest an Anglo-Saxon farm or homestead?",
                        ["Nottingham and Brighton", "Stafford and Bradford", "Leicester and Doncaster", "Oxford and Lancaster"], 0,
                        "-ham and -ton meant a farm or homestead, so Nottingham and Brighton both fit. Stafford and Bradford are -ford names (crossings), and Leicester and Doncaster come from Roman forts."),
                    new("Long ago, four sites were suggested for a new village. Which was the best site?",
                        ["Gently sloping land beside a river, with woods nearby", "A marsh where the ground is soaking wet and floods often", "A bare, windy hilltop many miles from any water", "A thick forest far from any river or stream"], 0,
                        "The riverside slope gives water, dry land for farming and wood. The marsh floods, the hilltop has no water, and the forest has no water and no flat open land for fields."),
                    new("Sam wrote: 'Manchester grew because it had a big shopping centre and a motorway.' What is wrong with Sam's answer?",
                        ["These came much later; the name shows it began as a Roman fort", "Nothing, because big shops are why all settlements grow", "-chester means a river crossing, so it began at a ford", "-chester means a farm, so it began as an Anglo-Saxon farm"], 0,
                        "Shops and motorways are modern, but the site was chosen nearly 2,000 years ago. -chester comes from a Roman fort; the crossing ending is -ford and the farm endings are -ham and -ton."),
                ]),

            new LessonSpec(
                Code: "4.2",
                Title: "Hamlets, Villages, Towns and Cities",
                SpecRef: "National Curriculum KS2 · Human geography: types of settlement",
                ConceptSummary: """
                    Settlements come in different sizes. Putting them in order from smallest to largest gives a settlement hierarchy: hamlet, village, town, city. A hamlet is a handful of homes. A village has hundreds of people, a town has thousands, and a city often has hundreds of thousands.

                    The bigger the population, the more services a place has. Services are things that help people, such as shops, schools and doctors. A hamlet may have only houses. A village might have a church, a primary school and one small shop. A town has a high street, a secondary school and a supermarket. A city has a large hospital, a university and many shops, so people from smaller places travel there.

                    In the UK, a place becomes a city only when the king or queen grants it city status. So St Davids in Wales, with under 2,000 people, is a city, while some towns are much bigger.

                    Key words: hierarchy (an order from smallest to largest), population (the number of people who live in a place), services.
                    """,
                DiagramSvg: SettlementPyramid,
                DiagramCaption: "Read the pyramid from the bottom up: each layer has more people and more services. The wide base shows there are many hamlets; the narrow top shows there are only a few cities.",
                KeyRuleLabel: "The settlement hierarchy",
                KeyRuleFormula: "hamlet → village → town → city   (smallest to largest)",
                KeyRuleNote: "Bigger settlements have more people and more services. In the UK the monarch grants city status, so a city is not always bigger than a town.",
                ExamplePrompt: "Four imaginary settlements: Ashby Cross has 25,000 people and a supermarket; Fernhill has 30 people and only houses; Norbridge has 300,000 people and a university; Wenlow has 600 people, a church and a primary school. Put them in order from smallest to largest and name each type.",
                Steps:
                [
                    new("Step 1 · Find the smallest", "Fernhill: 30 people, only houses → hamlet"),
                    new("Step 2 · Find the next", "Wenlow: 600, church, school → village"),
                    new("Step 3 · Find the next", "Ashby Cross: 25,000, supermarket → town"),
                    new("Step 4 · Find the largest", "Norbridge: 300,000, university → city"),
                    new("Step 5 · Write the order", "Fernhill, Wenlow, Ashby Cross, Norbridge")
                ],
                CommonPitfall: "Thinking that every city is bigger than every town, or that a cathedral makes a place a city. In the UK the monarch grants city status: St Davids has under 2,000 people but is a city, while some towns are much larger. Use population and services to judge size, and remember that city status is a separate title.",
                Questions:
                [
                    new("Which list puts settlements in order from smallest to largest?",
                        ["hamlet, village, town, city", "village, hamlet, town, city", "hamlet, town, village, city", "city, town, village, hamlet"], 0,
                        "A hamlet is smallest, then a village, a town and a city. Hamlet and village are often swapped, and the last list is the right order but from largest to smallest."),
                    new("What does 'population' mean?",
                        ["The number of people who live in a place", "The number of buildings in a place", "The number of shops in a place", "The amount of land a place covers"], 0,
                        "Population counts people, not buildings, shops or land. A place can cover a lot of land but have a small population."),
                    new("Which of these is a service?",
                        ["A doctor's surgery", "A field of wheat", "A family's house", "A river"], 0,
                        "A service is something that helps people, such as a doctor, a school or a shop. A house is a home, a field is farmland and a river is a natural feature."),
                    new("Which settlement is most likely to have just a few houses and a farm?",
                        ["A hamlet", "A village", "A town", "A city"], 0,
                        "A hamlet is the smallest settlement, often only a few homes with no shop or school. A village is bigger and usually has at least a church, a pub or a small school."),
                    new("Which service are you most likely to find in a city but not in a village?",
                        ["A university", "A church", "A post box", "A primary school"], 0,
                        "A university needs thousands of students, so it is found in cities. Villages often have a church, a post box and a primary school too, so those do not show a place is a city."),
                    new("Ella lives in a small village. Her grandad needs to go to a large hospital. Where is the family most likely to travel?",
                        ["To the nearest city", "To a hamlet nearby", "To the next village", "To the village shop"], 0,
                        "Large hospitals serve lots of people, so they are in big towns and cities. People in hamlets and villages travel up the hierarchy for services they do not have."),
                    new("Place P has 400 people, a pub and a primary school. Place Q has 40,000 people, a secondary school and a supermarket. Which is correct?",
                        ["P is a village and Q is a town", "P is a hamlet and Q is a village", "P is a town and Q is a city", "P is a village and Q is a hamlet"], 0,
                        "Hundreds of people with a pub and a primary school is a village; tens of thousands with a secondary school and supermarket is a town. Q is much bigger, so it cannot be the hamlet."),
                    new("Who decides whether a place in the UK is a city?",
                        ["The monarch (the king or queen)", "The people who live there, by voting", "Whichever place has a cathedral", "Any place with over 100,000 people"], 0,
                        "City status is granted by the monarch. Many cities have a cathedral and lots of people, but neither rule decides it: tiny St Davids is a city, and some big towns are not."),
                    new("Tom says, 'Every city is bigger than every town.' Which fact shows that Tom is wrong?",
                        ["St Davids is a city with under 2,000 people", "London is a city with millions of people", "A hamlet is smaller than a village", "Most towns have a secondary school"], 0,
                        "St Davids is a city but has fewer people than many towns, so Tom's rule fails. The other facts are true, but none of them shows a city that is smaller than a town."),
                    new("A region has 1 city, 6 towns, 40 villages and 150 hamlets. Why is a pyramid a good way to show this settlement hierarchy?",
                        ["There are many small settlements and only a few large ones", "There are more cities than hamlets in most regions", "Every settlement has the same number of services", "Cities are always built on the tops of hills"], 0,
                        "150 hamlets make a wide base and 1 city makes a narrow top, so the shape matches the numbers. The second option is backwards: small settlements are far more common than cities."),
                ]),

            new LessonSpec(
                Code: "4.3",
                Title: "Land Use and How Places Change Over Time",
                SpecRef: "National Curriculum KS2 · Human geography: types of settlement and land use",
                ConceptSummary: """
                    Land use means what a piece of land is used for. There are six main types: housing (residential), shops and offices (commercial), factories (industrial), farmland (agricultural), parks and sports fields (leisure), and roads and railways (transport). On a land-use map each type has its own colour.

                    Land use changes over time. Compare two maps of the same place from different years: what has gone and what is new? In the imaginary village of Hollowmere, fields that were farmland in 1900 are now a housing estate, and a new road runs round the village. Every change has a reason, such as more people needing homes, and an effect, such as less farmland or more traffic.

                    Milton Keynes is a real example. In 1967 it was chosen as a new town, planned on farmland around existing towns and villages, and named after one of those villages. Planners added homes, offices, parks and a grid of roads. Today over 200,000 people live there.
                    """,
                DiagramSvg: HollowmereLandUse,
                DiagramCaption: "Compare the two maps. The fields east of the village are now new houses. A park, a factory and a supermarket have been added, and a new road curves round the south of the village.",
                KeyRuleLabel: "Six main types of land use",
                KeyRuleFormula: "residential · commercial · industrial · agricultural · leisure · transport",
                KeyRuleNote: "To describe a change, compare two maps of the same place. Say what the land was used for before, what it is used for now, one reason for the change and one effect it had.",
                ExamplePrompt: "In 1900 the land east of the imaginary village of Hollowmere was fields. Today it is a housing estate. Describe the change, give one reason for it and one effect it had.",
                Steps:
                [
                    new("Step 1 · Find the same place", "The land east of the village, on both maps"),
                    new("Step 2 · Land use in 1900", "Fields: agricultural land use"),
                    new("Step 3 · Land use today", "A housing estate: residential land use"),
                    new("Step 4 · Give a reason", "More people wanted homes in Hollowmere"),
                    new("Step 5 · Give an effect", "Less farmland, and more cars on the roads")
                ],
                CommonPitfall: "Describing only what is there now. A change needs both maps: say what the land was used for before and what it is used for now. Keep reason and effect apart. The reason is why it changed (more people needed homes); the effect is what happened because of it (less farmland, more traffic).",
                Questions:
                [
                    new("What does 'land use' mean?",
                        ["What a piece of land is used for", "How much a piece of land costs", "How high the land is above the sea", "Who owns a piece of land"], 0,
                        "Land use describes what is on the land and what people do there, such as housing, farming or roads. Height and cost are other facts about land, not its use."),
                    new("A housing estate is which type of land use?",
                        ["Residential", "Commercial", "Industrial", "Leisure"], 0,
                        "Residential means land where people live. Commercial is shops and offices, and industrial is factories, which are easy to mix up with each other."),
                    new("Which of these is an example of industrial land use?",
                        ["A factory making car parts", "A supermarket selling food", "A field of wheat", "A row of houses"], 0,
                        "Industrial land is where things are made, such as a factory. A supermarket sells things rather than making them, so it is commercial."),
                    new("A football pitch and a park are both which type of land use?",
                        ["Leisure", "Agricultural", "Residential", "Transport"], 0,
                        "Parks and sports fields are for leisure: free time and fun. They are green and grassy like farmland, but nothing is grown or farmed there."),
                    new("A bank, a shoe shop and some offices on a high street are which type of land use?",
                        ["Commercial", "Industrial", "Residential", "Transport"], 0,
                        "Shops, banks and offices are commercial land use, where people buy, sell and do business. Industrial land is for making things in factories."),
                    new("On a map from 1900, a place is a field of sheep. Today it is a road. How has the land use changed?",
                        ["From agricultural to transport", "From transport to agricultural", "From agricultural to industrial", "From leisure to transport"], 0,
                        "Sheep fields are farmland (agricultural) and a road is transport. Always say the old use first, then the new one, so the second option has the change backwards."),
                    new("Which is the best reason why farmland next to a village became a housing estate?",
                        ["More people wanted to live in the village", "The farmers needed more fields for crops", "Fewer people lived in the village than before", "The village needed less space for homes"], 0,
                        "Houses are built when more people need homes. If farmers needed more fields, the land would have stayed farmland, and fewer people would mean fewer houses, not more."),
                    new("A new bypass road was built round a village. Which of these is an effect of the change, not a reason for it?",
                        ["Fewer lorries now drive through the village centre", "Traffic was jamming the narrow village streets", "Lorries kept getting stuck by the old church", "People complained about noisy traffic in the high street"], 0,
                        "An effect is what happened after the road was built: lorries now go round, not through. The other three describe problems before the road, so they are reasons for building it."),
                    new("Milton Keynes was chosen as a new town in 1967. What was most of the land used for before it was built?",
                        ["Farmland, around a few towns and villages", "Factories and coal mines", "Thick forest where nobody lived", "An old Roman city"], 0,
                        "Milton Keynes was planned on farmland around existing towns and villages, and took its name from the village of Milton Keynes. It was a brand-new plan, not an old Roman city."),
                    new("Which sentence gives one change in Milton Keynes since 1967 and one effect of that change?",
                        ["Farmland was built on for homes, so many more people live there now", "Farmland was built on for homes because people needed somewhere to live", "There are lots of houses, offices and parks in Milton Keynes today", "Milton Keynes has many roads and roundabouts and some lakes"], 0,
                        "The first sentence names a change (farmland to homes) and an effect (more people). The second gives a reason, not an effect, and the last two only describe the place today without any change."),
                ]),
        ]);

    private const string VillageSiteMap = """
        <svg viewBox="0 0 400 284" class="diagram-svg" role="img" aria-label="Sketch map of a village inside a U-shaped river bend, with water on three sides and a wooded hill on the fourth side. A track crosses the river at a ford and flat fields lie between the village and the river. A box lists six reasons: 1 river for fresh water, 2 river bend with water on 3 sides, 3 hill to see enemies coming, 4 ford for a shallow crossing, 5 wood for building and fuel, 6 flat land for fields.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Why a village grew in a river bend below a hill</text>
          <rect x="10" y="30" width="232" height="246" rx="6" fill="#FFFFFF" stroke="#CBD5E1"/>
          <path d="M 62 104 Q 125 34 188 104 Z" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <circle cx="84" cy="96" r="5" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <circle cx="96" cy="88" r="5" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <circle cx="154" cy="88" r="5" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <circle cx="166" cy="96" r="5" fill="#ECFDF5" stroke="#059669" stroke-width="1.5"/>
          <path d="M 40 30 C 40 150, 60 250, 125 252 C 190 250, 210 150, 210 30" fill="none" stroke="#2563EB" stroke-width="7"/>
          <line x1="158" y1="146" x2="240" y2="172" stroke="#64748B" stroke-width="2" stroke-dasharray="4 3"/>
          <rect x="98" y="140" width="14" height="10" fill="#FFFFFF" stroke="#0F172A"/>
          <polygon points="96,140 105,132 114,140" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="120" y="134" width="14" height="10" fill="#FFFFFF" stroke="#0F172A"/>
          <polygon points="118,134 127,126 136,134" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="142" y="140" width="14" height="10" fill="#FFFFFF" stroke="#0F172A"/>
          <polygon points="140,140 149,132 158,140" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="108" y="156" width="14" height="10" fill="#FFFFFF" stroke="#0F172A"/>
          <polygon points="106,156 115,148 124,156" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="132" y="156" width="14" height="10" fill="#FFFFFF" stroke="#0F172A"/>
          <polygon points="130,156 139,148 148,156" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="125" y="183" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">Village</text>
          <rect x="92" y="194" width="66" height="30" fill="#ECFDF5" stroke="#059669"/>
          <line x1="114" y1="194" x2="114" y2="224" stroke="#059669"/>
          <line x1="136" y1="194" x2="136" y2="224" stroke="#059669"/>
          <g font-size="10.5" font-weight="700" fill="#0F172A" text-anchor="middle">
            <circle cx="24" cy="150" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="24" y="154">1</text>
            <circle cx="125" cy="266" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="125" y="270">2</text>
            <circle cx="125" cy="88" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="125" y="92">3</text>
            <circle cx="222" cy="140" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="222" y="144">4</text>
            <circle cx="70" cy="72" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="70" y="76">5</text>
            <circle cx="125" cy="209" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="125" y="213">6</text>
          </g>
          <rect x="250" y="30" width="144" height="246" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="322" y="48" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Why here?</text>
          <g font-size="10.5" font-weight="700" fill="#0F172A" text-anchor="middle">
            <circle cx="264" cy="68" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="72">1</text>
            <circle cx="264" cy="102" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="106">2</text>
            <circle cx="264" cy="136" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="140">3</text>
            <circle cx="264" cy="170" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="174">4</text>
            <circle cx="264" cy="204" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="208">5</text>
            <circle cx="264" cy="238" r="8" fill="#FFFFFF" stroke="#0F172A"/>
            <text x="264" y="242">6</text>
          </g>
          <g font-size="11" font-weight="700" fill="#0F172A">
            <text x="278" y="72">River</text>
            <text x="278" y="106">River bend</text>
            <text x="278" y="140">Hill</text>
            <text x="278" y="174">Ford</text>
            <text x="278" y="208">Wood</text>
            <text x="278" y="242">Flat land</text>
          </g>
          <g font-size="10.5" fill="#64748B">
            <text x="278" y="86">fresh water</text>
            <text x="278" y="120">water on 3 sides</text>
            <text x="278" y="154">see enemies coming</text>
            <text x="278" y="188">shallow crossing</text>
            <text x="278" y="222">building and fuel</text>
            <text x="278" y="256">fields for farming</text>
          </g>
        </svg>
        """;

    private const string SettlementPyramid = """
        <svg viewBox="0 0 400 264" class="diagram-svg" role="img" aria-label="Settlement hierarchy pyramid. From the wide bottom to the narrow top the layers are hamlet, village, town and city. Hamlet: a few houses, maybe a farm. Village: church, primary school, pub, one small shop. Town: secondary school, library, supermarket, high street. City: large hospital, university, many shops and offices. An arrow shows more people and more services going up. There are many hamlets and only a few cities.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">The settlement hierarchy</text>
          <polygon points="115,36 140,86 90,86" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <polygon points="90,86 140,86 165,136 65,136" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <polygon points="65,136 165,136 190,186 40,186" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <polygon points="40,186 190,186 215,236 15,236" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <text x="115" y="76" text-anchor="middle" fill="#6D28D9" font-size="12" font-weight="700">City</text>
          <text x="115" y="116" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">Town</text>
          <text x="115" y="166" text-anchor="middle" fill="#0F766E" font-size="12" font-weight="700">Village</text>
          <text x="115" y="216" text-anchor="middle" fill="#B45309" font-size="12" font-weight="700">Hamlet</text>
          <defs>
            <marker id="pyrArrow" viewBox="0 0 10 10" refX="5" refY="5" markerWidth="6" markerHeight="6" orient="auto">
              <path d="M 0 0 L 10 5 L 0 10 Z" fill="#0F172A"/>
            </marker>
          </defs>
          <line x1="24" y1="176" x2="24" y2="52" stroke="#0F172A" stroke-width="1.5" marker-end="url(#pyrArrow)"/>
          <text x="14" y="114" text-anchor="middle" fill="#64748B" font-size="10.5" transform="rotate(-90 14 114)">more people, more services</text>
          <g font-size="10.5" fill="#0F172A">
            <text x="228" y="56">large hospital, university,</text>
            <text x="228" y="70">many shops and offices</text>
            <text x="228" y="106">secondary school, library,</text>
            <text x="228" y="120">supermarket, high street</text>
            <text x="228" y="156">church, primary school,</text>
            <text x="228" y="170">pub, one small shop</text>
            <text x="228" y="206">a few houses,</text>
            <text x="228" y="220">maybe a farm</text>
          </g>
          <g stroke="#CBD5E1" stroke-dasharray="3 3">
            <line x1="132" y1="66" x2="222" y2="66"/>
            <line x1="155" y1="112" x2="222" y2="112"/>
            <line x1="180" y1="162" x2="222" y2="162"/>
            <line x1="205" y1="212" x2="222" y2="212"/>
          </g>
          <text x="200" y="256" text-anchor="middle" fill="#64748B" font-size="10.5">Wide base: many hamlets. Narrow top: only a few cities.</text>
        </svg>
        """;

    private const string HollowmereLandUse = """
        <svg viewBox="0 0 400 290" class="diagram-svg" role="img" aria-label="Two land-use maps of the imaginary village of Hollowmere. In 1900 the village is a few houses and one shop on a lane, surrounded by farmland. Today the same houses and shop remain, but the fields to the east are a new housing estate, there is a park and a factory to the west, a supermarket to the east, and a new road curves round the south of the village. A key shows colours for housing, shops and offices, factories, farmland, parks and sports, and roads and railways.">
          <text x="200" y="18" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Hollowmere: land use in 1900 and today</text>
          <text x="102" y="44" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">1900</text>
          <text x="298" y="44" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Today</text>
          <rect x="12" y="52" width="180" height="160" fill="#ECFDF5" stroke="#CBD5E1"/>
          <rect x="208" y="52" width="180" height="160" fill="#ECFDF5" stroke="#CBD5E1"/>
          <g stroke="#059669" stroke-width="0.8">
            <line x1="70" y1="52" x2="70" y2="130"/>
            <line x1="140" y1="52" x2="140" y2="130"/>
            <line x1="12" y1="92" x2="192" y2="92"/>
            <line x1="60" y1="134" x2="60" y2="212"/>
            <line x1="150" y1="134" x2="150" y2="212"/>
            <line x1="12" y1="176" x2="192" y2="176"/>
          </g>
          <text x="40" y="76" text-anchor="middle" fill="#047857" font-size="10.5">fields</text>
          <text x="166" y="76" text-anchor="middle" fill="#047857" font-size="10.5">fields</text>
          <line x1="12" y1="132" x2="192" y2="132" stroke="#64748B" stroke-width="4"/>
          <g fill="#FEF3C7" stroke="#D97706">
            <rect x="80" y="112" width="14" height="12"/>
            <rect x="98" y="112" width="14" height="12"/>
            <rect x="116" y="112" width="14" height="12"/>
            <rect x="88" y="140" width="14" height="12"/>
            <rect x="106" y="140" width="14" height="12"/>
          </g>
          <rect x="124" y="140" width="14" height="12" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="220" y="62" width="52" height="40" fill="#CCFBF1" stroke="#0D9488"/>
          <text x="246" y="86" text-anchor="middle" fill="#0F766E" font-size="10.5" font-weight="700">park</text>
          <rect x="338" y="58" width="46" height="66" fill="#FEF3C7" stroke="#D97706"/>
          <text x="361" y="88" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">new</text>
          <text x="361" y="102" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">houses</text>
          <line x1="208" y1="132" x2="388" y2="132" stroke="#64748B" stroke-width="4"/>
          <g fill="#FEF3C7" stroke="#D97706">
            <rect x="276" y="112" width="14" height="12"/>
            <rect x="294" y="112" width="14" height="12"/>
            <rect x="312" y="112" width="14" height="12"/>
            <rect x="284" y="140" width="14" height="12"/>
            <rect x="302" y="140" width="14" height="12"/>
          </g>
          <rect x="320" y="140" width="14" height="12" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="344" y="142" width="36" height="22" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="220" y="146" width="40" height="22" fill="#DBEAFE" stroke="#2563EB"/>
          <path d="M 208 180 Q 298 215 388 180" fill="none" stroke="#64748B" stroke-width="4"/>
          <text x="298" y="186" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">new road</text>
          <rect x="12" y="220" width="376" height="60" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="24" y="227" width="12" height="10" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="24" y="243" width="12" height="10" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="24" y="259" width="12" height="10" fill="#DBEAFE" stroke="#2563EB"/>
          <rect x="210" y="227" width="12" height="10" fill="#ECFDF5" stroke="#059669"/>
          <rect x="210" y="243" width="12" height="10" fill="#CCFBF1" stroke="#0D9488"/>
          <line x1="210" y1="264" x2="222" y2="264" stroke="#64748B" stroke-width="4"/>
          <g font-size="10.5" fill="#0F172A">
            <text x="42" y="236">Housing (residential)</text>
            <text x="42" y="252">Shops, offices (commercial)</text>
            <text x="42" y="268">Factories (industrial)</text>
            <text x="228" y="236">Farmland (agricultural)</text>
            <text x="228" y="252">Parks, sports (leisure)</text>
            <text x="228" y="268">Roads, railways (transport)</text>
          </g>
        </svg>
        """;
}
