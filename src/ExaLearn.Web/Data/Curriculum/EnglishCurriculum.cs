namespace ExaLearn.Web.Data.Curriculum;

public static class EnglishCurriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== YEAR 3 ENGLISH ====================
        new("ENGLISH", 3, "Y3-E1", "SPaG: Word Classes, Conjunctions & Speech Marks", 1,
        [
            new("1.1", "Word Jobs: Nouns, Verbs, Adjectives, Adverbs & Prepositions", "UK NC Y3-SPaG1",
                "In a football team, every player has a job. Every word in a sentence has a job too! Nouns name people, places and things (fox, park, Mum), and verbs are doing words (ran, eats). Adjectives describe nouns (hungry, red), and adverbs tell you how something is done (quickly, quietly). Prepositions tell you where something is (under, on, behind). Knowing the jobs helps you build sentences that paint a picture.",
                LessonModels.Model("y3-word-sorter", Year3EnglishDiagrams.WordClasses), "Try it: look at the dark word, then tap the box it belongs in. Sort every word in the sentence, then ask for a new sentence.",
                "Ask what job the word is doing", "Noun = naming word  |  Verb = doing word  |  Adjective = describes a noun  |  Adverb = tells how it is done  |  Preposition = tells where it is", "One word can do different jobs. In 'a light bag', light is an adjective. In 'turn on the light', light is a noun. Always look at the job the word does in that sentence.",
                "Sort the words in: 'The fox darted swiftly beneath the wooden gate.'",
                [new("Step 1 · Find the doing word", "'darted' is what the fox does, so it is the verb."), new("Step 2 · Find the naming words", "'fox' names an animal and 'gate' names a thing, so they are nouns."), new("Step 3 · Look for a describing word", "'wooden' tells you more about the gate, so it is an adjective."), new("Step 4 · Ask how it is done", "'swiftly' tells you how the fox darted, so it is an adverb."), new("Step 5 · Ask where", "'beneath' tells you where the fox went, so it is a preposition.")],
                "Watch out: -ly does not always mean adverb. 'Friendly' describes a person, so it is an adjective. 'Fast' can be an adverb with no -ly at all!",
                [
                    new("Which word is the ADVERB in 'She spoke quietly in the hall'?", ["quietly", "spoke", "hall", "in"], 0, "'Quietly' tells you how she spoke. A word that tells you how something is done is an adverb."),
                    new("Which word is the PREPOSITION in 'The keys are inside the drawer'?", ["inside", "keys", "drawer", "are"], 0, "'Inside' tells you where the keys are. That is the job of a preposition."),
                    new("Which word is the ADJECTIVE in 'The old bridge creaked loudly'?", ["old", "bridge", "creaked", "loudly"], 0, "'Old' describes the bridge. A word that describes a noun is an adjective."),
                    new("Which word is the VERB in 'A tiny mouse nibbled the cheese'?", ["nibbled", "tiny", "mouse", "cheese"], 0, "'Nibbled' is what the mouse does. A doing word is a verb."),
                    new("Which word is a NOUN in 'The happy dog jumped over the puddle'?", ["puddle", "happy", "jumped", "over"], 0, "A puddle is a thing, so 'puddle' is a noun. 'Dog' is a noun too."),
                    new("Choose the right words: 'I ate ___ apple and ___ banana.'", ["an … a", "a … an", "an … an", "a … a"], 0, "Use 'an' when the next word starts with a vowel sound (a, e, i, o, u), like apple. Use 'a' before other sounds, like the b in banana.")
                ]),
            new("1.2", "Speech Marks (Inverted Commas) & Joining Words (Conjunctions)", "UK NC Y3-SPaG2",
                "In a comic, a speech bubble shows the words someone says. In a story, you use inverted commas (also called speech marks) instead. They hug only the words said out loud, and the comma, ? or ! goes inside them. Conjunctions are joining words, like because, when, if, although and so. They stick two ideas together to make one longer, better sentence.",
                LessonModels.Model("y3-speech-and-joiners", Year3EnglishDiagrams.SpeechMarksAndJoiners, new { start = "speech" }), "Try it: tap the first word that is said out loud, then the last one. Then press Joining words and pick the word that makes sense.",
                "Speech marks hug the spoken words", "\"Spoken words,\" said Tom.   The comma, ? or ! goes inside the marks.", "Start a new line each time a new person speaks. Joining words: 'because' gives a reason. 'When' gives a time. 'If' says what must happen first. 'Although' joins on a surprise. 'So' says what happens next.",
                "Add the missing punctuation: come inside called mum it is starting to rain",
                [new("Step 1 · Find the spoken words", "Mum says two things: 'come inside' and 'it is starting to rain'. The words 'called mum' are not said out loud."), new("Step 2 · Wrap the first speech", "\"Come inside,\" called Mum.  The speech starts with a capital letter and the comma sits inside the marks."), new("Step 3 · Wrap the second speech", "\"It is starting to rain.\"  This is a new sentence, so it gets its own marks, with the full stop inside."), new("Step 4 · Read it back", "\"Come inside,\" called Mum. \"It is starting to rain.\"  Only Mum's own words are inside the marks.")],
                "Watch out: the comma goes inside the speech marks. Write \"Hello,\" said Sam, not \"Hello\", said Sam.",
                [
                    new("Which sentence has the speech marks in the right place?", ["\"Watch out!\" shouted Leo.", "\"Watch out\"! shouted Leo.", "\"Watch out! shouted Leo.\"", "Watch out! \"shouted Leo.\""], 0, "Leo only says 'Watch out!'. The marks hug those words, with the exclamation mark inside."),
                    new("\"Time for tea,\" said Dad.  Which words did Dad say out loud?", ["Time for tea", "said Dad", "Time for tea, said Dad", "Dad"], 0, "The words inside the inverted commas are the spoken words. 'said Dad' tells you the speaker."),
                    new("Pick the best joining word: 'I put on my wellies ___ it was muddy.'", ["because", "although", "so", "or"], 0, "The mud is the reason for the wellies. 'Because' gives a reason."),
                    new("Pick the best joining word: 'Ravi was tired, ___ he went to bed.'", ["so", "because", "although", "if"], 0, "Going to bed came next, after being tired. 'So' tells you what happens next."),
                    new("Pick the best joining word: 'Ella still went out to play ___ it was pouring with rain.'", ["although", "so", "or", "if"], 0, "Playing out in pouring rain is a surprise. 'Although' joins on a surprise. It means 'even though'."),
                    new("A new person starts to speak in your story. What should you do?", ["Start a new line", "Leave out the speech marks", "Write in capital letters", "Put a full stop before the name"], 0, "A new speaker gets a new line. It helps your reader follow the conversation."),
                    new("Which word is a conjunction (a joining word)?", ["although", "table", "quickly", "bright"], 0, "'Although' joins two ideas. 'Table' is a noun, 'quickly' is an adverb and 'bright' is an adjective.")
                ])
        ]),
        new("ENGLISH", 3, "Y3-E2", "Reading Comprehension & Inference", 2,
        [
            new("2.1", "Reading Detectives: Find It (Retrieval) or Work It Out (Inference)", "UK NC Y3-R1",
                "Good readers are like detectives. Sometimes the answer is written in the text, and finding it is called retrieval. Other times the writer leaves clues instead of telling you. Working the answer out from a clue and what you know is called inference. Both help you see how characters feel and why things happen.",
                LessonModels.Model("y3-clue-detective", Year3EnglishDiagrams.ClueDetective, new { start = "find" }), "Try it: read the question. For Find it, tap the sentence that tells you. For Work it out, tap a clue, then choose the answer it points to.",
                "Find it, or work it out", "Retrieval = the words tell you.   Inference = a clue in the text + the things you know.", "Always go back to the text. For every answer, point to the word or sentence that proves it. A good detective never just guesses.",
                "Text: 'Sam gripped his umbrella as his trainers squelched along the pavement.' What is the weather like?",
                [new("Step 1 · Check the words", "The text never says 'it is raining'. You cannot just find the answer, so you must work it out."), new("Step 2 · Spot the clues", "'umbrella' and 'squelched' are clues the writer left for you."), new("Step 3 · Add the things you know", "You use an umbrella in the rain, and shoes squelch on wet ground."), new("Step 4 · Give your answer with proof", "It is raining. I know because Sam has an umbrella and his trainers squelched.")],
                "Watch out: don't just guess from your own ideas. If you cannot point to a clue in the text, look again.",
                [
                    new("'Maya's hands shook as she stepped onto the stage.' How is Maya feeling?", ["Maya is nervous", "Maya is angry", "Maya is sleepy", "Maya is hungry"], 0, "Hands often shake when a person is nervous. The text does not say it, so you work it out from the clue."),
                    new("'Tom put his red lunchbox in his bag.' Which question can you answer just by finding the words?", ["What colour is the lunchbox?", "How is Tom feeling?", "What food is in the lunchbox?", "Where is Tom going?"], 0, "The text says the lunchbox is red, so you can find that answer. The sentence does not tell you the other things."),
                    new("'His trainers squelched along the path.' What is the ground like?", ["It is wet and muddy", "It is dry and dusty", "It is icy", "It is covered in carpet"], 0, "Shoes squelch on wet, muddy ground. 'Squelched' is the clue."),
                    new("'Dad yawned and rubbed his eyes.' What can you work out?", ["Dad is tired", "Dad is cross", "Dad is cold", "Dad is hungry"], 0, "People yawn and rub their eyes when they are tired. The clues tell you, even though the text does not say it."),
                    new("'Lily zipped up her coat and pulled her hat over her ears.' What can you work out?", ["It is cold", "It is hot", "It is bedtime", "It is her birthday"], 0, "People zip up coats and cover their ears to keep warm, so it must be cold."),
                    new("Which two things does a good inference need?", ["A clue from the text and the things you already know", "A lucky guess and a long answer", "Only your own ideas", "The longest sentence in the text"], 0, "Inference = a clue in the text + the things you know. Without a clue, it is only a guess.")
                ])
        ]),

        // ==================== YEAR 4 ENGLISH ====================
        new("ENGLISH", 4, "Y4-E1", "Fronted Adverbials, Possessive Apostrophes & Paragraphs", 1,
        [
            new("1.1", "Fronted Adverbials & Expanded Noun Phrases", "UK NC Y4-SPaG1",
                "A fronted adverbial is a word or phrase placed at the start of a sentence to explain when, where, or how the main action happens — and MUST be followed by a comma.",
                DiagramLibrary.GrammarClauseTree, "Fronted adverbials sit before the main clause separated cleanly by a comma.",
                "Fronted Adverbial Rule", "[Time / Place / Manner Fronted Adverbial] , [Main Clause]", "Expanded noun phrases add precise adjectives and prepositional phrases (e.g. 'the rusty iron lantern beside the door').",
                "Rewrite with a fronted adverbial: 'The owl swooped silently across the moonlit field.'",
                [new("Step 1 · Move manner phrase to front", "Silently,"), new("Step 2 · Add comma + main clause", "Silently, the owl swooped across the moonlit field.")],
                "Forgetting the comma after a fronted adverbial is the #1 Year 4 grammar slip.",
                [
                    new("Which sentence punctuates a fronted adverbial correctly?", ["Without warning, the alarm rang.", "Without warning the alarm, rang.", "Without, warning the alarm rang.", "Without warning the alarm rang."], 0, "Place a comma directly after the fronted adverbial 'Without warning'."),
                    new("Which phrase is a fronted adverbial of TIME?", ["Before sunrise,", "Cautiously,", "Beneath the floorboards,", "With great courage,"], 0, "'Before sunrise' tells us WHEN."),
                    new("Identify the expanded noun phrase:", ["the ferocious stone dragon on the roof", "ran very quickly", "although it rained", "suddenly shouted"], 0, "Determiner + adjectives + noun + prepositional phrase."),
                    new("Which sentence uses plural possessive apostrophe correctly?", ["The girls' football boots were muddy.", "The girl's football boots were muddy (3 girls).", "The girls football's boots were muddy.", "The girls's football boots were muddy."], 0, "For regular plurals ending in s, place the apostrophe AFTER the s (girls').")
                ]),
            new("1.2", "Reading Comprehension: Summarising & Vocabulary in Context", "UK NC Y4-R1",
                "When encountering an unfamiliar word in comprehension, read the surrounding sentence for context clues (synonyms, contrasts, or cause-and-effect) to deduce its meaning accurately.",
                DiagramLibrary.RhetoricalStructure, "Context clues unlock unfamiliar academic vocabulary without a dictionary.",
                "Context Clue Strategy", "Read before + after → Substitute your guess → Check it makes sense", "Summaries capture ONLY the main events in chronological order — skip minor details.",
                "Deduce 'reluctant' in: 'Although everyone cheered, Leo was reluctant to dive and stepped slowly back from the edge.'",
                [new("Step 1 · Spot contrast word", "'Although' signals contrast with cheering"), new("Step 2 · Action clue", "'stepped slowly back'"), new("Step 3 · Meaning", "Hesitant or unwilling")],
                "Always check your substituted synonym fits the grammar of the original sentence.",
                [
                    new("In 'The arid desert had not seen rain for three years', 'arid' means:", ["Extremely dry", "Freezing cold", "Crowded", "Fertile"], 0, "'not seen rain for three years' defines arid as very dry."),
                    new("Which word is an ANTONYM of 'scarce'?", ["Abundant", "Rare", "Limited", "Tiny"], 0, "Scarce means in short supply; abundant means plentiful."),
                    new("A strong summary of a story should:", ["State key turning points briefly in your own words", "Copy every dialogue line", "Focus only on one minor description", "Rewrite the ending"], 0, "Summaries distil core ideas concisely."),
                    new("What does the prefix 'sub-' mean in 'submarine' and 'submerge'?", ["Under / beneath", "Above", "Fast", "Opposite"], 0, "Latin prefix sub- means under or below.")
                ])
        ]),

        // ==================== YEAR 5 ENGLISH ====================
        new("ENGLISH", 5, "Y5-E1", "Relative Clauses, Modal Verbs & Parenthesis", 1,
        [
            new("1.1", "Relative Clauses & Parenthesis (Brackets, Dashes, Commas)", "UK NC Y5-SPaG1",
                "A relative clause begins with a relative pronoun (who, which, where, when, whose, that) to add extra detail about a noun. Parenthesis inserts non-essential extra information using pairs of brackets, dashes, or commas.",
                DiagramLibrary.GrammarClauseTree, "Remove the parenthetical clause mentally — the remaining main sentence MUST still make complete sense!",
                "Parenthesis Test", "Main sentence still makes 100% sense if the parenthesis is deleted", "Never mix parenthesis symbols (e.g. opening with a dash and closing with a comma!).",
                "Combine using a relative clause: 'The explorer reached the summit. She had trained for two years.'",
                [new("Step 1 · Choose relative pronoun for person", "'who'"), new("Step 2 · Embed with commas", "The explorer, who had trained for two years, reached the summit.")],
                "Use 'who' for people and 'which' for objects/animals.",
                [
                    new("Which sentence uses a relative clause correctly?", ["The castle, which stood on the cliff, was built in 1180.", "The castle, who stood on the cliff, was built in 1180.", "The castle which stood on the cliff, was built.", "The castle, where stood on the cliff, was old."], 0, "'which' refers to a thing and is enclosed by a matching pair of commas."),
                    new("Which sentence uses parenthesis punctuation correctly?", ["My cousin — a champion swimmer — won gold.", "My cousin — a champion swimmer, won gold.", "My cousin (a champion swimmer — won gold.", "My cousin, a champion swimmer) won gold."], 0, "Parenthesis requires a matching pair (two dashes, two brackets, or two commas)."),
                    new("Which modal verb expresses the HIGHEST certainty?", ["must", "might", "could", "may"], 0, "'must' expresses certainty/obligation; 'might/could' express possibility."),
                    new("Which relative pronoun shows possession?", ["whose", "which", "where", "that"], 0, "'whose' shows ownership (e.g. 'the girl whose violin won').")
                ]),
            new("1.2", "Figurative Language: Metaphor, Simile, Personification & Imagery", "UK NC Y5-R2",
                "Writers paint vivid mental pictures using figurative devices: Similes compare with 'like' or 'as'; Metaphors state one thing IS another; Personification gives human qualities to non-human objects.",
                DiagramLibrary.RhetoricalStructure, "Always name the figurative technique AND explain the image/emotion it creates.",
                "Figurative Toolkit", "Simile (like/as)  |  Metaphor (IS)  |  Personification (human traits)", "Avoid stopping at 'it is a metaphor' — always explain WHY the writer chose that comparison!",
                "Analyse: 'The angry sea swallowed the tiny wooden boat.'",
                [new("Step 1 · Name technique", "Personification ('angry', 'swallowed')"), new("Step 2 · Explain effect", "Makes the ocean sound like a hungry monster, emphasising danger and helplessness.")],
                "Do not call a sentence a simile just because it contains the word 'like' ('I like apples' is NOT a simile!).",
                [
                    new("'Her voice was velvet in the quiet hall.' This is a:", ["Metaphor", "Simile", "Onomatopoeia", "Hyperbole"], 0, "Directly calls her voice velvet without using 'like' or 'as'."),
                    new("'The ancient floorboards groaned under his footsteps.' This is:", ["Personification", "Simile", "Alliteration", "Rhetorical question"], 0, "Gives the human sound of groaning to wooden floorboards."),
                    new("Which sentence contains a SIMILE?", ["The comet blazed like a silver spear.", "The comet was a silver spear.", "The comet danced across space.", "The comet raced silently."], 0, "Explicit comparison using 'like'."),
                    new("What effect does sibilance ('softly slithering shadows') often create?", ["A hushed, sinister or eerie atmosphere", "A loud explosion", "Humour", "Factual objectivity"], 0, "Repeated 's' sounds create a whispering, ominous tone.")
                ])
        ]),

        // ==================== YEAR 6 ENGLISH — SATs SPaG & READING ====================
        new("ENGLISH", 6, "Y6-E1", "SATs SPaG Mastery: Active/Passive, Subjunctive & Colons/Semicolons", 1,
        [
            new("1.1", "Active vs Passive Voice & Formal Subjunctive Mood", "UK NC Y6-SPaG1",
                "In the ACTIVE voice, the subject performs the action ('The chef baked the cake'). In the PASSIVE voice, the subject receives the action using 'was/were + past participle' ('The cake was baked by the chef').",
                DiagramLibrary.GrammarClauseTree, "Converting Active → Passive swaps the object into subject position and adds a form of 'to be'.",
                "Active → Passive", "Active: [Actor] [Verb] [Object]  →  Passive: [Object] was [Verb-ed] by [Actor]", "Test passive voice by adding '…by zombies' at the end — if it makes grammatical sense, it's passive!",
                "Rewrite in the passive voice: 'The storm shattered the greenhouse glass.'",
                [new("Step 1 · Move object to front", "The greenhouse glass"), new("Step 2 · Add 'was' + past participle", "was shattered"), new("Step 3 · Optional agent", "The greenhouse glass was shattered by the storm.")],
                "Do NOT change the tense when switching active to passive (present stays present, past stays past!).",
                [
                    new("Which sentence is in the PASSIVE voice?", ["The trophy was lifted by the captain.", "The captain lifted the trophy.", "The captain is lifting the trophy.", "The crowd cheered loudly."], 0, "Subject ('The trophy') receives the action 'was lifted'."),
                    new("Which sentence uses the formal SUBJUNCTIVE mood?", ["If I were you, I would revise early.", "If I was you, I would revise.", "I am revising today.", "You should revise."], 0, "Subjunctive uses 'were' after 'If I…' for hypothetical formal statements."),
                    new("Choose the correctly placed SEMICOLON:", ["The train was delayed; we arrived twenty minutes late.", "The train was delayed; because of snow.", "I bought; apples, pears and plums.", "Although it rained; we walked."], 0, "A semicolon joins two closely related INDEPENDENT clauses."),
                    new("When is a COLON correctly used?", ["To introduce a list or an explanation after a complete clause", "Between a verb and its object", "Instead of every comma", "Only in dialogue"], 0, "The clause before a colon must normally stand as a complete sentence.")
                ]),
            new("1.2", "Year 6 SATs 3-Mark Reading Inference (PEE Structure)", "UK NC Y6-R1",
                "Three-mark SATs reading questions require TWO distinct points backed by direct textual evidence (or one developed point with two pieces of evidence). Use Point → Evidence → Explain cleanly.",
                DiagramLibrary.RhetoricalStructure, "Point → Embedded Quotation → Reader Impact earns full 3/3 marks on UK SATs.",
                "3-Mark SATs Formula", "2 Distinct Points + 2 Short Quotes + Clear Explanations = 3/3", "Never write 'it says in the text' without quoting or referencing the exact detail!",
                "How does the author show the explorer is determined? (3 marks)",
                [new("Point 1 + Evidence", "She refuses to quit despite injury: 'ignoring the blistered frostbite, she hauled the sled forward.'"), new("Point 2 + Evidence", "She motivates her crew: 'her steady voice cut through the howling gale.'")],
                "Giving two variations of the exact SAME point only scores 1 or 2 marks — ensure your two points are genuinely distinct!",
                [
                    new("To earn full 3/3 marks on a SATs 'Impression' question, you should give:", ["Two distinct impressions backed by evidence from the text", "One single word with no evidence", "A summary of the whole story", "Your personal opinion without quotes"], 0, "UK SATs mark schemes award 3 marks for two acceptable points with textual evidence."),
                    new("What does 'impression' mean in a reading exam question?", ["What you think or feel about a character/place based on clues", "A physical footprint", "The title of the book", "The word count"], 0, "An impression is an evidence-based judgement formed by the reader."),
                    new("Why are short 3–6 word quotes better than copying whole paragraphs?", ["They pinpoint exact evidence quickly and show clear focus", "They hide misunderstanding", "They avoid punctuation", "They replace explanation"], 0, "Precise quotations prove you understand exactly which words carry the meaning."),
                    new("Which phrase best introduces textual evidence?", ["This is shown when the writer describes…", "I think maybe…", "Once upon a time…", "In conclusion…"], 0, "Directly anchors your point to the writer's text.")
                ])
        ]),

        // ==================== YEAR 7 ENGLISH ====================
        new("ENGLISH", 7, "Y7-E1", "Secondary Analytical Writing & Narrative Craft", 1,
        [
            new("1.1", "PETAL / PEE Analytical Paragraphs for Secondary English", "UK NC KS3-R1",
                "In KS3 English, strong analytical essays use Point, Evidence, Technique, Analysis (zooming in on a single key word), and Link back to the writer's wider purpose.",
                DiagramLibrary.RhetoricalStructure, "Zooming into individual word connotations transforms Grade 5 answers into Grade 8–9 responses.",
                "Word-Zoom Rule", "Quote → Name Technique → 'The verb/noun X connotes…' → Reader effect", "Avoid feature-spotting (naming a metaphor without analysing WHY it works).",
                "Zoom in on the word 'devoured' in 'The wildfire devoured the pine ridge.'",
                [new("Step 1 · Technique", "Personification / violent verb 'devoured'"), new("Step 2 · Connotations", "'devoured' connotes uncontrollable hunger and total destruction"), new("Step 3 · Effect", "Positions nature as a terrifying predator, creating dread for the reader.")],
                "Never write 'this makes the reader want to read on' — be specific about the emotion (dread, sympathy, tension, awe).",
                [
                    new("What does 'zooming in on a key word' mean in analytical writing?", ["Analysing the specific connotations of a single powerful word from your quote", "Writing in bigger handwriting", "Defining every word in the paragraph", "Copying the whole sentence twice"], 0, "Single-word analysis unlocks top-band marks in KS3 and GCSE English."),
                    new("What is 'feature-spotting' (and why is it weak)?", ["Naming a technique without explaining its effect on the reader", "Quoting accurately", "Using sophisticated vocabulary", "Linking paragraphs"], 0, "Simply stating 'the writer uses a metaphor' earns minimal credit without analysis."),
                    new("Which verb gives the strongest analytical precision?", ["conveys / evokes / underscores", "says", "shows stuff", "does"], 0, "Academic analytical verbs express exact writerly intent."),
                    new("In 'The iron gates groaned shut like prison bars', what tone is established?", ["Claustrophobic and foreboding", "Cheerful and playful", "Humorous", "Casual"], 0, "'groaned' and 'prison bars' connote entrapment and dread.")
                ]),
            new("1.2", "Narrative Structure: Exposition, Rising Action, Climax & Cyclical Endings", "UK NC KS3-W1",
                "Compelling narratives control pace using Freytag's arc (Exposition → Inciting Incident → Rising Tension → Climax → Resolution) and structural techniques such as in medias res, flashbacks, and cyclical endings.",
                DiagramLibrary.RhetoricalStructure, "Deliberate structural shifts keep readers hooked across every paragraph.",
                "Show, Don't Tell", "Instead of 'He was terrified', write physical clues ('His pulse hammered against his ribs')", "Vary sentence lengths: long flowing sentences build description; short 3-word sentences spike tension!",
                "Improve 'She was very scared in the dark alley' using Show, Don't Tell.",
                [new("Step 1 · Remove 'scared'", "Focus on sensory & physical reactions"), new("Step 2 · Craft vivid draft", "Her breath caught in her throat as shadows lengthened across the cobbles. A footstep echoed behind her. Freeze.")],
                "Don't cram five action scenes into a 45-minute exam story — zoom deeply into ONE vivid moment!",
                [
                    new("What does 'in medias res' mean?", ["Starting a narrative right in the middle of the action", "Ending with a cliffhanger", "Writing in the third person", "Using dialogue only"], 0, "Latin for 'in the midst of things' — hooks the reader immediately."),
                    new("What is a 'cyclical structure'?", ["The ending echoes an image, line, or setting from the opening", "Writing in short sentences only", "A story about bicycles", "Changing narrator every paragraph"], 0, "Returning to the opening motif gives a polished, deliberate sense of closure."),
                    new("How do short, fragmented sentences affect narrative pacing?", ["They accelerate pace and heighten tension or shock", "They slow the story down", "They make tone humorous", "They explain historical context"], 0, "Short syntax mimics a racing heartbeat or sudden crisis."),
                    new("Which sentence best demonstrates 'Show, Don't Tell' for anger?", ["His knuckles whitened as he slammed the ledger shut.", "He was extremely angry.", "He felt very mad indeed.", "Anger was inside him."], 0, "Physical gestures convey emotion far more powerfully than naming the emotion.")
                ])
        ]),

        // ==================== YEAR 8 ENGLISH ====================
        new("ENGLISH", 8, "Y8-E1", "Rhetoric, Persuasive Writing & Shakespeare", 1,
        [
            new("1.1", "Aristotelian Rhetoric: Ethos, Pathos, Logos & DAFOREST", "UK NC KS3-W2",
                "Master persuasive speeches and articles by balancing Ethos (credibility/trust), Pathos (emotional appeal), and Logos (logical statistics/evidence), reinforced with rhetorical questions, tricolons (rule of three), and counter-arguments.",
                DiagramLibrary.RhetoricalStructure, "Balanced rhetoric persuades both the reader's head (Logos) and heart (Pathos).",
                "Rhetorical Pillars", "Ethos (Trust)  +  Logos (Logic/Facts)  +  Pathos (Emotion)", "Addressing and dismantling a counter-argument makes your viewpoint far more authoritative!",
                "Write a tricolon (rule of three) arguing for greener UK towns.",
                [new("Step 1 · Pick 3 escalating nouns/phrases", "Cleaner air, quieter streets, and a healthier future for every child."), new("Step 2 · Check rhythm", "Parallel grammatical structure creates memorable cadence.")],
                "Overusing rhetorical questions or exclamation marks sounds informal — keep tone controlled and authoritative.",
                [
                    new("Appealing to logic using statistics and expert evidence is called:", ["Logos", "Pathos", "Ethos", "Anaphora"], 0, "Logos relies on reasoned evidence and data."),
                    new("Repeating the exact same opening phrase across consecutive sentences ('We will fight… We will build…') is:", ["Anaphora", "Oxymoron", "Simile", "Enjambment"], 0, "Anaphora creates rhythmic emphasis and emotional momentum."),
                    new("Why is including a counter-argument effective in persuasive writing?", ["It shows balanced awareness and lets you dismantle opposing views", "It weakens your own case", "It wastes words", "It turns an article into a story"], 0, "Pre-empting objections establishes Ethos (credibility)."),
                    new("A 'tricolon' is:", ["A patterned group of three parallel words or clauses", "Three colons in a row", "A 3-line poem", "A paragraph with three sentences"], 0, "Rule of three (e.g. 'bold, fair, and unstoppable').")
                ]),
            new("1.2", "Shakespeare: Dramatic Irony, Soliloquy & Iambic Pentameter", "UK NC KS3-L1",
                "Shakespeare wrote plays to be PERFORMED, not merely read. Key dramatic devices include Soliloquies (speaking inner thoughts alone onstage), Dramatic Irony (audience knows a secret characters do not), and Iambic Pentameter (10-syllable heartbeat rhythm: da-DUM ×5).",
                DiagramLibrary.HistorySourceMatrix, "Link dramatic methods directly to Elizabethan/Jacobean audience reactions.",
                "Shakespearean Craft", "Soliloquy = Inner mind | Dramatic Irony = Audience knows more | Iambic = 5 da-DUM beats", "When Shakespeare breaks iambic pentameter into prose or shared lines, it signals madness, tension, or urgency!",
                "Why does Shakespeare use a soliloquy rather than dialogue to reveal a character's plot?",
                [new("Step 1 · Direct audience access", "The character speaks unguarded truth with nobody listening onstage."), new("Step 2 · Dramatic tension", "Creates dramatic irony because the audience now knows the hidden plan while other characters stay blind.")],
                "Always refer to 'the audience' (NOT 'the reader') when writing about Shakespearean drama!",
                [
                    new("When the audience knows a tragic secret that characters onstage do not, this is:", ["Dramatic irony", "Pathetic fallacy", "Alliteration", "Metaphor"], 0, "Dramatic irony builds intense suspense for the audience."),
                    new("How many syllables are in a standard line of iambic pentameter?", ["10 (5 unstressed/stressed pairs)", "8", "12", "14"], 0, "Penta = five iambs (2 syllables each) = 10 syllables."),
                    new("A speech delivered by a character alone onstage revealing inner thoughts is a:", ["Soliloquy", "Sonnet", "Prologue", "Epilogue"], 0, "Soliloquies expose private doubts, ambition, or guilt directly to the audience."),
                    new("When analysing a play in UK exams, you should write about the effect on:", ["The audience", "The novelist", "The publisher", "The narrator"], 0, "Plays are staged performances experienced by an audience.")
                ])
        ]),

        // ==================== YEAR 9 ENGLISH ====================
        new("ENGLISH", 9, "Y9-E1", "Pre-GCSE Poetry Comparison & Unseen Structural Analysis", 1,
        [
            new("1.1", "Analysing Poetry: Form, Caesura, Enjambment & Volta", "UK NC KS3-L2",
                "Beyond imagery, top-grade poetry analysis examines STRUCTURE: Enjambment (lines flowing over without punctuation), Caesura (mid-line pause using punctuation), and the Volta (turning point in mood or argument).",
                DiagramLibrary.RhetoricalStructure, "Combine language imagery with structural choices (enjambment/caesura) for Band 8–9 essays.",
                "Poetic Structure Key", "Enjambment = Unstoppable flow  |  Caesura = Sudden halt/fracture  |  Volta = Shift", "Always compare TWO poems using discourse markers ('Similarly', 'Whereas', 'Conversely').",
                "Why might a war poet place a caesura (full stop) in the middle of a line?",
                [new("Step 1 · Rhythm impact", "Abruptly halts the rhythm mid-line"), new("Step 2 · Symbolic link", "Mirrors shock, hesitation, or a life suddenly cut short.")],
                "Never count rhymes without linking the rhyme scheme to the poem's mood or theme!",
                [
                    new("When a sentence runs directly onto the next poetic line without end punctuation, it is:", ["Enjambment", "Caesura", "Alliteration", "Couplet"], 0, "Enjambment creates fluidity, speed, or lack of control."),
                    new("A deliberate pause in the middle of a line of poetry created by punctuation is a:", ["Caesura", "Volta", "Stanza", "Refrain"], 0, "Caesura breaks rhythm to draw focus or signal disruption."),
                    new("What is the 'volta' in a sonnet?", ["The turning point where argument or tone shifts", "The first line", "The rhyme scheme", "The poem's title"], 0, "Volta marks a shift in perspective or emotion."),
                    new("Which connective signals a CONTRAST between two poems?", ["Whereas / Conversely", "Similarly", "Furthermore", "Likewise"], 0, "'Whereas' and 'Conversely' introduce comparative contrast.")
                ])
        ]),

        // ==================== YEAR 10 & 11 ENGLISH — GCSE LANGUAGE & LITERATURE ====================
        new("ENGLISH", 10, "Y10-E1", "GCSE English Language Paper 1 & 2 Core Skills", 1,
        [
            new("1.1", "GCSE Paper 1 Q3: Analysing Structure (Focus Shifts, Perspective & Pace)", "GCSE Lang AO2",
                "Paper 1 Question 3 tests STRUCTURE (not language!). Track how the writer steers the reader's attention across the whole extract: Opening focus → Shift in perspective/time/zoom → Climax or tonal contrast at the ending.",
                DiagramLibrary.RhetoricalStructure, "Think like a film director: wide establishing shot → close-up zoom → sudden cut.",
                "Structure Framework", "Opening Hook → Mid-text Shift (Zoom / Flashback / Perspective) → Ending Echo", "NEVER analyse individual metaphors in Paper 1 Q3 — talk about focus shifts, pacing, and narrative order!",
                "How do you score Level 4 (7–8/8 marks) on GCSE Paper 1 Question 3?",
                [new("Step 1 · Track whole-text journey", "Opening, middle shift, and closing resolution"), new("Step 2 · Use structural terminology", "Zoom-in, shift from external setting to internal thought, foreshadowing"), new("Step 3 · Explain reader effect", "Why the writer reveals information in THAT exact order.")],
                "Writing about similes or word choices in Q3 scores ZERO for AO2 structure!",
                [
                    new("GCSE Paper 1 Question 3 focuses strictly on:", ["Structural choices across the whole extract", "Spelling and punctuation", "Comparing two 19th-century letters", "Historical biography"], 0, "Q3 assesses AO2 structural sequencing and shifts in focus."),
                    new("Moving from a wide landscape view to a character's trembling hands is called:", ["Zooming in / narrowing focus", "Pathetic fallacy", "Anaphora", "Oxymoron"], 0, "Narrowing focus draws the reader intimately into personal tension."),
                    new("Linking weather conditions directly to a character's inner mood is:", ["Pathetic fallacy", "Dramatic irony", "Foreshadowing", "Juxtaposition"], 0, "Pathetic fallacy reflects emotional mood through nature/weather."),
                    new("Placing two sharply contrasting ideas or settings side by side is:", ["Juxtaposition", "Onomatopoeia", "Assonance", "Hyperbole"], 0, "Juxtaposition highlights stark differences for thematic impact.")
                ]),
            new("1.2", "GCSE Paper 2 Q4: Comparing Writers’ Viewpoints & Perspectives", "GCSE Lang AO3",
                "Paper 2 Question 4 asks you to compare HOW two writers (typically one 19th-century and one modern) convey different or similar attitudes to a shared theme, comparing BOTH viewpoints AND methods side by side.",
                DiagramLibrary.HistorySourceMatrix, "Integrate comparison throughout every paragraph: Source A method ↔ Source B method.",
                "Paper 2 Q4 Formula", "Shared/Contrasting Attitude + Source A Method/Quote + Comparative Link + Source B Method/Quote", "Never write about Source A completely, then Source B separately without direct comparison!",
                "Compare a Victorian explorer's celebratory tone with a modern conservationist's cautionary tone.",
                [new("Step 1 · Conceptual thesis", "While Source A celebrates conquering nature with imperial pride, Source B warns urgently of ecological fragility."), new("Step 2 · Compare methods", "Source A uses triumphant military metaphors ('vanquished the peak'), whereas Source B employs stark statistical Logos to provoke urgency.")],
                "Always name the writers' METHODS (tone, irony, statistics, imagery) — comparing content alone caps you at Grade 4–5!",
                [
                    new("What MUST you compare in GCSE Paper 2 Question 4 to reach top bands?", ["Both writers' viewpoints AND the methods they use to convey them", "Only which text is older", "Only the word counts", "Only punctuation"], 0, "AO3 requires comparing ideas/perspectives alongside HOW writers craft them."),
                    new("Why is an integrated paragraph structure superior for Paper 2 Q4?", ["It forces direct point-by-point comparison between Source A and Source B", "It avoids using quotes", "It skips Source B", "It eliminates analysis"], 0, "Weaving Source A and Source B together ensures sustained comparative marks."),
                    new("If a writer uses subtle humour to criticise hypocrisy, the method is:", ["Satire / Irony", "Simile", "Alliteration", "Enjambment"], 0, "Irony and satire expose flaws through understated or mocked contrast."),
                    new("Which thesis statement shows high-level comparison?", ["Whereas Writer A idealises urban speed as progress, Writer B frames it as alienating.", "Both texts are about cities.", "Text A is old and Text B is new.", "I liked Text B more."], 0, "Pinpoints precise contrasting attitudes immediately.")
                ])
        ]),
        new("ENGLISH", 11, "Y11-E1", "GCSE Literature Essays: Thesis, Context (AO3) & Grade 9 Evaluation", 1,
        [
            new("1.1", "Crafting Conceptualised Literature Theses & Weaving AO3 Context", "GCSE Lit AO1-AO3",
                "Grade 8–9 GCSE Literature essays open with a conceptualised thesis treating characters as deliberate CONSTRUCTS used by the author to critique society — weaving historical context (AO3) organically into analysis rather than bolting on history facts.",
                DiagramLibrary.HistorySourceMatrix, "Link Text (AO1) + Method (AO2) + Writer's Social Message/Context (AO3) seamlessly.",
                "Grade 9 Essay Mindset", "Author uses [Character] as a construct to critique [Social Issue] for [Audience]", "Avoid 'bolt-on context' (random biography sentences) — ask WHY the author wrote this message for THAT era!",
                "Transform a Grade 4 sentence ('Macbeth is greedy for power') into a Grade 9 thesis.",
                [new("Step 1 · Treat character as construct", "Shakespeare constructs Macbeth's spiral into tyranny…"), new("Step 2 · Embed Jacobean context", "…as a cautionary warning to King James I's Jacobean audience about the chaos unleashed when unchecked ambition violates the Divine Right of Kings.")],
                "Never treat fictional characters as real people with free will — always credit the WRITER'S deliberate craft!",
                [
                    new("What does 'treating a character as a construct' mean in GCSE Literature?", ["Analysing how the writer deliberately crafted the character to convey a message", "Describing the character's clothes", "Guessing what the character did after the book ended", "Summarising the plot"], 0, "Examiners reward conceptual awareness of authorial intent."),
                    new("How should AO3 historical context be included in a Literature essay?", ["Woven naturally to explain WHY the writer made specific choices", "Placed in one separate history paragraph at the end", "Ignored completely", "Copied as a list of monarch dates"], 0, "Integrated context shows deep understanding of the writer's purpose."),
                    new("What does Paper 1 Question 4 ('Evaluate critically') require?", ["A clear evaluative judgement ('To a large extent…') supported by method analysis", "Retelling the extract", "Listing adjectives", "Disagreeing with every statement automatically"], 0, "AO4 rewards personal, critically justified evaluation of how successfully the writer achieves effects."),
                    new("Why does exploring an alternative interpretation boost marks into Grade 8–9?", ["It shows perceptive, nuanced critical thinking beyond surface readings", "It contradicts your essay", "It replaces quotations", "It shortens your essay"], 0, "Perceptive multiple interpretations ('Alternatively, a modern audience might view…') signal top-band sophistication.")
                ])
        ])
    ];
}
