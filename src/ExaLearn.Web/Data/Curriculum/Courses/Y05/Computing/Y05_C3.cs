namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 5, Code: "Y5-C3",
        Title: "Publish a multimedia exhibition", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Plan a slideshow soundtrack",
                SpecRef: "ExaLearn · Year 5 Computing · Timeline intervals",
                ConceptSummary: "A multimedia timeline coordinates pictures, narration and music. Follow the start and finish time for each clip. Clips placed one after another add to the duration, while clips that play at the same time share part of the timeline. In this example all timings are measured in seconds from the start of the slideshow. Start at second 3 and advance 8 seconds on the timeline, reaching second 11.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Start at second 3 and advance 8 seconds on the timeline, reaching second 11.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">finish time = start time + duration</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Start at second 3 and advance 8 seconds</text>
                    <text x="178" y="132" fill="#182845" font-size="13">on the timeline, reaching second 11.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">11</text>
                    </svg>
                    """,
                DiagramCaption: "Start at second 3 and advance 8 seconds on the timeline, reaching second 11.",
                KeyRuleLabel: "Timeline intervals",
                KeyRuleFormula: "finish time = start time + duration",
                KeyRuleNote: "In this example all timings are measured in seconds from the start of the slideshow.",
                ExamplePrompt: "Narration starts at second 3 and runs for 8 seconds. At which second does it finish?",
                Steps:
                [
                    new("Identify the quantities", "Narration starts at second 3 and runs for 8 seconds. At which second does it finish?"),
                    new("Choose a rule", "finish time = start time + duration. In this example all timings are measured in seconds from the start of the slideshow."),
                    new("Calculate and interpret", "Start at second 3 and advance 8 seconds on the timeline, reaching second 11.")
                ],
                CommonPitfall: "Adding the durations of two overlapping tracks double-counts the time they share.",
                Questions:
                [
                    new("Two clips start together and last 5 s and 8 s. When do both finish?",
                        ["After 3 s", "After 40 s", "After 8 s", "After 13 s"], 2,
                        "The longer clip sets the end time when both start together."),
                    new("Narration starts at second 12 and runs for 6 seconds. At which second does it finish?",
                        ["6", "18", "72", "12"], 1,
                        "Start at second 12 and advance 6 seconds on the timeline, reaching second 18."),
                    new("Narration starts at second 0 and runs for 15 seconds. At which second does it finish?",
                        ["15", "0", "16", "17"], 0,
                        "Start at second 0 and advance 15 seconds on the timeline, reaching second 15."),
                    new("Which test checks synchronisation?",
                        ["Count file names", "Change all colours", "Mute every track", "Play the sequence and compare speech with the pictures"], 3,
                        "Playback reveals whether the narration matches the intended image."),
                    new("A clip finishes at second 16 after starting at second 3. What is its duration in seconds?",
                        ["3", "14", "13", "16"], 2,
                        "The length of the interval from 3 to 16 is 13 seconds."),
                    new("Narration starts at second 25 and runs for 9 seconds. At which second does it finish?",
                        ["9", "34", "225", "25"], 1,
                        "Start at second 25 and advance 9 seconds on the timeline, reaching second 34."),
                    new("Why leave a short pause after a key idea?",
                        ["To give listeners processing time", "To make all clips the same size", "To delete information", "To change the frame order"], 0,
                        "A pause can help the audience absorb the narration before the next idea."),
                    new("A clip finishes at second 25 after starting at second 20. What is its duration in seconds?",
                        ["45", "500", "25", "5"], 3,
                        "The length of the interval from 20 to 25 is 5 seconds."),
                    new("Narration starts at second 18 and runs for 12 seconds. At which second does it finish?",
                        ["18", "12", "30", "216"], 2,
                        "Start at second 18 and advance 12 seconds on the timeline, reaching second 30."),
                    new("A clip finishes at second 12 after starting at second 0. What is its duration in seconds?",
                        ["14", "12", "0", "13"], 1,
                        "The length of the interval from 0 to 12 is 12 seconds.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Choose sources for a public exhibit",
                SpecRef: "ExaLearn · Year 5 Computing · Computational thinking",
                ConceptSummary: "A search result can be relevant without being accurate, current or available for reuse. Before publishing, check who made the material, what supports it and what permission the creator gives. Credit the source so a visitor can follow the evidence. Build an exhibit about a local river. Select evidence for four different checks on a proposed photograph or factual claim. Record enough information for someone else to repeat your checks.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Check the creator, date, independent support and permission to reuse.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Authorship</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The museum collections page identifies</text>
                    <text x="178" y="98" fill="#182845" font-size="13">the photographer.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Currency</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The river survey gives the date of its</text>
                    <text x="178" y="149" fill="#182845" font-size="13">last measurements.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Corroboration</text>
                    <text x="178" y="183" fill="#182845" font-size="13">A separate survey using its own</text>
                    <text x="178" y="200" fill="#182845" font-size="13">measurements finds a similar result.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Reuse rights</text>
                    <text x="178" y="234" fill="#182845" font-size="13">The licence explains how the photograph</text>
                    <text x="178" y="251" fill="#182845" font-size="13">may be displayed.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Check the creator, date, independent support and permission to reuse.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Check the creator, date, independent support and permission to reuse.",
                KeyRuleNote: "Build an exhibit about a local river. Select evidence for four different checks on a proposed photograph or factual claim. Record enough information for someone else to repeat your checks.",
                ExamplePrompt: "Build an exhibit about a local river. Select evidence for four different checks on a proposed photograph or factual claim. Record enough information for someone else to repeat your checks.",
                Steps:
                [
                    new("Authorship", "The museum collections page identifies the photographer. The named photographer provides a starting point for attribution."),
                    new("Currency", "The river survey gives the date of its last measurements. A measurement date helps a reader judge whether it fits the question."),
                    new("Corroboration", "A separate survey using its own measurements finds a similar result. Independently gathered measurements can support or challenge the first result."),
                    new("Reuse rights", "The licence explains how the photograph may be displayed. A licence describes permission and may require attribution or other conditions.")
                ],
                CommonPitfall: "Two websites repeating the same article are not two independent observations.",
                Questions:
                [
                    new("Which check asks who created the item?",
                        ["Reuse rights", "Authorship", "Currency", "Corroboration"], 1,
                        "The named photographer provides a starting point for attribution."),
                    new("Which check asks whether data are recent enough for this use?",
                        ["Authorship", "Currency", "Corroboration", "Reuse rights"], 1,
                        "A measurement date helps a reader judge whether it fits the question."),
                    new("Which check seeks independent supporting evidence?",
                        ["Currency", "Corroboration", "Reuse rights", "Authorship"], 1,
                        "Independently gathered measurements can support or challenge the first result."),
                    new("Which check asks whether the exhibit can legally reproduce the picture?",
                        ["Corroboration", "Reuse rights", "Authorship", "Currency"], 1,
                        "A licence describes permission and may require attribution or other conditions."),
                    new("Does appearing first in search results guarantee accuracy?",
                        ["Only on a phone", "No, ranking is not a proof of accuracy", "Yes, always", "Only for pictures"], 1,
                        "Search ranking can reflect many signals beyond the truth of a claim."),
                    new("Which evidence directly identifies the maker?",
                        ["The museum collections page identifies the photographer.", "The river survey gives the date of its last measurements.", "A separate survey using its own measurements finds a similar result.", "The licence explains how the photograph may be displayed."], 0,
                        "The named photographer provides a starting point for attribution. The museum collections page identifies the photographer."),
                    new("Which detail would help assess a claim about this year’s water levels?",
                        ["The river survey gives the date of its last measurements.", "A separate survey using its own measurements finds a similar result.", "The licence explains how the photograph may be displayed.", "The museum collections page identifies the photographer."], 0,
                        "A measurement date helps a reader judge whether it fits the question. The river survey gives the date of its last measurements."),
                    new("Which example tests a claim beyond copying the original source?",
                        ["A separate survey using its own measurements finds a similar result.", "The licence explains how the photograph may be displayed.", "The museum collections page identifies the photographer.", "The river survey gives the date of its last measurements."], 0,
                        "Independently gathered measurements can support or challenge the first result. A separate survey using its own measurements finds a similar result."),
                    new("Which evidence sets conditions for using the image publicly?",
                        ["The licence explains how the photograph may be displayed.", "The museum collections page identifies the photographer.", "The river survey gives the date of its last measurements.", "A separate survey using its own measurements finds a similar result."], 0,
                        "A licence describes permission and may require attribution or other conditions. The licence explains how the photograph may be displayed."),
                    new("If reuse permission is unclear, what is a sound next step?",
                        ["Choose clearly licensed material or obtain permission", "Remove the author’s name", "Assume all online images are free", "Crop away the watermark"], 0,
                        "Clear permission lets the group publish with a known basis for reuse.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Prototype an exhibition slide for two audiences",
                SpecRef: "ExaLearn · Year 5 Computing · Project brief",
                ConceptSummary: "A digital exhibit has to communicate even when an audience cannot hear the sound or see a fine detail. Select one message, choose suitable media and test whether the same information remains available through another route. Make one slide about a fictional clock. Use the caption “The long hand shows minutes”, a labelled image and a short spoken explanation. Test it once with the sound muted and once by reading the image description without the picture.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Preserve the main message across text, image and audio.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Focus</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The slide teaches one idea about the</text>
                    <text x="178" y="98" fill="#182845" font-size="13">minute hand.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Label visual</text>
                    <text x="14" y="149" fill="#182845" font-size="13">evidence</text>
                    <text x="178" y="132" fill="#182845" font-size="13">An arrow points to the long hand on the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">clock.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Offer an</text>
                    <text x="14" y="200" fill="#182845" font-size="13">alternative</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The essential spoken sentence also</text>
                    <text x="178" y="200" fill="#182845" font-size="13">appears as text.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Test with a viewer</text>
                    <text x="178" y="234" fill="#182845" font-size="13">A viewer identifies the minute hand and</text>
                    <text x="178" y="251" fill="#182845" font-size="13">explains its role.</text>
                    </svg>
                    """,
                DiagramCaption: "Preserve the main message across text, image and audio.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Preserve the main message across text, image and audio.",
                KeyRuleNote: "Preserve the main message across text, image and audio.",
                ExamplePrompt: "Make one slide about a fictional clock. Use the caption “The long hand shows minutes”, a labelled image and a short spoken explanation. Test it once with the sound muted and once by reading the image description without the picture.",
                Steps:
                [
                    new("Focus", "The slide teaches one idea about the minute hand. A focused message makes it easier to judge what belongs."),
                    new("Label visual evidence", "An arrow points to the long hand on the clock. The label identifies the part that illustrates the message."),
                    new("Offer an alternative", "The essential spoken sentence also appears as text. A text alternative can communicate information when audio is unavailable."),
                    new("Test with a viewer", "A viewer identifies the minute hand and explains its role. A task based on the learning purpose tests whether the explanation worked.")
                ],
                CommonPitfall: "Background music cannot substitute for a written version of essential spoken words.",
                Questions:
                [
                    new("Your draft covers five unrelated inventions. Which project decision fits?",
                        ["Focus", "Label visual evidence", "Offer an alternative", "Test with a viewer"], 0,
                        "A focused message makes it easier to judge what belongs."),
                    new("A viewer cannot tell which hand is being discussed. Which project decision fits?",
                        ["Label visual evidence", "Offer an alternative", "Test with a viewer", "Focus"], 0,
                        "The label identifies the part that illustrates the message."),
                    new("A viewer watches with the sound off. Which project decision fits?",
                        ["Offer an alternative", "Test with a viewer", "Focus", "Label visual evidence"], 0,
                        "A text alternative can communicate information when audio is unavailable."),
                    new("You need evidence that the exhibit taught its message. Which project decision fits?",
                        ["Test with a viewer", "Focus", "Label visual evidence", "Offer an alternative"], 0,
                        "A task based on the learning purpose tests whether the explanation worked."),
                    new("Which description best conveys the key visual detail?",
                        ["The longer hand points to the minute marks.", "A picture called clock.png.", "An attractive image.", "See the slide."], 0,
                        "An alternative should convey the information that makes the image relevant."),
                    new("Which case note sets a single learning purpose?",
                        ["An arrow points to the long hand on the clock.", "The essential spoken sentence also appears as text.", "A viewer identifies the minute hand and explains its role.", "The slide teaches one idea about the minute hand."], 3,
                        "A focused message makes it easier to judge what belongs. The slide teaches one idea about the minute hand."),
                    new("Which case note connects a visible feature to the explanation?",
                        ["The essential spoken sentence also appears as text.", "A viewer identifies the minute hand and explains its role.", "The slide teaches one idea about the minute hand.", "An arrow points to the long hand on the clock."], 3,
                        "The label identifies the part that illustrates the message. An arrow points to the long hand on the clock."),
                    new("Which case note preserves the spoken information in another form?",
                        ["A viewer identifies the minute hand and explains its role.", "The slide teaches one idea about the minute hand.", "An arrow points to the long hand on the clock.", "The essential spoken sentence also appears as text."], 3,
                        "A text alternative can communicate information when audio is unavailable. The essential spoken sentence also appears as text."),
                    new("Which case note checks understanding of the finished slide?",
                        ["The slide teaches one idea about the minute hand.", "An arrow points to the long hand on the clock.", "The essential spoken sentence also appears as text.", "A viewer identifies the minute hand and explains its role."], 3,
                        "A task based on the learning purpose tests whether the explanation worked. A viewer identifies the minute hand and explains its role."),
                    new("A viewer recognises the hand but cannot explain it. What should change first?",
                        ["Increase the music volume", "Add unrelated pictures", "Remove the caption", "Clarify what the long hand measures"], 3,
                        "The test reveals a gap in the explanation of function.")
                ])
        ]);
}
