namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_E4
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 3, Code: "Y3-E4",
        Title: "Writing a scene", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Choose a verb that shows how someone moves",
                SpecRef: "ExaLearn · Year 3 English · Powerful action verbs",
                ConceptSummary: "A well-chosen verb paints an instant picture in the reader's mind without needing lots of extra words. Compare 'Moss went past the cat' with 'Moss crept past the sleeping cat'. The verb 'crept' immediately shows slow, tiptoeing movement! By choosing between verbs like creep, dash, stumble, and trudge, you tell your reader whether a character is moving quietly, swiftly, clumsily, or with tired heavy steps.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Four illustrated story panels showing Moss the mouse creeping, dashing, stumbling, and trudging">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">How one verb changes the picture of Moss the mouse</text>
                    <g transform="translate(20,42)">
                      <rect width="118" height="166" rx="10" fill="#EEF2FF" stroke="#818CF8" stroke-width="1.5"/>
                      <text x="59" y="22" text-anchor="middle" fill="#3730A3" font-size="13" font-weight="800">CREEP</text>
                      <text x="59" y="38" text-anchor="middle" fill="#4338CA" font-size="10">slow &amp; silent</text>
                      <line x1="14" y1="112" x2="104" y2="112" stroke="#94A3B8" stroke-width="2"/>
                      <ellipse cx="45" cy="103" rx="13" ry="8" fill="#64748B"/><circle cx="57" cy="100" r="5" fill="#64748B"/><circle cx="53" cy="94" r="3" fill="#CBD5E1"/>
                      <path d="M 32 105 Q 20 107 16 101" fill="none" stroke="#475569" stroke-width="1.8"/>
                      <circle cx="88" cy="103" r="10" fill="#FDBA74" stroke="#C2410C" stroke-width="1.3"/>
                      <text x="88" y="88" text-anchor="middle" fill="#9A3412" font-size="9" font-weight="700">zzz</text>
                      <text x="59" y="136" text-anchor="middle" fill="#1E293B" font-size="10.5">Moss crept past</text>
                      <text x="59" y="151" text-anchor="middle" fill="#1E293B" font-size="10.5">the sleeping cat.</text>
                    </g>
                    <g transform="translate(148,42)">
                      <rect width="118" height="166" rx="10" fill="#ECFDF5" stroke="#34D399" stroke-width="1.5"/>
                      <text x="59" y="22" text-anchor="middle" fill="#065F46" font-size="13" font-weight="800">DASH</text>
                      <text x="59" y="38" text-anchor="middle" fill="#047857" font-size="10">fast burst!</text>
                      <line x1="14" y1="112" x2="104" y2="112" stroke="#94A3B8" stroke-width="2"/>
                      <line x1="16" y1="95" x2="42" y2="95" stroke="#10B981" stroke-width="2" stroke-dasharray="4 3"/>
                      <line x1="20" y1="104" x2="46" y2="104" stroke="#10B981" stroke-width="2" stroke-dasharray="4 3"/>
                      <ellipse cx="66" cy="99" rx="14" ry="7" fill="#64748B"/><circle cx="79" cy="97" r="5" fill="#64748B"/>
                      <rect x="92" y="64" width="14" height="48" fill="#A7F3D0" stroke="#059669" stroke-width="1.5"/>
                      <text x="59" y="136" text-anchor="middle" fill="#1E293B" font-size="10.5">Moss dashed out</text>
                      <text x="59" y="151" text-anchor="middle" fill="#1E293B" font-size="10.5">the open door.</text>
                    </g>
                    <g transform="translate(276,42)">
                      <rect width="118" height="166" rx="10" fill="#FFFBEB" stroke="#FBBF24" stroke-width="1.5"/>
                      <text x="59" y="22" text-anchor="middle" fill="#92400E" font-size="13" font-weight="800">STUMBLE</text>
                      <text x="59" y="38" text-anchor="middle" fill="#B45309" font-size="10">trip &amp; wobble</text>
                      <line x1="14" y1="112" x2="104" y2="112" stroke="#94A3B8" stroke-width="2"/>
                      <polygon points="48,112 58,101 70,112" fill="#9CA3AF" stroke="#4B5563" stroke-width="1.3"/>
                      <g transform="rotate(20 68 92)">
                        <ellipse cx="66" cy="92" rx="13" ry="8" fill="#64748B"/><circle cx="78" cy="89" r="5" fill="#64748B"/>
                      </g>
                      <text x="34" y="84" fill="#D97706" font-size="12" font-weight="800">!</text>
                      <text x="59" y="136" text-anchor="middle" fill="#1E293B" font-size="10.5">Moss stumbled</text>
                      <text x="59" y="151" text-anchor="middle" fill="#1E293B" font-size="10.5">over a loose stone.</text>
                    </g>
                    <g transform="translate(404,42)">
                      <rect width="118" height="166" rx="10" fill="#FDF2F8" stroke="#F472B6" stroke-width="1.5"/>
                      <text x="59" y="22" text-anchor="middle" fill="#9D174D" font-size="13" font-weight="800">TRUDGE</text>
                      <text x="59" y="38" text-anchor="middle" fill="#BE185D" font-size="10">heavy &amp; tired</text>
                      <line x1="14" y1="114" x2="104" y2="76" stroke="#94A3B8" stroke-width="2.5"/>
                      <ellipse cx="56" cy="87" rx="13" ry="8" fill="#64748B"/><circle cx="68" cy="84" r="5" fill="#64748B"/>
                      <text x="59" y="136" text-anchor="middle" fill="#1E293B" font-size="10.5">Moss trudged up</text>
                      <text x="59" y="151" text-anchor="middle" fill="#1E293B" font-size="10.5">the steep hill.</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Each action verb shows a different speed and mood: creeping quietly, dashing fast, stumbling clumsily, or trudging wearily.",
                KeyRuleLabel: "Choosing precise verbs",
                KeyRuleFormula: "Replace plain verbs (went, walked) with a verb that shows speed, sound, or effort.",
                KeyRuleNote: "Always read the whole sentence aloud to check the verb fits what is happening in the scene.",
                ExamplePrompt: "Moss the field mouse needs to cross a kitchen floor while a ginger cat is curled up asleep nearby. Which movement verb fits best, and why?",
                Steps:
                [
                    new("Picture the scene", "A cat is sleeping nearby, so Moss must move very quietly and carefully to stay safe."),
                    new("Test possible verbs aloud", "'Dashed' sounds fast and noisy, 'stumbled' means tripping, and 'trudged' sounds heavy and slow."),
                    new("Pick the exact match", "'Crept' fits best: 'Moss crept past the sleeping cat' shows quiet, careful movement in a single word.")
                ],
                CommonPitfall: "Swapping in a dramatic verb just because it sounds exciting can change the meaning — dashing past a sleeping cat creates a completely different scene from creeping!",
                Questions:
                [
                    QuestionSpec.Spelling("Write the verb beginning with cr that means to move slowly and quietly. Moss had to ___ past the cat.", "creep", "Creep has a double e and describes moving slowly and quietly so nobody notices."),
                    QuestionSpec.Spelling("Use dash in the past tense. The mouse ___ through the open door.", "dashed", "Keep the sh at the end of dash and add -ed to write the past tense: dashed."),
                    QuestionSpec.Spelling("Finish the verb that means to trip over something. A loose stone can make you stum___. Write the whole word.", "stumble", "Stumble ends with -ble and means to trip or nearly lose your balance."),
                    new("Which verb best suggests a slow, heavy, tiring walk uphill?",
                        ["Dash", "Trudge", "Creep", "Leap"], 1,
                        "Trudge describes slow, heavy steps when someone is tired or pushing through mud or up a hill."),
                    new("Which word is the verb in the sentence: 'The small red fox leapt over the gate'?",
                        ["small", "fox", "leapt", "gate"], 2,
                        "Leapt is the action word (verb) telling us what the fox did."),
                    new("Moss spots a saucer of milk right before the back door swings shut. Which verb shows a quick burst of speed?",
                        ["Moss crept towards the door.", "Moss trudged towards the door.", "Moss stumbled towards the door.", "Moss dashed towards the door."], 3,
                        "Dashed shows a sudden, fast burst of running to reach the door in time."),
                    new("Which sentence shows a character almost losing their balance?",
                        ["Moss stumbled over the loose stone.", "Moss crept past the sleeping cat.", "Moss dashed across the grass.", "Moss trudged up the muddy track."], 0,
                        "Stumbled tells the reader that Moss tripped and wobbled on the loose stone."),
                    new("Why is 'crept' more effective than 'went' in 'Moss crept past the sleeping cat'?",
                        ["Because crept is a longer word", "Because crept tells the reader how quietly and carefully Moss moved", "Because went is not a verb", "Because crept rhymes with cat"], 1,
                        "A precise verb like crept gives the reader a clear mental picture of quiet, careful movement."),
                    new("A hiker is carrying a heavy rucksack through deep snow at the end of a long day. Which verb fits best?",
                        ["Skipped", "Sprinted", "Trudged", "Darted"], 2,
                        "Trudged matches heavy, tiring movement through deep snow much better than fast or playful verbs."),
                    new("What is the best way to check whether a new verb works in your story?",
                        ["Pick the longest word in the dictionary", "Make sure it rhymes with the noun", "Read the whole sentence aloud and picture the movement", "Remove the main character's name"], 2,
                        "Reading the whole sentence aloud helps you check whether the verb matches the mood and action of the scene.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Place the reader inside a scene",
                SpecRef: "ExaLearn · Year 3 English · Prepositions of place & movement",
                ConceptSummary: "A story setting comes alive when the reader knows exactly where everything is placed. Tiny connecting words called prepositions — such as under, inside, beside, behind, and through — tell us where objects sit or which route a character takes. Change just one preposition and the entire picture shifts! 'Inside the bucket' puts Moss hidden within the bucket walls, whereas 'beside the bucket' leaves Moss sitting out in the open right next to it.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Garden shed scene illustrating four prepositions: under a shelf, inside a bucket, beside a boot, and through a pipe">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#FEFCE8" stroke="#CA8A04" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#713F12" font-size="14" font-weight="700">Inside the Garden Shed: Prepositions show WHERE Moss is</text>
                    <rect x="24" y="46" width="112" height="162" rx="9" fill="#FFFFFF" stroke="#CBD5E1"/>
                    <rect x="36" y="84" width="88" height="10" rx="3" fill="#B45309"/>
                    <line x1="46" y1="94" x2="46" y2="110" stroke="#92400E" stroke-width="3"/>
                    <line x1="114" y1="94" x2="114" y2="110" stroke="#92400E" stroke-width="3"/>
                    <ellipse cx="80" cy="128" rx="13" ry="8" fill="#64748B"/><circle cx="92" cy="125" r="5" fill="#64748B"/>
                    <text x="80" y="68" text-anchor="middle" fill="#1D4ED8" font-size="12.5" font-weight="800">UNDER</text>
                    <text x="80" y="168" text-anchor="middle" fill="#334155" font-size="10.5">under the shelf</text>
                    <text x="80" y="184" text-anchor="middle" fill="#64748B" font-size="9.5">(below it)</text>
                    <rect x="150" y="46" width="112" height="162" rx="9" fill="#FFFFFF" stroke="#CBD5E1"/>
                    <polygon points="178,94 234,94 226,144 186,144" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
                    <ellipse cx="206" cy="96" rx="11" ry="7" fill="#64748B"/><circle cx="215" cy="91" r="4.5" fill="#64748B"/>
                    <text x="206" y="68" text-anchor="middle" fill="#047857" font-size="12.5" font-weight="800">INSIDE</text>
                    <text x="206" y="168" text-anchor="middle" fill="#334155" font-size="10.5">inside the bucket</text>
                    <text x="206" y="184" text-anchor="middle" fill="#64748B" font-size="9.5">(surrounded)</text>
                    <rect x="276" y="46" width="112" height="162" rx="9" fill="#FFFFFF" stroke="#CBD5E1"/>
                    <path d="M 300 84 L 320 84 L 320 124 L 336 124 L 336 142 L 296 142 Z" fill="#15803D" stroke="#14532D" stroke-width="1.8"/>
                    <ellipse cx="358" cy="134" rx="12" ry="7.5" fill="#64748B"/><circle cx="368" cy="131" r="4.5" fill="#64748B"/>
                    <text x="332" y="68" text-anchor="middle" fill="#7C3AED" font-size="12.5" font-weight="800">BESIDE</text>
                    <text x="332" y="168" text-anchor="middle" fill="#334155" font-size="10.5">beside the boot</text>
                    <text x="332" y="184" text-anchor="middle" fill="#64748B" font-size="9.5">(next to it)</text>
                    <rect x="402" y="46" width="114" height="162" rx="9" fill="#FFFFFF" stroke="#CBD5E1"/>
                    <rect x="424" y="102" width="66" height="28" rx="6" fill="#E2E8F0" stroke="#475569" stroke-width="2"/>
                    <line x1="410" y1="116" x2="504" y2="116" stroke="#EA580C" stroke-width="2.5" stroke-dasharray="5 3"/>
                    <polygon points="508,116 499,111 499,121" fill="#EA580C"/>
                    <text x="459" y="68" text-anchor="middle" fill="#C2410C" font-size="12.5" font-weight="800">THROUGH</text>
                    <text x="459" y="168" text-anchor="middle" fill="#334155" font-size="10.5">through the pipe</text>
                    <text x="459" y="184" text-anchor="middle" fill="#64748B" font-size="9.5">(in &amp; out path)</text>
                    </svg>
                    """,
                DiagramCaption: "Four prepositions place Moss clearly in the garden shed: under the shelf, inside the bucket, beside the boot, and running through the pipe.",
                KeyRuleLabel: "Prepositions of position and direction",
                KeyRuleFormula: "Choose a preposition that shows exact position (under, inside, beside) or movement (through, across).",
                KeyRuleNote: "A clear preposition lets a reader sketch the exact arrangement of characters and objects in your scene.",
                ExamplePrompt: "Moss enters a garden shed. How can prepositions tell the reader where Moss hides and how it escapes?",
                Steps:
                [
                    new("Place still objects with position words", "Use 'under a shelf', 'inside a bucket', or 'beside a boot' so the reader can picture exactly where Moss rests."),
                    new("Show routes with direction words", "Use 'through a drainpipe' when Moss enters one side and comes out the other."),
                    new("Test by sketching", "Check your sentence by imagining a drawing of it — if 'inside' and 'beside' make different pictures, make sure you chose the right one!")
                ],
                CommonPitfall: "Confusing 'beside' (next to) with 'inside' (within) completely changes whether a character is hidden or out in plain sight.",
                Questions:
                [
                    QuestionSpec.Spelling("Use the preposition beginning with und. A mouse below the shelf is ___ it.", "under", "Under places the mouse directly below the shelf. Remember the d after the n."),
                    QuestionSpec.Spelling("Use the preposition beginning with ins. The lid was shut and the mouse was ___ the box.", "inside", "Inside puts the mouse within the walls of the box. Join in + side."),
                    new("Which preposition means one object is right next to another?",
                        ["Under", "Beside", "Through", "Inside"], 1,
                        "Beside means next to or alongside something, such as sitting beside a muddy boot."),
                    QuestionSpec.Spelling("Write the preposition beginning with thr. Moss went in one end of the pipe and out the other. It ran ___ the pipe.", "through", "Through describes moving all the way in one side and out the other — check the -ough spelling."),
                    new("Which word adds a clear position to: 'The red kite landed ___ the garden wall'?",
                        ["quickly", "yesterday", "behind", "brightly"], 2,
                        "Behind is a preposition telling the reader the kite's location relative to the wall."),
                    new("Which sentence places a wooden shelf directly above Moss?",
                        ["Moss rested beneath a wooden shelf.", "Moss curled up inside a blue bucket.", "Moss slept beside a rubber boot.", "Moss darted through a plastic pipe."], 0,
                        "Beneath means under or below, which places the wooden shelf directly above Moss."),
                    new("In which scene is Moss surrounded by the walls of a container?",
                        ["Moss sat beside a watering can.", "Moss ran across a flat paving slab.", "Moss hid inside an empty flowerpot.", "Moss paused beneath the bench."], 2,
                        "Inside tells the reader that Moss is enclosed within the walls of the flowerpot."),
                    new("Which sentence describes a path of movement rather than a resting place?",
                        ["Moss waited under the wheelbarrow.", "Moss squeezed through a gap in the fence.", "Moss napped beside a trowel.", "Moss curled up inside a woollen glove."], 1,
                        "Through describes a route entering one side of the gap and exiting the other side."),
                    new("A writer changes 'The cat sat inside the box' to 'The cat sat beside the box'. What changes in the reader's picture?",
                        ["The cat is now next to the box instead of within it", "The box becomes much larger", "The cat runs away quickly", "Nothing changes at all"], 0,
                        "Swapping inside for beside moves the cat out of the container to a spot right alongside it."),
                    new("If your description uses clear prepositions, what should a reader easily be able to do?",
                        ["Guess the price of every object", "Sketch where the objects and characters are arranged", "Know the weather next Tuesday", "Count how many pages are in the book"], 1,
                        "Clear prepositions map out space so any reader can picture or sketch the exact scene.")
                ])
        ]);
}
