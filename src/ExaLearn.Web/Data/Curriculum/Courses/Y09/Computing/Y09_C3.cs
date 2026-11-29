namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y09_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 9, Code: "Y9-C3",
        Title: "Search index workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Write a document indexing policy",
                SpecRef: "ExaLearn · Year 9 Computing · Project rule",
                ConceptSummary: "A search index needs the same normalisation rules for documents and queries. In this project, words are separated by whitespace and only case is ignored. Specify the treatment of punctuation whenever it is allowed. Split on whitespace, lowercase every token and sort the unique terms for display. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line. Inside quotation marks, · shows each space.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Search index test table. Split on whitespace, lowercase every token and sort the unique terms for display.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Owl OWL owl</text>
                    <text x="178" y="81" fill="#182845" font-size="13">owl</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">yak ant</text>
                    <text x="178" y="115" fill="#182845" font-size="13">ant yak</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">“···”</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Empty</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">“Fox···Bee”</text>
                    <text x="178" y="183" fill="#182845" font-size="13">bee fox</text>
                    </svg>
                    """,
                DiagramCaption: "Search index test table. Split on whitespace, lowercase every token and sort the unique terms for display.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Split on whitespace, lowercase every token and sort the unique terms for display.",
                KeyRuleNote: "Read one line containing letters and whitespace. Print the distinct lowercase words in alphabetical order separated by spaces, or Empty for no words.",
                ExamplePrompt: "Take three short document titles and mark each distinct search term. Write down how case, repeated words and whitespace are handled. Compare token by token before agreeing on the form stored by the index.",
                Steps:
                [
                    new("Has duplicates differing only in case", "Owl OWL owl gives owl. All three tokens produce the same lowercase term."),
                    new("Starts in reverse alphabetical order", "yak ant gives ant yak. Normalised distinct words are shown in ascending order."),
                    new("Contains only whitespace", "“···” gives Empty. There are no terms to index after whitespace tokenisation."),
                    new("Contains an internal run of spaces between different words", "“Fox···Bee” gives bee fox. Consecutive separators do not create extra empty terms.")
                ],
                CommonPitfall: "Treating a whole sentence as one string prevents a search for an individual word.",
                Questions:
                [
                    new("What should the program print for this input? Cat dog CAT",
                        ["ant yak", "Empty", "cat dog", "owl"], 2,
                        "The repeated cat is collapsed and both words appear in lowercase order."),
                    new("What should the program print for this input? b A c",
                        ["Empty", "a b c", "owl", "ant yak"], 1,
                        "Normalisation happens before sorting into alphabetical order."),
                    new("What should the program print for this input? “Y··y··Y”",
                        ["y", "owl", "ant yak", "Empty"], 0,
                        "Multiple separators and repeated case variants leave one term."),
                    new("What should the program print for this input? “·kiwi·”",
                        ["owl", "ant yak", "Empty", "kiwi"], 3,
                        "Outer whitespace does not create extra index terms."),
                    new("Why must the query use the same normalisation as the documents?",
                        ["To retain duplicate tokens.", "To guarantee all words are found in every document.", "So matching terms produce identical keys.", "To increase document length."], 2,
                        "A query with a different case convention can miss an existing term."),
                    new("Which of the four test inputs has duplicates differing only in case?",
                        ["“Fox···Bee”", "Owl OWL owl", "yak ant", "“···”"], 1,
                        "All three tokens produce the same lowercase term."),
                    new("Which of the four test inputs starts in reverse alphabetical order?",
                        ["Owl OWL owl", "yak ant", "“···”", "“Fox···Bee”"], 1,
                        "Normalised distinct words are shown in ascending order."),
                    new("Which of the four test inputs contains only whitespace?",
                        ["yak ant", "“···”", "“Fox···Bee”", "Owl OWL owl"], 1,
                        "There are no terms to index after whitespace tokenisation."),
                    new("Which of the four test inputs contains an internal run of spaces between different words?",
                        ["“···”", "“Fox···Bee”", "Owl OWL owl", "yak ant"], 1,
                        "Consecutive separators do not create extra empty terms."),
                    new("Which information is deliberately lost in a distinct-term list?",
                        ["The displayed alphabetical order.", "How often a word occurred.", "Which words were present.", "The spelling of the lowercase terms."], 1,
                        "Deduplication keeps presence but discards frequency.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Construct an inverted posting list",
                SpecRef: "ExaLearn · Year 9 Computing · Project rule",
                ConceptSummary: "A posting list contains the document numbers in which a term occurs. Count each document once even if the term is repeated within it. Numbering documents in input order naturally keeps postings ordered. A posting records one document containing the term, irrespective of its frequency in that document. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Search index test table. A posting records one document containing the term, irrespective of its frequency in that document.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">2 ↵ oak oak ↵ elm</text>
                    <text x="14" y="98" fill="#182845" font-size="13">↵ oak</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">1 ↵ redwood ↵ red</text>
                    <text x="178" y="132" fill="#182845" font-size="13">None</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">3 ↵ FOX ↵ owl ↵</text>
                    <text x="14" y="183" fill="#182845" font-size="13">red fox ↵ fox</text>
                    <text x="178" y="166" fill="#182845" font-size="13">1 3</text>
                    <rect x="4" y="198" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">0 ↵ owl</text>
                    <text x="178" y="217" fill="#182845" font-size="13">None</text>
                    </svg>
                    """,
                DiagramCaption: "Search index test table. A posting records one document containing the term, irrespective of its frequency in that document.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A posting records one document containing the term, irrespective of its frequency in that document.",
                KeyRuleNote: "Read a document count, one line of words per document, then one query word. Ignore case. Print the one-based numbers of documents containing that whole word separated by spaces, or None.",
                ExamplePrompt: "Number a set of short documents and circle every occurrence of a chosen term. Write the document number once for each document containing it. Compare the resulting posting list against a whole-word search of the originals.",
                Steps:
                [
                    new("Repeats the term within the first document", "2 ↵ oak oak ↵ elm ↵ oak gives 1. The first document contributes its number only once."),
                    new("Has the word only as part of a longer token", "1 ↵ redwood ↵ red gives None. No whole token equals red in the document."),
                    new("Matches documents separated by a non-match", "3 ↵ FOX ↵ owl ↵ red fox ↵ fox gives 1 3. The first and third documents contain the normalised query term."),
                    new("Searches an empty collection", "0 ↵ owl gives None. Without documents there are no document numbers to return.")
                ],
                CommonPitfall: "Substring matching puts redwood into the posting list for red even though it is a different word.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ maple ↵ map MAP ↵ paper ↵ map",
                        ["1 3", "2", "1", "None"], 1,
                        "Only document two contains the whole token map."),
                    new("What should the program print for this input? 2 ↵ Oak oak ↵ OAK ↵ oak",
                        ["1 2", "1", "None", "1 3"], 0,
                        "Repeated occurrences in the first document still produce just one posting for it."),
                    new("What should the program print for this input? 2 ↵ blue ↵ green ↵ red",
                        ["1", "1 3", "1 1", "None"], 3,
                        "Neither document contains the query as a whole token."),
                    new("What should the program print for this input? 3 ↵ bee ↵ beech ↵ bee hive ↵ BEE",
                        ["None", "1 1", "1 3", "1"], 2,
                        "Normalised exact matches occur in documents one and three."),
                    new("What do the values in a posting list identify?",
                        ["The total character count", "Documents containing a term", "Letters inside the term", "The frequency in a single document"], 1,
                        "Each posting points to a document that contains the indexed word."),
                    new("Which of the four test inputs repeats the term within the first document?",
                        ["2 ↵ oak oak ↵ elm ↵ oak", "1 ↵ redwood ↵ red", "3 ↵ FOX ↵ owl ↵ red fox ↵ fox", "0 ↵ owl"], 0,
                        "The first document contributes its number only once."),
                    new("Which of the four test inputs has the word only as part of a longer token?",
                        ["1 ↵ redwood ↵ red", "3 ↵ FOX ↵ owl ↵ red fox ↵ fox", "0 ↵ owl", "2 ↵ oak oak ↵ elm ↵ oak"], 0,
                        "No whole token equals red in the document."),
                    new("Which of the four test inputs matches documents separated by a non-match?",
                        ["3 ↵ FOX ↵ owl ↵ red fox ↵ fox", "0 ↵ owl", "2 ↵ oak oak ↵ elm ↵ oak", "1 ↵ redwood ↵ red"], 0,
                        "The first and third documents contain the normalised query term."),
                    new("Which of the four test inputs searches an empty collection?",
                        ["0 ↵ owl", "2 ↵ oak oak ↵ elm ↵ oak", "1 ↵ redwood ↵ red", "3 ↵ FOX ↵ owl ↵ red fox ↵ fox"], 0,
                        "Without documents there are no document numbers to return."),
                    new("Which query targets an error in document numbering?",
                        ["Search for a word found only in document one.", "Search only for absent terms.", "Use a word with no letters.", "Search no documents at all."], 0,
                        "The expected result one distinguishes public numbering from a zero-based index.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Trace an AND query with sets",
                SpecRef: "ExaLearn · Year 9 Computing · Project rule",
                ConceptSummary: "For an AND query, a document qualifies only if both terms occur in it. Intersecting two posting lists expresses that rule directly. Sort numeric document IDs as numbers before converting to display text. AND returns the intersection of the two posting sets in numeric order. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Search index test table. AND returns the intersection of the two posting sets in numeric order.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">10 2 ↵ 2 10</text>
                    <text x="178" y="81" fill="#182845" font-size="13">2 10</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">1 3 ↵ 2 4</text>
                    <text x="178" y="115" fill="#182845" font-size="13">None</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">4 4 5 ↵ 4</text>
                    <text x="178" y="149" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">⟨empty⟩ ↵ 3 8</text>
                    <text x="178" y="183" fill="#182845" font-size="13">None</text>
                    </svg>
                    """,
                DiagramCaption: "Search index test table. AND returns the intersection of the two posting sets in numeric order.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "AND returns the intersection of the two posting sets in numeric order.",
                KeyRuleNote: "Read two lines of positive document IDs separated by spaces (either can be empty). Print their distinct intersection in numeric ascending order, or None.",
                ExamplePrompt: "Write two lists of document numbers on separate cards. Mark only numbers present on both cards. Test disjoint lists, an empty list and a list containing both 2 and 10 so you can distinguish numeric from text sorting.",
                Steps:
                [
                    new("Has common IDs that sort differently as text", "10 2 ↵ 2 10 gives 2 10. Numeric ordering places two before ten."),
                    new("Has two non-empty disjoint lists", "1 3 ↵ 2 4 gives None. The lists share no document number so the intersection is empty."),
                    new("Repeats a shared ID in one list", "4 4 5 ↵ 4 gives 4. Set intersection removes repetitions while keeping the shared document."),
                    new("Uses an empty first list", "⟨empty⟩ ↵ 3 8 gives None. No document can be present in both lists if one is empty.")
                ],
                CommonPitfall: "Using a union would admit documents containing just one of the two search terms.",
                Questions:
                [
                    new("What should the program print for this input? 8 3 4 ↵ 3 8",
                        ["3 8", "2 10", "None", "4"], 0,
                        "Three and eight occur in both sets and are printed numerically."),
                    new("What should the program print for this input? 2 20 ↵ 20 2 20",
                        ["2 10", "None", "4", "2 20"], 3,
                        "The repeat of twenty does not add an extra result."),
                    new("What should the program print for this input? 1 5 ↵ 2 6",
                        ["4", "10 2", "None", "2 10"], 2,
                        "The two lists do not share any document ID."),
                    new("What should the program print for this input? 9 1 ↵ 1",
                        ["4", "1", "2 10", "None"], 1,
                        "Only document one occurs in both input lists."),
                    new("Which operation would implement an OR query instead?",
                        ["Union", "Intersection", "Subtraction of all terms", "Numeric division"], 0,
                        "Union includes IDs present in either posting list."),
                    new("Which of the four test inputs has common IDs that sort differently as text?",
                        ["1 3 ↵ 2 4", "4 4 5 ↵ 4", "⟨empty⟩ ↵ 3 8", "10 2 ↵ 2 10"], 3,
                        "Numeric ordering places two before ten."),
                    new("Which of the four test inputs has two non-empty disjoint lists?",
                        ["4 4 5 ↵ 4", "⟨empty⟩ ↵ 3 8", "10 2 ↵ 2 10", "1 3 ↵ 2 4"], 3,
                        "The lists share no document number so the intersection is empty."),
                    new("Which of the four test inputs repeats a shared ID in one list?",
                        ["⟨empty⟩ ↵ 3 8", "10 2 ↵ 2 10", "1 3 ↵ 2 4", "4 4 5 ↵ 4"], 3,
                        "Set intersection removes repetitions while keeping the shared document."),
                    new("Which of the four test inputs uses an empty first list?",
                        ["10 2 ↵ 2 10", "1 3 ↵ 2 4", "4 4 5 ↵ 4", "⟨empty⟩ ↵ 3 8"], 3,
                        "No document can be present in both lists if one is empty."),
                    new("What should happen if the two input lists are swapped?",
                        ["The larger list replaces the answer.", "The output reverses automatically.", "All IDs are removed.", "The intersection and its sorted display stay the same."], 3,
                        "Membership in both sets does not depend on their argument order.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Evaluate a reusable search index",
                SpecRef: "ExaLearn · Year 9 Computing · Project rule",
                ConceptSummary: "Build a dictionary of posting sets once, then answer different queries by looking up their terms. A missing term has an empty posting set. Reuse the index without removing entries while answering. Build once, then intersect lookup results independently for every query. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Search index test table. Build once, then intersect lookup results independently for every query.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">2 ↵ Oak ↵ elm oak</text>
                    <text x="14" y="98" fill="#182845" font-size="13">↵ 1 ↵ oak OAK</text>
                    <text x="178" y="81" fill="#182845" font-size="13">1 2</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">1 ↵ red fox ↵ 1 ↵</text>
                    <text x="14" y="149" fill="#182845" font-size="13">red blue</text>
                    <text x="178" y="132" fill="#182845" font-size="13">None</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2 ↵ a b ↵ a c ↵ 3</text>
                    <text x="14" y="200" fill="#182845" font-size="13">↵ a b ↵ a c ↵ a b</text>
                    <text x="178" y="183" fill="#182845" font-size="13">1 ↵ 2 ↵ 1</text>
                    <rect x="4" y="215" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">0 ↵ 2 ↵ a b ↵ a a</text>
                    <text x="178" y="234" fill="#182845" font-size="13">None ↵ None</text>
                    </svg>
                    """,
                DiagramCaption: "Search index test table. Build once, then intersect lookup results independently for every query.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Build once, then intersect lookup results independently for every query.",
                KeyRuleNote: "Read document count, the documents (one line each), a positive query count, then two words per query. Ignore case. For each query print one-based document numbers containing both whole words in increasing order, or None. Documents contain only words and spaces.",
                ExamplePrompt: "Build a small collection containing a repeated word, a word shared by two documents and a word that never appears. Hand-build its posting lists. Answer several queries from those lists and rerun the first query to detect a search that alters the index.",
                Steps:
                [
                    new("Queries the same term twice", "2 ↵ Oak ↵ elm oak ↵ 1 ↵ oak OAK gives 1 2. Intersecting a posting set with itself returns every document containing that term."),
                    new("Queries an unknown term in a populated collection", "1 ↵ red fox ↵ 1 ↵ red blue gives None. The unknown term supplies an empty posting set."),
                    new("Repeats a query after a different query", "2 ↵ a b ↵ a c ↵ 3 ↵ a b ↵ a c ↵ a b gives 1 ↵ 2 ↵ 1. The first answer must be reproduced because queries leave the index intact."),
                    new("Runs two queries on an empty collection", "0 ↵ 2 ↵ a b ↵ a a gives None ↵ None. Each query independently produces a missing result on an empty collection.")
                ],
                CommonPitfall: "Updating a stored posting set in place during a query can silently break later searches.",
                Questions:
                [
                    new("What should the program print for this input? 2 ↵ sun sea ↵ sun ↵ 2 ↵ SUN sea ↵ sun sun",
                        ["1 2", "None", "1 ↵ 2 ↵ 1", "1 ↵ 1 2"], 3,
                        "Only the first document mentions sea but both contain sun."),
                    new("What should the program print for this input? 1 ↵ red red ↵ 2 ↵ red blue ↵ red red",
                        ["None", "1 ↵ 2 ↵ 1", "None ↵ 1", "1 2"], 2,
                        "The missing blue posting does not alter the posting for red."),
                    new("What should the program print for this input? 3 ↵ a b ↵ b c ↵ a c ↵ 2 ↵ b c ↵ a c",
                        ["1 ↵ 2 ↵ 1", "2 ↵ 3", "1 2", "None"], 1,
                        "Different intersections select documents two and three respectively."),
                    new("What should the program print for this input? 2 ↵ redwood ↵ red wood ↵ 1 ↵ red wood",
                        ["2", "1 2", "None", "1 ↵ 2 ↵ 1"], 0,
                        "Only the second document contains the two separate whole terms."),
                    new("Which workload benefits most from building a reusable index?",
                        ["One document that is never searched.", "Deleting every document before each query.", "Only counting how many documents exist.", "Many queries against the same documents."], 3,
                        "The initial indexing work is shared across repeated searches."),
                    new("Which of the four test inputs queries the same term twice?",
                        ["2 ↵ a b ↵ a c ↵ 3 ↵ a b ↵ a c ↵ a b", "0 ↵ 2 ↵ a b ↵ a a", "2 ↵ Oak ↵ elm oak ↵ 1 ↵ oak OAK", "1 ↵ red fox ↵ 1 ↵ red blue"], 2,
                        "Intersecting a posting set with itself returns every document containing that term."),
                    new("Which of the four test inputs queries an unknown term in a populated collection?",
                        ["0 ↵ 2 ↵ a b ↵ a a", "2 ↵ Oak ↵ elm oak ↵ 1 ↵ oak OAK", "1 ↵ red fox ↵ 1 ↵ red blue", "2 ↵ a b ↵ a c ↵ 3 ↵ a b ↵ a c ↵ a b"], 2,
                        "The unknown term supplies an empty posting set."),
                    new("Which of the four test inputs repeats a query after a different query?",
                        ["2 ↵ Oak ↵ elm oak ↵ 1 ↵ oak OAK", "1 ↵ red fox ↵ 1 ↵ red blue", "2 ↵ a b ↵ a c ↵ 3 ↵ a b ↵ a c ↵ a b", "0 ↵ 2 ↵ a b ↵ a a"], 2,
                        "The first answer must be reproduced because queries leave the index intact."),
                    new("Which of the four test inputs runs two queries on an empty collection?",
                        ["1 ↵ red fox ↵ 1 ↵ red blue", "2 ↵ a b ↵ a c ↵ 3 ↵ a b ↵ a c ↵ a b", "0 ↵ 2 ↵ a b ↵ a a", "2 ↵ Oak ↵ elm oak ↵ 1 ↵ oak OAK"], 2,
                        "Each query independently produces a missing result on an empty collection."),
                    new("What check detects accidental mutation of a posting set?",
                        ["Display the number of characters in one term.", "Always search absent words.", "Repeat an earlier query after a different intersection.", "Run only one query on a new index."], 2,
                        "A changed repeated result reveals that reading the index altered its contents.")
                ])
        ]);
}
