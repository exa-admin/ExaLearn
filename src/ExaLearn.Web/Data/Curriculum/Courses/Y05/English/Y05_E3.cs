namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_E3
{
    public static TopicSpec Topic => new(
        SubjectCode: "ENGLISH", YearGroup: 5, Code: "Y5-E3",
        Title: "Cohesive paragraphs", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Guide a reader from one idea to the next",
                SpecRef: "ExaLearn · Year 5 English · Reading and writing choices",
                ConceptSummary: "A paragraph is easier to follow when each new sentence connects to an existing idea. Pronouns refer back to nouns, time phrases place events in order and contrast words signal a change of direction. First decide how the ideas are related. A class is revising an account of a river trip. Identify the relationship between sentences, then choose wording that makes the link clear without repeating the whole previous sentence.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Reading and writing choices. Match the linking phrase to the relationship between ideas.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Time</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Later that afternoon, the banks grew</text>
                    <text x="178" y="98" fill="#182845" font-size="13">steep.</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Contrast</text>
                    <text x="178" y="132" fill="#182845" font-size="13">However, the return journey was calm.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Cause</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Because the tide rose, we turned back.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Reference</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The canoe lay on the bank. It was empty.</text>
                    </svg>
                    """,
                DiagramCaption: "Reading and writing choices. Match the linking phrase to the relationship between ideas.",
                KeyRuleLabel: "Reading and writing choices",
                KeyRuleFormula: "Match the linking phrase to the relationship between ideas.",
                KeyRuleNote: "A class is revising an account of a river trip. Identify the relationship between sentences, then choose wording that makes the link clear without repeating the whole previous sentence.",
                ExamplePrompt: "A class is revising an account of a river trip. Identify the relationship between sentences, then choose wording that makes the link clear without repeating the whole previous sentence.",
                Steps:
                [
                    new("Time", "Later that afternoon, the banks grew steep. The time phrase places the new observation later in the trip."),
                    new("Contrast", "However, the return journey was calm. However prepares the reader for a change from the previous idea."),
                    new("Cause", "Because the tide rose, we turned back. Because identifies the rising tide as the reason for returning."),
                    new("Reference", "The canoe lay on the bank. It was empty. The singular pronoun it clearly points back to the canoe.")
                ],
                CommonPitfall: "Adding however to two agreeing sentences signals a contrast the reader cannot find.",
                Questions:
                [
                    new("Which link tells the reader when the next event happened?",
                        ["Cause", "Reference", "Time", "Contrast"], 2,
                        "The time phrase places the new observation later in the trip."),
                    new("Which link signals an unexpected difference?",
                        ["Reference", "Time", "Contrast", "Cause"], 2,
                        "However prepares the reader for a change from the previous idea."),
                    new("Which link explains a reason for an action?",
                        ["Time", "Contrast", "Cause", "Reference"], 2,
                        "Because identifies the rising tide as the reason for returning."),
                    new("Which link uses a pronoun to refer back to a noun?",
                        ["Contrast", "Cause", "Reference", "Time"], 2,
                        "The singular pronoun it clearly points back to the canoe."),
                    new("When might “it” be unclear?",
                        ["The sentence is short", "The paragraph ends", "Two possible objects were just named", "There is one clear object"], 2,
                        "A reader may be unable to choose between two possible referents."),
                    new("Which sentence would move an account from morning into afternoon?",
                        ["The canoe lay on the bank. It was empty.", "Later that afternoon, the banks grew steep.", "However, the return journey was calm.", "Because the tide rose, we turned back."], 1,
                        "The time phrase places the new observation later in the trip. Later that afternoon, the banks grew steep."),
                    new("Which sentence balances an earlier description of rough water?",
                        ["Later that afternoon, the banks grew steep.", "However, the return journey was calm.", "Because the tide rose, we turned back.", "The canoe lay on the bank. It was empty."], 1,
                        "However prepares the reader for a change from the previous idea. However, the return journey was calm."),
                    new("Which sentence explains the decision to turn the boat?",
                        ["However, the return journey was calm.", "Because the tide rose, we turned back.", "The canoe lay on the bank. It was empty.", "Later that afternoon, the banks grew steep."], 1,
                        "Because identifies the rising tide as the reason for returning. Because the tide rose, we turned back."),
                    new("Which passage avoids repeating the noun canoe in sentence two?",
                        ["Because the tide rose, we turned back.", "The canoe lay on the bank. It was empty.", "Later that afternoon, the banks grew steep.", "However, the return journey was calm."], 1,
                        "The singular pronoun it clearly points back to the canoe. The canoe lay on the bank. It was empty."),
                    new("Which edit best starts a paragraph about a new place?",
                        ["Remove every noun", "Introduce the new location", "Add three random connectives", "Repeat the final sentence"], 1,
                        "A location phrase helps readers follow a change of scene.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Choose a precise paragraph opening",
                SpecRef: "ExaLearn · Year 5 English · Evidence and reasoning",
                ConceptSummary: "A paragraph opening prepares the reader for a change in place, time, topic or viewpoint. A useful opening tells enough to orient the reader but leaves the following sentences to develop the idea. Read the previous paragraph before selecting the link. Reorganise a river-trip report into four short sections. Decide which new focus each opening prepares the reader for.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Name the element that changes at the paragraph boundary.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">New location</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Beyond the lock, the water widened.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Later time</text>
                    <text x="178" y="115" fill="#182845" font-size="13">By sunset the towpath was empty.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">New viewpoint</text>
                    <text x="178" y="149" fill="#182845" font-size="13">From the bridge, Leila saw the whole</text>
                    <text x="178" y="166" fill="#182845" font-size="13">convoy.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">New topic</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The crew’s equipment needed careful</text>
                    <text x="178" y="217" fill="#182845" font-size="13">storage.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Name the element that changes at the paragraph boundary.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Name the element that changes at the paragraph boundary.",
                KeyRuleNote: "Reorganise a river-trip report into four short sections. Decide which new focus each opening prepares the reader for.",
                ExamplePrompt: "Reorganise a river-trip report into four short sections. Decide which new focus each opening prepares the reader for.",
                Steps:
                [
                    new("New location", "Beyond the lock, the water widened. The location phrase places the next observations downstream of the lock."),
                    new("Later time", "By sunset the towpath was empty. The time phrase marks the approach of evening."),
                    new("New viewpoint", "From the bridge, Leila saw the whole convoy. The observer and vantage point alter what the reader can see."),
                    new("New topic", "The crew’s equipment needed careful storage. The topic sentence establishes equipment as the subject to be developed.")
                ],
                CommonPitfall: "A new paragraph does not automatically need a time connective.",
                Questions:
                [
                    new("Which focus changes when the boat enters a different stretch?",
                        ["New topic", "New location", "Later time", "New viewpoint"], 1,
                        "The location phrase places the next observations downstream of the lock."),
                    new("Which shift moves the narrative forward in the day?",
                        ["New location", "Later time", "New viewpoint", "New topic"], 1,
                        "The time phrase marks the approach of evening."),
                    new("Which opening changes the position of the observer?",
                        ["Later time", "New viewpoint", "New topic", "New location"], 1,
                        "The observer and vantage point alter what the reader can see."),
                    new("Which shift introduces a discussion of kit rather than the route?",
                        ["New viewpoint", "New topic", "New location", "Later time"], 1,
                        "The topic sentence establishes equipment as the subject to be developed."),
                    new("Which sentence would best follow an opening about equipment?",
                        ["It was a Tuesday.", "The spare rope lay in a dry locker.", "The sun rose yesterday.", "The village is north."], 1,
                        "The detail develops the named topic of equipment storage."),
                    new("Which opening moves the reader beyond a named landmark?",
                        ["Beyond the lock, the water widened.", "By sunset the towpath was empty.", "From the bridge, Leila saw the whole convoy.", "The crew’s equipment needed careful storage."], 0,
                        "The location phrase places the next observations downstream of the lock. Beyond the lock, the water widened."),
                    new("Which opening signals a later observation from the same place?",
                        ["By sunset the towpath was empty.", "From the bridge, Leila saw the whole convoy.", "The crew’s equipment needed careful storage.", "Beyond the lock, the water widened."], 0,
                        "The time phrase marks the approach of evening. By sunset the towpath was empty."),
                    new("Which example introduces another person’s perspective?",
                        ["From the bridge, Leila saw the whole convoy.", "The crew’s equipment needed careful storage.", "Beyond the lock, the water widened.", "By sunset the towpath was empty."], 0,
                        "The observer and vantage point alter what the reader can see. From the bridge, Leila saw the whole convoy."),
                    new("Which opening prepares a paragraph about ropes and lifejackets?",
                        ["The crew’s equipment needed careful storage.", "Beyond the lock, the water widened.", "By sunset the towpath was empty.", "From the bridge, Leila saw the whole convoy."], 0,
                        "The topic sentence establishes equipment as the subject to be developed. The crew’s equipment needed careful storage."),
                    new("How can a writer test paragraph order?",
                        ["Read each opening in sequence", "Count only the adjectives", "Remove all time phrases", "Alphabetise the sentences"], 0,
                        "The sequence of openings should make the progression of ideas clear.")
                ])
        ]);
}
