namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 9, Code: "Y9-E3",
        Title: "Poetry and structure", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Trace a change in a poem",
                SpecRef: "ExaLearn · Year 9 English · Reading and writing choices",
                ConceptSummary: "Structure concerns when and how a reader meets ideas. Track a shift in focus, scale, time or tone across a poem. Quote from both sides of the change so your explanation shows a movement rather than an isolated language feature. Study four original pairs of lines about a harbour. Identify the main movement across each pair and explain which contrasting details make that movement visible.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Reading and writing choices. Track what changes and use evidence from each side.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Scale</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A whole fleet filled the bay. / One knot</text>
                    <text x="178" y="98" fill="#182845" font-size="13">tightened on a rope.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Time</text>
                    <text x="178" y="132" fill="#182845" font-size="13">At dawn the boats leaned out. / By dusk</text>
                    <text x="178" y="149" fill="#182845" font-size="13">their lamps were stars.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Voice</text>
                    <text x="178" y="183" fill="#182845" font-size="13">They said the sea was empty. / I heard</text>
                    <text x="178" y="200" fill="#182845" font-size="13">it answer back.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Tone</text>
                    <text x="178" y="234" fill="#182845" font-size="13">We laughed above the engine. / Then</text>
                    <text x="178" y="251" fill="#182845" font-size="13">nobody spoke.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Track what changes and use evidence from each side.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Track what changes and use evidence from each side.",
                KeyRuleNote: "Study four original pairs of lines about a harbour. Identify the main movement across each pair and explain which contrasting details make that movement visible.",
                ExamplePrompt: "Study four original pairs of lines about a harbour. Identify the main movement across each pair and explain which contrasting details make that movement visible.",
                Steps:
                [
                    new("Scale", "A whole fleet filled the bay. / One knot tightened on a rope. The fleet is panoramic while one tightening knot is a close observation."),
                    new("Time", "At dawn the boats leaned out. / By dusk their lamps were stars. Dawn and dusk explicitly bracket different times."),
                    new("Voice", "They said the sea was empty. / I heard it answer back. They gives way to I and the second speaker presents a different account."),
                    new("Tone", "We laughed above the engine. / Then nobody spoke. The contrast between laughter and silence suggests an emotional change.")
                ],
                CommonPitfall: "Naming the final mood alone misses how the poem reached it.",
                Questions:
                [
                    new("Which shift moves the reader from a wide view to a close detail?",
                        ["Voice", "Tone", "Scale", "Time"], 2,
                        "The fleet is panoramic while one tightening knot is a close observation."),
                    new("Which shift moves from one point in the day to another?",
                        ["Tone", "Scale", "Time", "Voice"], 2,
                        "Dawn and dusk explicitly bracket different times."),
                    new("Which shift sets a collective claim against a personal response?",
                        ["Scale", "Time", "Voice", "Tone"], 2,
                        "They gives way to I and the second speaker presents a different account."),
                    new("Which shift changes the mood from lively to apprehensive?",
                        ["Time", "Voice", "Tone", "Scale"], 2,
                        "The contrast between laughter and silence suggests an emotional change."),
                    new("Which quotation choice best demonstrates a structural shift?",
                        ["Only the longest line", "Any adjective", "A detail from before and after it", "Only the title"], 2,
                        "The two points allow a reader to see the relationship across the poem."),
                    new("Which pair narrows attention from a fleet to a single object?",
                        ["We laughed above the engine. / Then nobody spoke.", "A whole fleet filled the bay. / One knot tightened on a rope.", "At dawn the boats leaned out. / By dusk their lamps were stars.", "They said the sea was empty. / I heard it answer back."], 1,
                        "The fleet is panoramic while one tightening knot is a close observation. A whole fleet filled the bay. / One knot tightened on a rope."),
                    new("Which pair frames the harbour through passing hours?",
                        ["A whole fleet filled the bay. / One knot tightened on a rope.", "At dawn the boats leaned out. / By dusk their lamps were stars.", "They said the sea was empty. / I heard it answer back.", "We laughed above the engine. / Then nobody spoke."], 1,
                        "Dawn and dusk explicitly bracket different times. At dawn the boats leaned out. / By dusk their lamps were stars."),
                    new("Which pair introduces an individual voice to challenge what others say?",
                        ["At dawn the boats leaned out. / By dusk their lamps were stars.", "They said the sea was empty. / I heard it answer back.", "We laughed above the engine. / Then nobody spoke.", "A whole fleet filled the bay. / One knot tightened on a rope."], 1,
                        "They gives way to I and the second speaker presents a different account. They said the sea was empty. / I heard it answer back."),
                    new("Which pair makes a sudden silence feel significant?",
                        ["They said the sea was empty. / I heard it answer back.", "We laughed above the engine. / Then nobody spoke.", "A whole fleet filled the bay. / One knot tightened on a rope.", "At dawn the boats leaned out. / By dusk their lamps were stars."], 1,
                        "The contrast between laughter and silence suggests an emotional change. We laughed above the engine. / Then nobody spoke."),
                    new("Which claim is appropriately qualified?",
                        ["Every reader will agree", "The silence may suggest unease", "All silence proves grief", "Short lines are always frightening"], 1,
                        "The interpretation remains grounded while allowing other readings.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Explore the sound of a line",
                SpecRef: "ExaLearn · Year 9 English · Evidence and reasoning",
                ConceptSummary: "Patterns of sound can echo an action or alter the pace at which a line is read. Start with a precise feature, read the line aloud and explain its contribution in context. One repeated sound can have different effects in different poems. Read four original harbour lines aloud. Decide whether the most prominent feature is initial consonant repetition, an imitative word, rhyme or a pause inside the line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Name the sound pattern and explain it in the scene.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Alliteration</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Black boats brushed the bank.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Onomatopoeia</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The rope snapped with a sharp crack.</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Rhyme</text>
                    <text x="178" y="149" fill="#182845" font-size="13">The tide ran wide beside the pier.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Caesura</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The gulls rose — then the bay fell</text>
                    <text x="178" y="200" fill="#182845" font-size="13">still.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Name the sound pattern and explain it in the scene.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Name the sound pattern and explain it in the scene.",
                KeyRuleNote: "Read four original harbour lines aloud. Decide whether the most prominent feature is initial consonant repetition, an imitative word, rhyme or a pause inside the line.",
                ExamplePrompt: "Read four original harbour lines aloud. Decide whether the most prominent feature is initial consonant repetition, an imitative word, rhyme or a pause inside the line.",
                Steps:
                [
                    new("Alliteration", "Black boats brushed the bank. The repeated consonant links the sequence of movements."),
                    new("Onomatopoeia", "The rope snapped with a sharp crack. The word evokes a sudden sound as well as naming it."),
                    new("Rhyme", "The tide ran wide beside the pier. The shared ending sound links words within a single line."),
                    new("Caesura", "The gulls rose — then the bay fell still. The dash interrupts the line and helps mark the shift.")
                ],
                CommonPitfall: "A sound device has no single guaranteed mood in every context.",
                Questions:
                [
                    new("Which device repeats initial consonant sounds?",
                        ["Caesura", "Alliteration", "Onomatopoeia", "Rhyme"], 1,
                        "The repeated consonant links the sequence of movements."),
                    new("Which device uses a word that imitates a noise?",
                        ["Alliteration", "Onomatopoeia", "Rhyme", "Caesura"], 1,
                        "The word evokes a sudden sound as well as naming it."),
                    new("Which device links wide and tide by their ending sounds?",
                        ["Onomatopoeia", "Rhyme", "Caesura", "Alliteration"], 1,
                        "The shared ending sound links words within a single line."),
                    new("Which feature creates a strong pause within a line?",
                        ["Rhyme", "Caesura", "Alliteration", "Onomatopoeia"], 1,
                        "The dash interrupts the line and helps mark the shift."),
                    new("Which offers a contextual interpretation?",
                        ["Rhyme always means joy.", "The pause separates the rush of flight from the still bay.", "All pauses mean death.", "The poem has words."], 1,
                        "The explanation connects the audible pause to the particular change in the scene."),
                    new("Which line repeats the initial b sound across several words?",
                        ["Black boats brushed the bank.", "The rope snapped with a sharp crack.", "The tide ran wide beside the pier.", "The gulls rose — then the bay fell still."], 0,
                        "The repeated consonant links the sequence of movements. Black boats brushed the bank."),
                    new("Which line uses crack to suggest the actual noise heard?",
                        ["The rope snapped with a sharp crack.", "The tide ran wide beside the pier.", "The gulls rose — then the bay fell still.", "Black boats brushed the bank."], 0,
                        "The word evokes a sudden sound as well as naming it. The rope snapped with a sharp crack."),
                    new("Which line uses an internal echo between tide and wide?",
                        ["The tide ran wide beside the pier.", "The gulls rose — then the bay fell still.", "Black boats brushed the bank.", "The rope snapped with a sharp crack."], 0,
                        "The shared ending sound links words within a single line. The tide ran wide beside the pier."),
                    new("Which line creates a pause between motion and stillness?",
                        ["The gulls rose — then the bay fell still.", "Black boats brushed the bank.", "The rope snapped with a sharp crack.", "The tide ran wide beside the pier."], 0,
                        "The dash interrupts the line and helps mark the shift. The gulls rose — then the bay fell still."),
                    new("Why listen as well as look?",
                        ["Sounds may repeat despite different spellings", "Spelling has no use", "Every line must rhyme", "Punctuation never matters"], 0,
                        "Sound patterns depend on pronunciation as well as visual form.")
                ])
        ]);
}
