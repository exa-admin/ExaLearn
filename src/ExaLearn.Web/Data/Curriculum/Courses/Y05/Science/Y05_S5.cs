namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_S5
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 5, Code: "Y5-S5",
        Title: "Sorting materials at a recycling centre", DisplayOrder: 5,
        Lessons:
    [
        new LessonSpec(
            Code: "5.1",
            Title: "Pick up and release steel with an electromagnet",
            SpecRef: "National Curriculum KS2 · Year 5 · Uses of everyday materials · extension",
            ConceptSummary: """
                A permanent magnet pulls on a steel can even when you want it to let go. A recycling crane needs a magnet it can switch on and off. Inside its lifting head is a coil of insulated wire around an iron core. An electric current through the coil produces a magnetic field. The iron core makes the field stronger.

                Close the switch in the model and the head attracts the steel can. Move the crane over the sorting bin, then open the switch. With the current off, the soft iron loses most of its magnetism and the can drops. Try an aluminium can of the same shape. The crane responds to the material it is made from.
                """,
            DiagramSvg: SortingCrane,
            DiagramCaption: "Choose a can, switch the crane on, move it over the bin and release. Test whether the same sequence sorts aluminium.",
            KeyRuleLabel: "Electromagnet",
            KeyRuleFormula: "Current through a coil creates a magnetic field.",
            KeyRuleNote: "The iron core helps the crane attract steel. Opening the switch allows it to release the load.",
            ExamplePrompt: "A steel can is clinging to the crane above the correct bin. How can the operator make it fall?",
            Steps:
            [
                new("Step 1 · Place the load", "Move the energised crane over the bin."),
                new("Step 2 · Open the switch", "Current in the coil stops."),
                new("Step 3 · Follow the can", "The magnetic pull weakens and gravity pulls the can down.")
            ],
            CommonPitfall: "An aluminium can and a steel can can look alike. Copper and aluminium can carry electric current, yet a simple lifting magnet leaves them on the belt.",
            Questions:
            [
                new("What produces the magnetic field of the crane’s coil?", ["Electric current in the wire", "Paint on the head", "Light from the control panel", "Air inside the bin"], 0,
                    "A current-carrying wire produces a magnetic field around it."),
                new("What does the iron core do?", ["Powers the circuit by itself", "Strengthens the magnetic effect", "Makes every metal stick", "Replaces the switch"], 1,
                    "The iron core concentrates and strengthens the coil’s magnetic field."),
                new("Which can does this lifting crane collect?", ["An aluminium can", "A paper cup", "A steel can", "A glass jar"], 2,
                    "Ordinary steel contains iron and is attracted to an energised crane head."),
                new("Why use an electromagnet to sort steel?", ["It attracts every type of rubbish", "It works only in sunlight", "It never needs electrical energy", "The operator can control when it holds and releases"], 3,
                    "Controlling the current lets the operator pick up steel and then drop it."),
                new("The head is holding a steel can. Which action releases it?", ["Open the switch", "Close the switch again", "Turn the bin sideways", "Change the paint colour"], 0,
                    "Opening the circuit stops current and greatly weakens the field."),
                new("What makes the released can fall into the bin?", ["Light from the coil", "Gravity", "Repulsion by the bin", "Air pushing only upwards"], 1,
                    "Gravity pulls the can down when the magnetic force no longer holds it."),
                new("The current is on but an aluminium can stays on the belt. Why?", ["Aluminium is always an insulator", "The can has no mass", "The simple lifting magnet does not attract aluminium noticeably", "All electric circuits are open"], 2,
                    "Aluminium conducts electricity but does not respond like steel to this magnet."),
                new("A pupil tries the crane with an iron washer and a wooden disc of the same size. What is changed?", ["Drop height", "Size", "Position of the switch", "Material"], 3,
                    "Keeping size fixed makes the comparison about the material."),
                new("A crane loses power halfway to the bin. What is the likely result?", ["The steel load falls before it reaches the bin", "The steel changes into aluminium", "The coil becomes a battery", "The crane permanently doubles its pull"], 0,
                    "Loss of current weakens the lifting field and the load can drop."),
                new("Steel and aluminium cans are both shiny and conduct electricity. Which test separates these properties?", ["Sort them only by shine", "Test attraction with the magnet", "Look for a wire nearby", "Put all shiny cans in the steel bin"], 1,
                    "Only the steel in this pair is noticeably attracted by the lifting magnet.")
            ],
            ModelKey: "y5-magnetic-crane"),
        new LessonSpec(
            Code: "5.2",
            Title: "Separate gravel, sand and steel",
            SpecRef: "National Curriculum KS2 · Year 5 · Properties and changes of materials",
            ConceptSummary: """
                A tray holds three materials. There are large pieces of gravel, fine grains of sand and tiny steel beads. A useful way to separate a mixture is to find a property that one part has and the others do not. The beads are magnetic. The gravel pieces are larger than the holes in the sieve.

                Start with a magnet and the steel beads lift out. Tip the rest into the sieve. The sand falls through the holes while the gravel remains above them. You can also sieve first, then separate the steel beads from the sand below. No new material is made when a mixture is sorted.
                """,
            DiagramSvg: SortingStation,
            DiagramCaption: "Try the magnet and the sieve in either order. The model collects gravel on the mesh and returns the fine material to the tray.",
            KeyRuleLabel: "Choosing a tool",
            KeyRuleFormula: "Magnet → magnetic material. Sieve → pieces larger than its holes.",
            KeyRuleNote: "Choose mesh holes larger than the sand and beads but smaller than the gravel.",
            ExamplePrompt: "Why would a sieve alone fail to separate the fine steel beads from the fine sand?",
            Steps:
            [
                new("Step 1 · Check their size", "Both are small enough to fit through the holes."),
                new("Step 2 · Look for a difference", "The steel beads are magnetic. The sand in this mixture is not."),
                new("Step 3 · Select the tool", "Use the magnet to collect the steel separately.")
            ],
            CommonPitfall: "A sieve separates by size. Being heavier does not guarantee that a piece will stay on top of the mesh.",
            Questions:
            [
                new("What is a mixture?", ["Only one pure material", "Different materials together", "A new metal made by a magnet", "Always a liquid"], 1,
                    "Materials in a mixture can often be separated using their different properties."),
                new("What property does a magnet use in this tray?", ["Colour", "Smell", "Magnetic attraction", "Grain size only"], 2,
                    "The magnet attracts the steel and leaves this sand and gravel."),
                new("Which property does a sieve use?", ["Magnetic strength", "Colour", "Temperature", "Particle size"], 3,
                    "Particles smaller than the holes pass through while larger ones remain."),
                new("Fine sand and large pebbles are poured into a suitable sieve. What stays on top?", ["The pebbles", "The sand only", "Everything", "Nothing"], 0,
                    "The pebbles are larger than the holes while fine sand can pass."),
                new("Why might a steel bead pass through a sieve with sand?", ["All steel turns to liquid", "Both are smaller than the holes", "The sieve attracts sand", "The bead has no mass"], 1,
                    "A sieve sorts by size, even when two materials differ in magnetism."),
                new("What remains after a magnet removes steel from gravel, sand and steel?", ["Steel and gravel", "Only steel", "Gravel and sand", "Only air"], 2,
                    "The magnet removes the magnetic part of this mixture."),
                new("What happens if the holes are larger than every piece of gravel?", ["Only steel remains on top", "The sand becomes magnetic", "The gravel dissolves", "All these materials can pass through"], 3,
                    "Holes must be smaller than the pieces you want the sieve to retain."),
                new("A pupil sieves first. Which two parts still need separating below the mesh?", ["Fine steel and sand", "Large gravel and larger gravel", "Only steel", "Only gravel"], 0,
                    "The fine steel and sand both fit through the chosen mesh."),
                new("What shows this separation was a physical change?", ["The steel turns into sand", "The same materials can be recovered and mixed again", "The gravel changes colour forever", "The mixture creates a gas"], 1,
                    "Sorting changes the arrangement while preserving the materials."),
                new("A tray contains plastic beads and steel beads of equal size. Which tool could separate them?", ["A sieve with holes bigger than both", "A sieve with holes smaller than both", "A magnet", "A ruler measuring their equal diameters"], 2,
                    "Their size is alike but the steel beads respond to a magnet.")
            ],
            ModelKey: "y5-mixture-sorter")
    ]);

    private const string SortingCrane = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="An overhead crane has a coil wound round an iron lifting head above a steel can, with a collection bin on the right.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Steel sorting crane</text>
          <path d="M39 43H358" fill="none" stroke="#64748B" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="head">
            <path d="M102 43v25" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <rect x="80" y="67" width="44" height="25" rx="4" fill="#DBEAFE" stroke="#2563EB" stroke-width="2" data-part="core"/>
            <path d="M83 64l6 31" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M91 64l6 31" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M99 64l6 31" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M107 64l6 31" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M115 64l6 31" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g data-part="can">
            <rect x="87" y="129" width="30" height="29" rx="4" fill="#FFFFFF" stroke="#64748B" stroke-width="2" data-part="body"/>
            <path d="M91 137h22m-22 12h22" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <path d="M250 124l6 37h81l6-37" fill="#CCFBF1" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="324" y="149" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Bin</text>
          <path d="M58 161h84" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="102" y="184" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Sorting belt</text>
          <text x="296" y="184" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Steel collection</text>
        </svg>
        """;

    private const string SortingStation = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Three sample groups start together on a tray. Marked collection areas hold magnetic steel, large gravel and fine sand after sorting.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Mixed tray</text>
          <rect x="34" y="34" width="332" height="57" rx="6" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
          <g data-part="steel">
            <circle cx="89" cy="62" r="4" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
            <circle cx="99" cy="57" r="4" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
            <circle cx="109" cy="63" r="4" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
          </g>
          <g data-part="gravel">
            <path d="M181 70l2-18 16-6 15 16-10 12Z" fill="#FEF3C7" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g data-part="sand">
            <circle cx="291" cy="55" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="295" cy="55" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="299" cy="55" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="303" cy="55" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="307" cy="55" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="291" cy="60" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="295" cy="60" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="299" cy="60" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="303" cy="60" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="307" cy="60" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
            <circle cx="291" cy="65" r="1.4" fill="#B45309" stroke="#B45309" stroke-width="2"/>
          </g>
          <g>
            <path d="M61 115l5 35h68l5-35" fill="#CCFBF1" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="100" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Steel</text>
          </g>
          <g>
            <path d="M161 115l5 35h68l5-35" fill="#CCFBF1" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="200" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Gravel</text>
          </g>
          <g>
            <path d="M261 115l5 35h68l5-35" fill="#CCFBF1" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="300" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Sand</text>
          </g>
          <text x="200" y="195" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Choose a tool and watch what it collects.</text>
        </svg>
        """;
}
