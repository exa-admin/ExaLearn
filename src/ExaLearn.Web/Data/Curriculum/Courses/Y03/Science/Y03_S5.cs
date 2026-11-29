namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_S5
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 3, Code: "Y3-S5",
        Title: "Light, reflections and shadows", DisplayOrder: 5,
        Lessons:
    [
        new LessonSpec(
            Code: "5.1",
            Title: "Follow light from a torch to your eye",
            SpecRef: "National Curriculum KS2 · Year 3 · Light",
            ConceptSummary: """
                In a dark den, a toy is hard to see. Switch on a torch and light travels from the torch to the toy. Some of the light bounces off the toy and travels into your eye. Bouncing light is called reflection. A pale toy usually reflects more light than a dark one.

                A torch makes light, so it is a light source. The toy can be seen because it reflects light from a source. Even a dull toy reflects some light in many directions. A smooth mirror reflects it in a much more orderly way.
                """,
            DiagramSvg: ReflectedLight,
            DiagramCaption: "Switch the torch on and follow the two arrows. Add a screen between the toy and the eye to interrupt the second part of the path.",
            KeyRuleLabel: "Seeing an object",
            KeyRuleFormula: "Light source → object → eye",
            KeyRuleNote: "Light must reach your eye for you to see the object.",
            ExamplePrompt: "Why can you see a blue book when you shine a torch on its cover in a dark room?",
            Steps:
            [
                new("Step 1 · Find the source", "The torch makes light."),
                new("Step 2 · Trace the first path", "Light travels from the torch to the cover."),
                new("Step 3 · Trace the second path", "The cover reflects some light into your eye.")
            ],
            CommonPitfall: "Your eye receives light. Drawing an arrow from the eye to the toy puts the path the wrong way round.",
            Questions:
            [
                new("Which object makes its own visible light?", ["A lit lamp", "A mirror", "A wooden toy", "A silver spoon"], 0,
                    "A lit lamp is a light source. The others reflect light."),
                new("What does reflection mean?", ["Light making a sound", "Light bouncing off a surface", "An object getting heavier", "An eye sending out light"], 1,
                    "Reflection happens when light changes direction at a surface."),
                new("Which part receives light so you can see?", ["Your ear", "Your elbow", "Your eye", "Your teeth"], 2,
                    "Light entering the eye allows you to see."),
                new("Light hits a page. Where must some go next for you to read the page?", ["Into your shoes", "Back into the battery only", "Under the table only", "Into your eyes"], 3,
                    "Some light reflected by the page has to reach your eyes."),
                new("Which is the correct path for seeing a ball indoors?", ["Lamp to ball to eye", "Eye to ball to lamp", "Ball to eye to lamp", "Eye to lamp to ball"], 0,
                    "The lamp supplies light and the ball reflects some of it to the eye."),
                new("Which surface usually gives the clearest reflected image?", ["A woolly scarf", "A smooth flat mirror", "Rough cardboard", "Crumpled paper"], 1,
                    "A smooth mirror reflects light in an orderly direction."),
                new("Why can you see a sheet of ordinary paper?", ["It must contain a battery", "It lights up like a flame", "It reflects some light into your eye", "Your eyes shine on it"], 2,
                    "A dull surface can scatter reflected light in many directions."),
                new("A torch shines on a bear. A thick book hides the bear from the eye. What is blocked?", ["All light from torch to bear", "The energy inside the cell", "The light inside the torch only", "Light travelling from bear to eye"], 3,
                    "The book intercepts the reflected light travelling towards the eye."),
                new("Which object reflects sunlight and can be seen in the night sky?", ["The Moon", "A lit candle", "A glowing firefly", "A switched-on lamp"], 0,
                    "The Moon is visible because sunlight reflects from its surface."),
                new("A white card and black card receive the same light. Why might the white card look brighter?", ["It is always a light source", "It reflects more light towards you", "It uses up the torch cell faster", "It sends out sound"], 1,
                    "Pale surfaces generally reflect more of the incoming light.")
            ],
            ModelKey: "y3-reflected-light"),
        new LessonSpec(
            Code: "5.2",
            Title: "Make a puppet shadow grow",
            SpecRef: "National Curriculum KS2 · Year 3 · Light",
            ConceptSummary: """
                A shadow forms when an object blocks light. Cut a puppet from thick card and place it between a small lamp and a white screen. The card is opaque, which means light cannot pass through it. The patch on the screen where light is blocked has the outline of the puppet.

                Light from a small source spreads out as it travels in straight lines. Move the same puppet nearer the lamp and it blocks a wider bundle of paths to the screen. Its shadow grows. Move it nearer the screen and the shadow gets smaller, although the puppet itself stays the same size.
                """,
            DiagramSvg: PuppetShadow,
            DiagramCaption: "Move the puppet between the fixed lamp and screen. Follow the two edge rays and compare the height of the purple shadow.",
            KeyRuleLabel: "Shadow size",
            KeyRuleFormula: "Closer to the small light source → larger shadow",
            KeyRuleNote: "Keep the lamp and screen in place and use the same puppet.",
            ExamplePrompt: "A puppet is too large on a theatre screen. How can you shrink the shadow without cutting the card?",
            Steps:
            [
                new("Step 1 · Keep two things fixed", "Leave the lamp and the screen where they are."),
                new("Step 2 · Move the puppet", "Slide it towards the screen."),
                new("Step 3 · Check the outline", "The blocked patch shrinks towards the size of the puppet.")
            ],
            CommonPitfall: "A larger shadow does not mean the puppet grew. Its distance from the source has changed.",
            Questions:
            [
                new("What is an opaque material?", ["One that makes light", "One that blocks light passing through", "One that lets all light through", "One that is always shiny"], 1,
                    "An opaque material prevents light passing through it."),
                new("Where is the puppet for a shadow on a screen?", ["Behind the screen away from the lamp", "Inside the lamp battery", "Between lamp and screen", "Beside the lamp pointing away"], 2,
                    "The puppet must interrupt the path from the source to the screen."),
                new("What forms the shadow?", ["A stain from the card", "Dark paint moving through the air", "Light from the screen", "A region receiving less light"], 3,
                    "The puppet blocks some light that would otherwise reach the screen."),
                new("Which material suits a dark puppet outline?", ["Thick card", "Clear glass", "Clear film", "Clean transparent acrylic"], 0,
                    "Thick opaque card blocks most light and casts a distinct shadow."),
                new("Move the puppet nearer a small lamp. What happens to its shadow on the fixed screen?", ["It shrinks", "It grows", "It stays the same height always", "It becomes a light source"], 1,
                    "Near the source it blocks a wider spread of paths to the screen."),
                new("Move the puppet towards the screen. What usually happens?", ["The card gets larger", "The screen makes more light", "The shadow gets smaller", "The lamp becomes darker"], 2,
                    "Further from the source the puppet intercepts a narrower spread of rays."),
                new("Which feature helps predict the outline?", ["The name on the battery", "The weight of the table", "The colour of the cable", "The shape facing the lamp"], 3,
                    "The outline follows the shape that blocks the light."),
                new("A hand turns sideways without moving nearer the lamp. Why can its shadow change?", ["Its outline facing the lamp changes", "Its fingers grow longer", "Air starts making light", "The screen becomes transparent"], 0,
                    "Turning the hand changes which light paths it blocks."),
                new("What would make a fair test of puppet distance?", ["Use a bigger puppet each time", "Keep the puppet, lamp and screen the same", "Change the lamp and move the screen", "Move everything at once"], 1,
                    "Holding the other parts still helps isolate the effect of distance."),
                new("Two shadows have different sizes. What extra detail helps explain why?", ["Only the name of the room", "The colour of the table legs", "The puppet distances from the same lamp and screen", "Only the time on the clock"], 2,
                    "Distances affect the spread of blocked rays, so they help explain the sizes.")
            ],
            ModelKey: "y3-shadow-stage")
    ]);

    private const string ReflectedLight = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A torch points at a toy bear. One arrow shows light reaching the bear, and another shows reflected light reaching an eye.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Inside the dark den</text>
          <g data-part="torch">
            <rect x="30" y="72" width="52" height="25" rx="5" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M82 73l13-7v36l-13-7Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g data-part="incoming">
            <path d="M100 85h67m-9-6 9 6-9 6" fill="none" stroke="#B45309" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g data-part="toy">
            <circle cx="190" cy="67" r="8" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <circle cx="214" cy="67" r="8" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <circle cx="202" cy="82" r="19" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <circle cx="196" cy="80" r="2" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
            <circle cx="208" cy="80" r="2" fill="#0F172A" stroke="#0F172A" stroke-width="2"/>
            <circle cx="202" cy="88" r="3" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
          </g>
          <g data-part="reflected">
            <path d="M228 86l64 29m-6-10 6 10-12 1" fill="none" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <g data-part="eye">
            <path d="M301 118q25-24 50 0-25 24-50 0Z" fill="#FFFFFF" stroke="#0F172A" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
            <circle cx="326" cy="118" r="7" fill="#2563EB" stroke="#0F172A" stroke-width="2"/>
          </g>
          <text x="60" y="137" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Torch</text>
          <text x="202" y="137" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Toy</text>
          <text x="326" y="154" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Eye</text>
          <text x="200" y="184" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Torch → toy → eye</text>
        </svg>
        """;

    private const string PuppetShadow = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="Two straight rays from a small lamp pass the edges of a puppet and reach a screen. They mark the shadow boundaries.">
          <text x="200" y="24" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Shadow theatre · side view</text>
          <path d="M45 102L340 47 M45 102L340 157" fill="none" stroke="#B45309" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="rays"/>
          <circle cx="45" cy="102" r="8" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <path d="M340 37V168" fill="none" stroke="#64748B" stroke-width="5" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M340 47V157" fill="none" stroke="#6D28D9" stroke-width="9" stroke-linecap="round" stroke-linejoin="round" data-part="shadow"/>
          <rect x="185" y="76" width="7" height="52" rx="0" fill="#EDE9FE" stroke="#6D28D9" stroke-width="2" data-part="puppet"/>
          <text x="44" y="183" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Lamp</text>
          <text x="184" y="183" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Card puppet</text>
          <text x="340" y="183" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Screen</text>
        </svg>
        """;
}
