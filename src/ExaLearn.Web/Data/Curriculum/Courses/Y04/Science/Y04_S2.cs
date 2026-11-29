namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_S2
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 4, Code: "Y4-S2",
        Title: "Electricity from cell to bulb", DisplayOrder: 2,
        Lessons:
    [
        new LessonSpec(
            Code: "2.1",
            Title: "Light a bulb with one cell",
            SpecRef: "National Curriculum KS2 · Year 4 · Electricity",
            ConceptSummary: """
                Inside a torch, a cell supplies energy to a bulb. The bulb has two metal contacts. Connect a different contact to each end of the cell and you make a complete loop. Electric charge can now move around the wires and through the bulb. This flow is called an electric current. The glowing bulb transfers energy to its surroundings as light and heat.

                Trace the drawing with your finger. Can you go from one end of the cell, through the bulb and back to the other end? If your finger has to jump a gap, the current cannot keep flowing. Use only classroom cells and matching bulbs for practical circuits.
                """,
            DiagramSvg: CompleteLoop,
            DiagramCaption: "Follow the wires from the cell to the bulb. Predict what a loose lead does, then connect or disconnect it.",
            KeyRuleLabel: "A complete circuit",
            KeyRuleFormula: "Cell → wire → bulb → wire → other end of cell",
            KeyRuleNote: "Both bulb contacts must be connected into the loop.",
            ExamplePrompt: "One lead already joins the metal case of a bulb to the negative end of a cell. Where should the return lead go?",
            Steps:
            [
                new("Step 1 · Find the unused contact", "Find the metal tip at the base of the bulb."),
                new("Step 2 · Complete the loop", "Join the tip to the positive end of the cell."),
                new("Step 3 · Trace and check", "Both contacts are in one unbroken loop. The bulb lights.")
            ],
            CommonPitfall: "Two leads touching the same bulb contact miss the filament. Use the two separate contacts on a suitable bulb holder.",
            Questions:
            [
                new("What supplies energy in a simple torch circuit?", ["A cell", "A loose wire", "A bulb holder", "An open switch"], 0,
                    "The cell supplies energy when the circuit is complete."),
                new("What is an electric current?", ["Light around a lamp", "A flow of electric charge", "A break in a wire", "The plastic on a lead"], 1,
                    "Charge moving around a complete circuit is an electric current."),
                new("Which material forms the conducting part inside most classroom leads?", ["Rubber", "Plastic", "Copper", "Cotton"], 2,
                    "The copper core carries current between the components."),
                new("A single wire joins a cell and a bulb. There is no route back. What happens?", ["The bulb lights steadily", "The wire becomes another cell", "The bulb lights only at one end", "The bulb stays dark"], 3,
                    "A single connection leaves a gap in the loop."),
                new("Where should the wires connect on a suitable bulb holder?", ["To its two different terminals", "Both to one terminal", "Only to the glass", "Only to its plastic base"], 0,
                    "The two terminals lead to opposite ends of the filament."),
                new("Which appliance can run on a cell away from a wall socket?", ["A mains-only kettle", "A battery torch", "A mains-only toaster", "An unplugged mains-only iron"], 1,
                    "The torch can get energy from the cell carried inside it."),
                new("A bulb is glowing. A wire slips off one terminal. What changes?", ["Current ends only after the gap", "The cell gains a new end", "Current stops throughout the loop", "The bulb grows brighter"], 2,
                    "The loose wire opens the only route through the circuit."),
                new("What does a glowing filament bulb transfer to its surroundings?", ["Only sound", "Only movement", "Fresh electric charge", "Light and heat"], 3,
                    "The cell supplies energy and the hot filament gives out light and heat."),
                new("A longer wire replaces a short one in a working loop. What must you check first?", ["That both ends still make metal contact", "That the wire is red", "That the wire runs straight", "That the bulb is higher than the cell"], 0,
                    "A complete conducting path is essential, even when the arrangement changes."),
                new("A pupil says the bulb uses up all the current. Which explanation fits a complete loop?", ["Charge collects forever inside the glass", "Charge flows all round while energy is transferred at the bulb", "The return wire is only a decoration", "Only one end of the cell supplies the circuit"], 1,
                    "Current flows on both sides of the bulb. The cell supplies the energy.")
            ],
            ModelKey: "y4-circuit-loop"),
        new LessonSpec(
            Code: "2.2",
            Title: "Find the fault in a switched circuit",
            SpecRef: "National Curriculum KS2 · Year 4 · Electricity",
            ConceptSummary: """
                A switch is a small movable bridge. Close it and its metal contacts touch. Open it and the gap stops current everywhere in a simple series circuit. A series circuit has a single path for the current.

                Imagine that the reading lamp inside a tent stays dark even with its switch closed. A clip may have slipped off the return lead. Follow the whole loop and check one possible fault at a time. Closing one gap helps only if the rest of the path is complete.
                """,
            DiagramSvg: SwitchFault,
            DiagramCaption: "Close the switch, then trace the return lead. Try all four combinations and find the one that lights the tent lamp.",
            KeyRuleLabel: "Switches in series",
            KeyRuleFormula: "Every gap must be closed for current to flow.",
            KeyRuleNote: "A switch can control the bulb from anywhere in the loop.",
            ExamplePrompt: "A closed switch and a good cell are in place, but one clip hangs loose. Will moving the switch nearer the bulb help?",
            Steps:
            [
                new("Step 1 · Inspect the switch", "The switch is already closed."),
                new("Step 2 · Trace the loop", "The hanging clip leaves a second gap."),
                new("Step 3 · Repair and test", "Reconnect the clip to complete the path.")
            ],
            CommonPitfall: "In everyday speech an open gate lets you through. In a circuit an open switch makes a gap and stops current.",
            Questions:
            [
                new("What does closing a switch do?", ["Removes the cell", "Joins its metal contacts", "Breaks the bulb", "Makes a new wire coating"], 1,
                    "Closing the switch makes a conducting bridge between its terminals."),
                new("What does an open switch contain?", ["An extra cell", "Two extra bulbs", "A gap between contacts", "A new metal bridge"], 2,
                    "An open switch separates the contacts, breaking the path."),
                new("How many routes are there in a simple series loop?", ["Two", "Three", "One for each wire colour", "One"], 3,
                    "The components are joined one after another along one route."),
                new("A working lamp goes dark when the switch opens. Where does current stop?", ["Throughout the loop", "Only inside the switch", "Only after the lamp", "Only in the return wire"], 0,
                    "Opening the only path stops sustained current throughout the circuit."),
                new("Where can a single switch go to control a series lamp?", ["Only next to the positive end", "Anywhere in the same loop", "Only touching the glass", "Only outside the loop"], 1,
                    "A gap anywhere breaks the same single route."),
                new("One of two series switches is open. What will the bulb do?", ["Glow steadily", "Glow only beside the closed switch", "Stay dark", "Glow twice as brightly"], 2,
                    "One open switch is enough to leave a gap in the loop."),
                new("Which is the most informative first check for a loose connection?", ["Replace every part together", "Change the wire colours", "Hide the cell", "Trace each metal contact in turn"], 3,
                    "Following the path can reveal where the connection has broken."),
                new("Two switches must both be closed for a bell to ring. How could they be arranged?", ["In the same single loop", "Both beside the circuit, unattached", "One glued to the bell case", "One touching just a single terminal"], 0,
                    "In series, opening either switch interrupts the whole loop."),
                new("A pupil closes a switch and the lamp stays dark. What is still possible?", ["Switches never control bulbs", "Another connection is loose", "Current only flows in daylight", "The lamp must be above the cell"], 1,
                    "A closed switch completes only its own part of the path."),
                new("A working lamp goes out when a lead is wiggled. Which fault best fits?", ["A change in the wire colour", "The cell has too many labels", "An unreliable contact", "The switch is too near the bulb"], 2,
                    "Movement can briefly separate a poorly attached lead from its terminal.")
            ],
            ModelKey: "y4-switch-detective"),
        new LessonSpec(
            Code: "2.3",
            Title: "Build a conductor tester",
            SpecRef: "National Curriculum KS2 · Year 4 · Electricity",
            ConceptSummary: """
                There is one gap in a working cell-and-bulb circuit. Bridge that gap with a bare copper strip and the bulb lights. Charge can move through the copper. A material that lets current pass easily is called an electrical conductor. Bridge the same gap with dry plastic and the bulb stays dark. Plastic is an electrical insulator.

                A cable uses both properties. Its metal core carries current and its plastic covering keeps the core away from your hand. Notice that copper conducts even though an ordinary magnet does not pick it up. Conducting electricity and being magnetic are different tests.
                """,
            DiagramSvg: Year4CircuitDiagrams.ConductorTester,
            DiagramCaption: "Choose a sample, predict the bulb state and test the bridge. Compare bare copper with dry plastic and rubber.",
            KeyRuleLabel: "Material test",
            KeyRuleFormula: "Lit test bulb → conducting path through the sample",
            KeyRuleNote: "First check the tester with a known conductor.",
            ExamplePrompt: "A paper fastener has a painted head and bare brass legs. Why might the bulb light only when both clips touch bare brass?",
            Steps:
            [
                new("Step 1 · Find the contacts", "Paint can separate the clips from the metal."),
                new("Step 2 · Expose the conductor", "Put one clip on each bare brass leg."),
                new("Step 3 · Observe the loop", "The brass links the clips and the lamp lights.")
            ],
            CommonPitfall: "A dark bulb alone cannot identify an insulator. First check that the tester works and that both clips touch the sample.",
            Questions:
            [
                new("Which sample is an electrical conductor?", ["Dry rubber", "Dry plastic", "Bare copper", "Dry glass"], 2,
                    "Electric charge moves easily through bare copper."),
                new("What do we call a material that strongly resists electric current?", ["A contact", "A cell", "A filament", "An insulator"], 3,
                    "An insulator such as dry plastic makes it difficult for current to pass."),
                new("Why is the outside of an ordinary lead covered in plastic?", ["To insulate the metal core", "To supply the energy", "To turn the core magnetic", "To replace the return lead"], 0,
                    "The plastic covering separates the conducting core from other things."),
                new("A bare aluminium strip links both clips of a working tester. What should happen?", ["The cell turns off", "The bulb lights", "The strip becomes a switch gap", "Only one wire carries current"], 1,
                    "Aluminium is a conductor, so the strip completes the circuit."),
                new("Why leave the bulb in the tester loop?", ["It stores spare test samples", "It makes plastic into metal", "It shows when current flows", "It holds the two clips apart"], 2,
                    "A glowing bulb provides an observable sign of current through the circuit."),
                new("A copper strip touches only one clip. Why is the bulb dark?", ["Copper cannot conduct", "Copper has no north pole", "The bulb needs two colours of wire", "The second clip still has a gap"], 3,
                    "Even a conducting sample must touch both clips to complete the loop."),
                new("Which pair suits the inside and outside of a lead respectively?", ["Copper core and plastic covering", "Plastic core and copper covering", "Rubber core and glass covering", "Glass core and rubber covering"], 0,
                    "A metal core conducts charge and an insulating covering surrounds it."),
                new("A copper ring conducts but a magnet does not lift it. Which is true?", ["The circuit test must be wrong", "Conducting and being magnetic are different properties", "All conductors must stick to magnets", "Only magnetic materials allow current"], 1,
                    "Copper is an example of a conductor that a classroom magnet will not attract."),
                new("Every sample leaves the bulb dark, including clean copper. What should you check?", ["Whether every sample is plastic", "Whether the clips have matching colours", "The tester and its connections", "The height of the table only"], 2,
                    "A known conductor should light a working tester, so check the apparatus."),
                new("A steel spoon has a dry plastic handle. Where should both clips touch to test the steel?", ["Only the handle", "One metal point and one plastic point", "Only the air near the bowl", "Two bare metal points"], 3,
                    "Both clips need contact with the same conducting metal route.")
            ],
            Experiment: new ExperimentSpec(
                Aim: "Compare materials in a low-voltage tester.",
                Apparatus: ["One classroom cell and matching bulb in holders", "Three insulated clip leads", "Copper strip", "Dry plastic strip", "Aluminium foil"],
                IndependentVar: "Material bridging the test gap",
                DependentVar: "Whether the bulb lights",
                ControlVars: ["Same cell and bulb", "Both clips touching clean surfaces"],
                MethodSteps: ["With an adult, make a single series loop with the bulb always in the path. Use only a classroom cell.", "Leave a gap between two clips. Bridge it with copper to check that the bulb lights.", "Swap the copper for each sample. Record the bulb state and recheck with copper."],
                ExpectedObservation: "Copper and foil light the bulb. Dry plastic leaves it dark.",
                ScientificConclusion: "Different materials conduct differently. A working tester can distinguish these samples."),
            ModelKey: "y4-conductor-bench")
    ]);

    private const string CompleteLoop = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="An open wire on the top left breaks the path from a cell to a bulb. Joining the wire completes the loop.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Trace the path from + to −</text>
          <path d="M176 142H70V62H145 M253 62H289 M331 62H350V142H206" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="bridge">
            <path d="M145 62h58l21-15" fill="none" stroke="#2563EB" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" data-part="link"/>
          </g>
          <circle cx="310" cy="62" r="20" fill="#FFFFFF" stroke="#0F172A" stroke-width="2" data-part="lamp"/>
          <path d="M297 49l26 26m0-26l-26 26" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="310" y="107" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Bulb</text>
          <text x="196" y="101" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="gap-label">Loose lead</text>
          <path d="M176 121v42 M188 132v20" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M188 142H206" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="160" y="163" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">+</text>
          <text x="202" y="164" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">−</text>
          <text x="187" y="186" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Cell</text>
          <circle cx="145" cy="62" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <circle cx="253" cy="62" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <text x="70" y="42" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">Lead</text>
          <text x="350" y="42" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">Lead</text>
        </svg>
        """;

    private const string SwitchFault = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A cell and bulb share a single loop. There is an open switch at the top and a second loose connection on the right.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">The tent lamp has two possible breaks</text>
          <path d="M169 149H64V67H112 M190 67H258 M300 67H340V97 M340 125V149H183" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M112 67l65-25" fill="none" stroke="#2563EB" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" data-part="switch"/>
          <circle cx="112" cy="67" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <circle cx="190" cy="67" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <text x="149" y="102" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Switch</text>
          <circle cx="279" cy="67" r="20" fill="#FFFFFF" stroke="#0F172A" stroke-width="2" data-part="lamp"/>
          <path d="M265 53l28 28m0-28l-28 28" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M340 97l-11 17" fill="none" stroke="#0F766E" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" data-part="lead"/>
          <text x="278" y="119" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Return lead</text>
          <path d="M169 131v36 M183 140v18" fill="none" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="176" y="187" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Cell</text>
        </svg>
        """;
}
