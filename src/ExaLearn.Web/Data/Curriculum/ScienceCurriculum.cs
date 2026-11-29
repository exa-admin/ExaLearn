namespace ExaLearn.Web.Data.Curriculum;

public static class ScienceCurriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== YEAR 3 SCIENCE ====================
        new("SCIENCE", 3, "Y3-S1", "Plants, Animals & Skeletons (Biology)", 1,
        [
            new("1.1", "Parts of a Flowering Plant & How Water Travels Up", "UK NC Y3-B1",
                "Have you ever seen a plant flop over on a hot day? It was thirsty! A flowering plant has four main parts, and each part has a job. The roots hold the plant in the soil and drink up water. The stem carries the water up to the leaves and the flower. The leaves use sunlight to make food, and the flower makes seeds for new plants.",
                LessonModels.Model("y3-plant-grower", Year3ScienceDiagrams.FloweringPlantParts, new { water = true, light = true }), "Try it: press the buttons to take away water or light, and watch what happens to the plant. Tap each part to see its job. Then press Give me one to try.",
                "A plant needs these to grow well", "Light + water + air + warmth + room to grow + goodness from the soil = a healthy plant", "Plants make their own food in their leaves, using sunlight. The soil does not feed them. It gives them water and tiny bits of goodness called nutrients.",
                "A white flower stands in a glass of water with blue food colouring. The next day, its petals have turned blue. Why?",
                [new("Step 1 · Water goes in at the bottom", "The cut stem sits in the blue water. The plant takes the water in, just as roots do."), new("Step 2 · The stem carries it up", "Inside the stem are tiny tubes, like thin straws. They carry the blue water up the plant."), new("Step 3 · It reaches the petals", "The water travels all the way up to the flower. The blue colour stays in the petals."), new("Step 4 · The answer", "The petals turned blue because the stem carried the water up. This shows how water travels through a plant.")],
                "Watch out: plants do not get their food from the soil; they make it in their leaves, using sunlight.",
                [
                    new("Which part of a plant holds it in the soil and drinks up water?", ["Roots", "Petals", "Leaves", "Flower"], 0, "The roots spread out under the ground. They hold the plant firm and take in water."),
                    new("What do green leaves do?", ["Make food for the plant using sunlight", "Hold the plant in the ground", "Drink water from the soil", "Make seeds"], 0, "Leaves catch sunlight. They use it to make food for the whole plant."),
                    new("Which part carries water from the roots up to the leaves?", ["Stem", "Petals", "Seeds", "Flower"], 0, "The stem has tiny tubes inside, like straws. They carry water up the plant."),
                    new("A plant is left in a dark cupboard for a week. What happens to its leaves?", ["They go pale and yellow", "They grow bigger and greener", "They turn blue", "Nothing at all"], 0, "Leaves need light to make food. Without light, the plant gets weak and its leaves go pale."),
                    new("What is the job of the flower?", ["To make seeds for new plants", "To drink water", "To hold the plant up", "To make soil"], 0, "Bees carry pollen, a fine yellow dust, from flower to flower. This helps the flower make seeds, and seeds grow into new plants."),
                    new("How are dandelion seeds spread?", ["By the wind", "By ocean waves", "By exploding pods", "By sticking to fur"], 0, "Dandelion seeds have fluffy parachutes. The wind carries them far away to grow.")
                ]),
            new("1.2", "Your Skeleton, Your Muscles & the Food You Need", "UK NC Y3-B2",
                "Squeeze your arm and feel the hard bone inside. All your bones join up to make your skeleton. It holds you up, keeps soft parts like your brain and heart safe, and helps you move. Muscles pull on your bones to move them. Your body also needs the right food to stay healthy. People cannot make their own food like plants do, so we have to eat it.",
                LessonModels.Model("y3-body-explorer", Year3ScienceDiagrams.SkeletonAndArmMuscles, new { start = "skeleton" }), "Try it: tap the bones to find their jobs. Choose Arm muscles and bend the arm to watch the muscles take turns. Choose Food plate to build a meal. Then press Give me one to try.",
                "Your skeleton's three jobs", "Hold you up  ·  Keep soft parts safe  ·  Help you move (muscles pull in pairs)", "A muscle can only pull, never push. To bend your arm, the biceps pulls and the triceps relaxes. To straighten it, they swap.",
                "You need two muscles, the biceps and the triceps, to move your lower arm up and down. Why two?",
                [new("Step 1 · Bend your arm", "Your biceps, on the front of your upper arm, gets short and fat. It pulls your lower arm up."), new("Step 2 · The other muscle rests", "While the biceps pulls, the triceps at the back relaxes. It goes long and thin."), new("Step 3 · Straighten your arm", "Now the triceps pulls and the biceps relaxes. Your arm goes straight again."), new("Step 4 · The answer", "A muscle can only pull, not push. So one muscle pulls the arm up and the other pulls it back.")],
                "Watch out: muscles never push bones; they can only pull (by getting shorter) or relax.",
                [
                    new("Which bones keep your heart and lungs safe?", ["Your ribs", "Your skull", "Your leg bones", "Your backbone"], 0, "Your ribs curve round your chest like a cage. They keep your heart and lungs safe."),
                    new("Which bone protects your brain?", ["Your skull", "Your ribs", "Your knee", "Your arm bone"], 0, "Your skull is like a hard helmet. Your brain sits safely inside it."),
                    new("How do muscles move your bones?", ["They pull on them, working in pairs", "They push the bones apart", "They fill up with air", "They make the bones longer"], 0, "A muscle gets shorter to pull a bone. Then its partner muscle pulls it back."),
                    new("When you bend your arm, what does your triceps do?", ["It relaxes", "It pulls hard", "It pushes the arm up", "It gets short and fat"], 0, "The biceps pulls to bend the arm. The triceps relaxes and goes long and thin."),
                    new("Sam grazed his knee. Which food helps his body grow and mend?", ["Chicken, eggs or beans", "Sweets", "Crisps", "A fizzy drink"], 0, "These foods have lots of protein. Protein helps your body grow and mend itself."),
                    new("Which of these animals has no bones at all?", ["A worm", "A dog", "A fish", "A frog"], 0, "Dogs, fish and frogs all have skeletons. A worm has no bones, so its soft body can bend any way."),
                    new("Plants make their own food. What about people?", ["We must eat food to get what we need", "We make food in our skin", "We get all our food from the air", "We only need water"], 0, "People cannot make their own food. We get energy and goodness by eating the right foods.")
                ])
        ]),
        new("SCIENCE", 3, "Y3-S2", "Rocks, Light & Magnets (Chemistry & Physics)", 2,
        [
            new("2.1", "Rocks, Fossils, Shadows & Magnets", "UK NC Y3-CP1",
                "Have you ever made a shadow puppet with a torch? Rocks are made in three ways: from melted rock, from layers pressed together, or by heat and squeezing. Fossils are usually found in the layered kind, called sedimentary rock. Light travels in straight lines, so anything that blocks it makes a shadow. Magnets pull things made of iron or steel, and they can push or pull other magnets.",
                LessonModels.Model("y3-rocks-light-magnets", Year3ScienceDiagrams.ShadowsRocksMagnets, new { start = "shadows" }), "Try it: choose Shadows and move the puppet nearer the torch to see the shadow grow. Then try Rock sorter and Magnets. Press Give me one to try in each one.",
                "Three things to remember", "Light goes in straight lines  |  Blocking light makes a shadow  |  Different poles pull together (attract), same poles push apart (repel)", "Not every metal is magnetic. A magnet pulls iron and steel, but not copper, aluminium or gold.",
                "You hold a card puppet between a torch and a wall. You move the puppet closer to the torch. What happens to its shadow?",
                [new("Step 1 · Light goes in straight lines", "Light shines out from the torch in straight lines. It cannot bend round the puppet."), new("Step 2 · The puppet blocks some light", "Card is opaque, which means light cannot get through it. Where the light is blocked, a shadow forms on the wall."), new("Step 3 · Move it closer to the torch", "Near the torch, the puppet blocks much more of the light. So a bigger patch of wall is left dark."), new("Step 4 · The answer", "The shadow gets bigger. Move the puppet away from the torch and the shadow gets smaller.")],
                "Watch out: the Moon makes no light of its own; it only shines because sunlight bounces off it.",
                [
                    new("In which kind of rock are fossils found?", ["Sedimentary rock", "Igneous rock", "Metamorphic rock", "Inside hot lava"], 0, "Sedimentary rock forms slowly in gentle layers. Plants and animals trapped in the layers can become fossils."),
                    new("What happens when you put two North poles of magnets together?", ["They push apart (repel)", "They pull together (attract)", "Nothing happens", "They lose their magnetism"], 0, "Same poles push each other away. Different poles, N and S, pull together."),
                    new("Which of these makes a dark shadow?", ["A piece of cardboard", "A clear glass", "Clean water in a jar", "A clear plastic bag"], 0, "Cardboard is opaque, so light cannot get through it. Light passes through clear things, so their shadows are faint or missing."),
                    new("Which of these will a magnet pull?", ["An iron nail", "A copper wire", "An aluminium can", "A gold ring"], 0, "Iron and steel are magnetic. Copper, aluminium and gold are metals too, but a magnet does not pull them."),
                    new("You move a puppet closer to the torch. What happens to its shadow?", ["It gets bigger", "It gets smaller", "It disappears", "It stays the same"], 0, "Closer to the torch, the puppet blocks more of the light, so the shadow grows."),
                    new("Granite was made when hot, melted rock cooled down. What kind of rock is it?", ["Igneous", "Sedimentary", "Metamorphic", "A fossil"], 0, "Igneous rock is made from melted rock that cooled down and went hard."),
                    new("Why should you never look straight at the Sun?", ["Its light is so strong it can hurt your eyes", "It makes the Sun go dim", "It makes your shadow vanish", "It is not bright enough to see"], 0, "Sunlight is very strong. Looking straight at the Sun can damage your eyes, even with sunglasses on.")
                ])
        ]),

        // ==================== YEAR 4 SCIENCE ====================
        new("SCIENCE", 4, "Y4-S1", "States of Matter, Sound & Simple Circuits", 1,
        [
            new("1.1", "Solids, Liquids, Gases & the Water Cycle", "UK NC Y4-C1",
                "Solids keep a fixed shape and volume (tightly packed vibrating particles); liquids flow to take container shape; gases expand to fill any space. Heating causes melting (0°C for ice) and evaporation; cooling causes condensation and freezing.",
                DiagramLibrary.WaterCycle, "Evaporation, condensation, and precipitation circulate water continuously.",
                "State Changes", "Solid →(Melt)→ Liquid →(Evaporate)→ Gas  |  Gas →(Condense)→ Liquid", "Water boils at 100°C and freezes/melts at 0°C.",
                "Why do water droplets appear on the OUTSIDE of an ice-cold glass on a warm day?",
                [new("Step 1 · Invisible vapour in warm air", "Warm air contains gaseous water vapour"), new("Step 2 · Cooling contact", "Touching the cold glass cools the vapour back into liquid droplets (condensation).")],
                "Water does NOT leak through the glass — droplets come from water vapour in the surrounding air condensing!",
                [
                    new("What process changes liquid water into water vapour below boiling point?", ["Evaporation", "Condensation", "Freezing", "Melting"], 0, "Evaporation turns surface liquid into gas."),
                    new("At what temperature does pure ice melt into liquid water?", ["0°C", "100°C", "37°C", "-10°C"], 0, "0°C is the melting/freezing point of pure water."),
                    new("In which state of matter are particles packed tightly in a regular fixed arrangement?", ["Solid", "Liquid", "Gas", "Steam"], 0, "Solid particles vibrate about fixed positions."),
                    new("How does sound travel from a vibrating drum to your ear?", ["As vibrations travelling through air particles", "As light beams", "Through a total vacuum", "By electricity"], 0, "Sound requires vibrating particles and cannot travel through a vacuum.")
                ]),
            new("1.2", "Electrical Circuits, Conductors & Insulators", "UK NC Y4-P1",
                "A cell can light a bulb when a conducting path connects one end of the cell, through the bulb, to the other end. A flow of electric charge around the loop is called a current.\n\nImagine leaving a gap between two clips. A strip of bare copper joining the clips completes the path. A dry plastic strip fills the space but does not let enough current through to light the bulb. This difference explains why a lead has copper on the inside and plastic on the outside.",
                Year4CircuitDiagrams.ConductorTester, "Test a conducting bridge and an insulating bridge in the same low-voltage circuit. Watch the bulb.",
                "Circuit rule", "A cell and a complete conducting loop allow current to flow.", "An open switch breaks the path anywhere in a series circuit.",
                "Why are copper electrical wires always wrapped in plastic?",
                [new("Step 1 · Find the path", "Current travels along the copper core."), new("Step 2 · Identify the covering", "Plastic is an electrical insulator."), new("Step 3 · Explain both jobs", "The core carries current. The covering separates it from your hand.")],
                "A broken bulb or open switch anywhere in a series loop turns OFF every bulb in that loop!",
                [
                    new("Which material is a good electrical CONDUCTOR?", ["Copper", "Plastic", "Rubber", "Dry wood"], 0, "Metals like copper conduct electricity readily."),
                    new("Why will a bulb NOT light if a switch in a series circuit is open?", ["There is a gap breaking the complete circuit loop", "The battery ran out instantly", "The bulb is too hot", "Air conducts too much power"], 0, "Current cannot jump across an open air gap."),
                    new("Adding a second identical cell (battery) in the same direction makes a bulb:", ["Brighter", "Dimmer", "Go out", "Change colour"], 0, "Higher voltage pushes greater current through the bulb."),
                    new("A dry plastic strip bridges two clips. Why does the test bulb stay dark?", ["The plastic is an insulator", "Every solid is a conductor", "The clips must be the same colour", "The bulb needs a second switch"], 0, "Dry plastic does not provide a conducting path between the clips.")
                ], ModelKey: "y4-conductor-bench")
        ]),

        // ==================== YEAR 5 SCIENCE ====================
        new("SCIENCE", 5, "Y5-S1", "Forces, Earth & Space & Separating Mixtures", 1,
        [
            new("1.1", "Gravity, Air Resistance, Friction & Levers", "UK NC Y5-P1",
                "Gravity pulls all masses toward Earth's centre (weight is measured in Newtons, N). Friction, air resistance, and water resistance oppose motion. Simple machines (levers, pulleys, gears) allow a smaller effort force to lift a larger load.",
                DiagramLibrary.ForcesDiagram, "Opposing force arrows show thrust versus drag and net resultant force.",
                "Forces Key", "Force Unit = Newton (N)  |  Streamlined shape = Lower Drag", "Mass (kg) stays the same everywhere; Weight (N) changes with gravity!",
                "Why does a wide parachute fall much more slowly than a crumpled ball of paper?",
                [new("Step 1 · Surface area", "The open parachute has a large surface area catching air particles"), new("Step 2 · Opposing force", "Much greater upward air resistance opposes downward gravity, slowing the fall.")],
                "Do NOT say gravity disappears on the Moon — Moon gravity is simply weaker (~1/6th of Earth's).",
                [
                    new("What unit is force (including weight) measured in?", ["Newtons (N)", "Kilograms (kg)", "Metres (m)", "Watts (W)"], 0, "Forces are measured in Newtons using a Newton-meter."),
                    new("What force slows down a skydiver once their parachute opens?", ["Air resistance (drag)", "Magnetism", "Upthrust from water", "Nuclear force"], 0, "Large surface area increases upward air resistance."),
                    new("Why do we experience Day and Night on Earth?", ["Earth spins once on its axis every 24 hours", "The Sun orbits the Earth daily", "The Moon blocks the Sun nightly", "Earth orbits the Sun every 24 hours"], 0, "Earth's 24-hour axial rotation brings each side into and out of sunlight."),
                    new("How long does Earth take to complete one full orbit around the Sun?", ["365.25 days (1 year)", "24 hours", "28 days", "12 days"], 0, "One Earth orbit defines 1 year (giving a leap day every 4 years).")
                ]),
            new("1.2", "Dissolving, Separating Mixtures & Reversible Changes", "UK NC Y5-C1",
                "Soluble solids (like salt) dissolve in water to form a clear solution (reversible via evaporation). Insoluble solids (like sand) are separated by filtration. Burning and rusting are IRREVERSIBLE chemical reactions forming brand-new materials.",
                DiagramLibrary.AtomStructure, "Physical changes rearrange particles without making new substances; chemical reactions form new substances.",
                "Separation Toolkit", "Insoluble solid → Filtering  |  Dissolved salt → Evaporation  |  Iron filings → Magnet", "Dissolving is REVERSIBLE — the salt has NOT vanished; it can be recovered by evaporating the water!",
                "How would you separate a mixture of sand, salt, and water cleanly?",
                [new("Step 1 · Filter", "Pour through filter paper → traps insoluble sand"), new("Step 2 · Evaporate", "Heat salty filtrate → water evaporates, leaving solid salt crystals behind.")],
                "Melting ice is reversible (physical); burning wood is irreversible (chemical).",
                [
                    new("Which method separates insoluble sand from water?", ["Filtration", "Evaporation", "Magnetism", "Freezing"], 0, "Sand grains are too large to pass through filter paper pores."),
                    new("How do you recover dissolved salt from salty water?", ["Evaporate the water", "Use a sieve", "Use a magnet", "Filter it"], 0, "Dissolved salt passes through filter paper, so evaporation leaves salt crystals behind."),
                    new("Which change is IRREVERSIBLE (creates new substances)?", ["Burning a piece of wood", "Melting chocolate", "Freezing water", "Dissolving sugar"], 0, "Burning produces ash and gases that cannot turn back into wood."),
                    new("A solid that dissolves cleanly in a liquid is described as:", ["Soluble", "Insoluble", "Opaque", "Magnetic"], 0, "Soluble substances dissolve to form a solution.")
                ])
        ]),

        // ==================== YEAR 6 SCIENCE ====================
        new("SCIENCE", 6, "Y6-S1", "Circulatory System, Evolution & Light/Electricity", 1,
        [
            new("1.1", "Human Circulatory System & Evolution by Natural Selection", "UK NC Y6-B1",
                "The heart is a muscular double pump driving oxygenated blood from the lungs through arteries to body cells, and deoxygenated blood back via veins. Evolution occurs over many generations as organisms with helpful inherited adaptations survive and reproduce (Natural Selection).",
                DiagramLibrary.PlantCell, "Living cells rely on oxygen and glucose delivered by the circulatory system for respiration.",
                "Blood Vessels & Evolution", "Arteries = Away from heart  |  Veins = Back to heart  |  Variation + Selection = Evolution", "Remember 'A' for Arteries = Away from the heart!",
                "Why does heart rate increase rapidly during sprinting?",
                [new("Step 1 · Muscle demand", "Working muscles need more oxygen and glucose for respiration to release energy"), new("Step 2 · Heart response", "Heart beats faster to pump oxygenated blood more quickly and remove carbon dioxide.")],
                "Individual organisms do NOT choose to evolve during their lifetime — populations adapt across many generations.",
                [
                    new("Which blood vessels carry blood AWAY from the heart at high pressure?", ["Arteries", "Veins", "Alveoli", "Bronchi"], 0, "Arteries carry blood away from the heart with thick muscular walls."),
                    new("What evidence provides a record of how ancient organisms changed over millions of years?", ["Fossils", "Clouds", "Magnets", "Rainbows"], 0, "Fossil sequences show structural evolution across geological time."),
                    new("Why do polar bears have thick white fur and blubber?", ["Inherited adaptations for insulation and camouflage in Arctic habitats", "They paint their fur", "They chose to grow blubber last winter", "To reflect magnets"], 0, "Natural selection favoured individuals best suited to freezing snow environments."),
                    new("Which component of blood carries oxygen using haemoglobin?", ["Red blood cells", "Platelets", "Plasma only", "White blood cells"], 0, "Red blood cells transport oxygen from lungs to respiring tissues.")
                ])
        ]),

        // ==================== YEAR 7 SCIENCE (KS3) ====================
        new("SCIENCE", 7, "Y7-S1", "Biology: Cells, Microscopes & Organ Systems", 1,
        [
            new("1.1", "Plant vs Animal Eukaryotic Cells & Specialised Cells", "UK NC KS3-B1",
                "Both plant and animal cells have a nucleus, cytoplasm, cell membrane, ribosomes, and mitochondria. Plant cells additionally possess a cellulose cell wall, permanent vacuole, and chloroplasts. Magnification = Image Size ÷ Actual Size.",
                DiagramLibrary.PlantCell, "Labelled plant cell comparing shared eukaryotic organelles with plant-exclusive features.",
                "Microscope Formula", "Magnification = Image Size ÷ Actual Size  (Convert mm ↔ μm: ×1,000)", "Plant cells STILL contain mitochondria — they respire 24 hours a day!",
                "A cell has actual size 0.05 mm and appears 20 mm wide under a microscope. Find magnification.",
                [new("Step 1 · Formula", "M = Image ÷ Actual"), new("Step 2 · Divide", "20 ÷ 0.05 = ×400")],
                "Always ensure Image Size and Actual Size use the EXACT same units before dividing!",
                [
                    new("Which organelle is the site of aerobic respiration in BOTH plant and animal cells?", ["Mitochondria", "Chloroplasts", "Cell wall", "Vacuole"], 0, "Mitochondria release energy via aerobic respiration."),
                    new("Which three structures are found in plant cells but NOT animal cells?", ["Cell wall, chloroplasts, permanent vacuole", "Nucleus, membrane, cytoplasm", "Mitochondria, ribosomes, DNA", "Cilia, haemoglobin, flagella"], 0, "Cellulose cell wall, chloroplasts, and permanent vacuole are plant-specific."),
                    new("Why do root hair cells have a long hair-like projection and NO chloroplasts?", ["Large surface area for water uptake; underground so no light for photosynthesis", "To attract insects", "To store oxygen bubbles", "To swim through soil"], 0, "Root hair shape maximises absorption; dark soil makes chloroplasts unnecessary."),
                    new("An image measures 15 mm and actual cell size is 0.03 mm. Magnification?", ["×500", "×450", "×50", "×0.45"], 0, "15 ÷ 0.03 = 500.")
                ])
        ]),
        new("SCIENCE", 7, "Y7-S2", "Chemistry & Physics: Atoms, Acids/Alkalis & Energy Stores", 2,
        [
            new("2.1", "Elements, Compounds, Mixtures & Neutralisation (pH Scale)", "UK NC KS3-C1",
                "Elements contain one type of atom; compounds contain two or more elements CHEMICALLY bonded; mixtures are physically combined. On the pH scale (0–14): Acids < 7, Neutral = 7, Alkalis > 7. Acid + Alkali → Salt + Water (Neutralisation).",
                DiagramLibrary.AtomStructure, "Atomic structure determines how elements bond chemically into compounds.",
                "Neutralisation Equation", "Acid + Alkali  →  Salt + Water   (pH moves towards 7)", "Universal Indicator: Red = strong acid, Green = neutral (pH 7), Purple = strong alkali.",
                "Write the word equation for reacting Hydrochloric Acid with Sodium Hydroxide.",
                [new("Step 1 · Identify salt name", "Sodium + Chloride → Sodium Chloride"), new("Step 2 · Complete equation", "Hydrochloric Acid + Sodium Hydroxide → Sodium Chloride + Water")],
                "Hydrochloric acid makes CHLORIDES, Sulphuric acid makes SULPHATES, Nitric acid makes NITRATES!",
                [
                    new("What colour does Universal Indicator turn in a neutral solution (pH 7)?", ["Green", "Red", "Purple", "Dark blue"], 0, "pH 7 neutral turns green."),
                    new("What are the products of Acid + Alkali?", ["Salt + Water", "Hydrogen only", "Carbon dioxide + Oxygen", "Metal + Acid"], 0, "Neutralisation always forms a salt and water."),
                    new("Which substance is a COMPOUND (chemically bonded different elements)?", ["Water (H₂O)", "Pure oxygen (O₂)", "Air (mixture of gases)", "Iron filings (Fe)"], 0, "H₂O has hydrogen and oxygen chemically bonded in a fixed 2:1 ratio."),
                    new("What is the Conservation of Energy principle?", ["Energy cannot be created or destroyed, only transferred between stores", "Energy disappears when friction happens", "Energy increases every second", "Heat is not energy"], 0, "Total energy before and after a transfer remains constant.")
                ])
        ]),

        // ==================== YEAR 8 SCIENCE (KS3) ====================
        new("SCIENCE", 8, "Y8-S1", "Photosynthesis, Respiration & Electrical Circuits", 1,
        [
            new("1.1", "Photosynthesis vs Aerobic Respiration", "UK NC KS3-B2",
                "Photosynthesis converts light energy into glucose inside chloroplasts: Carbon Dioxide + Water → Glucose + Oxygen. Aerobic respiration reverses this inside mitochondria to release energy: Glucose + Oxygen → Carbon Dioxide + Water (+ Energy).",
                DiagramLibrary.PlantCell, "Chloroplasts drive photosynthesis in light; mitochondria drive respiration continuously.",
                "Life's Two Equations", "Photosynthesis: CO₂ + H₂O → Glucose + O₂  |  Respiration: Glucose + O₂ → CO₂ + H₂O", "Do NOT write 'energy is produced' — energy is RELEASED/TRANSFERRED by respiration!",
                "Why are leaves wide, flat, and packed with stomata on their underside?",
                [new("Step 1 · Wide flat shape", "Maximises surface area to absorb maximum sunlight"), new("Step 2 · Stomata pores", "Allow CO₂ gas to diffuse in and O₂ to diffuse out.")],
                "Anaerobic respiration in muscles during sprinting produces LACTIC ACID (causing fatigue/oxygen debt).",
                [
                    new("Which gas is a PRODUCT released during photosynthesis?", ["Oxygen", "Carbon dioxide", "Nitrogen", "Methane"], 0, "CO₂ + H₂O → Glucose + Oxygen."),
                    new("Where inside a cell does aerobic respiration occur?", ["Mitochondria", "Chloroplasts", "Cell wall", "Vacuole"], 0, "Mitochondria release energy from glucose and oxygen."),
                    new("What builds up in human muscles during anaerobic respiration?", ["Lactic acid", "Ethanol", "Chlorophyll", "Hydrochloric acid"], 0, "Glucose → Lactic acid (incomplete breakdown without oxygen)."),
                    new("How do you test a leaf for starch produced by photosynthesis?", ["Iodine solution turns blue-black", "Limewater turns milky", "Lit splint pops", "Universal indicator turns red"], 0, "Iodine shifts from orange-brown to blue-black in presence of starch.")
                ]),
            new("1.2", "Electrical Circuits: Series, Parallel & Ohm’s Law (V = I × R)", "UK NC KS3-P2",
                "In a series circuit, current (I, Amps) is identical everywhere while potential difference (V, Volts) splits across components. Ohm's Law links them via V = I × R.",
                DiagramLibrary.ElectricCircuit, "12V cell across a 4 Ω resistor drives 3.0 A measured by the series ammeter.",
                "Ohm’s Law", "V = I × R   |   I = V ÷ R   |   R = V ÷ I", "Ammeter = Series (measures Amps); Voltmeter = Parallel across component (measures Volts).",
                "A 12 V supply drives current through a 4 Ω resistor. Find current I.",
                [new("Step 1 · Rearrange", "I = V ÷ R"), new("Step 2 · Substitute", "I = 12 ÷ 4 = 3.0 A")],
                "In a PARALLEL circuit, adding an extra branch DECREASES total resistance and increases total current from the battery!",
                [
                    new("Voltage is 18 V and resistance is 6 Ω. Calculate current I.", ["3 A", "108 A", "12 A", "0.33 A"], 0, "I = 18 ÷ 6 = 3 A."),
                    new("In a series circuit, how does current behave at different points?", ["It is identical everywhere in the loop", "It gets used up by the bulb", "It doubles after the resistor", "It is zero before the switch"], 0, "Charge is conserved — current is the same everywhere in series."),
                    new("How must a voltmeter be connected?", ["In parallel across the component", "In series inside the loop", "Inside the battery only", "Disconnected from the circuit"], 0, "Voltmeters measure potential difference ACROSS two points."),
                    new("What is the unit of electrical resistance?", ["Ohms (Ω)", "Amps (A)", "Volts (V)", "Joules (J)"], 0, "Resistance is measured in Ohms (Ω).")
                ])
        ]),

        // ==================== YEAR 9 SCIENCE (PRE-GCSE) ====================
        new("SCIENCE", 9, "Y9-S1", "Atomic Structure, Periodic Table & Newton’s Laws", 1,
        [
            new("1.1", "Subatomic Particles, Isotopes & Electron Shells (2,8,8)", "UK NC KS3-C3",
                "Atoms consist of a tiny dense nucleus (Protons +1, mass 1; Neutrons 0, mass 1) surrounded by orbiting Electrons (-1, negligible mass) arranged in shells: 2, 8, 8. Atomic Number = Protons; Mass Number = Protons + Neutrons.",
                DiagramLibrary.AtomStructure, "Carbon atom (Atomic No. 6, Mass No. 12) with 6p+, 6n, and 2,4 electron shells.",
                "Atomic Numbers", "Protons = Atomic No.  |  Neutrons = Mass No. - Atomic No.  |  Electrons = Protons (neutral atom)", "Isotopes are atoms of the SAME element (same protons) with DIFFERENT numbers of neutrons!",
                "Find the protons, neutrons, and electron configuration of Sodium (²³₁₁Na).",
                [new("Step 1 · Protons & Electrons", "11 protons, 11 electrons"), new("Step 2 · Neutrons", "23 - 11 = 12 neutrons"), new("Step 3 · Electron shells", "2, 8, 1 (Group 1 Alkali Metal)")],
                "The Group number equals the number of OUTER SHELL electrons!",
                [
                    new("How many neutrons are in an atom of Fluorine (¹⁹₉F)?", ["10", "9", "19", "28"], 0, "Mass number 19 - Atomic number 9 = 10 neutrons."),
                    new("What is the electron configuration of Oxygen (Atomic No. 8)?", ["2, 6", "2, 8", "4, 4", "1, 7"], 0, "2 electrons fill shell 1; remaining 6 sit in shell 2."),
                    new("What defines two atoms as ISOTOPES of the same element?", ["Same number of protons, different number of neutrons", "Different protons, same neutrons", "Different electrons only", "No nucleus"], 0, "Protons define element identity; neutron count varies between isotopes."),
                    new("Why are Group 0 Noble Gases (like Helium and Neon) unreactive?", ["They already have full outer electron shells", "They have zero protons", "They are metals", "They are liquid at room temperature"], 0, "Stable full outer shells mean they do not easily gain, lose, or share electrons.")
                ]),
            new("1.2", "Resultant Forces & Newton’s Second Law (F = m × a)", "UK NC KS3-P3",
                "If resultant force = 0 N, a stationary object stays stationary and a moving object continues at CONSTANT velocity (Newton's 1st Law). A non-zero resultant force causes acceleration: F = m × a.",
                DiagramLibrary.ForcesDiagram, "30 N thrust opposed by 10 N drag yields 20 N resultant force on 5 kg mass → 4 m/s².",
                "Newton’s 2nd Law", "Resultant Force (N) = Mass (kg) × Acceleration (m/s²)", "Balanced forces (Resultant = 0) do NOT mean the object is stopped — it can move at constant speed!",
                "A 1,200 kg car experiences 4,200 N forward thrust and 600 N drag. Find its acceleration.",
                [new("Step 1 · Resultant force", "F = 4,200 - 600 = 3,600 N"), new("Step 2 · Divide by mass", "a = 3,600 ÷ 1,200 = 3.0 m/s²")],
                "Always subtract opposing forces BEFORE dividing by mass!",
                [
                    new("A 4 kg trolley accelerates at 3 m/s². What is the resultant force?", ["12 N", "1.33 N", "7 N", "0.75 N"], 0, "F = m × a = 4 × 3 = 12 N."),
                    new("A car drives at a steady 70 mph on a straight motorway. What is the resultant force?", ["0 N (thrust equals drag)", "70 N forward", "Increasing", "Negative"], 0, "Constant velocity means acceleration = 0, so resultant force = 0 N."),
                    new("Mass is 8 kg and resultant force is 40 N. Acceleration?", ["5 m/s²", "320 m/s²", "0.2 m/s²", "32 m/s²"], 0, "a = F ÷ m = 40 ÷ 8 = 5 m/s²."),
                    new("Weight on Earth (g = 9.8 N/kg) of a 10 kg backpack is:", ["98 N", "10 N", "0.98 N", "100 kg"], 0, "W = m × g = 10 × 9.8 = 98 N.")
                ])
        ]),

        // ==================== YEAR 10 & 11 SCIENCE (GCSE) ====================
        new("SCIENCE", 10, "Y10-S1", "GCSE Biology, Chemistry & Physics Core (Paper 1)", 1,
        [
            new("1.1", "Transport in Cells: Diffusion, Osmosis & Active Transport", "GCSE Bio 4.1.3",
                "Diffusion moves particles passively down a concentration gradient (High → Low). Osmosis is specifically the diffusion of WATER across a partially permeable membrane from dilute to concentrated solution. Active Transport moves substances AGAINST a gradient (Low → High) using energy from respiration.",
                DiagramLibrary.PlantCell, "Cell membrane regulates passive diffusion, osmosis, and energy-driven active transport.",
                "3 Transport Modes", "Diffusion: High→Low | Osmosis: WATER across membrane | Active: Low→High + ATP Energy", "Osmosis applies STRICTLY to WATER molecules — never say sugar or salt moves by osmosis!",
                "Why does a potato cylinder LOSE mass when placed in strong concentrated sugar solution?",
                [new("Step 1 · Water concentration gradient", "Higher water concentration inside potato cells than in the sugar solution"), new("Step 2 · Osmosis", "Water diffuses OUT of cells across the partially permeable membrane, reducing mass.")],
                "Always state the direction of WATER movement ('from dilute solution to more concentrated solution').",
                [
                    new("Which transport process moves mineral ions from LOW concentration in soil to HIGH concentration in root cells?", ["Active transport", "Osmosis", "Simple diffusion", "Evaporation"], 0, "Moving against a concentration gradient requires Active Transport and energy from mitochondria."),
                    new("Osmosis is defined strictly as the net movement of:", ["Water molecules across a partially permeable membrane", "Any gas in air", "Glucose against a gradient", "Solid starch"], 0, "Osmosis refers exclusively to water across a partially permeable membrane."),
                    new("Percentage change in mass = (Change ÷ Initial Mass) × 100. A potato grows from 2.0 g to 2.4 g. % change?", ["+20%", "+0.4%", "+16.7%", "+40%"], 0, "(0.4 ÷ 2.0) × 100 = +20%."),
                    new("Which factor INCREASES the rate of diffusion?", ["Higher temperature & larger surface area", "Thicker membrane", "Lower temperature", "Smaller concentration difference"], 0, "Higher kinetic energy and greater surface area speed diffusion.")
                ]),
            new("1.2", "Chemical Bonding: Ionic, Covalent & Metallic Structures", "GCSE Chem 4.2",
                "Ionic bonding transfers electrons from a Metal to a Non-Metal forming oppositely charged ions in a giant lattice (high melting point; conducts ONLY when molten/dissolved). Covalent bonding SHARES electrons between Non-Metals (simple molecules have low boiling points due to weak intermolecular forces).",
                DiagramLibrary.AtomStructure, "Outer-shell electron transfer (ionic) vs sharing (covalent) explains physical properties.",
                "Bonding Rules", "Metal + Non-Metal = Ionic (Transfer)  |  Non-Metal + Non-Metal = Covalent (Share)", "Simple covalent substances melt easily because WEAK INTERMOLECULAR FORCES break — NOT the strong covalent bonds!",
                "Explain why solid sodium chloride (NaCl) does not conduct electricity, but molten NaCl does.",
                [new("Step 1 · Solid state", "Ions are locked rigidly in a giant ionic lattice and cannot move"), new("Step 2 · Molten state", "Ions are free to move and carry electrical charge.")],
                "NEVER say ionic compounds conduct because of 'free electrons' — it is FREE-MOVING IONS (metals/graphite use delocalised electrons!).",
                [
                    new("Why do simple covalent molecules like water and CO₂ have low boiling points?", ["Weak intermolecular forces between molecules need little energy to overcome", "Covalent bonds are very weak", "They contain free ions", "They have no electrons"], 0, "Intermolecular forces between molecules break on boiling, not internal covalent bonds."),
                    new("Why can graphite conduct electricity even though it is a non-metal?", ["Each carbon forms 3 bonds, leaving 1 delocalised electron free to carry charge", "It contains mobile ions", "It is a liquid", "It has weak covalent bonds"], 0, "Delocalised electrons move freely between hexagonal carbon layers."),
                    new("What type of bond forms between Magnesium (metal) and Oxygen (non-metal)?", ["Ionic bond", "Simple covalent bond", "Metallic bond", "Hydrogen bond"], 0, "Metal + Non-Metal transfers electrons to form Mg²⁺ and O²⁻ ions."),
                    new("Why are pure metals malleable (easy to bend)?", ["Regular layers of metal ions can slide over each other", "They have no bonds", "They have low melting points", "Their atoms are gases"], 0, "Uniform ion layers slide cleanly while delocalised electrons hold the structure together.")
                ])
        ]),
        new("SCIENCE", 11, "Y11-S1", "GCSE Paper 2 Mastery: Quantitative Chem, Genetics & Waves", 1,
        [
            new("1.1", "Quantitative Chemistry (Moles) & Physics Energy/Wave Equations", "GCSE Paper 2 Mastery",
                "In GCSE Quantitative Chemistry, Moles = Mass (g) ÷ Relative Formula Mass (Mr). In GCSE Physics, Kinetic Energy Ek = ½mv², Gravitational Potential Ep = mgh, Electrical Power P = VI = I²R, and Wave Speed v = f × λ.",
                DiagramLibrary.ElectricCircuit, "Recall and rearrange core GCSE Physics & Chemistry equations with exact SI units.",
                "Core GCSE Equations", "Moles = Mass ÷ Mr  |  Ek = ½mv²  |  P = V×I  |  v = f × λ", "Always convert mass to kg for Ek/Ep, and wavelength to metres for v = fλ!",
                "Calculate the kinetic energy of a 2 kg ball moving at 6 m/s, and the moles in 88 g of CO₂ (Mr = 44).",
                [new("Step 1 · Kinetic Energy", "Ek = 0.5 × 2 × 6² = 1 × 36 = 36 J"), new("Step 2 · Moles of CO₂", "Moles = 88 ÷ 44 = 2.0 mol")],
                "In Ek = ½mv², square ONLY velocity v — never square (m × v)!",
                [
                    new("Calculate the kinetic energy of a 4 kg object moving at 5 m/s.", ["50 J", "100 J", "20 J", "200 J"], 0, "½ × 4 × 5² = 2 × 25 = 50 J."),
                    new("How many moles are in 36 g of water (H₂O, Mr = 18)?", ["2.0 mol", "0.5 mol", "18 mol", "648 mol"], 0, "Moles = 36 ÷ 18 = 2.0 mol."),
                    new("A wave has frequency 50 Hz and wavelength 0.4 m. Wave speed v?", ["20 m/s", "125 m/s", "50.4 m/s", "0.008 m/s"], 0, "v = f × λ = 50 × 0.4 = 20 m/s."),
                    new("An appliance draws 5 A at 230 V. What is its electrical power?", ["1,150 W", "46 W", "235 W", "1,000 W"], 0, "P = V × I = 230 × 5 = 1,150 W.")
                ])
        ])
    ];
}
