namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_S4
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 5, Code: "Y5-S4",
        Title: "Earth, Sun and Moon in motion", DisplayOrder: 4,
        Lessons:
    [
        new LessonSpec(
            Code: "4.1",
            Title: "Why the sky changes from day to night",
            SpecRef: "National Curriculum KS2 · Year 5 · Earth and space",
            ConceptSummary: """
                At lunchtime you see a bright sky, yet a child on the other side of Earth may be looking at stars. Sunlight reaches the half of Earth facing the Sun. The other half faces away. Earth spins on its axis, an imaginary line through its poles. Your town moves with the surface through daylight and darkness.

                One spin takes about 24 hours. In the view from above the North Pole, the Sun stays to the left and the marked town travels round. Follow the town across the boundary between the lit and dark halves. That boundary is where sunrise or sunset happens.
                """,
            DiagramSvg: DayNight,
            DiagramCaption: "Advance the marked town by six hours at a time. Track noon, sunset, midnight and sunrise while the sunlight stays on the same side.",
            KeyRuleLabel: "Earth’s rotation",
            KeyRuleFormula: "One spin ≈ 24 hours → day and night",
            KeyRuleNote: "The marker represents a town near the equator in a simplified equal-day model.",
            ExamplePrompt: "A town starts at noon facing the Sun. Where will the town be about 12 hours later in this model?",
            Steps:
            [
                new("Step 1 · Find the fraction of a spin", "12 hours is half of 24 hours."),
                new("Step 2 · Move the town", "Half a turn carries it to the opposite side."),
                new("Step 3 · Read the light", "It faces away from the Sun at local midnight.")
            ],
            CommonPitfall: "Night is usually Earth’s own dark side. The Moon does not cross in front of the Sun every evening.",
            Questions:
            [
                new("What is Earth’s axis?", ["An imaginary line through its poles", "The path of the Moon", "A bright stripe around the equator", "The boundary of a cloud"], 0,
                    "Earth spins about an imaginary line joining the poles."),
                new("About how long does one spin of Earth take?", ["One hour", "24 hours", "One month", "One year"], 1,
                    "Earth takes about one day to turn once on its axis."),
                new("Which half of Earth has daylight?", ["The half facing away", "Only the northern half", "The half facing the Sun", "Only the half under the Moon"], 2,
                    "Sunlight lights the side of Earth that faces the Sun."),
                new("Why does the Sun appear to move across the sky during the day?", ["The Sun circles Earth once a day", "The Moon pushes the Sun", "Clouds carry the Sun", "Earth is spinning"], 3,
                    "As the ground turns with Earth our view of the Sun changes."),
                new("A town moves from the dark side into sunlight. What event is this?", ["Sunrise", "Sunset", "Midnight", "A lunar orbit"], 0,
                    "The Sun comes into view as the town turns towards its light."),
                new("What fraction of a spin happens in about six hours?", ["A half", "A quarter", "A full turn", "Two turns"], 1,
                    "Six of the roughly 24 hours in a day is one quarter."),
                new("A town faces directly away from sunlight. Which time fits this simple model?", ["Local noon", "Sunrise", "Local midnight", "Sunset"], 2,
                    "The middle of the night occurs when the town is on the far side from the Sun."),
                new("Two equatorial towns are on opposite sides of Earth. One has noon. What fits the other?", ["Also noon", "Necessarily sunrise", "Necessarily sunset", "Around midnight"], 3,
                    "Opposite towns face opposite directions relative to the Sun."),
                new("Why keep the lamp still when using a globe to show day and night?", ["To isolate the effect of the globe turning", "To show the Sun never moves in space", "To stop the globe casting any shadow", "To show only one town can have daylight"], 0,
                    "Turning the globe alone is enough to model the daily change."),
                new("What motion would a model need to add to show a year as well as a day?", ["The Moon blocking the Sun daily", "Earth travelling around the Sun", "A faster spin of the lamp", "The Sun travelling round the town"], 1,
                    "A year comes from Earth’s orbit, while a day comes mainly from its spin.")
            ],
            ModelKey: "y5-earth-spin"),
        new LessonSpec(
            Code: "4.2",
            Title: "Follow Earth and the Moon in their orbits",
            SpecRef: "National Curriculum KS2 · Year 5 · Earth and space",
            ConceptSummary: """
                An orbit is a curved path around another object in space. Earth orbits the Sun. The Moon orbits Earth while Earth carries on moving around the Sun. Gravity pulls the moving objects towards one another, bending their paths. Neither orbit needs a track or a string.

                Earth goes round the Sun in about 365 days. The Moon goes round Earth in about 27 days compared with the distant stars. A month of Moon shapes takes a little longer, about 29½ days, because Earth also moves. In the diagram sizes and distances are adjusted so you can see both journeys.
                """,
            DiagramSvg: NestedOrbits,
            DiagramCaption: "Advance a day, follow one lunar orbit or run a year. Watch the small path travel with Earth along the large path.",
            KeyRuleLabel: "Two orbital periods",
            KeyRuleFormula: "Earth around Sun ≈ 365 days. Moon around Earth ≈ 27 days.",
            KeyRuleNote: "Compare each object with the centre of its own orbit.",
            ExamplePrompt: "After one trip by the Moon around Earth, has Earth finished its trip around the Sun?",
            Steps:
            [
                new("Step 1 · Compare the times", "One lunar orbit takes about 27 days."),
                new("Step 2 · Locate Earth", "Earth has moved along part of its 365-day path."),
                new("Step 3 · Locate the Moon", "Its small path has travelled with Earth.")
            ],
            CommonPitfall: "Orbiting and spinning are different motions. Turning a globe in your hand shows rotation. Carrying it around a lamp shows an orbit.",
            Questions:
            [
                new("What does Earth orbit?", ["The Moon", "The Sun", "Mars", "The North Pole"], 1,
                    "Earth is a planet moving in orbit around the Sun."),
                new("What does the Moon orbit most directly?", ["Venus", "The North Pole", "Earth", "The equator"], 2,
                    "The Moon is Earth’s natural satellite."),
                new("What is an orbit?", ["A spin about an axis only", "A straight track on the ground", "A mark drawn on the Moon", "A curved path around another object in space"], 3,
                    "A body in orbit continually changes direction around another body."),
                new("What gives us a year?", ["One Earth orbit around the Sun", "One spin of Earth", "One orbit of the Moon around Earth", "One sunrise"], 0,
                    "Earth takes roughly 365 days to go once around the Sun."),
                new("Roughly how long is the Moon’s orbit of Earth relative to the stars?", ["24 hours", "27 days", "365 days", "12 hours"], 1,
                    "A lunar orbit compared with distant stars is roughly 27 days."),
                new("What helps keep planets moving along curved orbits?", ["Air resistance in a parachute", "Friction with a rail", "Gravity", "Light reflecting from oceans"], 2,
                    "Gravity acts towards the attracting body and curves the moving planet’s path."),
                new("Earth moves along its orbit. What happens to the Moon’s path around Earth?", ["It stays centred on yesterday’s location", "It becomes centred on Mars", "It stops after one day", "It travels along with Earth"], 3,
                    "The Moon stays bound to the moving Earth while both travel around the Sun."),
                new("Why enlarge the Moon in a classroom orbit diagram?", ["So its position can be seen", "Because it is larger than Earth", "Because all objects have equal sizes", "To show that it shines by itself"], 0,
                    "A visible model often changes the scale of sizes and distances."),
                new("About how many 27-day orbits fit into a 365-day year?", ["Exactly one", "Between 13 and 14", "Between two and three", "Exactly 27"], 1,
                    "Thirteen lots of 27 make 351 days, leaving part of another orbit."),
                new("Which pair of actions models both spin and orbit?", ["Hold both still", "Only switch the lamp on and off", "Turn a globe as you carry it around a lamp", "Only move a label on the globe"], 2,
                    "Turning the globe models rotation while carrying it round the lamp models its orbit.")
            ],
            ModelKey: "y5-earth-moon-orbits")
    ]);

    private const string DayNight = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="View from above the North Pole. The Sun shines from the left onto half of Earth. A town marker starts on the lit side at noon.">
          <text x="200" y="20" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">View from above the North Pole</text>
          <circle cx="44" cy="92" r="23" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <path d="M78 75h65m-6-4 6 4-6 4" fill="none" stroke="#B45309" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M78 92h65m-6-4 6 4-6 4" fill="none" stroke="#B45309" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M78 109h65m-6-4 6 4-6 4" fill="none" stroke="#B45309" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="240" cy="94" r="61" fill="#334155" stroke="#0F172A" stroke-width="2"/>
          <path d="M240 33a61 61 0 0 0 0 122Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="240" cy="94" r="3" fill="#FFFFFF" stroke="#0F172A" stroke-width="2"/>
          <circle cx="190" cy="94" r="7" fill="#F97316" stroke="#0F172A" stroke-width="2" data-part="town"/>
          <text x="49" y="140" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Sun</text>
          <text x="207" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Day side</text>
          <text x="291" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Night side</text>
          <text x="200" y="195" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Marked town at noon</text>
        </svg>
        """;

    private const string NestedOrbits = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A wide path surrounds the Sun. A smaller Moon path is centred on Earth at the right side of the wider path.">
          <text x="200" y="20" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Two journeys at the same time</text>
          <path d="M76 100a124 53 0 1 0 248 0a124 53 0 1 0-248 0" fill="none" stroke="#CBD5E1" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="200" cy="100" r="19" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <text x="200" y="139" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Sun</text>
          <g data-part="system">
            <circle cx="324" cy="100" r="24" fill="none" stroke="#64748B" stroke-width="2"/>
            <circle cx="324" cy="100" r="9" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <circle cx="348" cy="100" r="4" fill="#64748B" stroke="#0F172A" stroke-width="2" data-part="moon"/>
          </g>
          <text x="200" y="179" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Blue = Earth   ·   Grey = Moon</text>
          <text x="200" y="197" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Model day 0</text>
        </svg>
        """;
}
