namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 3 Geography · UK counties, cities, mountains and rivers.</summary>
public static class Y03_G3
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG",
        YearGroup: 3,
        Code: "Y3-G3",
        Title: "UK Counties, Cities, Mountains and Rivers",
        DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Counties and Major Cities of the UK",
                SpecRef: "National Curriculum KS2 · Locational knowledge: counties and cities of the UK",
                ConceptSummary: """
                    Each of the four countries of the UK is divided into smaller areas. In England these areas are called counties. Kent is in the south-east, Cornwall is in the far south-west, Yorkshire is in the north and Cumbria is in the north-west. Northern Ireland has six counties: Antrim, Armagh, Down, Fermanagh, Londonderry and Tyrone. Scotland and Wales are divided into smaller areas too.

                    A county is a whole area of land, with towns, villages and countryside inside it. A city is one large place where many people live and work, such as Leeds, which is in Yorkshire. A capital is the city a country is run from: London for England and the whole UK, Edinburgh for Scotland, Cardiff for Wales and Belfast for Northern Ireland. A border is the line where one country or county meets another.

                    To find a direction, start at the city you are going from and look towards the city you are going to. On a map, up is north, down is south, right is east and left is west. Start at Birmingham and look at Liverpool: it is up and to the left, so Liverpool is north-west of Birmingham.
                    """,
                DiagramSvg: CitiesAndCountiesMap,
                DiagramCaption: "Each dot is a city and a ringed dot is a capital. The green arrow goes from Birmingham up and to the left to Liverpool, so Liverpool is north-west of Birmingham. Amber words are counties: whole areas, not single places.",
                KeyRuleLabel: "Giving the direction from one place to another",
                KeyRuleFormula: "Start at the place after the word 'of' → look at the other place → name the compass point",
                KeyRuleNote: "London is south-east of Birmingham, so you start at Birmingham. Swap the places and the direction flips to its opposite: Birmingham is north-west of London.",
                ExamplePrompt: "Use the map. Start at Birmingham. Which of these cities is north-west of Birmingham: Liverpool, Leeds, London or Cardiff?",
                Steps:
                [
                    new("Step 1 · Find the start", "Finger on Birmingham, in the middle of England"),
                    new("Step 2 · Picture north-west", "Halfway between north (up) and west (left)"),
                    new("Step 3 · Rule out the others", "Leeds: up = N   London: down-right = SE   Cardiff: down-left = SW"),
                    new("Step 4 · Check Liverpool", "Up and to the left = north-west"),
                    new("Step 5 · Answer", "Liverpool is north-west of Birmingham ✓")
                ],
                CommonPitfall: "Starting from the wrong place. 'Glasgow is west of Edinburgh' means you start at Edinburgh, the place after 'of'. If you start at Glasgow instead, you get the opposite answer, east. Also, do not mix up counties and cities: Kent and Cornwall are counties (big areas), while Leeds and Bristol are cities (single places).",
                Questions:
                [
                    new("What is a county?",
                        ["A smaller area that a country is divided into", "A very large city where many people live", "The line where two countries meet", "The city that a country is run from"], 0,
                        "A county is a whole area of land with towns, villages and countryside inside it, such as Kent. A very large place is a city, a line where areas meet is a border, and the city a country is run from is its capital."),
                    new("Which of these is a county in England?",
                        ["Leeds", "Kent", "Belfast", "Glasgow"], 1,
                        "Kent is a county in the south-east of England. Leeds is a city (in the county of Yorkshire), Belfast is the capital city of Northern Ireland and Glasgow is a city in Scotland."),
                    new("Which of these is one of the six counties of Northern Ireland?",
                        ["Cumbria", "Belfast", "Tyrone", "Cornwall"], 2,
                        "Northern Ireland's six counties are Antrim, Armagh, Down, Fermanagh, Londonderry and Tyrone. Belfast is Northern Ireland's capital city, not a county. Cumbria and Cornwall are counties in England."),
                    new("What do we call the line on a map where Wales meets England?",
                        ["The coast", "The capital", "The county", "The border"], 3,
                        "A border is the line where one country or county meets another. The coast is where land meets the sea, not where two countries meet."),
                    new("Cardiff is west of London. Which direction is London from Cardiff?",
                        ["West", "East", "North", "South"], 1,
                        "Start at Cardiff and look towards London: London is to the right on the map, so it is east. If one place is west of another, the second place is east of the first. Answering 'west' means starting from the wrong city."),
                    new("Start at Birmingham. Which city is south-west of Birmingham?",
                        ["Leeds", "London", "Cardiff", "Manchester"], 2,
                        "Cardiff is below and to the left of Birmingham on a map, so it is south-west. London is south-east (down and to the right), and Leeds and Manchester are both north of Birmingham."),
                    new("Start at Manchester. Which city is north-east of Manchester?",
                        ["Liverpool", "Leeds", "Birmingham", "Bristol"], 1,
                        "Leeds is up and to the right of Manchester on a map, so it is north-east. Liverpool is west of Manchester, while Birmingham and Bristol are to the south."),
                    new("A plane flies from Belfast across the sea to Glasgow. In which direction is it flying?",
                        ["South-west", "North-west", "North-east", "South-east"], 2,
                        "Start at Belfast and look at Glasgow: Glasgow is up and to the right, so the plane flies north-east. South-west is the direction of the return trip, from Glasgow back to Belfast."),
                    new("Sam wrote: 'Cornwall is a city in the north of England.' Which correction is right?",
                        ["Cornwall is a county in the far south-west of England", "Cornwall is a city in the south-west of England", "Cornwall is a county in the north of Scotland", "Cornwall is a capital city in the south of Wales"], 0,
                        "Cornwall is a county, a whole area, at the far south-west tip of England. Calling it a city is the trap: a city is one place, but a county has many towns and villages inside it."),
                    new("Start at Cardiff. Travel east across the water to Bristol, then keep going east. Which capital city do you reach?",
                        ["Edinburgh", "Belfast", "Birmingham", "London"], 3,
                        "Bristol is east of Cardiff, and London is east of Bristol, so you reach London, the capital of England and of the UK. Birmingham is a big city but not a capital, and it lies north of Bristol, not east."),
                ]),

            new LessonSpec(
                Code: "3.2",
                Title: "Mountains, Hills and Upland Regions of the UK",
                SpecRef: "National Curriculum KS2 · Locational knowledge: hills, mountains and upland regions of the UK",
                ConceptSummary: """
                    Hills and mountains are both land that rises above the land around it. A mountain is higher and steeper than a hill, and its top is often bare rock. There is no single height where a hill turns into a mountain, so compare how high and how steep the land is. The very top is called the summit, and a line of mountains joined together is a range.

                    Each UK country has a highest peak. Ben Nevis in Scotland is 1,345 m, the highest in the whole UK. Yr Wyddfa (Snowdon) in Wales is 1,085 m, Scafell Pike in England is 978 m and Slieve Donard, in the Mourne Mountains of Northern Ireland, is 850 m. On a bar chart the tallest bar is the highest peak, and you read its height from the scale at the side.

                    High land is called upland, and low, flatter land is called lowland. The big upland areas include the Scottish Highlands, home of Ben Nevis; the Lake District in Cumbria, home of Scafell Pike; Snowdonia (Eryri) in north Wales, home of Yr Wyddfa; and the Pennines, a long line of hills running north to south through northern England, called the 'backbone of England'.
                    """,
                DiagramSvg: HighestPeaksBarChart,
                DiagramCaption: "Each bar shows one peak's height. Read across from the top of a bar to the scale on the left. Ben Nevis has the tallest bar, and the dashed line shows that Yr Wyddfa is 107 m higher than Scafell Pike.",
                KeyRuleLabel: "Reading heights from a bar chart",
                KeyRuleFormula: "Taller bar = higher peak. Read across from the top of the bar to the scale.",
                KeyRuleNote: "Check what each step on the scale is worth first (here 200 m). Heights are in metres (m), measured from sea level. To compare two peaks, take the lower height away from the higher one.",
                ExamplePrompt: "Use the bar chart. Put the four peaks in order from highest to lowest. Then work out how much higher Yr Wyddfa (1,085 m) is than Scafell Pike (978 m).",
                Steps:
                [
                    new("Step 1 · Tallest bar", "Ben Nevis, 1,345 m (Scotland)"),
                    new("Step 2 · Order the rest", "Yr Wyddfa 1,085 m → Scafell Pike 978 m → Slieve Donard 850 m"),
                    new("Step 3 · Set up the difference", "1,085 m − 978 m"),
                    new("Step 4 · Count on", "978 → 1,000 is 22;  1,000 → 1,085 is 85"),
                    new("Step 5 · Answer", "22 + 85 = 107, so Yr Wyddfa is 107 m higher ✓")
                ],
                CommonPitfall: "Reading the height from the wrong place, such as the gridline below the bar. Put a ruler flat across the very top of the bar to the scale. Another trap is thinking a hill becomes a mountain at one exact height: compare how high and steep the land is instead. And remember Scafell Pike is in England, not Scotland.",
                Questions:
                [
                    new("What is the summit of a mountain?",
                        ["The very top of the mountain", "The bottom of the mountain", "A line of mountains joined together", "Low, flat land near the sea"], 0,
                        "The summit is the highest point, the very top. A line of mountains joined together is a range, and low, flat land is called lowland."),
                    new("Which sentence about hills and mountains is correct?",
                        ["A hill is always higher than a mountain", "A mountain is higher and steeper than a hill", "A hill becomes a mountain at exactly 500 m", "Mountains are flat and hills are steep"], 1,
                        "Mountains are higher and steeper than hills. There is no single height where a hill turns into a mountain, so a rule like 'exactly 500 m' is not right: compare how high and steep the land is."),
                    new("What is the highest mountain in the whole UK?",
                        ["Yr Wyddfa (Snowdon)", "Scafell Pike", "Ben Nevis", "Mount Everest"], 2,
                        "Ben Nevis in the Scottish Highlands is 1,345 m, the highest in the UK. Yr Wyddfa is the highest in Wales and Scafell Pike the highest in England. Mount Everest is the highest in the world, but it is in Asia, not the UK."),
                    new("Scafell Pike is the highest peak in which country?",
                        ["Scotland", "Wales", "Northern Ireland", "England"], 3,
                        "Scafell Pike (978 m) is in the Lake District in Cumbria, so it is the highest peak in England. Many people guess Scotland because it is in the north, but Scotland's highest peak is Ben Nevis."),
                    new("A bar chart's scale goes up in steps of 200 m. The top of a bar is exactly halfway between the 800 m line and the 1,000 m line. How high is the peak?",
                        ["900 m", "800 m", "1,000 m", "1,800 m"], 0,
                        "Halfway between 800 and 1,000 is 900, because 800 + 100 = 900 and 900 + 100 = 1,000. 800 m reads the line below the top of the bar, and 1,800 m comes from adding the two lines together."),
                    new("Which of these is an upland area in England?",
                        ["The Lake District", "Eryri (Snowdonia)", "The Scottish Highlands", "The Fens"], 0,
                        "The Lake District in Cumbria is high, mountainous land in England. Eryri is upland but it is in Wales, and the Highlands are in Scotland. The Fens in eastern England are lowland: very low, flat land."),
                    new("Why are the Pennines called the 'backbone of England'?",
                        ["They are the highest mountains in the UK", "They are a long line of hills running north to south through northern England", "They run along the south coast of England", "They form the border between England and Wales"], 1,
                        "Like a backbone, the Pennines run in a long line down the middle of northern England. They are not the highest land in the UK (Ben Nevis in Scotland is higher), and they are nowhere near the south coast."),
                    new("Three more UK mountains are Helvellyn 950 m, Ben Macdui 1,309 m and Pen y Fan 886 m. Mia ordered them from highest to lowest: Helvellyn, Ben Macdui, Pen y Fan. What is her mistake?",
                        ["Pen y Fan should come first", "Helvellyn should come last", "Ben Macdui should come first", "Pen y Fan should come before Helvellyn"], 2,
                        "1,309 m is more than 950 m, so Ben Macdui comes first. 950 has only three digits, so it is smaller than any four-digit number such as 1,309. The right order is Ben Macdui, Helvellyn, Pen y Fan. Mia was tricked because 9 is bigger than 1."),
                    new("Ben Nevis is 1,345 m high and Slieve Donard is 850 m high. How much higher is Ben Nevis?",
                        ["495 m", "345 m", "150 m", "2,195 m"], 0,
                        "Count on from 850 m: 850 to 1,000 is 150, and 1,000 to 1,345 is 345, so 150 + 345 = 495 m. 345 m and 150 m use only one part of the count, and 2,195 m comes from adding the heights instead of finding the difference."),
                    new("A walker climbs the highest peak in Scotland on Monday and the highest peak in England on Tuesday. Which day's mountain was higher, and which upland area was Tuesday's mountain in?",
                        ["Monday's; the Lake District", "Tuesday's; the Lake District", "Monday's; the Pennines", "Tuesday's; the Scottish Highlands"], 0,
                        "Monday's peak is Ben Nevis (1,345 m) and Tuesday's is Scafell Pike (978 m), so Monday's was higher. Scafell Pike is in the Lake District, not the Pennines; the Scottish Highlands are where Ben Nevis is."),
                ]),

            new LessonSpec(
                Code: "3.3",
                Title: "Rivers, Coasts and Seas around the UK",
                SpecRef: "National Curriculum KS2 · Locational knowledge: rivers, coasts and seas around the UK",
                ConceptSummary: """
                    A river starts at its source, usually on high land, and flows downhill to its mouth, where it meets the sea. The River Thames has its source in the Cotswold hills. It flows east through Oxford, Reading and London, and its mouth opens into the North Sea. A smaller river that joins a bigger one is a tributary: the River Kennet joins the Thames at Reading. Near the sea the Thames grows very wide. This wide part, where river water mixes with salty sea water, is the estuary. The UK's longest river is the River Severn, about 354 km long.

                    The coast is where the land meets the sea. A cliff is a high, steep wall of rock, like the chalk White Cliffs of Dover in Kent. A beach is a strip of sand or pebbles at the edge of the sea, and a bay is a curve in the coast where the sea reaches into the land.

                    The seas around the UK include the North Sea to the east, the Irish Sea between Great Britain and Ireland, and the English Channel to the south. The Atlantic Ocean lies to the west. To find which sea a river flows into, follow it to its mouth and see which coast it reaches.
                    """,
                DiagramSvg: RiversCoastsAndSeas,
                DiagramCaption: "On the map, find where each river reaches the coast and which sea is there. The drawing on the right follows the Thames from its source in the Cotswolds, past its tributary the Kennet, to its wide estuary and its mouth at the North Sea.",
                KeyRuleLabel: "Which sea does a river flow into?",
                KeyRuleFormula: "Follow the river from source to mouth → which coast? East = North Sea · South = English Channel · Facing Ireland = Irish Sea",
                KeyRuleNote: "Rivers always flow downhill, from the source to the mouth. Not every river fits these three: the Severn flows into the Bristol Channel, between south Wales and south-west England.",
                ExamplePrompt: "On the map, the River Mersey reaches the coast at Liverpool, on the west side of England, facing Ireland. Which sea does the Mersey flow into?",
                Steps:
                [
                    new("Step 1 · Find the mouth", "The Mersey meets the sea at Liverpool"),
                    new("Step 2 · Which coast?", "Liverpool is on England's west coast"),
                    new("Step 3 · Look across the water", "West of Liverpool, across the sea, is Ireland"),
                    new("Step 4 · Name the sea", "The sea between Great Britain and Ireland"),
                    new("Step 5 · Answer", "The Mersey flows into the Irish Sea ✓")
                ],
                CommonPitfall: "Thinking a river's mouth is where it starts, because your mouth is where words come out. A river starts at its source and ends at its mouth, where it meets the sea. Another trap: the Thames is the most famous UK river, but the Severn is longer, at about 354 km.",
                Questions:
                [
                    new("What is the source of a river?",
                        ["The place where the river starts", "The place where the river meets the sea", "A smaller river that joins a bigger one", "The wide, salty part near the sea"], 0,
                        "The source is where a river begins, often on hills. Where it meets the sea is the mouth (a common mix-up), a smaller joining river is a tributary and the wide part near the sea is the estuary."),
                    new("The River Kennet flows into the River Thames at Reading. What is the River Kennet?",
                        ["The source of the Thames", "A tributary of the Thames", "The estuary of the Thames", "The mouth of the Thames"], 1,
                        "A tributary is a smaller river that joins a bigger one, and the Kennet joins the Thames at Reading. The Thames's source is in the Cotswold hills, and its estuary and mouth are by the North Sea."),
                    new("Where is the source of the River Thames?",
                        ["In London", "In the North Sea", "In the Cotswold hills", "In the mountains of Wales"], 2,
                        "The Thames starts in the Cotswold hills and flows east. London is a city it flows through, the North Sea is where it ends, and the mountains of mid Wales are where the River Severn starts."),
                    new("Which is the longest river in the UK?",
                        ["The River Thames", "The River Severn", "The River Mersey", "The River Kennet"], 1,
                        "The River Severn is the longest, at about 354 km. The Thames is the most famous and only a little shorter, which is why many people guess it."),
                    new("The River Tyne flows east through Newcastle and reaches the sea on the east coast of England. Which sea does it flow into?",
                        ["The North Sea", "The Irish Sea", "The English Channel", "The Atlantic Ocean"], 0,
                        "The east coast of England faces the North Sea, so the Tyne flows into the North Sea. The Irish Sea is on the west side of England, between Great Britain and Ireland."),
                    new("The River Exe flows south through Exeter and reaches the sea on the south coast of England. Which sea does it flow into?",
                        ["The North Sea", "The Irish Sea", "The English Channel", "The Bristol Channel"], 2,
                        "The south coast of England faces the English Channel, so that is where the Exe ends. The Bristol Channel is on the north side of Devon, where the River Severn flows out."),
                    new("The White Cliffs of Dover are an example of which coastal feature?",
                        ["A beach", "A bay", "An estuary", "A cliff"], 3,
                        "A cliff is a high, steep wall of rock at the coast, and the White Cliffs of Dover are made of white chalk. A beach is low sand or pebbles, and a bay is a curve where the sea reaches into the land."),
                    new("Which sentence about the River Thames is correct?",
                        ["It flows west through London to the Irish Sea", "It flows east through London to the North Sea", "It starts in London and ends in the Cotswolds", "It flows south from London to the English Channel"], 1,
                        "The Thames rises in the Cotswolds, flows east through London and reaches the North Sea. 'Starts in London and ends in the Cotswolds' gets the source and the mouth the wrong way round."),
                    new("Spot the mistake: 'A bay is a high, steep wall of rock at the edge of the sea.' Which correction is right?",
                        ["That is a cliff; a bay is a curve where the sea reaches into the land", "That is a beach; a bay is the place where a river starts", "That is an estuary; a bay is a tall hill beside the sea", "That is a mouth; a bay is a smaller river joining a big one"], 0,
                        "A high, steep wall of rock is a cliff. A bay is a curved part of the coast where the sea reaches into the land, often with a beach. The other answers mix up river words with coast words."),
                    new("A boat sails out of the mouth of the River Thames into the North Sea. It goes south past the White Cliffs of Dover, then turns west along England's south coast. Which sea is it sailing in now?",
                        ["The North Sea", "The Irish Sea", "The English Channel", "The Thames estuary"], 2,
                        "England's south coast faces the English Channel, so after passing Dover and turning west the boat is in the Channel. The North Sea is where it started: the trap is forgetting that the boat has gone round the corner of Kent."),
                ]),
        ]);

    private const string CitiesAndCountiesMap = """
        <svg viewBox="0 0 400 320" class="diagram-svg" role="img" aria-label="Sketch map of the UK with ten major cities marked as dots: Glasgow and Edinburgh in Scotland, Belfast in Northern Ireland, Cardiff in Wales, and Liverpool, Manchester, Leeds, Birmingham, Bristol and London in England. The counties Cumbria, Yorkshire, Kent and Cornwall are labelled. A green arrow goes from Birmingham up and to the left to Liverpool, showing Liverpool is north-west of Birmingham. A compass rose shows the 8 points, and a box lists the six counties of Northern Ireland.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">UK cities, counties and compass directions</text>
          <polygon points="69,136 66,141 53,143 49,147 44,156 54,159 47,169 23,168 19,178 30,183 19,195 38,201 35,203 24,220 24,224 14,233 16,240 26,254 54,246 77,233 87,232 89,220 93,208 91,199 92,196 89,183 86,177 91,176 95,170 99,170 103,166 101,158 97,157 96,152 90,140 82,141 76,142" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1"/>
          <polygon points="90,140 96,152 97,157 101,158 103,166 99,170 95,170 91,176 88,175 82,174 75,171 70,173 65,171 60,168 55,163 62,159 67,152 71,146 76,142 82,141" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1"/>
          <polygon points="139,37 145,38 144,44 131,57 132,61 126,70 124,73 135,68 146,66 163,66 167,72 162,83 155,96 148,103 153,108 146,116 141,118 155,117 163,124 171,138 174,147 180,159 188,162 197,173 198,185 200,190 205,203 202,210 207,209 221,209 228,216 229,223 222,238 215,245 211,251 208,254 224,256 222,263 216,270 203,275 196,272 179,274 165,275 155,280 147,275 139,278 134,290 126,286 114,291 107,298 98,295 109,284 118,275 119,266 126,265 137,261 146,257 152,248 143,253 137,255 129,248 122,250 116,248 111,249 106,245 105,240 116,234 127,225 126,213 115,213 121,206 118,201 118,195 125,194 131,197 140,197 144,200 145,195 145,182 148,175 142,176 135,162 139,151 144,148 135,148 121,152 113,158 108,147 117,133 115,118 109,129 96,138 100,123 102,104 89,95 96,87 96,72 104,60 107,50 111,38 123,41 133,39" fill="#DBEAFE" stroke="#2563EB" stroke-width="1"/>
          <polyline points="145,148 153,144 160,138 159,131 163,124" fill="none" stroke="#0F172A" stroke-width="1.2" stroke-dasharray="3 2"/>
          <polyline points="144,200 145,208 144,219 145,228 146,236 150,242 152,248" fill="none" stroke="#0F172A" stroke-width="1.2" stroke-dasharray="3 2"/>
          <defs><marker id="nwArrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto"><path d="M 0 0 L 10 5 L 0 10 z" fill="#059669"/></marker></defs>
          <line x1="165" y1="222" x2="149" y2="199" stroke="#059669" stroke-width="2.2" marker-end="url(#nwArrow)"/>
          <g fill="#B45309" font-size="10.5" font-style="italic">
            <text x="158" y="161" text-anchor="middle">Cumbria</text>
            <text x="170" y="171" text-anchor="middle">Yorkshire</text>
            <text x="207" y="265" text-anchor="middle">Kent</text>
            <text x="112" y="312" text-anchor="middle">Cornwall</text>
          </g>
          <g fill="#0F172A">
            <circle cx="196" cy="252" r="3"/><circle cx="165" cy="222" r="3"/><circle cx="159" cy="193" r="3"/><circle cx="146" cy="195" r="3"/><circle cx="171" cy="183" r="3"/>
            <circle cx="153" cy="254" r="3"/><circle cx="143" cy="253" r="3"/><circle cx="124" cy="121" r="3"/><circle cx="142" cy="118" r="3"/><circle cx="94" cy="159" r="3"/>
          </g>
          <g fill="none" stroke="#0F172A" stroke-width="1.2">
            <circle cx="196" cy="252" r="6"/><circle cx="143" cy="253" r="6"/><circle cx="142" cy="118" r="6"/><circle cx="94" cy="159" r="6"/>
          </g>
          <g fill="#0F172A" font-size="10.5">
            <text x="202" y="245">London</text>
            <text x="171" y="226">Birmingham</text>
            <text x="164" y="201">Manchester</text>
            <text x="141" y="189" text-anchor="end" fill="#047857" font-weight="700">Liverpool</text>
            <text x="176" y="184">Leeds</text>
            <text x="158" y="264">Bristol</text>
            <text x="136" y="243" text-anchor="end">Cardiff</text>
            <text x="119" y="112" text-anchor="end">Glasgow</text>
            <text x="149" y="111">Edinburgh</text>
            <text x="86" y="163" text-anchor="end">Belfast</text>
          </g>
          <g stroke="#64748B" stroke-width="1.2">
            <line x1="322" y1="54" x2="322" y2="130"/><line x1="284" y1="92" x2="360" y2="92"/>
            <line x1="297" y1="67" x2="347" y2="117" stroke-dasharray="3 2"/><line x1="347" y1="67" x2="297" y2="117" stroke-dasharray="3 2"/>
          </g>
          <g fill="#0F172A" font-size="11" font-weight="700" text-anchor="middle">
            <text x="322" y="48">N</text><text x="322" y="144">S</text><text x="370" y="96">E</text><text x="274" y="96">W</text>
          </g>
          <g fill="#64748B" font-size="10.5" text-anchor="middle">
            <text x="355" y="62">NE</text><text x="355" y="129">SE</text><text x="289" y="129">SW</text><text x="289" y="62" fill="#047857" font-weight="700">NW</text>
          </g>
          <rect x="252" y="156" width="142" height="74" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <circle cx="264" cy="171" r="3" fill="#0F172A"/><text x="275" y="175" fill="#0F172A" font-size="10.5">city</text>
          <circle cx="264" cy="188" r="3" fill="#0F172A"/><circle cx="264" cy="188" r="6" fill="none" stroke="#0F172A" stroke-width="1.2"/><text x="275" y="192" fill="#0F172A" font-size="10.5">capital city</text>
          <text x="258" y="209" fill="#B45309" font-size="10.5" font-style="italic">Kent</text><text x="285" y="209" fill="#0F172A" font-size="10.5">= county (an area)</text>
          <line x1="258" y1="222" x2="280" y2="222" stroke="#0F172A" stroke-width="1.2" stroke-dasharray="3 2"/><text x="285" y="226" fill="#0F172A" font-size="10.5">border</text>
          <rect x="252" y="238" width="142" height="78" rx="6" fill="#EDE9FE" stroke="#7C3AED"/>
          <text x="323" y="253" text-anchor="middle" fill="#6D28D9" font-size="10.5" font-weight="700">Northern Ireland's</text>
          <text x="323" y="266" text-anchor="middle" fill="#6D28D9" font-size="10.5" font-weight="700">6 counties</text>
          <text x="323" y="281" text-anchor="middle" fill="#0F172A" font-size="10.5">Antrim, Armagh, Down,</text>
          <text x="323" y="295" text-anchor="middle" fill="#0F172A" font-size="10.5">Fermanagh, Tyrone,</text>
          <text x="323" y="309" text-anchor="middle" fill="#0F172A" font-size="10.5">Londonderry</text>
        </svg>
        """;

    private const string HighestPeaksBarChart = """
        <svg viewBox="0 0 400 300" class="diagram-svg" role="img" aria-label="Bar chart of the highest peak in each UK country, on a scale from 0 to 1,400 metres in steps of 200. Ben Nevis in the Scottish Highlands is 1,345 m, Yr Wyddfa (Snowdon) in Eryri, Wales, is 1,085 m, Scafell Pike in the Lake District, England, is 978 m and Slieve Donard in the Mourne Mountains, Northern Ireland, is 850 m. A dashed line shows Yr Wyddfa is 107 m higher than Scafell Pike.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Highest peak in each UK country</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="62" y1="50" x2="392" y2="50"/><line x1="62" y1="78.6" x2="392" y2="78.6"/><line x1="62" y1="107.1" x2="392" y2="107.1"/><line x1="62" y1="135.7" x2="392" y2="135.7"/>
            <line x1="62" y1="164.3" x2="392" y2="164.3"/><line x1="62" y1="192.9" x2="392" y2="192.9"/><line x1="62" y1="221.4" x2="392" y2="221.4"/>
          </g>
          <g fill="#64748B" font-size="10.5" text-anchor="end">
            <text x="57" y="54">1,400</text><text x="57" y="82.6">1,200</text><text x="57" y="111.1">1,000</text><text x="57" y="139.7">800</text>
            <text x="57" y="168.3">600</text><text x="57" y="196.9">400</text><text x="57" y="225.4">200</text><text x="57" y="254">0</text>
          </g>
          <text x="16" y="150" text-anchor="middle" fill="#64748B" font-size="10.5" transform="rotate(-90 16 150)">height in metres (m)</text>
          <rect x="78" y="57.9" width="50" height="192.1" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.5"/>
          <rect x="160" y="95" width="50" height="155" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <rect x="242" y="110.3" width="50" height="139.7" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5"/>
          <rect x="324" y="128.6" width="50" height="121.4" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.5"/>
          <line x1="62" y1="250" x2="392" y2="250" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="62" y1="46" x2="62" y2="250" stroke="#0F172A" stroke-width="1.5"/>
          <g font-size="10.5" font-weight="700" text-anchor="middle">
            <text x="103" y="74" fill="#0F766E">1,345 m</text><text x="185" y="124" fill="#B45309">1,085 m</text>
            <text x="267" y="126" fill="#1D4ED8">978 m</text><text x="349" y="145" fill="#6D28D9">850 m</text>
          </g>
          <line x1="210" y1="95" x2="300" y2="95" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4 3"/>
          <line x1="298" y1="96" x2="298" y2="109" stroke="#D97706" stroke-width="1.5"/>
          <text x="304" y="104" fill="#B45309" font-size="10.5" font-weight="700">107 m</text>
          <g font-size="10.5" text-anchor="middle" fill="#0F172A">
            <text x="103" y="264" font-weight="700">Ben Nevis</text><text x="185" y="264" font-weight="700">Yr Wyddfa</text>
            <text x="267" y="264" font-weight="700">Scafell Pike</text><text x="349" y="264" font-weight="700">Slieve Donard</text>
            <text x="103" y="277">Scotland</text><text x="185" y="277">Wales</text><text x="267" y="277">England</text><text x="349" y="277">N. Ireland</text>
          </g>
          <g font-size="10.5" text-anchor="middle" fill="#64748B">
            <text x="103" y="290">Highlands</text><text x="185" y="290">Eryri (Snowdonia)</text><text x="267" y="290">Lake District</text><text x="349" y="290">Mourne Mountains</text>
          </g>
        </svg>
        """;

    private const string RiversCoastsAndSeas = """
        <svg viewBox="0 0 400 300" class="diagram-svg" role="img" aria-label="Left: sketch map of the seas around England and Wales. The North Sea is to the east, the Irish Sea is between Great Britain and Ireland, and the English Channel is to the south. The River Thames flows east through London to the North Sea, the River Severn flows from mid Wales into England and on to the labelled Bristol Channel, the River Mersey reaches the Irish Sea at Liverpool, marked with a dot, and the White Cliffs of Dover are marked on the Kent coast. Right: a not-to-scale drawing of the River Thames, with its source in the Cotswold hills, Oxford, the River Kennet joining as a tributary at Reading, London, then the wide estuary and the mouth opening into the North Sea.">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Rivers, coasts and seas around the UK</text>
          <rect x="10" y="36" width="228" height="254" fill="#DBEAFE" stroke="#CBD5E1"/>
          <polygon points="10,177 16,177 21,160 26,142 23,129 24,124 20,106 16,97 23,95 29,87 35,87 40,80 38,69 33,67 31,60 22,44 10,45" fill="#F8FAFC" stroke="#64748B" stroke-width="1"/>
          <polygon points="141,36 143,40 147,53 157,71 169,76 183,92 184,108 188,115 194,134 190,145 198,143 219,143 230,153 231,163 221,186 210,195 204,204 199,208 223,211 220,222 211,231 192,239 181,235 156,237 135,240 120,246 107,240 95,244 88,261 75,255 58,262 47,273 34,268 50,253 63,238 65,227 76,224 93,219 106,212 115,200 101,207 92,210 80,200 70,203 60,199 54,201 46,196 44,188 60,180 77,166 76,149 58,150 68,138 64,132 64,123 74,122 83,126 97,126 103,130 104,123 104,105 109,94 99,95 89,76 95,59 103,56 89,54 68,60 56,69 48,53 60,36 37,36 31,40 32,36" fill="#F8FAFC" stroke="#64748B" stroke-width="1"/>
          <polyline points="131,197 140,197 152,195 155,201 159,207 166,205 169,207 177,210 182,206 185,206 195,208 205,207" fill="none" stroke="#2563EB" stroke-width="2"/>
          <polyline points="139,209 150,210 159,207" fill="none" stroke="#2563EB" stroke-width="1.2"/>
          <polyline points="86,163 97,162 101,155 112,153 121,161 126,176 128,184 125,190 115,200" fill="none" stroke="#2563EB" stroke-width="2"/>
          <polyline points="128,123 116,124 112,126 105,121" fill="none" stroke="#2563EB" stroke-width="2"/>
          <polyline points="223,211 220,222" fill="none" stroke="#D97706" stroke-width="3.5"/>
          <circle cx="181" cy="205" r="2.5" fill="#0F172A"/>
          <circle cx="107" cy="118" r="2.5" fill="#0F172A"/>
          <text x="101" y="120" text-anchor="end" fill="#0F172A" font-size="10.5">Liverpool</text>
          <g font-size="10.5" font-style="italic" fill="#1D4ED8" text-anchor="middle">
            <text x="48" y="214">Bristol</text><text x="48" y="226">Channel</text>
          </g>
          <g font-size="10.5" font-weight="700" fill="#1D4ED8">
            <text x="168" y="190" text-anchor="middle">River Thames</text>
            <text x="131" y="170">River Severn</text>
            <text x="116" y="115">River Mersey</text>
          </g>
          <text x="181" y="223" text-anchor="middle" fill="#0F172A" font-size="10.5">London</text>
          <g font-size="10.5" fill="#B45309" font-weight="700" text-anchor="end">
            <text x="236" y="250">White Cliffs</text><text x="236" y="262">of Dover</text>
          </g>
          <g font-size="11" font-weight="700" font-style="italic" fill="#1D4ED8" text-anchor="middle">
            <text x="210" y="84">North Sea</text><text x="56" y="104">Irish Sea</text><text x="140" y="270">English Channel</text>
          </g>
          <rect x="246" y="36" width="149" height="254" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="320" y="52" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">River Thames</text>
          <text x="320" y="64" text-anchor="middle" fill="#64748B" font-size="10">(not to scale)</text>
          <polygon points="300,100 322,74 344,100" fill="#CCFBF1" stroke="#0D9488" stroke-width="1.2"/>
          <text x="297" y="96" text-anchor="end" fill="#0F766E" font-size="10.5">Cotswolds</text>
          <rect x="246" y="268" width="149" height="22" fill="#DBEAFE" stroke="#CBD5E1"/>
          <polygon points="335,244 341,244 358,268 300,268" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.2"/>
          <path d="M 330 90 C 322 112 346 124 334 146 C 324 166 346 178 336 198 C 326 218 348 228 338 244" fill="none" stroke="#2563EB" stroke-width="3"/>
          <path d="M 252 182 C 280 182 310 196 336 198" fill="none" stroke="#2563EB" stroke-width="1.8"/>
          <circle cx="330" cy="90" r="3.5" fill="#059669"/>
          <circle cx="334" cy="146" r="2.5" fill="#0F172A"/><circle cx="336" cy="198" r="2.5" fill="#0F172A"/><circle cx="338" cy="244" r="2.5" fill="#0F172A"/>
          <text x="348" y="90" fill="#047857" font-size="10.5" font-weight="700">source</text>
          <g fill="#0F172A" font-size="10.5">
            <text x="344" y="150">Oxford</text><text x="346" y="202">Reading</text><text x="348" y="248">London</text>
          </g>
          <text x="252" y="174" fill="#6D28D9" font-size="10.5" font-weight="700">tributary</text>
          <text x="252" y="212" fill="#6D28D9" font-size="10.5">River Kennet</text>
          <text x="296" y="260" text-anchor="end" fill="#B45309" font-size="10.5" font-weight="700">estuary</text>
          <text x="375" y="262" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">mouth</text>
          <text x="320" y="283" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700" font-style="italic">North Sea</text>
        </svg>
        """;
}
