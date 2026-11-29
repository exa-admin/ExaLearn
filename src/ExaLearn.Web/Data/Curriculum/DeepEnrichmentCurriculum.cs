namespace ExaLearn.Web.Data.Curriculum;

/// <summary>
/// Rich, deep curriculum expansion:
/// 1. English full reading stories with interactive "Write this story in short" summary rubric + Grammar & Vocabulary builders (Y3-Y11).
/// 2. World Geography: Continents, Countries, Mountain Ranges (Alps, Himalayas, Andes, Rockies), and Seas/Oceans (Y3-Y11).
/// 3. Science Hands-On Experiment lessons embedded directly into year courses (Y3-Y11).
/// </summary>
public static class DeepEnrichmentCurriculum
{
    public static List<TopicSpec> GetTopics()
    {
        var list = new List<TopicSpec>();
        list.AddRange(BuildEnglishStoriesAndVocab());
        list.AddRange(BuildWorldGeographyTopics());
        list.AddRange(BuildScienceExperimentLessons());
        return list;
    }

    private static List<TopicSpec> BuildEnglishStoriesAndVocab() =>
    [
        // YEAR 3
        new("ENGLISH", 3, "Y3-E3", "Short Story Reading & Write in Short", 3,
        [
            new("3.1", "Story: The Clockmaker’s Lighthouse (Read It, Then Tell It in Short)", "UK NC Y3-R2",
                "Has a friend ever asked you, \"What was that film about?\" You did not tell them every single bit. You told them the main things. That is called a summary: a story told in short. Read the story about Thomas and his lighthouse below. Then tell it in 2 or 3 sentences. Say who it is about, what went wrong and how it was put right.",
                LessonModels.Model("y3-story-map", Year3EnrichmentDiagrams.StoryMap), "Try it: tap the four parts of the story into the right order. Then press \"Keep or leave out?\" and sort the main events from the small details.",
                "The tell-it-short rule", "Who + what went wrong + how it was fixed + how it ended", "A summary is short: 2 or 3 sentences. Keep the main events. Leave out small details and the words people say.",
                "Let's tell The Clockmaker’s Lighthouse in short. Answer one question at a time.",
                [
                    new("Step 1 · Who and where?", "Thomas the clockmaker looks after a lighthouse. Start here, so your reader knows who the story is about."),
                    new("Step 2 · What went wrong?", "A storm snapped the big gear, so the light stopped. This is the problem. Every summary needs it."),
                    new("Step 3 · How was it fixed?", "Thomas fitted a spare cog. This is the solution: it shows how the problem was put right."),
                    new("Step 4 · How did it end?", "The light came back and the fishing boat got home safely. Now join your four answers into 2 or 3 sentences.")
                ],
                "Watch out: do not copy whole sentences from the story. Look away, think of the main events, and write them in your own words.",
                [
                    new("Why did the lighthouse beam stop turning?", ["The biggest brass gear snapped", "Thomas forgot to wind it up", "The lamp ran out of oil", "A wave put the light out"], 0, "The storm shook the tower and the biggest gear snapped in two. Without it, the clockwork could not turn the lamp."),
                    new("The story says the rocks were 'treacherous'. What does that word mean?", ["Dangerous, with hidden risks", "Shiny and pretty", "Very far away", "Soft and smooth"], 0, "Treacherous means full of hidden danger. In the dark, a boat could crash on rocks it could not see."),
                    new("How did Thomas solve the problem?", ["He fitted a spare cog he had made", "He rowed out to the fishing boat", "He waited until the morning", "He shouted from the cliff"], 0, "Thomas is a clockmaker, so he knows about gears. He bolted in a spare cog and the beam turned again."),
                    new("What kind of person is Thomas? How do you know?", ["Calm and clever, because he did not panic and he mended the light", "Lazy, because he stayed in bed", "Scared, because he ran away from the tower", "Grumpy, because he shouted at the boat"], 0, "The story says Thomas did not panic. He went straight to his workbench and fixed the gear."),
                    new("Which of these is a small detail you can LEAVE OUT of a summary?", ["It was a night in November", "A storm snapped the gear", "Thomas mended the light", "The boat got home safely"], 0, "The month does not change what happens. The other three are main events, so a summary needs them."),
                    new("Which is the BEST short summary of the story?", ["A storm broke the lighthouse gear, so Thomas the clockmaker mended it with a spare cog and the boat got home safely.", "Thomas had oily fingers and a workbench at the bottom of the stairs.", "The wind howled and there was a sharp crack.", "A lighthouse stood high on the cliffs in Cornwall."], 0, "It says who, what went wrong, how it was fixed and how it ended. The others are only small details.")
                ],
                StoryPassage: """
                High on the Cornish cliffs stood the lighthouse at Lantern Point. Old Thomas the clockmaker looked after it. Every evening, as the sky grew dark, he wound up the great brass clockwork. The clockwork turned the lamp, and its golden beam swept across the sea.

                One wild November night, a storm crashed against the tower. The wind howled. Suddenly there was a sharp crack! The biggest brass gear had snapped in two. The beam stopped turning. Now nobody could see the treacherous rocks below. Out on the dark water, a little fishing boat was trying to reach the harbour.

                Thomas did not panic. He raced down the stairs to his workbench. There lay a strong spare cog he had made for the town hall clock. With steady, oily fingers he bolted it into place. Just in time, the warm beam swept over the waves once more. It showed the fishing boat the safe way home.
                """,
                SummaryKeyPoints: ["Thomas|clockmaker", "lighthouse|beam|lamp|light", "storm|gear|snapped|broke", "spare|cog|wheel|fixed|repaired|mended", "boat|ship|safe|harbour|home"]),
            new("3.2", "Word Builder: The Prefixes un-, dis-, mis- and re-", "UK NC Y3-V1",
                "What is the difference between lucky and unlucky? Just two little letters! A prefix is a group of letters you fix to the front of a word. The word you start with is called the root word. The prefix changes what the root word means. Un- means not, or undo. Dis- means not. Mis- means wrongly. Re- means again. Learn these four and you can work out hundreds of new words.",
                LessonModels.Model("y3-prefix-machine", Year3EnrichmentDiagrams.PrefixMachine), "Try it: tap a prefix, then tap a root word. Read the new word and what it means. Some pairs do not make a real word, so keep testing!",
                "Prefix power", "un- = not or undo  ·  dis- = not  ·  mis- = wrongly  ·  re- = again", "Fix the prefix to the front. The root word keeps all its letters: mis + spell = misspell, dis + appear = disappear.",
                "What does the word 'misunderstand' mean? Let's take it apart.",
                [
                    new("Step 1 · Find the prefix", "The word starts with mis-. Mis- means wrongly."),
                    new("Step 2 · Find the root word", "Take mis- away. The root word that is left is understand."),
                    new("Step 3 · Join the two meanings", "mis + understand = understand wrongly. If you misunderstand the rules of a game, you get them mixed up."),
                    new("Step 4 · Test it in a sentence", "\"I misunderstood and went to the wrong classroom.\" That makes sense, so the meaning is right.")
                ],
                "Watch out: keep every letter, even when the same letter comes twice. Misspell has two s's: one from mis- and one from spell.",
                [
                    new("What does the prefix re- mean in 'rebuild' and 'rewrite'?", ["Again", "Not", "Wrongly", "Before"], 0, "Re- means again. If you rebuild a sandcastle, you build it again."),
                    new("Which word means 'not happy'?", ["unhappy", "mishappy", "rehappy", "dishappy"], 0, "Un- means not, so unhappy means not happy. The other three are not real words."),
                    new("What does 'misbehave' mean?", ["To behave badly", "To behave again", "To behave well", "To stop moving"], 0, "Mis- means wrongly or badly. A puppy that chews your shoes is misbehaving!"),
                    new("Which spelling is correct?", ["disappear", "dissappear", "disapear", "dissapear"], 0, "dis + appear = disappear. Dis- has one s and appear has two p's. No letter is added or dropped."),
                    new("You are home from holiday. Mum says, \"Please ___ your bag.\" Which word fits?", ["unpack", "repack", "mispack", "dispack"], 0, "Unpack means take the things out. Repack means pack again, which you do not need at home."),
                    new("Which spelling is correct?", ["misspell", "mispell", "mispel", "missspell"], 0, "mis + spell = misspell. Keep the s from mis- and the s from spell, so there are two.")
                ])
        ]),

        // YEAR 4
        new("ENGLISH", 4, "Y4-E2", "Short Story Reading, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: The Roman Coin in the Orchard (Read & Write in Short)", "UK NC Y4-R2",
                "Read this short historical mystery, examine its descriptive vocabulary, and then write the story in short (2–3 sentences) capturing the discovery, the clue, and the museum outcome.",
                DiagramLibrary.RhetoricalStructure, "Summarising connects the discovery directly to the ending without copying dialogue.",
                "Story Summary Check", "Character + Discovery + Key Clue + Outcome", "Keep your short version focused — aim for 20 to 60 crisp words.",
                "Identify how Priya proved the metal disc was genuinely Roman.",
                [new("Discovery", "Priya dug up a tarnished bronze disc under an old apple tree"), new("Clue", "Cleaning revealed a crowned emperor and Latin letters"), new("Outcome", "The local museum confirmed it was a 1,800-year-old Roman coin.")],
                "Do not add facts that were NOT in the story!",
                [
                    new("Where did Priya find the tarnished bronze disc?", ["Among the roots of an old apple tree in her grandfather's orchard", "On a sandy beach", "Inside a library book", "At the bottom of a swimming pool"], 0, "She spotted it glinting in the damp soil beneath the apple tree."),
                    new("What does 'tarnished' mean?", ["Dulled or discoloured on the surface with age", "Brand new and polished", "Made of plastic", "Broken in half"], 0, "Metal tarnishes over centuries buried in soil."),
                    new("What clues proved the coin was Roman?", ["An emperor's profile and worn Latin lettering", "A modern date stamp", "A plastic barcode", "Viking runes"], 0, "Latin inscriptions and an emperor portrait identified it as Roman."),
                    new("What did Priya decide to do with the coin at the end?", ["Loan it to the town museum so everyone could learn from it", "Throw it back in the mud", "Spend it at a sweet shop", "Hide it forever"], 0, "She donated/loaned it to the local museum display.")
                ],
                StoryPassage: """
                While helping her grandfather dig a compost trench beneath an ancient apple tree in York, Priya struck something hard with her trowel. Nestled in the dark clay lay a heavy, tarnished bronze disc no wider than a thumbnail.

                Curious, Priya rinsed the earth gently off its surface under the garden tap. Faint ridges emerged: the sharp profile of a laurel-crowned emperor surrounded by weathered Latin letters. Her grandfather gasped, remembering that a Roman road had once run right past the valley.

                The next morning, they carried the find to the Yorkshire Museum. An archaeologist inspected it through a magnifying lens and smiled in amazement — it was an authentic 1,800-year-old coin from Emperor Hadrian's reign. Proudly, Priya agreed to loan it to the museum gallery so visitors could glimpse York's hidden past.
                """,
                SummaryKeyPoints: ["Priya", "coin|disc|bronze", "orchard|apple|tree|dug|York", "Roman|Hadrian|Latin|emperor", "museum|archaeologist|loaned|display"]),
            new("2.2", "Vocabulary & Grammar: Homophones, Suffixes (-tion, -ous) & Precision", "UK NC Y4-V1",
                "Homophones sound identical but have completely different meanings and spellings (there/their/they're; accept/except; weather/whether). Suffixes (-ous, -tion, -ful) change a word's grammatical class (danger → dangerous; invent → invention).",
                DiagramLibrary.GrammarClauseTree, "Check sentence meaning carefully to select the right homophone every time.",
                "Top 3 UK Homophones", "their (belongs) · there (place) · they're (they are)", "Test 'they're' by expanding it to 'they are' — if it sounds wrong, use 'their' or 'there'!",
                "Choose the right words: '___ going to leave ___ coats over ___.'",
                [new("Slot 1", "'They are' works → They're"), new("Slot 2", "Possession (belongs to them) → their"), new("Slot 3", "Location → there")],
                "'Could of' is ALWAYS wrong — write 'could have' (or 'could've')!",
                [
                    new("Choose the correct sentence:", ["They're parking their bicycles over there.", "Their parking they're bicycles over there.", "There parking their bicycles over they're.", "They're parking there bicycles over their."], 0, "They're = they are; their = possession; there = place."),
                    new("Which suffix turns the noun 'courage' into an adjective?", ["-ous (courageous)", "-tion", "-ment", "-ness"], 0, "courage + -ous = courageous (keeps the 'e' to keep the soft 'g' sound!)."),
                    new("Choose the right homophone: 'Everyone arrived on time ___ Oliver.'", ["except", "accept", "expect", "aspect"], 0, "'except' means excluding; 'accept' means to receive/agree."),
                    new("Which sentence uses 'weather / whether' correctly?", ["We checked whether the weather would stay dry.", "We checked weather the whether would stay dry.", "Whether is sunny today.", "I don't know weather to go."], 0, "'whether' introduces a choice/if; 'weather' means climate/rain/sun.")
                ])
        ]),

        // YEAR 5
        new("ENGLISH", 5, "Y5-E2", "Short Story Reading, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: Storm Over Snowdonia (Read & Write in Short)", "UK NC Y5-R3",
                "Read this adventure extract set in Wales, analyse its vivid verbs and vocabulary, then write a concise short summary (2–3 sentences) in the workshop below.",
                DiagramLibrary.RhetoricalStructure, "Distil rising action, turning point, and safe resolution into a crisp summary.",
                "Concise Summary Skill", "Aim for 25–65 words covering setting, crisis, navigation skill, and rescue/arrival.", "Focus on CAUSE and EFFECT: fog struck → used map & compass → reached the shelter safely.",
                "Note how Hannah used map-reading skills rather than panic when mist descended.",
                [new("Setting", "Hannah and her father hiking along a ridge in Snowdonia"), new("Crisis", "Sudden thick mist erased the footpath"), new("Resolution", "Hannah used her OS map and compass bearing to guide them safely to the mountain hut.")],
                "Avoid retelling every single sentence — compress paragraphs into clean overarching actions!",
                [
                    new("What sudden hazard trapped Hannah and her father on the ridge?", ["Thick freezing mist engulfed the footpath and cut visibility", "A forest fire", "An avalanche of sand", "A broken bicycle"], 0, "Dense Welsh mountain mist rapidly swallowed the trail."),
                    new("What does 'engulfed' suggest about the mist?", ["It completely surrounded and swallowed everything", "It drifted far away", "It was light and patchy", "It warmed the hillside"], 0, "'Engulfed' conveys total, sudden envelopment."),
                    new("How did Hannah find the right direction down?", ["She aligned her OS map with her compass bearing to locate the stone shelter", "She ran randomly downhill", "She followed sheep", "She waited for nightfall"], 0, "Careful compass navigation kept them safely on track."),
                    new("Which character trait best describes Hannah?", ["Calm and resourceful", "Careless and hasty", "Selfish", "Indifferent"], 0, "Staying composed and applying map skills demonstrates resourcefulness.")
                ],
                StoryPassage: """
                Sunlight glittered across the slate peaks of Snowdonia as Hannah and her father climbed the rocky ridge above Llyn Idwal. Halfway to the saddle, however, the breeze turned razor-cold and a dense wall of grey mist rolled swiftly across the summit, engulfing the footpath in seconds.

                Visibility shrank to barely three paces. Every cairn looked identical in the swirling fog, and Hannah's father frowned as his phone lost signal completely. Remembering her Geography lessons, Hannah unzipped her rucksack, pulled out the laminated OS map and compass, and calmly took a south-west bearing from the ridge contour line.

                Step by steady step, counting paces between rocky outcrops, she guided them down out of the cloud layer. Twenty minutes later, the slate roof of the mountain rescue hut appeared through the clearing drizzle, and her father laughed with relief at his daughter's steady navigation.
                """,
                SummaryKeyPoints: ["Hannah", "Snowdonia|mountain|ridge|Wales", "mist|fog|cloud|signal", "map|compass|bearing|navigation", "shelter|hut|safe|guided"]),
            new("2.2", "Vocabulary & Grammar: Greek/Latin Roots, Idioms & Colons", "UK NC Y5-V1",
                "Knowing Greek and Latin root families unlocks tough KS2/11+ vocabulary instantly: 'tele-' (far: telescope), 'chron-' (time: chronological), 'aqua-' (water: aquatic), 'bene-' (good: benevolent), 'mal-' (bad: malicious).",
                DiagramLibrary.GrammarClauseTree, "Root morphemes act like master keys for decoding unfamiliar exam words.",
                "Root Families", "chron = time  |  bene = good  |  mal = bad  |  bio = life  |  geo = earth", "Idioms ('break the ice', 'once in a blue moon') have figurative meanings beyond their literal words.",
                "Deduce the meaning of 'chronological' and 'benevolent' from their roots.",
                [new("chron + logical", "chron (time) → arranged in exact time order"), new("bene + volent", "bene (good) + volent (wishing) → kind and generous")],
                "Don't take idioms literally in comprehension questions — explain their figurative meaning!",
                [
                    new("What does 'chronological order' mean?", ["Arranged in the exact time order events occurred", "Arranged alphabetically", "Arranged by size", "Arranged backwards only"], 0, "Greek root 'chron' means time (chronometer, chronicle)."),
                    new("Based on the root 'bene-' (good), a 'benevolent' ruler is:", ["Kind, generous, and caring", "Cruel and greedy", "Frightened", "Forgetful"], 0, "bene- means good/well (benefit, benefactor)."),
                    new("What does the idiom 'burning the midnight oil' mean?", ["Working or studying late into the night", "Cooking dinner", "Wasting petrol", "Lighting a bonfire"], 0, "Figuratively refers to staying up late studying by lamp light."),
                    new("What does the root 'aqu-' mean in 'aqueduct' and 'aquatic'?", ["Water", "Fire", "Air", "Stone"], 0, "Latin 'aqua' means water.")
                ])
        ]),

        // YEAR 6
        new("ENGLISH", 6, "Y6-E2", "SATs Story Comprehension, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: The Signal Box Mystery (Read & Write in Short)", "UK NC Y6-R2",
                "Read this SATs-style suspense story, answer inference and vocabulary questions, and write a tight 2–3 sentence summary in the Write-in-Short workshop.",
                DiagramLibrary.RhetoricalStructure, "Great SATs summaries capture motive, decisive action, and outcome without fluff.",
                "SATs Summary Target", "Concise (20–65 words) · Own words · Key plot arc complete", "Spot every clue the author plants about WHY the signal lamp was flickering.",
                "Check how Arthur's quick thinking prevented a railway disaster.",
                [new("Problem", "A fallen oak tree blocked the railway line on a stormy evening"), new("Action", "Arthur sprinted to the signal box and switched the track signal to red"), new("Outcome", "The London express braked safely in time.")],
                "Always read ALL paragraphs before writing your summary so you don't miss the ending!",
                [
                    new("What obstructed the railway line around the blind bend?", ["A storm-felled oak tree lying across both steel rails", "A herd of sheep", "Floodwater only", "A stalled lorry"], 0, "A massive oak snapped in the gale and blocked the tracks."),
                    new("What does 'imminent' mean in 'sensing imminent danger'?", ["About to happen very soon", "Impossible", "Far in the past", "Unimportant"], 0, "'Imminent' means looming and about to occur immediately."),
                    new("How did Arthur warn the oncoming London express?", ["He alerted the signalman to pull the emergency lever turning the signal lamp red", "He stood on the track waving his coat", "He sent a letter", "He blew a whistle"], 0, "Switching the semaphore/signal to crimson halted the train safely."),
                    new("Why did the writer mention the distant 'rhythmic thunder of steel wheels'?", ["To build urgency and show how little time remained before the express arrived", "To describe the weather", "To show the train was late", "To create humour"], 0, "Auditory imagery heightens suspense and ticking-clock tension.")
                ],
                StoryPassage: """
                Rain lashed the embankment as twelve-year-old Arthur cycled home beside the Great Western railway cutting. Ahead, near the blind chalk bend, a deafening splintering roar shook the ground. A century-old oak had surrendered to the gale, crashing squarely across both gleaming steel rails.

                Arthur's stomach knotted as he heard the distant, rhythmic thunder of steel wheels echoing down the valley — the 6:15 London express was less than four minutes away. Sensing imminent danger, he abandoned his bicycle against the hedge and sprinted up the muddy steps of Elmwood Signal Box, hammering breathlessly on the timber door.

                Without wasting a second, the signalman heaved the heavy iron emergency lever, snapping the distant track lamp to blazing crimson. Moments later, sparks hissed along the rails as the express screeched to a halt fifty yards short of the fallen oak, its passengers safe thanks to Arthur's swift courage.
                """,
                SummaryKeyPoints: ["Arthur", "oak|tree|blocked|rails|track", "train|express", "signal|red|lever|warned", "stopped|safe|halt|saved"])
        ]),

        // YEAR 7–11 SHORT STORIES + WRITE IN SHORT WORKSHOPS
        new("ENGLISH", 7, "Y7-E2", "Short Story Comprehension, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: The Midnight Mapmaker (Read & Write in Short)", "UK NC KS3-R2",
                "Read this atmospheric KS3 narrative, decode Tier-2 vocabulary in context, and distil the entire story into a sharp 2–3 sentence summary.",
                DiagramLibrary.RhetoricalStructure, "Summarising KS3 fiction requires capturing character motivation and thematic resolution.",
                "KS3 Summary Craft", "Protagonist + Conflict + Turning Point + Resolution", "Use precise verbs ('discovered', 'restored', 'proved') instead of 'did' or 'got'.",
                "Focus on how Nadia uncovered the forged map margin and saved the coastal village's common land.",
                [new("Discovery", "Nadia noticed fresh ink altering a 1790 parish map"), new("Action", "She compared it against the county archive survey"), new("Resolution", "The council rejected the developer's false claim and protected the meadow.")],
                "Never include minor sensory adjectives when writing a concise factual summary.",
                [
                    new("What detail made Nadia suspicious of the 1790 parish map?", ["A boundary line drawn in modern blue-black ink that did not match the faded brown iron-gall ink", "The map was folded twice", "It was drawn in pencil", "It had no compass rose"], 0, "The mismatched fresh ink exposed tampering."),
                    new("What does 'meticulous' mean in 'her meticulous inspection'?", ["Showing extreme care and precision for small details", "Rushed and careless", "Loud and boastful", "Confused"], 0, "Meticulous = painstakingly thorough and exact."),
                    new("How did Nadia prove the boundary had been forged?", ["She cross-checked it against the untouched original copy held in the County Record Office", "She asked her neighbour", "She guessed", "She drew a new map"], 0, "Primary archival verification proved the alteration conclusively."),
                    new("What was the final outcome for the village?", ["The council rejected the land grab and preserved the historic meadow", "The meadow was paved over", "The archive closed", "Nadia moved away"], 0, "Her evidence protected the public meadow.")
                ],
                StoryPassage: """
                In the quiet parish archive of Whitby, fourteen-year-old Nadia volunteered every Saturday to catalogue fragile maps. When a wealthy developer claimed that the village's historic clifftop meadow belonged to his private estate, he produced a yellowed 1790 map as proof.

                During her meticulous inspection under a desk lamp, Nadia froze. While the original parish borders were inked in faded rusty brown, a single boundary line cutting across the meadow gleamed in sharp modern blue-black ink. Determined to verify her suspicion, she travelled by bus to the County Record Office and located the untouched duplicate survey from 1790.

                Side by side, the forgery was unmistakable. At Tuesday's parish hearing, Nadia presented both photographs to the stunned committee. Within an hour, the developer withdrew his claim, and Whitby's meadow remained open to the whole community.
                """,
                SummaryKeyPoints: ["Nadia", "map|1790|forged|ink|boundary", "developer|meadow|land", "archive|duplicate|survey|proved", "council|protected|community|withdrew"])
        ]),
        new("ENGLISH", 8, "Y8-E2", "Short Story Analysis, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: The Iron Foundry of 1848 (Read & Write in Short)", "UK NC KS3-R3",
                "Read this Victorian historical fiction piece, examine vocabulary and inference, and practise condensing it into a crisp 2–3 sentence summary.",
                DiagramLibrary.RhetoricalStructure, "Historical fiction summaries link setting, human dilemma, and turning point.",
                "Precise Synthesis", "Capture WHO, WHAT dilemma occurred, and HOW it changed the community.", "Aim for 25–65 words without quoting dialogue verbatim.",
                "Notice how Clara's safety valve redesign saved the workshop and challenged Victorian prejudice.",
                [new("Setting", "1848 Birmingham iron foundry facing dangerous boiler pressure"), new("Action", "Apprentice Clara spotted a hairline crack and fitted a weighted brass relief valve"), new("Outcome", "She prevented an explosion and earned a full engineering apprenticeship.")],
                "Keep summary tense consistent (present OR past tense — don't switch mid-sentence!).",
                [
                    new("What danger did Clara detect on the steam boiler?", ["A hissing hairline fracture beside a jammed pressure gauge", "A leak in the roof", "Missing coal", "Rusty hinges on the door"], 0, "The jammed gauge masked dangerous steam pressure building behind a crack."),
                    new("What does 'sceptical' mean when the foreman looked sceptical?", ["Doubtful and reluctant to believe", "Delighted and enthusiastic", "Furious", "Sleepy"], 0, "Sceptical means unconvinced or questioning."),
                    new("How did Clara's intervention change her future?", ["The foundry owner recognised her talent and granted her a formal engineering apprenticeship", "She left Birmingham", "She became a baker", "The foundry closed permanently"], 0, "Her quick engineering judgement won her formal training."),
                    new("Why did the author contrast 'roaring furnaces' with Clara's 'quiet calculation'?", ["To highlight that calm intelligence conquers chaotic danger", "To show she didn't like noise", "To make the setting funny", "To list factory machines"], 0, "Juxtaposition emphasises composure and skill under pressure.")
                ],
                StoryPassage: """
                Soot drifted across the rafters of Redbrick Ironworks in 1848 as roaring furnaces melted pig iron for Britain's booming railways. Fifteen-year-old Clara, employed only to sweep brass filings, quietly studied every steam diagram pinned to the foreman's wall.

                One sweltering afternoon, she heard a sharp rhythmic hiss beside boiler number three. Its pressure needle sat frozen at safe, yet steam pulsed angrily through a hairline fracture in the casing. The foreman was sceptical at first, dismissing her warning, until Clara pointed to the jammed dial pin and sketched an emergency weighted relief valve on her slate.

                Minutes before the casing could rupture, the crew released the steam and bolted Clara's bypass valve into place. Impressed by her quiet calculation, the foundry owner offered Clara the workshop's first female engineering apprenticeship the very next morning.
                """,
                SummaryKeyPoints: ["Clara", "foundry|boiler|crack|pressure|1848", "valve|warning|fixed|released", "explosion|rupture|prevented|saved", "apprenticeship|engineering|owner"])
        ]),
        new("ENGLISH", 9, "Y9-E2", "Pre-GCSE Story Synthesis, Vocabulary & Write in Short", 2,
        [
            new("2.1", "Story: The Last Telegraph from Shetland (Read & Write in Short)", "UK NC KS3-R4",
                "Read this tension-filled narrative, practise inferring tone and advanced vocabulary, then synthesise the story in short (2–3 sentences).",
                DiagramLibrary.RhetoricalStructure, "Synthesis condenses complex plot developments into clear, objective prose.",
                "Synthesis Standard", "Include setting, dilemma, decisive choice, and resolution in ≤65 words.", "Strong vocabulary (e.g. 'isolated', 'relayed', 'intercepted') makes summaries concise.",
                "Track how Callum's Morse code skill saved a stranded cargo crew in winter.",
                [new("Crisis", "A gale snapped Shetland's main radio mast as a cargo vessel drifted toward reefs"), new("Action", "Callum repaired an antique Morse telegraph key to transmit coordinates"), new("Resolution", "The Aberdeen coastguard intercepted the signal and rescued all twelve sailors.")],
                "Don't include personal opinions ('I liked this story') in an academic summary!",
                [
                    new("Why couldn't the station use its modern radio transmitter?", ["Hurricane-force gusts had snapped the main steel mast cleanly off the cliff", "Nobody knew the password", "The battery was stolen", "It was summer"], 0, "Storm damage knocked out modern communications."),
                    new("What does 'obsolete' mean in 'the obsolete brass telegraph key'?", ["Out of date and replaced by newer technology", "Extremely expensive", "Brand new", "Broken beyond repair"], 0, "Obsolete describes older technology superseded by modern tools."),
                    new("How did Callum alert the Aberdeen coastguard?", ["He wired the backup Morse key to an emergency battery and tapped out the vessel's coordinates", "He lit a bonfire", "He rowed to Aberdeen", "He called on a landline"], 0, "Simple Morse pulses cut through static where voice failed."),
                    new("What theme does this story explore?", ["Classic foundational skills remain vital when modern systems fail", "Technology is always bad", "Sailing is easy", "Winter storms are rare"], 0, "Callum's traditional Morse training proved life-saving during infrastructure failure.")
                ],
                StoryPassage: """
                When an Arctic gale snapped the main steel radio mast on Shetland's northern headland, the coastal watch room fell eerily silent. Through salt-crusted binoculars, junior operator Callum spotted red distress flares arcing above a crippled cargo ship drifting toward the granite skerries.

                Modern screens blinked dead, yet Callum remembered the obsolete brass Morse telegraph key stored in the oak cabinet beneath the chart table. Working by torchlight, he wired the key to a spare emergency battery and a low-slung copper wire aerial, tapping out the ship's exact coordinates in crisp, disciplined dots and dashes.

                Across two hundred miles of white static, an Aberdeen coastguard watchman intercepted the faint Morse pulse. Before dawn broke, a lifeboat reached the listing vessel and brought all twelve crew members safely ashore.
                """,
                SummaryKeyPoints: ["Callum|Shetland", "storm|gale|mast|radio|ship|flares", "Morse|telegraph|key|signal", "coastguard|Aberdeen", "rescued|saved|crew|sailors"])
        ]),
        new("ENGLISH", 10, "Y10-E2", "GCSE Story Reading, Tier-2 Vocabulary & Concise Synthesis", 2,
        [
            new("2.1", "Story: The Observatory Ledger (Read & Write in Short)", "GCSE Lang AO1/AO2",
                "Read this GCSE-level narrative extract, analyse Tier-2 vocabulary and writer's craft, and write a precise 2–3 sentence summary.",
                DiagramLibrary.RhetoricalStructure, "AO1 synthesis tests your ability to identify explicit and implicit key points concisely.",
                "AO1 Synthesis", "Objective · Concise (20–65 words) · Captures core conflict and resolution", "Use formal, detached language when summarising unseen GCSE texts.",
                "Summarise how Dr Patel's granddaughter restored credit for an overlooked Victorian astronomer.",
                [new("Discovery", "Meera found 1894 glass star plates and margin notes in the observatory cellar"), new("Insight", "They proved assistant astronomer Agnes Hale calculated the comet's orbit first"), new("Outcome", "The Royal Society updated its historical records to honour Agnes's achievement.")],
                "Ensure every claim in your summary is verifiable from the passage.",
                [
                    new("What hidden evidence did Meera uncover in the observatory cellar?", ["Glass photographic plates and neat margin calculations proving Agnes Hale computed the comet's orbit first", "A broken telescope mirror", "An empty safe", "A newspaper from 2020"], 0, "The original ledger entries bore Agnes's initials and earlier dates."),
                    new("What does 'overshadowed' imply about Agnes Hale's historical reputation?", ["Her achievements were unfairly obscured by a more famous senior figure", "She worked only at night", "She disliked sunlight", "She made calculation errors"], 0, "'Overshadowed' suggests her credit was hidden by another's prominence."),
                    new("Why did the Royal Society revise its archive?", ["Primary mathematical proof in the 1894 ledger verified Agnes's priority", "Meera wrote a fictional novel", "The director asked them to", "The comet disappeared"], 0, "Dated original calculations established undeniable historical accuracy."),
                    new("Which tone best characterises the final paragraph?", ["Quietly triumphant and restorative", "Sarcastic", "Pessimistic", "Chaotic"], 0, "Restoring long-overdue recognition creates a dignified, restorative tone.")
                ],
                StoryPassage: """
                Clearing dusty crates beneath Cambridge's old observatory dome, graduate student Meera opened a leather-bound ledger dated 1894. Alongside twelve fragile glass photographic plates lay columns of immaculate trigonometry initialled 'A.H.' — predating the celebrated director's published comet orbit by six full weeks.

                For more than a century, junior computer Agnes Hale had been overshadowed in official histories, reduced to an unnamed footnote despite performing the decisive orbital mathematics by candlelight. Meera photographed every dated margin proof and presented a formal paper to the Royal Society's historical committee.

                Three months later, a modest bronze plaque was unveiled beside the dome, permanently restoring Agnes Hale's name beside the comet she had charted first.
                """,
                SummaryKeyPoints: ["Meera", "ledger|1894|plates|calculations", "Agnes|astronomer|comet|orbit", "overshadowed|credit|Royal Society", "plaque|restored|honoured|recognised"])
        ]),
        new("ENGLISH", 11, "Y11-E2", "GCSE Unseen Fiction, Vocabulary & Synthesis Workshop", 2,
        [
            new("2.1", "Story: Winter at Cragmoor Station (Read & Write in Short)", "GCSE Lang Paper 1",
                "Read this GCSE-style unseen fiction extract, examine structural shifts and precise vocabulary, and write a disciplined 2–3 sentence summary.",
                DiagramLibrary.RhetoricalStructure, "Top GCSE candidates distil plot, atmosphere shift, and thematic insight effortlessly.",
                "Paper 1 Mastery", "Track opening isolation → crisis → human solidarity → ending shift", "Precision beats length: pack maximum meaning into 30–65 tight words.",
                "Summarise how snowbound passengers at Cragmoor Station transformed isolation into community.",
                [new("Crisis", "A blizzard stranded the evening train at remote Cragmoor Station"), new("Action", "Stationmaster Owen opened the waiting room coal stove and passengers shared food and stories"), new("Resolution", "By morning, strangers left as friends when the snowplough cleared the line.")],
                "Do not confuse summarising (WHAT happened) with analysing (HOW language works) — keep your short summary crisp and event-driven!",
                [
                    new("What structural shift occurs between paragraphs 1 and 2?", ["A shift from cold, isolated hostility to warmth and collective generosity", "A flashback to summer", "A shift from first-person to dialogue only", "No shift occurs"], 0, "The glowing stove and shared provisions invert the bleak opening mood."),
                    new("What does 'impenetrable' mean in 'an impenetrable curtain of snow'?", ["Impossible to see or pass through", "Thin and transparent", "Warm and melting", "Brief"], 0, "Emphasises total entrapment by the blizzard."),
                    new("How does the stationmaster Owen act as a catalyst in the narrative?", ["Opening the coal stove and brewing tea brings isolated commuters together", "He drives the snowplough", "He locks the station", "He abandons the platform"], 0, "His practical hospitality sparks solidarity among strangers."),
                    new("What wider human idea does the ending imply?", ["Shared adversity often dissolves everyday barriers between strangers", "Trains are unreliable", "Winter is always miserable", "Cities are too quiet"], 0, "The transformed farewell underscores empathy forged in crisis.")
                ],
                StoryPassage: """
                By seven o'clock, an impenetrable curtain of Yorkshire snow had buried the points at Cragmoor Station, stranding forty weary commuters inside unheated carriages. Phones lost signal across the moor; irritation hung heavily in the frost-rimmed air as strangers stared coldly at dark windows.

                Then stationmaster Owen unlocked the old timber waiting room, heaped coal onto the iron stove, and set a blackened kettle to boil. Gradually, barriers thawed. A baker unpacked a tin of ginger biscuits; a violinist tuned her instrument beside the hearth; commuters who had never exchanged a word shared scarves, flasks, and laughter through the howling night.

                When the yellow snowplough finally cleared the track at dawn, the passengers stepped back onto the platform not as irritable strangers, but exchanging addresses with quiet warmth beneath the pale winter sky.
                """,
                SummaryKeyPoints: ["blizzard|snow|stranded|Cragmoor|train", "Owen|stationmaster|stove|waiting room", "passengers|commuters|shared|food|music", "snowplough|morning|dawn", "strangers|friends|warmth|community"])
        ])
    ];

    private static List<TopicSpec> BuildWorldGeographyTopics() =>
    [
        new("GEOG", 3, "Y3-G2", "World Continents, Oceans & Famous Mountains (Interactive Globe)", 2,
        [
            new("2.1", "The 7 Continents, the 5 Oceans and the Alps", "UK NC Y3-G3",
                "If you looked at Earth from space, what would you see? Lots of blue sea and some huge areas of land. We split the land into seven continents. A continent is a huge area of land. We split the sea into five oceans. The UK is part of the continent of Europe. When you know the continents and oceans, you can find any place in the world. You can also open the World Globe in the top bar to spin the whole Earth.",
                LessonModels.Model("y3-world-map", Year3EnrichmentDiagrams.WorldMap), "Try it: tap any land or ocean circle to learn its name. Then press \"Give me one to find\" and test yourself with the names hidden.",
                "7 continents and 5 oceans", "Continents: Europe, Asia, Africa, North America, South America, Oceania, Antarctica  ·  Oceans: Pacific, Atlantic, Indian, Southern, Arctic", "Asia is the biggest continent. The Pacific is the biggest ocean. The UK is in Europe, with the Atlantic Ocean to the west.",
                "Where in the world is the UK? Let's find it on the map, one step at a time.",
                [
                    new("Step 1 · Find the continent", "Look for the red dot above Africa. That is the UK. The land around it is Europe, so the UK is in Europe."),
                    new("Step 2 · Find the nearest ocean", "Look to the left (west) of the UK. That wide stretch of water is the Atlantic Ocean. North America is on the far side."),
                    new("Step 3 · Find the mountains", "Stay in Europe and look for the little peak. Those are the Alps: high, snowy mountains in countries such as France, Switzerland, Italy and Austria.")
                ],
                "Watch out: a continent is not a country. Europe is a continent with lots of countries inside it, and the UK is one of them.",
                [
                    new("Which continent is the United Kingdom in?", ["Europe", "Asia", "North America", "Africa"], 0, "The UK is a group of islands in the north-west of Europe."),
                    new("How many continents are there?", ["7", "5", "6", "12"], 0, "There are 7 continents and 5 oceans. Try not to mix the two numbers up!"),
                    new("Which is the biggest ocean on Earth?", ["The Pacific Ocean", "The Atlantic Ocean", "The Indian Ocean", "The Arctic Ocean"], 0, "The Pacific is the biggest ocean by far. On a flat map it reaches both edges."),
                    new("Which continent are the Alps in?", ["Europe", "South America", "Africa", "Asia"], 0, "The Alps are high mountains in Europe. They cross countries such as France, Switzerland, Italy and Austria."),
                    new("Which continent is the coldest and is covered in ice?", ["Antarctica", "Asia", "Oceania", "Europe"], 0, "Antarctica is at the bottom of the map, around the South Pole. It is covered in thick ice."),
                    new("Which ocean is to the west of the UK?", ["The Atlantic Ocean", "The Pacific Ocean", "The Indian Ocean", "The Southern Ocean"], 0, "The Atlantic Ocean lies between Europe and the Americas. If you sail west from the UK, you cross it.")
                ])
        ]),
        new("GEOG", 4, "Y4-G2", "European Countries, Mountains (Alps/Pyrenees) & Seas", 2,
        [
            new("2.1", "Countries of Europe, The Alps & Mediterranean Seas", "UK NC Y4-G2",
                "Europe contains 44 nations with diverse landscapes: the snowy Alps (highest peak Mont Blanc, 4,808 m), the Pyrenees between France and Spain, the North Sea and Baltic Sea in the north, and the warm Mediterranean Sea in the south. Practise finding them on the Europe & UK Detail map in World Globe!",
                DiagramLibrary.RiverMeander, "Rivers like the Rhine and Danube begin high in the Alps and flow across Europe to the sea.",
                "Key European Landmarks", "Alps = Mont Blanc (4,808 m) | Pyrenees = France–Spain | UK Peak = Ben Nevis (1,345 m)", "Test yourself clicking all 14 European countries, mountains, and seas in the World Globe tab!",
                "Match France, Italy, and Spain with their capitals and neighbouring seas.",
                [new("France (Paris)", "Borders the English Channel, Atlantic, and Mediterranean"), new("Italy (Rome)", "Boot-shaped peninsula south of the Alps in the Mediterranean"), new("Spain (Madrid)", "Iberian Peninsula south of the Pyrenees.")],
                "Switzerland is landlocked inside the Alps — it has NO sea coastline!",
                [
                    new("What is the highest mountain peak in The Alps?", ["Mont Blanc (4,808 m)", "Ben Nevis (1,345 m)", "Mount Everest (8,849 m)", "Mount Kilimanjaro"], 0, "Mont Blanc sits on the France–Italy border in the Alps."),
                    new("Which mountain range forms the natural border between France and Spain?", ["The Pyrenees", "The Himalayas", "The Andes", "The Rockies"], 0, "The Pyrenees stretch from the Bay of Biscay to the Mediterranean."),
                    new("What is the highest mountain in the United Kingdom?", ["Ben Nevis (Scotland, 1,345 m)", "Mont Blanc", "Scafell Pike", "Snowdon"], 0, "Ben Nevis in the Scottish Highlands is the UK's tallest peak."),
                    new("Which warm sea borders Italy, Spain, and Greece to the south?", ["The Mediterranean Sea", "The North Sea", "The Arctic Ocean", "The Irish Sea"], 0, "The Mediterranean separates southern Europe from North Africa.")
                ])
        ]),
        new("GEOG", 5, "Y5-G2", "World Mountain Ranges & Major Seas Atlas", 2,
        [
            new("2.1", "Himalayas, Andes, Rockies, Alps & Global Oceans", "UK NC Y5-G2",
                "Earth's great mountain belts trace tectonic plate collisions: the Himalayas in Asia (Mount Everest, 8,849 m), the Andes along western South America (longest continental range, 7,000 km), the Rockies in North America, and the Alps in Europe. Practice pinpointing all of them on the World Globe (/globe)!",
                DiagramLibrary.TectonicPlates, "Fold mountains form where tectonic plates collide and buckle rock strata upward.",
                "World Mountains", "Himalayas (Asia) · Andes (S. America) · Rockies (N. America) · Alps (Europe)", "Temperature drops by ~6.5°C for every 1,000 m you climb — so even equatorial Kilimanjaro has summit snow!",
                "Compare how the Himalayas and the Andes formed.",
                [new("Himalayas", "Continental–continental collision (Indian & Eurasian plates) → towering fold mountains, no volcanoes"), new("Andes", "Oceanic–continental subduction (Nazca under South American plate) → fold mountains + active volcanoes.")],
                "The Andes are the LONGEST mountain range on land; the Himalayas are the HIGHEST!",
                [
                    new("Which mountain range contains Mount Everest (Earth's highest peak)?", ["The Himalayas (Asia)", "The Alps (Europe)", "The Andes (South America)", "The Rockies (North America)"], 0, "Everest reaches 8,849 m in the Himalayas."),
                    new("Which is the LONGEST continental mountain range on Earth (7,000 km)?", ["The Andes (South America)", "The Alps", "The Pyrenees", "The Pennines"], 0, "The Andes stretch along the entire western edge of South America."),
                    new("Which narrow sea connects to the Mediterranean via the Suez Canal?", ["The Red Sea", "The North Sea", "The Baltic Sea", "The Irish Sea"], 0, "The Red Sea + Suez Canal form Europe's fastest shipping link to Asia."),
                    new("Why is Mount Kilimanjaro snow-capped even though it lies near the Equator?", ["High altitude (5,895 m) makes air much colder than sea level", "It sits in Antarctica", "Ocean waves freeze on it", "Sunlight never reaches Africa"], 0, "Air temperature falls roughly 6.5°C per 1,000 m of elevation.")
                ])
        ]),
        new("GEOG", 6, "Y6-G2", "World Countries, Capitals & Maritime Geography", 2,
        [
            new("2.1", "Major World Countries, Seas & The Gulf Stream", "UK NC Y6-G2",
                "Understanding global locations connects physical and human geography: Brazil (Amazon Basin), India (Himalayas & Indian Ocean monsoons), Egypt (Nile & Red Sea), Japan (Pacific Ring of Fire), and the UK (warmed by the Atlantic Gulf Stream). Challenge yourself on the World Globe Map Quiz!",
                DiagramLibrary.WaterCycle, "Warm Atlantic ocean currents moderate the UK's climate compared to Canada at the same latitude.",
                "UK Maritime Advantage", "Warm North Atlantic Drift keeps UK ports ice-free year-round", "London sits further NORTH than Montreal in Canada, yet has far milder winters thanks to the Atlantic Gulf Stream!",
                "Explain why London has much milder winters than Calgary or Moscow at similar latitudes.",
                [new("Ocean Current", "The warm North Atlantic Drift (Gulf Stream) carries tropical heat northeast across the Atlantic"), new("Prevailing Winds", "Westerly winds blow across this warm water onto Britain, moderating winter frost.")],
                "Remember: latitude is NOT the only control on climate — ocean currents, altitude, and distance from the sea matter enormously!",
                [
                    new("Why are UK winters much milder than Canada at the exact same latitude?", ["The warm North Atlantic Drift (Gulf Stream) brings heat across the Atlantic", "The UK sits on the Equator", "The UK has taller mountains", "Canada has no oceans"], 0, "Warm ocean currents and westerly winds keep Britain temperate."),
                    new("Which country contains roughly 60% of the Amazon Rainforest?", ["Brazil", "Egypt", "India", "Japan"], 0, "Brazil occupies most of the Amazon River basin in South America."),
                    new("Which ocean surrounds Japan on the Pacific Ring of Fire?", ["Pacific Ocean", "Atlantic Ocean", "Arctic Ocean", "North Sea"], 0, "Japan sits along active subduction trenches in the western Pacific."),
                    new("What is the capital city of Egypt along the River Nile?", ["Cairo", "Nairobi", "Madrid", "New Delhi"], 0, "Cairo lies near the apex of the fertile Nile Delta.")
                ])
        ])
    ];

    private static List<TopicSpec> BuildScienceExperimentLessons() =>
    [
        new("SCIENCE", 3, "Y3-S3", "Hands-On Science Experiments", 3,
        [
            new("3.1", "Experiment: Celery and Coloured Water", "UK NC Y3-EXP1",
                "A plant has no mouth, so how does it drink? Water goes in at the roots and travels up the stem to the leaves. Inside the stem are tiny tubes, a bit like drinking straws. You cannot normally see the water moving. But if you colour the water, you can watch it climb! In this experiment you stand celery in coloured water and measure how high the colour gets.",
                LessonModels.Model("y3-celery-lab", Year3EnrichmentDiagrams.CeleryLab, new { leafRate = 3, bareRate = 1 }), "Try it: press \"Wait 1 hour\" and watch the colour climb the tubes. Which stick is faster: the one with leaves or the one without?",
                "The fair test rule", "Change one thing. Measure one thing. Keep everything else the same.", "At home you change the time and measure how high the colour climbs. In the model, the only difference between the two sticks is the leaves. Everything else stays the same.",
                "After the experiment, the celery leaves look blue. How can you show the water went up INSIDE the stem, and not up the outside?",
                [
                    new("Step 1 · Wipe the outside", "Dry the stem with a paper towel. Now no coloured water is left on the skin."),
                    new("Step 2 · Cut across the stem", "Ask a grown-up to slice across the stem. Look closely at the cut end."),
                    new("Step 3 · Look for the dots", "You see a row of coloured dots. Each dot is the end of a tiny tube full of coloured water. Scientists call these tubes xylem (say: zy-lem)."),
                    new("Step 4 · Say what it shows", "The colour is inside the tubes. So the water travelled up inside the stem.")
                ],
                "Watch out: if one glass has more water, or stands somewhere warmer, the test is not fair. Then you cannot tell what made the difference.",
                [
                    new("What are the coloured dots you see when you cut across the celery stem?", ["The ends of tiny tubes that carry water", "Seeds", "Tiny roots", "Air bubbles"], 0, "The stem is full of tiny tubes. The coloured water is inside them, so each tube shows up as a dot."),
                    new("Which way does water travel in a plant?", ["From the roots, up the stem, to the leaves", "From the leaves, down the stem, to the roots", "From the flowers to the roots", "It stays in the roots"], 0, "Roots take in water from the soil. The stem carries it up to the leaves."),
                    new("In a fair test, how many things do you change?", ["Just one", "Two", "As many as you can", "None"], 0, "If you change only one thing, you know that thing made the difference."),
                    new("In this experiment, what do you MEASURE?", ["How high the colour climbs up the stem", "How heavy the glass is", "How many leaves the celery has", "How many drops are left in the bottle"], 0, "You use a ruler to measure how many centimetres the colour has climbed."),
                    new("One celery stick has leaves and one has none. Both stand in blue water. Which pulls the colour up faster?", ["The stick with leaves", "The stick with no leaves", "Both are the same", "Neither, because celery cannot take in water"], 0, "Water escapes into the air from the leaves. That pulls more water up the tubes, so leaves speed it up."),
                    new("After 2 hours the colour is 6 cm up the stem. It climbs the same amount each hour. How high is it after 3 hours?", ["9 cm", "8 cm", "12 cm", "6 cm"], 0, "6 cm in 2 hours is 3 cm each hour. One more hour adds 3 cm: 6 + 3 = 9 cm.")
                ],
                Experiment: new ExperimentSpec(
                    "Find out how water travels up a plant stem, using coloured water.",
                    ["Fresh celery stick with leaves", "Clear glass or jar", "150 ml of water with blue food colouring", "Ruler and magnifying glass"],
                    "How long the celery stands in the coloured water (hours)",
                    "How high the colour climbs up the stem (cm)",
                    ["Same room", "Same amount of water (150 ml)", "Freshly cut stem"],
                    ["Stir 10 drops of blue food colouring into 150 ml of water.", "Ask a grown-up to cut 2 cm off the bottom of the celery.", "Stand the celery in the glass. Measure how high the colour is after 1, 3 and 6 hours.", "Ask a grown-up to slice across the stem. Look for the blue dots."],
                    "The blue colour climbs higher up the stem each time you look. Later, the leaves get blue lines in them. The cut stem shows a row of blue dots.",
                    "Water travels up the stem through tiny tubes. Water escaping from the leaves into the air pulls more water up behind it."
                ))
        ]),
        new("SCIENCE", 5, "Y5-S2", "Hands-On Science Experiments", 2,
        [
            new("2.1", "Experiment: Separating Sand, Salt & Iron Filings Lab", "UK NC Y5-EXP1",
                "Use physical properties (magnetism, solubility, particle size, and boiling point) to separate a three-part solid mixture cleanly into pure iron, pure sand, and pure salt crystals.",
                DiagramLibrary.AtomStructure, "Physical separation exploits magnetism, solubility, and evaporation without chemical reactions.",
                "3-Stage Separation", "1. Magnet (Iron) → 2. Dissolve & Filter (Sand) → 3. Evaporate (Salt)", "Wrap the magnet in a thin bag so iron filings detach cleanly afterwards!",
                "Why does evaporating salty water leave pure solid salt crystals behind?",
                [new("Step 1 · Boiling points", "Water evaporates easily at 100°C (or lower), whereas salt melts only above 800°C"), new("Step 2 · Crystallisation", "As liquid water escapes as vapour, dissolved salt ions crystallise back into solid white cubes.")],
                "Filtering CANNOT separate dissolved salt from water — you MUST evaporate!",
                [
                    new("Which step should come FIRST when separating dry iron, sand, and salt?", ["Use a magnet to remove dry iron filings", "Add water immediately", "Burn the mixture", "Freeze the mixture"], 0, "Dry iron lifts out cleanly before water makes it clump."),
                    new("What is the solid trapped on the filter paper called?", ["Residue (insoluble sand)", "Filtrate", "Solvent", "Vapour"], 0, "Insoluble residue stays on the filter paper; liquid filtrate passes through."),
                    new("How is dissolved salt finally recovered from the salty filtrate?", ["Evaporation / crystallisation", "Sieving", "Using a magnet", "Decanting"], 0, "Evaporating water leaves pure solid salt behind."),
                    new("Are these separation steps physical (reversible) or chemical?", ["Physical and reversible", "Irreversible chemical reactions", "Nuclear changes", "Biological"], 0, "No new chemical substances are created — the original components are recovered.")
                ],
                Experiment: new ExperimentSpec(
                    "Recover pure iron filings, sand, and salt crystals from a combined dry mixture.",
                    ["30 g mixture (sand + salt + iron)", "Bar magnet in plastic bag", "Warm water beaker & stirrer", "Filter funnel & paper", "Evaporating basin"],
                    "Physical separation technique applied",
                    "Pure substance recovered at each stage",
                    ["Dry starting mixture", "Clean filter paper", "Gentle safe evaporation"],
                    ["Sweep wrapped magnet through dry mixture to extract iron filings.", "Stir remaining sand + salt in warm water until salt dissolves.", "Pour through filter funnel to trap insoluble sand residue.", "Gently evaporate salty filtrate to leave white salt crystals."],
                    "9.8 g iron collected by magnet, 10.1 g sand trapped on filter paper, 9.9 g white cubic salt crystals recovered after evaporation.",
                    "Mixtures can be separated completely by exploiting distinct physical properties (magnetism, solubility, particle size, and boiling point)."
                ))
        ]),
        new("SCIENCE", 8, "Y8-S2", "Hands-On Science Experiments", 2,
        [
            new("2.1", "Experiment: Red Cabbage pH Indicator & Paper Chromatography", "UK NC KS3-EXP1",
                "Investigate chemical mixtures and acidity hands-on: extract anthocyanin pigment from red cabbage to measure pH (1–14), and use paper chromatography to reveal hidden coloured dyes inside black ink.",
                DiagramLibrary.AtomStructure, "Chromatography separates soluble dyes by mobile-phase solubility vs paper attraction.",
                "Rf Formula", "Rf = (Distance travelled by dye) ÷ (Distance travelled by solvent front)", "Draw the chromatography baseline in PENCIL because graphite is insoluble in water!",
                "A pink dye spot moves 4.8 cm while the water solvent front moves 8.0 cm. Calculate Rf.",
                [new("Step 1 · Formula", "Rf = dye distance ÷ solvent front"), new("Step 2 · Divide", "4.8 ÷ 8.0 = 0.60 (always < 1.0)")],
                "Rf can NEVER be greater than 1.0 — a dye cannot outrun the solvent carrying it!",
                [
                    new("Why must you draw the chromatography start line in pencil?", ["Pencil graphite is insoluble and will not run into the ink spots", "Pencil is brighter", "Ink evaporates instantly", "Paper repels ink"], 0, "Pen ink would dissolve and contaminate the separation."),
                    new("What colour does red cabbage indicator turn in acidic lemon juice?", ["Red / bright pink", "Green", "Yellow", "Dark blue"], 0, "Anthocyanin shifts bright red in low-pH acids."),
                    new("If a spot travels 3 cm and the solvent front travels 6 cm, what is Rf?", ["0.50", "2.0", "3.0", "18.0"], 0, "3 ÷ 6 = 0.50."),
                    new("If an ink produces ONLY ONE single spot on chromatography paper, it is:", ["A pure single substance", "A mixture of 5 dyes", "Insoluble sand", "An alkali"], 0, "A pure substance produces exactly one spot; mixtures split into multiple spots.")
                ],
                Experiment: new ExperimentSpec(
                    "Separate black water-soluble ink into hidden dyes and calculate Rf values.",
                    ["Chromatography paper strip", "Pencil & ruler", "Black water-soluble pen", "Beaker with 1 cm water"],
                    "Type of ink pigment",
                    "Distance travelled by each separated colour spot (Rf)",
                    ["Same solvent (water)", "Pencil baseline 2 cm from bottom", "Water level strictly BELOW baseline"],
                    ["Draw a pencil baseline 2 cm from the bottom of the strip.", "Spot black ink cleanly on the pencil line.", "Place strip into 1 cm water so the ink spot stays ABOVE the water.", "Remove before water hits the top, mark solvent front, and compute Rf for each colour."],
                    "Black ink splits cleanly into Yellow (Rf 0.30), Pink (Rf 0.60), and Blue (Rf 0.80) bands.",
                    "Black ink is a mixture of multiple dyes separated by differing solubility in water and affinity for paper."
                ))
        ]),
        new("SCIENCE", 10, "Y10-S2", "GCSE Required Practicals (Osmosis & Rates of Reaction)", 2,
        [
            new("2.1", "GCSE Practical: Osmosis in Potato Cylinders & Collision Theory Rates", "GCSE RP1 / RP5",
                "Master two high-mark GCSE Required Practicals: measuring % mass change of potato cylinders in sucrose solutions (Osmosis) and tracking CO₂ gas volume from marble chips + HCl (Rates of Reaction). Run both simulations in the Science Lab (/experiments)!",
                DiagramLibrary.PlantCell, "Plotting % mass change vs sucrose concentration pinpoints exact internal cell concentration where y = 0%.",
                "GCSE Practical Equations", "% Mass Change = ((Final - Initial) ÷ Initial) × 100  |  Rate = Volume ÷ Time", "Always gently BLOT surface water off potato cylinders before re-weighing so excess drops don't skew mass!",
                "A potato cylinder starts at 2.50 g and finishes at 2.15 g in 0.6 M sucrose. Calculate % mass change.",
                [new("Step 1 · Mass change", "2.15 - 2.50 = -0.35 g"), new("Step 2 · Divide by initial × 100", "(-0.35 ÷ 2.50) × 100 = -14.0%")],
                "Include the MINUS sign (-14.0%) to show mass was LOST by water exiting via osmosis!",
                [
                    new("Why do we blot potato cylinders dry with a paper towel before weighing?", ["To remove external surface water so only internal mass change is measured", "To heat the potato", "To add sugar", "To remove starch"], 0, "External droplets would artificially inflate final mass readings."),
                    new("Where the osmosis graph crosses 0% mass change, what does the sucrose concentration equal?", ["The exact internal solute concentration of the potato cells", "Zero water", "Boiling point", "Maximum rate of reaction"], 0, "Zero net osmosis means isotonic concentrations inside and outside."),
                    new("In the Rates practical, why does crushing marble chips increase reaction rate?", ["Greater surface area increases the frequency of successful collisions per second", "It adds more hydrochloric acid", "It cools the flask", "It produces twice as much total gas"], 0, "More exposed CaCO₃ particles collide more frequently with H⁺ ions."),
                    new("Why is % mass change plotted rather than raw grams changed?", ["Cylinders have slightly different starting masses, so % enables fair comparison", "Grams are too big", "Percentages ignore negative numbers", "Balances only read %"], 0, "Percentage normalises all trials against initial mass.")
                ],
                Experiment: new ExperimentSpec(
                    "Determine internal solute concentration of potato tissue via osmosis.",
                    ["5 uniform 30 mm potato cylinders", "0.0 M to 0.8 M sucrose solutions", "0.01 g digital balance", "Paper towels & boiling tubes"],
                    "Sucrose solution concentration (mol/dm³)",
                    "Percentage change in potato cylinder mass (%)",
                    ["Same cylinder length (30 mm) & peeled skin", "Same soak time (40 min)", "Same temperature & blotting method"],
                    ["Weigh 5 peeled 30 mm potato cylinders and record initial mass.", "Submerge one in each sucrose solution (0.0 M to 0.8 M) for 40 minutes.", "Remove, gently blot surface moisture, and record final mass.", "Compute % mass change and read x-intercept where % change = 0%."],
                    "0.0 M water gains +15.0% (turgid); 0.4 M loses -6.0%; 0.8 M loses -18.0% (flaccid). Zero crossing sits at ~0.28 M.",
                    "Water enters cells by osmosis in dilute solutions (mass increases) and leaves in concentrated solutions (mass decreases)."
                ))
        ])
    ];
}
