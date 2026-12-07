namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_H2
{
    public static TopicSpec Topic => new(
        SubjectCode: "HIST", YearGroup: 3, Code: "Y3-H2",
        Title: "Clues from an ancient settlement", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Read the clues left by everyday life",
                SpecRef: "ExaLearn · Year 3 History · Archaeological evidence",
                ConceptSummary: "Archaeologists are detectives of the past! When they excavate an ancient farming settlement, they look carefully at objects left behind in the ground and where each object was found. First, observe what you can actually see — its material, shape, and marks like soot or wear. Next, use those clues to suggest how people lived, such as grinding grain for flour, sewing warm clothes, cooking over a hearth, or building timber roundhouses.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Four archaeological clues from an ancient settlement: grinding stone with grain, bone needle with eye, soot-marked cooking pot, and ring of wooden postholes">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#FFFBEB" stroke="#D97706" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#78350F" font-size="14" font-weight="700">Archaeology Clue Board: What Each Find Tells Us</text>
                    <g transform="translate(20,42)">
                      <rect width="118" height="166" rx="10" fill="#FFFFFF" stroke="#E2E8F0" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#92400E" font-size="11.5" font-weight="800">Grinding Grain</text>
                      <ellipse cx="59" cy="88" rx="36" ry="16" fill="#CBD5E1" stroke="#475569" stroke-width="1.8"/>
                      <ellipse cx="59" cy="84" rx="24" ry="8" fill="#E2E8F0" stroke="#64748B" stroke-width="1.2"/>
                      <ellipse cx="52" cy="70" rx="14" ry="8" fill="#94A3B8" stroke="#334155" stroke-width="1.5"/>
                      <circle cx="72" cy="85" r="2" fill="#D97706"/><circle cx="67" cy="88" r="2" fill="#D97706"/><circle cx="76" cy="87" r="2" fill="#D97706"/>
                      <text x="59" y="130" text-anchor="middle" fill="#1E293B" font-size="10.5" font-weight="600">Worn stone</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="9.5">with cereal grain</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">traces inside</text>
                    </g>
                    <g transform="translate(148,42)">
                      <rect width="118" height="166" rx="10" fill="#FFFFFF" stroke="#E2E8F0" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#065F46" font-size="11.5" font-weight="800">Making Clothes</text>
                      <path d="M 26 98 L 92 58 L 96 63 L 32 104 Z" fill="#FEF3C7" stroke="#92400E" stroke-width="1.6"/>
                      <circle cx="88" cy="64" r="3" fill="#FFFFFF" stroke="#92400E" stroke-width="1.4"/>
                      <path d="M 88 64 Q 102 74 92 94 Q 82 108 104 106" fill="none" stroke="#059669" stroke-width="2" stroke-dasharray="4 2"/>
                      <text x="59" y="130" text-anchor="middle" fill="#1E293B" font-size="10.5" font-weight="600">Bone needle</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="9.5">with an eye for</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">pulling thread</text>
                    </g>
                    <g transform="translate(276,42)">
                      <rect width="118" height="166" rx="10" fill="#FFFFFF" stroke="#E2E8F0" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#991B1B" font-size="11.5" font-weight="800">Cooking Food</text>
                      <path d="M 38 62 Q 30 96 44 106 L 74 106 Q 88 96 80 62 Z" fill="#D97706" stroke="#78350F" stroke-width="1.8"/>
                      <ellipse cx="59" cy="62" rx="21" ry="6" fill="#FDE68A" stroke="#78350F" stroke-width="1.5"/>
                      <path d="M 40 94 Q 59 109 78 94 L 74 106 L 44 106 Z" fill="#334155" fill-opacity="0.7"/>
                      <path d="M 52 46 Q 55 38 52 32 M 64 48 Q 67 40 64 34" fill="none" stroke="#94A3B8" stroke-width="1.8"/>
                      <text x="59" y="130" text-anchor="middle" fill="#1E293B" font-size="10.5" font-weight="600">Clay pot</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="9.5">soot outside &amp;</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">food traces inside</text>
                    </g>
                    <g transform="translate(404,42)">
                      <rect width="118" height="166" rx="10" fill="#FFFFFF" stroke="#E2E8F0" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="800">Building Shelter</text>
                      <circle cx="59" cy="78" r="28" fill="none" stroke="#94A3B8" stroke-width="1.5" stroke-dasharray="4 3"/>
                      <g fill="#78350F">
                        <circle cx="59" cy="50" r="4.5"/><circle cx="79" cy="58" r="4.5"/><circle cx="87" cy="78" r="4.5"/>
                        <circle cx="79" cy="98" r="4.5"/><circle cx="59" cy="106" r="4.5"/><circle cx="39" cy="98" r="4.5"/>
                        <circle cx="31" cy="78" r="4.5"/><circle cx="39" cy="58" r="4.5"/>
                      </g>
                      <text x="59" y="130" text-anchor="middle" fill="#1E293B" font-size="10.5" font-weight="600">Ring of postholes</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="9.5">shows roundhouse</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">timber walls</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Archaeologists link each physical clue — wear, soot, holes, and shape — to the everyday activity it supported.",
                KeyRuleLabel: "Observation vs inference",
                KeyRuleFormula: "1. Observe the object carefully  →  2. Suggest its use  →  3. Explain your evidence",
                KeyRuleNote: "Objects show what people made and did, but one object alone cannot tell us its owner's name or feelings.",
                ExamplePrompt: "During a dig at a prehistoric farming village, archaeologists uncover a worn stone bowl, a carved bone needle, a blackened clay pot, and a circle of dark postholes. What everyday activities do they point to?",
                Steps:
                [
                    new("Describe what you can directly see", "Note physical facts first: grain traces on a worn stone, a tiny eye in a bone needle, black soot on the outside of a pot, and dark circular postholes in the earth."),
                    new("Link clues to daily tasks", "Grain + worn stone suggests grinding flour; an eyed needle suggests sewing hides or cloth; soot + food traces point to cooking over fire; postholes trace the walls of a roundhouse."),
                    new("Combine clues cautiously", "Remember that wooden posts rot away while the dark soil holes remain — and stay honest about what evidence CANNOT prove (such as names).")
                ],
                CommonPitfall: "Treating a wild guess — like 'the owner loved sewing' or 'the maker was famous' — as a proven historical fact instead of separating observation from inference.",
                Questions:
                [
                    new("Archaeologists find a heavy stone with a smooth hollow worn into it and tiny traces of wheat grain. Which activity does this support?",
                        ["Grinding grain into flour", "Sewing woollen cloaks", "Building a wooden roof", "Hunting fish in a river"], 0,
                        "The worn grinding surface and wheat residue together are strong clues that people ground grain into flour."),
                    new("Why does a sharp piece of bone with a small drilled hole ('eye') at one end suggest making clothes?",
                        ["Because bone is always dyed bright blue", "Because the eye lets thread be pulled through hides or cloth to stitch pieces together", "Because needles were used for digging postholes", "Because clothes were made out of solid bone"], 1,
                        "An eye at the blunt end of a sharp bone needle allows thread to pass through and stitch cloth or animal skins."),
                    new("A clay pot has black soot marks on the outside and burnt food traces stuck inside. What was it most likely used for?",
                        ["Storing dry pebbles", "Measuring wind direction", "Cooking food over a fire", "Holding up a roof beam"], 2,
                        "Soot on the outside shows heat from a fire, while food residue inside confirms it held meals being cooked."),
                    new("Wooden roundhouse walls rotted away thousands of years ago. What clue in the soil can still show archaeologists the circular outline of the house?",
                        ["Fresh green leaves", "A glass windowpane", "Printed house numbers", "A ring of dark postholes where the upright timber posts once stood"], 3,
                        "Even after wooden posts decay, the darker soil filling the deep holes leaves a clear ring showing the roundhouse shape."),
                    new("Which statement is a direct OBSERVATION you can see with your own eyes, rather than a guess?",
                        ["There is a small round hole drilled through one end of this bone needle", "The person who owned this needle loved sewing every evening", "Everyone in the village wore identical red tunics", "The maker of this needle was the richest villager"], 0,
                        "You can directly observe the drilled hole; feelings, fashions, and fame cannot be seen in a single needle."),
                    new("Why do archaeologists carefully draw and record the exact spot where each object is found before lifting it out?",
                        ["To make the object worth more money", "Because objects found close together (like a hearth, pot, and grinding stone) help explain how that space was used", "So they can guess the owner's first name", "To make every find look brand new"], 1,
                        "Context matters: finding a pot right next to hearth ash and grain tells a much richer story than a lone pot on a table."),
                    new("Which pair of clues found together gives the strongest evidence that villagers grew and cooked cereal crops?",
                        ["A pebble and a dry twig", "Two empty buckets", "A worn grinding stone with grain traces and a soot-marked cooking pot", "A modern coin and a brick"], 2,
                        "Multiple linked finds — grinding grain and cooking food — work together to strengthen an archaeological explanation."),
                    new("Why are bone needles and clay pots found much more often than woollen tunics from ancient settlements?",
                        ["Ancient people never wore clothes", "Cloth and wood rot away easily in damp soil, while stone, fired clay, and bone survive much longer", "Wool turns into iron underground", "Archaeologists throw cloth away"], 1,
                        "Organic materials like fabric and timber decay quickly in soil, whereas pottery and stone can survive for millennia."),
                    new("A student says: 'This cooking pot proves the village chief hated soup.' Why would a historian disagree?",
                        ["Because a single pot can show cooking happened, but it cannot tell us anyone's name, rank, or personal feelings", "Because soup was never invented", "Because pots cannot get soot on them", "Because chiefs never ate food"], 0,
                        "Physical finds tell us about tools and daily life, not private opinions or feelings unless written records exist."),
                    new("When explaining an ancient find in a museum label, what are the three best steps to follow?",
                        ["Guess the owner's name, pick a price, and hide the cracks", "Describe what you see, suggest its likely use, and explain the clue that supports your idea", "Only write a single word with no reason", "Assume every find was a royal crown"], 1,
                        "Good historical enquiry always links direct observation, a sensible suggestion, and the evidence behind it.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Put the layers of a settlement in order",
                SpecRef: "ExaLearn · Year 3 History · Stratigraphy & chronological order",
                ConceptSummary: "When archaeologists dig straight down into the earth, they often see stripes of different soil stacked like layers in a cake. If the ground has not been disturbed, the deepest layer at the bottom was laid down FIRST (oldest), and newer layers piled up on top over time. Sometimes people later dug a rubbish pit that sliced down through older layers — and a pit MUST be newer than every layer it cuts through!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Archaeological trench cross-section showing undisturbed layers from bottom to top: Clay floor (1st), Ash layer (2nd), Covering soil (3rd), cut through by a Later Pit (4th)">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Dig Trench Cross-Section: Oldest at Bottom, Pit Cut Last!</text>
                    <g transform="translate(26,44)">
                      <rect x="0" y="0" width="290" height="14" fill="#86EFAC"/>
                      <rect x="0" y="14" width="290" height="46" fill="#A16207" fill-opacity="0.72"/>
                      <rect x="0" y="60" width="290" height="36" fill="#64748B" fill-opacity="0.8"/>
                      <rect x="0" y="96" width="290" height="44" fill="#F59E0B" fill-opacity="0.75"/>
                      <rect x="0" y="140" width="290" height="26" fill="#D6D3D1"/>
                      <path d="M 184 14 L 194 128 Q 222 138 250 128 L 260 14 Z" fill="#44403C" stroke="#FEF08A" stroke-width="2.5" stroke-dasharray="5 3"/>
                      <text x="92" y="42" text-anchor="middle" fill="#FFFFFF" font-size="12" font-weight="700">3. Covering soil (newer)</text>
                      <text x="92" y="82" text-anchor="middle" fill="#FFFFFF" font-size="12" font-weight="700">2. Dark ash layer</text>
                      <text x="92" y="122" text-anchor="middle" fill="#78350F" font-size="12" font-weight="800">1. Clay floor (oldest)</text>
                      <text x="222" y="76" text-anchor="middle" fill="#FEF08A" font-size="11.5" font-weight="800">4. Later</text>
                      <text x="222" y="92" text-anchor="middle" fill="#FEF08A" font-size="11.5" font-weight="800">pit cut</text>
                      <rect x="0" y="14" width="290" height="152" fill="none" stroke="#334155" stroke-width="2"/>
                    </g>
                    <g transform="translate(334,48)">
                      <rect x="0" y="0" width="184" height="162" rx="10" fill="#EFF6FF" stroke="#93C5FD" stroke-width="1.5"/>
                      <text x="92" y="23" text-anchor="middle" fill="#1E3A8A" font-size="12.5" font-weight="800">Order of Events</text>
                      <text x="14" y="48" fill="#1E293B" font-size="11.5" font-weight="700">1st: Clay floor built</text>
                      <text x="14" y="72" fill="#1E293B" font-size="11.5" font-weight="700">2nd: Fire left ash on top</text>
                      <text x="14" y="96" fill="#1E293B" font-size="11.5" font-weight="700">3rd: Soil covered the ash</text>
                      <text x="14" y="120" fill="#B45309" font-size="11.5" font-weight="800">4th: Pit dug through all 3!</text>
                      <text x="14" y="147" fill="#64748B" font-size="10">Gives order — not exact year!</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Undisturbed layers build up from oldest (bottom) to newest (top); a pit slicing through them must have been dug last.",
                KeyRuleLabel: "Reading soil layers (stratigraphy)",
                KeyRuleFormula: "Bottom layer = oldest  →  Top layer = newer  →  A cut or pit = newer than everything it slices",
                KeyRuleNote: "Soil layers tell you the relative order (what came before or after), not the exact calendar year on their own.",
                ExamplePrompt: "In an archaeological trench, a hard clay floor lies underneath a stripe of dark ash, with brown soil covering the ash. A deep pit cuts down through all three layers. Put the four events in order from earliest to latest!",
                Steps:
                [
                    new("Start at the bottom undisturbed layer", "The clay floor lies beneath everything else, so people built and walked on the clay floor first."),
                    new("Move upwards layer by layer", "Dark ash sits directly on top of the clay floor (2nd), and covering soil built up over the ash after the fire (3rd)."),
                    new("Place any cuts last", "Because the pit slices right through the soil, ash, and clay floor, those three layers already had to exist — so the pit was dug 4th (last)!")
                ],
                CommonPitfall: "Thinking a pit is oldest just because its bottom reaches deep down — always check which layers the sides of the pit slice through!",
                Questions:
                [
                    new("In undisturbed ground, where do archaeologists usually find the OLDEST layer?",
                        ["At the bottom, underneath the newer layers", "Right at the grassy surface", "Always floating halfway up", "In whichever layer has the brightest colour"], 0,
                        "New layers pile up on top of older ones over time, so the deepest undisturbed layer formed earliest."),
                    new("In the trench diagram, a thick blanket of brown soil lies undisturbed directly over the dark ash layer. Which came later?",
                        ["The ash layer came after the soil", "The brown soil formed after the ash layer", "Both appeared at the exact same second", "Neither layer can be ordered"], 1,
                        "Material lying undisturbed on top of another deposit must have settled there later."),
                    new("A deep ditch cuts right through an old stone wall and breaks it in half. Which was made LATER?",
                        ["The stone wall", "Both were built at once", "The ditch, because the wall already had to be there to be cut through", "It is impossible to tell"], 2,
                        "A cut or pit can only slice through layers or walls that already exist, so the cut is always later."),
                    new("Put the four events in our trench in order from EARLIEST to LATEST:",
                        ["Pit, soil, ash, clay floor", "Ash, pit, clay floor, soil", "Soil, clay floor, pit, ash", "Clay floor, ash, covering soil, pit"], 3,
                        "The clay floor came first, then ash settled on it, then soil covered the ash, and finally the pit cut all three."),
                    new("Layers show that Floor A is older than Floor B, and no dated coins or science tests have been done yet. What do you know?",
                        ["You know the relative order (Floor A came first), but NOT the exact calendar year", "Floor A was definitely built in the year 1066", "Floor B is exactly 100 years newer", "Floor A and Floor B were built on the same day"], 0,
                        "Soil layers reveal relative order (earlier vs later), while exact calendar dates require dated finds or scientific dating."),
                    new("Why do archaeologists carefully sketch and photograph the trench wall BEFORE digging away each layer?",
                        ["To make the dirt change colour", "Because once you dig layers away, their original positions and cuts are gone forever", "To make every find the exact same age", "So they can put the soil back in reverse order"], 1,
                        "Excavation removes layers permanently, so recording every layer's position first preserves the evidence."),
                    new("A pot found inside the later pit sits just as deep as the ancient clay floor beside it. Is the pot as old as the clay floor?",
                        ["Yes — same depth always means same age", "Yes — clay pots are always the oldest find", "No — the pot was dropped into the later pit, so it is younger than the clay floor the pit cut through", "Only if the pot is broken"], 2,
                        "Because the pit was dug AFTER the clay floor, objects dropped into that pit are younger even if they sit at the same depth!"),
                    new("Which clue proves a fire happened AFTER the clay floor was laid?",
                        ["The dark ash layer sits directly on top of the clay floor", "The pit is round", "Grass grows at the top", "Soil is brown"], 0,
                        "Because the ash rests directly above the undisturbed clay floor, the clay floor must have existed before the burning."),
                    new("An undisturbed cobbled path lies underneath a brick courtyard, and a modern water pipe trench cuts through both. Which came FIRST?",
                        ["The water pipe", "The cobbled path", "The brick courtyard", "All three at once"], 1,
                        "The cobbled path is at the bottom (1st), the brick courtyard covers it (2nd), and the pipe trench cuts both (3rd)."),
                    new("What special word describes putting historical events in order from earliest to latest without knowing exact years?",
                        ["Relative order (chronological sequence)", "Random sorting", "Guesswork", "Alphabetical order"], 0,
                        "Relative order arranges events from earliest to latest based on evidence like layers and cuts.")
                ])
        ]);
}
