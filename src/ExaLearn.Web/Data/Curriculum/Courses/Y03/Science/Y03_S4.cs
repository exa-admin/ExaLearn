namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_S4
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 3, Code: "Y3-S4",
        Title: "Magnets and magnetic forces", DisplayOrder: 4,
        Lessons:
    [
        new LessonSpec(
            Code: "4.1",
            Title: "Which way will the magnet trolley roll?",
            SpecRef: "National Curriculum KS2 · Year 3 · Forces and magnets",
            ConceptSummary: """
                A magnet can give another magnet a push or a pull across a gap. The space around a magnet where you can feel its force is called a magnetic field. The force is strongest close to the poles. A bar magnet has a north pole at one end and a south pole at the other.

                Imagine two toy trolleys with magnets fixed on top. Hold the left trolley still. If the nearest ends are north and south, they attract and the free trolley rolls closer. Turn one magnet round and the nearest ends match. They repel and the free trolley rolls away.
                """,
            DiagramSvg: MagnetTrolleys,
            DiagramCaption: "Choose the facing pole on each trolley. Predict the movement, then release the free trolley.",
            KeyRuleLabel: "Magnet poles",
            KeyRuleFormula: "Matching poles repel. Different poles attract.",
            KeyRuleNote: "Read the two ends facing the gap.",
            ExamplePrompt: "The held trolley faces north. The free trolley faces north too. What changes if you turn just the free magnet round?",
            Steps:
            [
                new("Step 1 · Find the neighbours", "N faces N. The free trolley rolls away."),
                new("Step 2 · Turn one magnet", "The free trolley now faces S."),
                new("Step 3 · Predict again", "N faces S. The free trolley rolls closer.")
            ],
            CommonPitfall: "The colours can vary between magnet sets. Read the N and S labels on the ends nearest each other.",
            Questions:
            [
                new("What do we call the two ends of a bar magnet?", ["Poles", "Wheels", "Cells", "Loops"], 0,
                    "The two ends are the north and south poles."),
                new("A north pole faces a south pole. What happens on release?", ["The magnets push apart", "The magnets pull together", "The poles swap names", "The force disappears"], 1,
                    "Different poles attract across the gap between them."),
                new("Which pair of facing ends repels?", ["North and south", "South and north", "South and south", "North and an iron clip"], 2,
                    "Two like poles repel, whether both are north or both are south."),
                new("What is a magnetic field?", ["A line painted on a magnet", "A wire joining its ends", "The patch of paint at the north pole", "The region where a magnet exerts a force"], 3,
                    "Another magnet can feel the force in the space around the first magnet."),
                new("Where is the pull on an iron clip usually strongest on a bar magnet?", ["Near a pole", "Halfway along a long side", "Far beyond either end", "Equally strong at every distance"], 0,
                    "The field is strongest near the poles of a bar magnet."),
                new("A free trolley starts moving before its magnet touches another. Why?", ["Air changes into a solid", "Magnetic forces can act across air", "The wheels have become poles", "The rails must touch the other magnet"], 1,
                    "The gap can contain a magnetic field even with air between the magnets."),
                new("Two south poles face each other. You turn just one magnet round. What now?", ["They still repel", "Both ends become north", "They attract", "Both magnets lose their poles"], 2,
                    "Turning one magnet makes north face south, so the force is a pull."),
                new("A hidden end repels the north end of a known magnet. Which end is hidden?", ["South", "Either end equally", "The middle of an iron clip", "North"], 3,
                    "Repulsion from a north pole identifies another north pole."),
                new("A pupil turns both magnets round when north faces south. Predict the result.", ["They still attract", "They now repel", "They have no poles left", "Only the held trolley feels a force"], 0,
                    "Both facing ends change, so south now faces north and they still attract."),
                new("Which observation is the strongest clue that an unknown object is a magnet?", ["It looks like silver metal", "One end repels a known magnet", "It feels heavy for its size", "It is pulled by a known magnet"], 1,
                    "Ordinary iron can be attracted. Repulsion between poles is a stronger clue.")
            ],
            ModelKey: "y3-pole-trolley"),
        new LessonSpec(
            Code: "4.2",
            Title: "Rescue the lost piece",
            SpecRef: "National Curriculum KS2 · Year 3 · Forces and magnets",
            ConceptSummary: """
                A steel paper clip has slipped behind a cardboard screen. You can bring it back by sliding a magnet nearby. The magnet attracts the iron in ordinary steel. A thin piece of card can fit between the magnet and the clip and the pull still reaches it.

                Now try a copper ring. It is shiny and made of metal, yet a classroom magnet leaves it in place. Compare several objects made from known materials. The evidence tells you more than the colour, shape or shine of the object.
                """,
            DiagramSvg: MaterialTray,
            DiagramCaption: "Pick an object on the tray. Predict whether the magnet can lift it through the card, then test it.",
            KeyRuleLabel: "Magnetic materials",
            KeyRuleFormula: "A classroom magnet attracts iron and ordinary steel.",
            KeyRuleNote: "Look for a pattern in the materials you test.",
            ExamplePrompt: "Which part of a cardboard fishing game lets a magnet pick up a fish made of card and an ordinary steel clip?",
            Steps:
            [
                new("Step 1 · Test the card", "The card fish alone stays on the tray."),
                new("Step 2 · Add the clip", "The magnet pulls on the steel clip."),
                new("Step 3 · Explain the catch", "The attached clip carries the card fish with it.")
            ],
            CommonPitfall: "A silver colour is a poor guide. Aluminium foil and an ordinary steel paper clip look similar but respond differently.",
            Questions:
            [
                new("Which object should a classroom magnet pick up?", ["A wooden bead", "An iron washer", "A copper ring", "A glass marble"], 1,
                    "Iron is attracted by either pole of a bar magnet."),
                new("Which metal usually stays on the tray?", ["Iron", "Mild steel", "Aluminium", "Cast iron"], 2,
                    "Aluminium shows no noticeable attraction to a classroom magnet."),
                new("What lets the magnet pick up an ordinary steel pin?", ["Its pointed end", "Its silver colour", "Air inside the pin", "Iron in the steel"], 3,
                    "Ordinary steel contains iron and is attracted by the magnet."),
                new("A steel clip is just behind a thin paper sheet. What is possible?", ["It moves towards the magnet", "The paper always stops the pull", "It only moves if the paper is wet", "Its ends must be marked N and S"], 0,
                    "The force can act across a small gap occupied by paper."),
                new("Which pair would make a good test of the idea that all shiny things stick?", ["Two identical iron nails", "A shiny copper ring and a shiny iron washer", "Two identical wooden blocks", "A large nail and a small nail"], 1,
                    "Both are shiny, yet copper and iron respond differently."),
                new("Which object on a mixed tray can you lift with either pole?", ["A plastic lid", "A cork", "An ordinary steel screw", "A piece of chalk"], 2,
                    "An ordinary steel screw is attracted to both magnet poles."),
                new("What should you record after each material test?", ["Only the objects that moved", "Only the colour of the tray", "Only your prediction", "The material and whether it moved"], 3,
                    "Recording every result lets you compare evidence across materials."),
                new("A toy has a wooden body and steel axles. A magnet pulls the toy. What explains it?", ["The pull acts on the axles", "All wood is magnetic", "The wheels must be magnets", "The wood has changed into steel"], 0,
                    "A magnetic part can pull the rest of an attached object along."),
                new("A magnet collects iron washers from copper rings. What is left on the tray?", ["The iron washers", "The copper rings", "Nothing", "Both groups in equal numbers"], 1,
                    "The magnet attracts the iron washers while the copper rings stay behind."),
                new("An unknown silver disc stays still. A steel clip at the same gap moves. What can you say?", ["The disc is definitely plastic", "The magnet has stopped working", "The disc showed no detectable pull in this test", "All silver discs are copper"], 2,
                    "The test shows how this disc behaved. Its exact material needs more evidence.")
            ],
            Experiment: new ExperimentSpec(
                Aim: "Find which materials a magnet attracts.",
                Apparatus: ["Bar magnet", "Steel clip", "Copper wire", "Wooden stick", "Thin card"],
                IndependentVar: "Material of the test object",
                DependentVar: "Whether the object moves towards the magnet",
                ControlVars: ["Same magnet", "Same starting gap", "Same piece of card"],
                MethodSteps: ["Place one object on the table and stand the thin card between it and the magnet.", "Bring the same pole close to the card and watch for movement.", "Repeat for each material and record moves or stays still."],
                ExpectedObservation: "The steel clip moves. The copper and wood stay still.",
                ScientificConclusion: "A classroom magnet can pull on some materials through thin card."),
            ModelKey: "y3-magnetic-materials"),
        new LessonSpec(
            Code: "4.3",
            Title: "Measure the reach of a magnet",
            SpecRef: "National Curriculum KS2 · Year 3 · Forces and magnets",
            ConceptSummary: """
                Place a steel clip beside a ruler and slide a magnet towards it. Watch for the first twitch. The distance between the pole and the nearest end of the clip at that moment is a measurement you can compare. A smaller gap usually means a stronger pull.

                Two magnets might start the same clip moving at different gaps. Start far away each time and use the same clip, surface and pole end. Repeat the test. A result belongs to that particular set-up. A new clip or a rougher surface could change the distance.
                """,
            DiagramSvg: MagnetGap,
            DiagramCaption: "Compare the two model magnets using the same clip. Find the largest marked gap at which each moves the clip.",
            KeyRuleLabel: "A fair comparison",
            KeyRuleFormula: "Change the magnet. Keep the clip and surface the same.",
            KeyRuleNote: "The reading is the gap between the nearest edges.",
            ExamplePrompt: "A clip stays still at 4 cm and moves at 3 cm. What can you report from those two tests?",
            Steps:
            [
                new("Step 1 · Record the larger gap", "4 cm → clip stayed still."),
                new("Step 2 · Record the smaller gap", "3 cm → clip moved."),
                new("Step 3 · Use the evidence", "Of these two gaps, 3 cm is the largest that worked.")
            ],
            CommonPitfall: "Measuring from the back of the magnet includes its length. Start at the face nearest the clip.",
            Questions:
            [
                new("What should you measure in a magnet reach test?", ["Length of the whole table", "Width of your hand", "Gap between the nearest edges", "Distance round the magnet"], 2,
                    "The gap separates the pole face from the nearest part of the clip."),
                new("Which change usually increases the pull on the same clip?", ["Move the magnet further away", "Paint the magnet blue", "Write a label beside it", "Move the magnet closer"], 3,
                    "Closer to the pole the magnetic field is generally stronger."),
                new("Which item should stay the same when comparing two magnets?", ["The test clip", "The magnet being tested", "The name of each magnet", "The recorded result"], 0,
                    "Using the same clip makes the magnets easier to compare fairly."),
                new("What observation marks the reading?", ["Your hand touches the ruler", "The clip first starts to move", "The clip touches the magnet", "The ruler leaves the table"], 1,
                    "Measure at the first movement while the gap is still visible."),
                new("A clip moves at 2 cm and stays still at 3 cm. Which tested gap worked?", ["3 cm", "5 cm", "2 cm", "Every gap on the ruler"], 2,
                    "Only the 2 cm trial showed the clip moving."),
                new("Why repeat a reading?", ["To make the magnet taller", "To change the units to metres", "To guarantee a larger result", "To check whether the result is similar"], 3,
                    "Repeat readings help you spot variation in the measurement."),
                new("A pupil swaps the clip and magnet together. What is hard to tell?", ["Which change caused the result", "Which way the ruler points", "Whether centimetres are units", "Whether the clip is on the table"], 0,
                    "Two changes at once prevent you from isolating the effect of the magnet."),
                new("Magnet P first moves a clip at 5 cm and Q at 2 cm. Which reached further here?", ["Q by 3 cm", "P by 3 cm", "P by 7 cm", "Q by 7 cm"], 1,
                    "The larger gap was 5 cm and the difference was 5 − 2 = 3 cm."),
                new("The clip stays still at 6 cm. What can you conclude?", ["There is no magnetic field anywhere", "The clip can never move", "The pull did not move this clip at that gap", "The magnet must be wood"], 2,
                    "A pull can be too weak to overcome friction and make the clip move."),
                new("A group gets 2 cm, 2 cm and 5 cm for one magnet. What should they do?", ["Keep only the biggest number", "Change to a larger clip immediately", "Report that all three readings match", "Check the set-up and repeat the unusual reading"], 3,
                    "An unusual result is a reason to check the method and measure again.")
            ],
            ModelKey: "y3-magnet-gap")
    ]);

    private const string MagnetTrolleys = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Two trolleys on a track. The fixed magnet faces north towards the south end of the free trolley.">
          <text x="200" y="26" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Which way will the free trolley roll?</text>
          <path d="M14 132H386" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="fixed">
            <rect x="78" y="78" width="38" height="30" rx="0" fill="#2563EB" stroke="#0F172A" stroke-width="2" data-part="left-half"/>
            <rect x="116" y="78" width="38" height="30" rx="0" fill="#B91C1C" stroke="#0F172A" stroke-width="2" data-part="right-half"/>
            <text x="97" y="99" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="left">S</text>
            <text x="135" y="99" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="right">N</text>
          </g>
          <g>
            <rect x="74" y="108" width="84" height="8" rx="3" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
            <circle cx="88" cy="121" r="6" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
            <circle cx="145" cy="121" r="6" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
          </g>
          <g data-part="moving">
            <g data-part="free">
              <rect x="217" y="78" width="38" height="30" rx="0" fill="#2563EB" stroke="#0F172A" stroke-width="2" data-part="left-half"/>
              <rect x="255" y="78" width="38" height="30" rx="0" fill="#B91C1C" stroke="#0F172A" stroke-width="2" data-part="right-half"/>
              <text x="236" y="99" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="left">S</text>
              <text x="274" y="99" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="right">N</text>
            </g>
            <g>
              <rect x="213" y="108" width="84" height="8" rx="3" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
              <circle cx="227" cy="121" r="6" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
              <circle cx="284" cy="121" r="6" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
            </g>
            <text x="255" y="161" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Free to roll</text>
          </g>
          <text x="114" y="161" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Held still</text>
          <text x="200" y="187" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Look at the two ends across the gap.</text>
        </svg>
        """;

    private const string MaterialTray = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A magnet above a thin card screen can lift an ordinary steel clip on the other side.">
          <text x="200" y="25" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">The rescue tray</text>
          <g data-part="magnet">
            <rect x="162" y="44" width="38" height="30" rx="0" fill="#2563EB" stroke="#0F172A" stroke-width="2" data-part="left-half"/>
            <rect x="200" y="44" width="38" height="30" rx="0" fill="#B91C1C" stroke="#0F172A" stroke-width="2" data-part="right-half"/>
            <text x="181" y="65" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="left">S</text>
            <text x="219" y="65" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="right">N</text>
          </g>
          <rect x="62" y="89" width="276" height="5" rx="0" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <text x="81" y="79" text-anchor="middle" font-size="13" font-weight="600" fill="#B45309">Thin card</text>
          <g data-part="sample">
            <path d="M187 134v-17q0-11 10-11t10 11v23q0 14-14 14t-14-14v-24" fill="none" stroke="#64748B" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" data-part="shape"/>
          </g>
          <text x="200" y="181" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="name">Steel paper clip</text>
        </svg>
        """;

    private const string MagnetGap = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A ruler shows the gap between a bar magnet and a steel paper clip. Each division represents one centimetre.">
          <text x="200" y="26" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Find the first movement</text>
          <g data-part="bar">
            <rect x="40" y="62" width="38" height="30" rx="0" fill="#2563EB" stroke="#0F172A" stroke-width="2" data-part="left-half"/>
            <rect x="78" y="62" width="38" height="30" rx="0" fill="#B91C1C" stroke="#0F172A" stroke-width="2" data-part="right-half"/>
            <text x="59" y="83" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="left">S</text>
            <text x="97" y="83" text-anchor="middle" font-size="13" font-weight="600" fill="#FFFFFF" data-part="right">N</text>
          </g>
          <g data-part="clip">
            <path d="M265 70h22q12 0 12 10t-12 10h-21q-9 0-9-8t9-8h18" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <path d="M116 115H308" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g>
            <path d="M116 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="116" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">0</text>
          </g>
          <g>
            <path d="M145 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="145" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">1</text>
          </g>
          <g>
            <path d="M174 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="174" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">2</text>
          </g>
          <g>
            <path d="M203 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="203" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">3</text>
          </g>
          <g>
            <path d="M232 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="232" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">4</text>
          </g>
          <g>
            <path d="M261 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="261" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">5</text>
          </g>
          <g>
            <path d="M290 115v10" fill="none" stroke="#0F172A" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="290" y="143" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">6</text>
          </g>
          <text x="210" y="164" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Gap in centimetres</text>
          <text x="200" y="188" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Start at 5 cm. Move one mark closer.</text>
        </svg>
        """;
}
