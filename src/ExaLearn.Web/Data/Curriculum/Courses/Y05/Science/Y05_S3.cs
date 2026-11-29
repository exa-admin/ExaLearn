namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_S3
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 5, Code: "Y5-S3",
        Title: "Forces and simple machines", DisplayOrder: 3,
        Lessons:
    [
        new LessonSpec(
            Code: "3.1",
            Title: "Design a slower parachute",
            SpecRef: "National Curriculum KS2 · Year 5 · Forces",
            ConceptSummary: """
                When a parachute falls, gravity pulls it down. The falling canopy moves through air and the air pushes against it. This opposing force is air resistance. An open canopy with a larger area can catch more air. With the same load it usually gives a slower descent.

                Imagine delivering a fragile parcel. To test canopy area fairly, use the same load, material, string length and drop height. Release each design without a push. A longer fall time over the same distance means a slower average speed. The model shows sample results for these designs.
                """,
            DiagramSvg: DropRace,
            DiagramCaption: "Change only the test canopy. Release both loads together and compare their landing times.",
            KeyRuleLabel: "Air resistance",
            KeyRuleFormula: "Larger open canopy + same load → slower fall in this test",
            KeyRuleNote: "Air resistance acts against motion through the air.",
            ExamplePrompt: "Two equal parcels fall 2 m. The small canopy takes 1 second and the wide canopy takes 2 seconds. Which parcel has the slower average speed?",
            Steps:
            [
                new("Step 1 · Check the distance", "Both travel the same 2 m."),
                new("Step 2 · Compare the times", "The wide canopy takes 1 second longer."),
                new("Step 3 · Explain the result", "More time for the same distance means a slower average speed.")
            ],
            CommonPitfall: "Gravity still acts on a slowly falling parachute. The upward air resistance changes how it falls.",
            Questions:
            [
                new("Which force pulls a falling parcel down?", ["Gravity", "Air resistance", "Upthrust from the string", "A push from the ground"], 0,
                    "Earth attracts the parcel, giving it a downward weight."),
                new("Which way does air resistance act on a parcel falling straight down in still air?", ["Downwards", "Upwards", "Eastwards", "Always towards the Sun"], 1,
                    "It acts against the parcel’s downward motion through the air."),
                new("What should change in a test of canopy area?", ["Mass of the load", "Height of release", "Area of the canopy", "Length of every string as well"], 2,
                    "Changing area alone lets you compare its effect on descent."),
                new("Why use the same drop height?", ["To give both canopies equal area", "To remove all air resistance", "To switch off gravity", "To compare times over equal distances"], 3,
                    "When distance is constant, a longer time means a slower average speed."),
                new("A canopy folds shut. What usually happens to its descent?", ["It falls faster", "It stops in mid-air", "It travels upwards indefinitely", "Its mass vanishes"], 0,
                    "The folded canopy presents less area and experiences less air resistance at the same speed."),
                new("A drop takes 3 seconds instead of 2 over the same distance. Which was slower on average?", ["The 2-second drop", "The 3-second drop", "Both must be equal", "The one released first"], 1,
                    "More time to cover the same distance means a lower average speed."),
                new("What should you do with a trial where the strings tangle?", ["Quietly report the time as typical", "Replace only that load with a heavier one", "Record the problem and repeat the drop", "Change the starting height"], 2,
                    "A tangle changes how the canopy opens, so mark the trial and repeat it."),
                new("Which pair best tests shape while keeping canopy area fixed?", ["A large square and tiny circle", "Two squares with different loads", "Two identical canopies from different heights", "Equal-area canopies of different shapes"], 3,
                    "Equal area and load allow shape to be the chosen variable."),
                new("A large canopy carries a heavier load than a small one. Why is the comparison unclear?", ["Both load and area have changed", "Gravity has stopped acting", "Time can never measure a fall", "A small canopy has no area"], 0,
                    "Either change can affect the descent, so the result cannot isolate area."),
                new("A falling parachute travels at steady speed. Which forces balance vertically?", ["Two downward forces", "Downward weight and upward air resistance", "Two upward forces", "Weight and the colour of the canopy"], 1,
                    "When vertical forces balance, the falling speed can stay constant.")
            ],
            Experiment: new ExperimentSpec(
                Aim: "Investigate how canopy area affects descent.",
                Apparatus: ["Two sizes of the same lightweight canopy material", "Equal lengths of thread", "Identical small paper loads", "Stopwatch"],
                IndependentVar: "Area of the open canopy",
                DependentVar: "Time from release to landing",
                ControlVars: ["Load", "Drop height", "Material", "String length"],
                MethodSteps: ["Make two parachutes with different canopy areas and identical loads.", "Release each without pushing from the same marked height, while standing on the floor.", "Time three falls for each. Record tangles and compare successful falls."],
                ExpectedObservation: "A well-opened larger canopy will usually take longer.",
                ScientificConclusion: "Changing area changes air resistance. Repeated drops help reveal the pattern."),
            ModelKey: "y5-parachute-drop"),
        new LessonSpec(
            Code: "3.2",
            Title: "Lift a load with a lever",
            SpecRef: "National Curriculum KS2 · Year 5 · Forces",
            ConceptSummary: """
                A lever is a stiff bar that turns around a point called a pivot. Imagine lifting one end of a small crate with a plank. The crate pushes down on the short side and your hand pushes down on the other side. Both pushes try to turn the bar, but in opposite directions.

                The turning effect depends on the size of a force and its distance from the pivot. A small force further from the pivot can balance a bigger force close to it. Your end then travels further when the crate rises a little. The model uses a light, balanced beam and downward forces.
                """,
            DiagramSvg: LiftingBeam,
            DiagramCaption: "Keep the load one mark from the pivot. Move the effort along the other arm and release the beam.",
            KeyRuleLabel: "Turning effect",
            KeyRuleFormula: "More distance from the pivot gives the same force more turning effect.",
            KeyRuleNote: "Count equal marks from the pivot to the force.",
            ExamplePrompt: "A load of three units is one mark from the pivot. Where should one unit of effort act to balance it?",
            Steps:
            [
                new("Step 1 · Compare the forces", "The load is three times the effort."),
                new("Step 2 · Compare the arms", "Give the effort three times the distance."),
                new("Step 3 · Balance the turn", "3 × 1 mark balances 1 × 3 marks.")
            ],
            CommonPitfall: "Measure each arm from the pivot to the force. The length of the whole plank mixes the two arms together.",
            Questions:
            [
                new("What is the pivot of a lever?", ["The heaviest object", "The point it turns about", "The far end of the load", "A kind of string"], 1,
                    "A lever rotates around its pivot when the forces turn it."),
                new("Which object uses a lever?", ["A flat mirror", "A measuring jug", "A seesaw", "A plain light bulb"], 2,
                    "The seesaw beam turns about a supporting pivot."),
                new("With the same effort, where is the turning effect greater?", ["Exactly at the pivot", "One millimetre from the pivot", "At every position equally", "Further from the pivot"], 3,
                    "The distance of the effort from the pivot affects its turning effect."),
                new("Which tool handle needs less force for the same turn?", ["A longer handle held at its end", "A shorter handle held at its end", "A handle held at the pivot", "A handle with a brighter colour"], 0,
                    "A longer effort arm increases the turn from the same applied force."),
                new("A two-unit load is one mark left. One unit acts two marks right. What happens to a balanced light beam?", ["The left always drops", "It balances", "The right always drops", "The pivot moves left"], 1,
                    "Two units at one mark and one unit at two marks give equal opposite turns."),
                new("What do you give up when a longer effort arm reduces the force needed?", ["The load increases in mass", "Gravity disappears", "Your hand travels further", "The pivot stops turning"], 2,
                    "The longer arm moves through a larger distance for the same angle."),
                new("A child sits near the middle of a seesaw. Where can a lighter child sit to balance them?", ["At the same point on the same side", "Directly above the pivot", "Closer in on the same side", "Further out on the opposite side"], 3,
                    "A longer arm can make up for a smaller downward force."),
                new("A load of two units is two marks left. Where does one unit balance it on the right?", ["Four marks", "One mark", "Two marks", "Six marks"], 0,
                    "Two times two gives four units of turn, matched by one times four."),
                new("Where should you measure the length of an effort arm from?", ["One end of the bar to the other", "The pivot to the line of effort", "The crate to the floor", "The floor to your hand"], 1,
                    "The distance relevant to the turn starts at the pivot."),
                new("A plank raises a crate a little while the hand moves a long way. Why is this useful?", ["The crate loses its mass", "The hand supplies no energy", "A smaller effort can lift the heavier load", "The plank creates energy"], 2,
                    "A lever trades a longer effort distance for a smaller effort force.")
            ],
            ModelKey: "y5-lever-lift"),
        new LessonSpec(
            Code: "3.3",
            Title: "Follow a train of gears",
            SpecRef: "National Curriculum KS2 · Year 5 · Forces",
            ConceptSummary: """
                Turn a toy handle and watch the teeth of one gear push the teeth of the next. The driving gear is the one you turn. Two touching gears turn in opposite directions. A painted mark on each gear helps you follow a complete turn.

                The small driver here has 12 teeth. Its partner has 24. One turn of the driver moves 12 teeth past their meeting point, only half of the larger wheel. It takes two turns of the small gear to turn the large gear once. A larger driven gear turns more slowly and can give a larger turning effect.
                """,
            DiagramSvg: MeshingGears,
            DiagramCaption: "Choose which gear drives the other. Predict how far its partner will turn and follow the amber marks.",
            KeyRuleLabel: "Meshing gears",
            KeyRuleFormula: "Equal numbers of teeth pass the meeting point on both gears.",
            KeyRuleNote: "Two touching external gears turn in opposite directions.",
            ExamplePrompt: "A 12-tooth driver turns once clockwise. What happens to its 24-tooth partner?",
            Steps:
            [
                new("Step 1 · Count the passing teeth", "One turn sends 12 teeth past the meeting point."),
                new("Step 2 · Compare the partner", "12 of its 24 teeth pass, giving half a turn."),
                new("Step 3 · Find the direction", "The partner turns anticlockwise.")
            ],
            CommonPitfall: "Gears move the same number of teeth past the contact, but different-sized gears make different numbers of turns.",
            Questions:
            [
                new("What makes one gear turn its neighbour?", ["Their centres touch", "The paint pulls them", "Meshing teeth push each other", "Air blows between them"], 2,
                    "The teeth of one gear push the teeth of the next."),
                new("Two touching gears are the same size. One turns clockwise. Which way does the other turn?", ["Clockwise", "Neither way", "Alternately each tooth", "Anticlockwise"], 3,
                    "Touching external gears must turn in opposite directions."),
                new("Which gear is the driver?", ["The gear you turn", "Always the largest gear", "Always the smallest gear", "Only a gear with a handle drawn"], 0,
                    "The input gear receives the turn and drives the next one."),
                new("An 8-tooth driver turns once against a 16-tooth gear. How far does the larger gear go?", ["Two turns", "Half a turn", "One turn", "Eight turns"], 1,
                    "Eight passing teeth are half of the larger gear’s sixteen teeth."),
                new("What helps you count turns on a plain gear?", ["Painting every tooth the same colour", "Hiding the centre", "A mark on one tooth", "Counting only the gaps"], 2,
                    "One distinctive mark lets you see when the wheel returns to its start."),
                new("A 30-tooth gear drives a 10-tooth gear. How many turns does the small gear make per large turn?", ["One third", "One", "Thirty", "Three"], 3,
                    "Thirty teeth pass the contact, enough for three lots of ten teeth."),
                new("Three touching gears form a line. The first turns clockwise. Which way does the third turn?", ["Clockwise", "Anticlockwise", "It stays still", "It changes halfway"], 0,
                    "The direction reverses at each of the two contacts."),
                new("Two touching 20-tooth gears begin with marks at the top. After one driver turn, where are the marks?", ["Both at the bottom", "Both back at the top", "Only the driver is back", "A quarter turn apart"], 1,
                    "Equal tooth counts give one full turn each, in opposite directions."),
                new("A small driver turns a much larger gear. What is the usual trade-off?", ["Faster output with greater turning effect", "No output movement", "Slower output with greater turning effect", "Slower output with no teeth moving"], 2,
                    "A reduction gear trades turning speed for a greater turning effect."),
                new("A driver makes two turns and a 36-tooth partner makes one. How many teeth has the driver?", ["72", "36", "9", "18"], 3,
                    "Two turns must pass 36 teeth, so each driver turn passes 18.")
            ],
            ModelKey: "y5-gear-train")
    ]);

    private const string DropRace = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Two equal loads hang from open parachutes at the same height. The reference canopy is small and the test canopy is wide.">
          <text x="200" y="20" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Same load · same drop height</text>
          <g data-part="reference">
            <path d="M86 52q19 -19 38 0Z" fill="#CCFBF1" stroke="#0F766E" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M86 52l19 22 19 -22" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <rect x="100" y="74" width="10" height="9" rx="0" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          </g>
          <g data-part="test">
            <g data-part="canopy">
              <path d="M257 52q38-38 76 0Z" fill="#CCFBF1" stroke="#0F766E" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="cloth"/>
              <path d="M257 52l38 22 38-22" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="strings"/>
            </g>
            <rect x="290" y="74" width="10" height="9" rx="0" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          </g>
          <path d="M25 153H375" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="105" y="177" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Small reference</text>
          <text x="295" y="177" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Test canopy</text>
          <text x="200" y="196" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Ready to release</text>
        </svg>
        """;

    private const string LiftingBeam = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A beam has a pivot at the centre. A load of three units sits one mark left. One unit of effort acts on the right.">
          <text x="200" y="24" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Move the one-unit effort</text>
          <path d="M200 103l-15 26h30Z" fill="#DBEAFE" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="beam">
            <rect x="46" y="95" width="308" height="8" rx="0" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M56 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M92 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M128 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M164 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M200 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M236 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M272 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M308 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M344 95v8" fill="none" stroke="#0F172A" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
            <rect x="150" y="66" width="28" height="28" rx="0" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <text x="164" y="85" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">3</text>
            <g data-part="effort">
              <path d="M236 53v34m-6-7 6 7 6-7" fill="none" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="236" y="45" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">1</text>
            </g>
          </g>
          <text x="200" y="149" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Pivot</text>
          <text x="200" y="180" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Load = 3 units  ·  Effort = 1 unit</text>
        </svg>
        """;

    private const string MeshingGears = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A 12-tooth driver meshes with a 24-tooth gear of twice the radius. Marks show each gear’s starting position.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Watch the amber marks</text>
          <g data-part="small">
            <path d="M179.15 105.47l5.80 1.55" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M172.68 116.68l4.24 4.24" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M161.47 123.15l1.55 5.80" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M148.53 123.15l-1.55 5.80" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M137.32 116.68l-4.24 4.24" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M130.85 105.47l-5.80 1.55" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M130.85 92.53l-5.80 -1.55" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M137.32 81.32l-4.24 -4.24" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M148.53 74.85l-1.55 -5.80" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M161.47 74.85l1.55 -5.80" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M172.68 81.32l4.24 -4.24" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M179.15 92.53l5.80 -1.55" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <circle cx="155" cy="99" r="25" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M155 99v-20" fill="none" stroke="#B45309" stroke-width="5" stroke-linecap="round" stroke-linejoin="round"/>
            <circle cx="155" cy="99" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          </g>
          <g data-part="large">
            <path d="M295.54 106.05l5.95 0.78" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M291.89 119.66l5.54 2.30" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M284.84 131.87l4.76 3.65" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M274.87 141.84l3.65 4.76" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M262.66 148.89l2.30 5.54" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M249.05 152.54l0.78 5.95" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M234.95 152.54l-0.78 5.95" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M221.34 148.89l-2.30 5.54" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M209.13 141.84l-3.65 4.76" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M199.16 131.87l-4.76 3.65" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M192.11 119.66l-5.54 2.30" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M188.46 106.05l-5.95 0.78" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M188.46 91.95l-5.95 -0.78" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M192.11 78.34l-5.54 -2.30" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M199.16 66.13l-4.76 -3.65" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M209.13 56.16l-3.65 -4.76" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M221.34 49.11l-2.30 -5.54" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M234.95 45.46l-0.78 -5.95" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M249.05 45.46l0.78 -5.95" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M262.66 49.11l2.30 -5.54" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M274.87 56.16l3.65 -4.76" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M284.84 66.13l4.76 -3.65" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M291.89 78.34l5.54 -2.30" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <path d="M295.54 91.95l5.95 -0.78" fill="none" stroke="#2563EB" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>
            <circle cx="242" cy="99" r="54" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M242 99v-49" fill="none" stroke="#B45309" stroke-width="5" stroke-linecap="round" stroke-linejoin="round"/>
            <circle cx="242" cy="99" r="4" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          </g>
          <text x="121" y="174" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">12 teeth</text>
          <text x="273" y="174" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">24 teeth</text>
          <text x="200" y="195" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Choose a driver, then turn it once.</text>
        </svg>
        """;
}
