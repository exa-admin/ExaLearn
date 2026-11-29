namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 4, Code: "Y4-C3",
        Title: "Design a class data collection", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Count records and fields",
                SpecRef: "ExaLearn · Year 4 Computing · Data table",
                ConceptSummary: "A table holds one record per item, with the same fields for each record. For a class library, a book might have a title, author and shelf. The header labels the fields and is excluded when counting the books themselves. Count the header separately from the data rows. Each of 4 book records contains 3 fields. Multiplying gives 12 data cells.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Each of 4 book records contains 3 fields. Multiplying gives 12 data cells.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">data cells = records × fields per record</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Each of 4 book records contains 3</text>
                    <text x="178" y="132" fill="#182845" font-size="13">fields. Multiplying gives 12 data cells.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Each of 4 book records contains 3 fields. Multiplying gives 12 data cells.",
                KeyRuleLabel: "Data table",
                KeyRuleFormula: "data cells = records × fields per record",
                KeyRuleNote: "Count the header separately from the data rows.",
                ExamplePrompt: "A table records 4 books with 3 fields per book. How many data cells does it contain, excluding headers?",
                Steps:
                [
                    new("Identify the quantities", "A table records 4 books with 3 fields per book. How many data cells does it contain, excluding headers?"),
                    new("Choose a rule", "data cells = records × fields per record. Count the header separately from the data rows."),
                    new("Calculate and interpret", "Each of 4 book records contains 3 fields. Multiplying gives 12 data cells.")
                ],
                CommonPitfall: "Counting the header as a book gives one more record than the collection actually contains.",
                Questions:
                [
                    new("Which is a field name in a library table?",
                        ["One whole book record", "Every book on the shelf", "The number of shelves alone", "Author"], 3,
                        "Author labels one type of information repeated across books."),
                    new("A table records 7 books with 4 fields per book. How many data cells does it contain, excluding headers?",
                        ["4", "29", "28", "7"], 2,
                        "Each of 7 book records contains 4 fields. Multiplying gives 28 data cells."),
                    new("A table records 5 books with 2 fields per book. How many data cells does it contain, excluding headers?",
                        ["11", "10", "5", "2"], 1,
                        "Each of 5 book records contains 2 fields. Multiplying gives 10 data cells."),
                    new("What does a row normally represent here?",
                        ["One book", "One letter in a title", "Every author at once", "One heading only"], 0,
                        "The fields in one row all describe the same book."),
                    new("A table contains 24 data cells with 4 fields in every record. How many records are there?",
                        ["20", "28", "96", "6"], 3,
                        "Divide the 24 data cells by 4 fields per record to find 6 rows of data."),
                    new("A table records 8 books with 3 fields per book. How many data cells does it contain, excluding headers?",
                        ["3", "25", "24", "8"], 2,
                        "Each of 8 book records contains 3 fields. Multiplying gives 24 data cells."),
                    new("What makes two books with the same title easier to tell apart?",
                        ["Deleting both titles", "Different catalogue IDs", "Identical row colours", "Removing the author"], 1,
                        "A separate identifier can distinguish records even when titles match."),
                    new("A table contains 18 data cells with 3 fields in every record. How many records are there?",
                        ["6", "21", "54", "18"], 0,
                        "Divide the 18 data cells by 3 fields per record to find 6 rows of data."),
                    new("A table records 6 books with 5 fields per book. How many data cells does it contain, excluding headers?",
                        ["6", "5", "31", "30"], 3,
                        "Each of 6 book records contains 5 fields. Multiplying gives 30 data cells."),
                    new("A table contains 30 data cells with 5 fields in every record. How many records are there?",
                        ["5", "7", "6", "30"], 2,
                        "Divide the 30 data cells by 5 fields per record to find 6 rows of data.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Design a fair class survey",
                SpecRef: "ExaLearn · Year 4 Computing · Computational thinking",
                ConceptSummary: "A useful survey begins with a question that can be answered in a consistent way. Collect only the information you need. Before counting answers, check for missing entries and agree what labels mean so similar responses are not accidentally separated. The class wants to know how pupils travel to school. Decide what to ask, how to record replies and how to present the counts without publishing individual journeys.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Define the question and categories before collecting and counting replies.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Clear question</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Ask for the main way each pupil</text>
                    <text x="178" y="98" fill="#182845" font-size="13">travelled today.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Consistent</text>
                    <text x="14" y="149" fill="#182845" font-size="13">categories</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Offer Walk, Cycle, Bus, Car and Other.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Missing value</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Record No answer separately from a</text>
                    <text x="178" y="200" fill="#182845" font-size="13">travel mode.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Privacy</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Show totals for modes rather than a list</text>
                    <text x="178" y="251" fill="#182845" font-size="13">of pupils’ routes.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Define the question and categories before collecting and counting replies.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Define the question and categories before collecting and counting replies.",
                KeyRuleNote: "The class wants to know how pupils travel to school. Decide what to ask, how to record replies and how to present the counts without publishing individual journeys.",
                ExamplePrompt: "The class wants to know how pupils travel to school. Decide what to ask, how to record replies and how to present the counts without publishing individual journeys.",
                Steps:
                [
                    new("Clear question", "Ask for the main way each pupil travelled today. A time reference gives different respondents the same question."),
                    new("Consistent categories", "Offer Walk, Cycle, Bus, Car and Other. A common set of options reduces accidental variations in labels."),
                    new("Missing value", "Record No answer separately from a travel mode. Missing information should not be silently converted into an actual answer."),
                    new("Privacy", "Show totals for modes rather than a list of pupils’ routes. Aggregate totals support comparison while avoiding publication of personal routes.")
                ],
                CommonPitfall: "An empty cell is not evidence that a particular answer was chosen.",
                Questions:
                [
                    new("Which choice fixes a time and asks about one journey?",
                        ["Missing value", "Privacy", "Clear question", "Consistent categories"], 2,
                        "A time reference gives different respondents the same question."),
                    new("Which choice reduces spelling differences in answers?",
                        ["Privacy", "Clear question", "Consistent categories", "Missing value"], 2,
                        "A common set of options reduces accidental variations in labels."),
                    new("How should an unanswered item be represented?",
                        ["Clear question", "Consistent categories", "Missing value", "Privacy"], 2,
                        "Missing information should not be silently converted into an actual answer."),
                    new("Which decision minimises personal detail in the report?",
                        ["Consistent categories", "Missing value", "Privacy", "Clear question"], 2,
                        "Aggregate totals support comparison while avoiding publication of personal routes."),
                    new("Why include Other?",
                        ["To make every count equal", "To record pupils’ addresses", "To allow a response outside the listed modes", "To force a random answer"], 2,
                        "Without an appropriate option a pupil might select an inaccurate category."),
                    new("Which instruction avoids mixing yesterday’s journey with today’s?",
                        ["Show totals for modes rather than a list of pupils’ routes.", "Ask for the main way each pupil travelled today.", "Offer Walk, Cycle, Bus, Car and Other.", "Record No answer separately from a travel mode."], 1,
                        "A time reference gives different respondents the same question. Ask for the main way each pupil travelled today."),
                    new("Which design allows results to be counted consistently by travel mode?",
                        ["Ask for the main way each pupil travelled today.", "Offer Walk, Cycle, Bus, Car and Other.", "Record No answer separately from a travel mode.", "Show totals for modes rather than a list of pupils’ routes."], 1,
                        "A common set of options reduces accidental variations in labels. Offer Walk, Cycle, Bus, Car and Other."),
                    new("Which instruction avoids counting a blank response as Walk?",
                        ["Offer Walk, Cycle, Bus, Car and Other.", "Record No answer separately from a travel mode.", "Show totals for modes rather than a list of pupils’ routes.", "Ask for the main way each pupil travelled today."], 1,
                        "Missing information should not be silently converted into an actual answer. Record No answer separately from a travel mode."),
                    new("Which output answers the class question without naming travellers?",
                        ["Record No answer separately from a travel mode.", "Show totals for modes rather than a list of pupils’ routes.", "Ask for the main way each pupil travelled today.", "Offer Walk, Cycle, Bus, Car and Other."], 1,
                        "Aggregate totals support comparison while avoiding publication of personal routes. Show totals for modes rather than a list of pupils’ routes."),
                    new("Which display fits counts by travel mode?",
                        ["A list of passwords", "A labelled bar chart", "An unlabelled photo", "Only a map of houses"], 1,
                        "Bars allow the reader to compare counts across named categories.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Build a survey table someone else can use",
                SpecRef: "ExaLearn · Year 4 Computing · Project brief",
                ConceptSummary: "A class survey should make it easy to collect and count consistent answers. Design a table that someone else can extend without guessing what each column means. Test the design with made-up records before collecting real information. Build a table with two headings, Response number and Travel mode. Enter 1 Walk, 2 Bus and 3 Walk on separate rows. Count each mode, then add 4 Cycle and check the total number of responses.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="One row represents one response and each field stores one kind of value.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Define the fields</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The headings are Response number and</text>
                    <text x="178" y="98" fill="#182845" font-size="13">Travel mode.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Use consistent</text>
                    <text x="14" y="149" fill="#182845" font-size="13">categories</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Both walking responses use the label</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Walk.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Summarise</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The first three rows give Walk 2 and Bus</text>
                    <text x="178" y="200" fill="#182845" font-size="13">1.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Retest after a</text>
                    <text x="14" y="251" fill="#182845" font-size="13">change</text>
                    <text x="178" y="234" fill="#182845" font-size="13">After Cycle is added the counts sum to</text>
                    <text x="178" y="251" fill="#182845" font-size="13">four.</text>
                    </svg>
                    """,
                DiagramCaption: "One row represents one response and each field stores one kind of value.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "One row represents one response and each field stores one kind of value.",
                KeyRuleNote: "One row represents one response and each field stores one kind of value.",
                ExamplePrompt: "Build a table with two headings, Response number and Travel mode. Enter 1 Walk, 2 Bus and 3 Walk on separate rows. Count each mode, then add 4 Cycle and check the total number of responses.",
                Steps:
                [
                    new("Define the fields", "The headings are Response number and Travel mode. Field names give each column a clear purpose."),
                    new("Use consistent categories", "Both walking responses use the label Walk. An agreed category list keeps equivalent answers together."),
                    new("Summarise", "The first three rows give Walk 2 and Bus 1. A frequency counts records whose category matches."),
                    new("Retest after a change", "After Cycle is added the counts sum to four. Rechecking after an addition reveals a summary range that is too short.")
                ],
                CommonPitfall: "An empty travel-mode cell means the response is missing, not that someone walked.",
                Questions:
                [
                    new("A classmate needs to know what to enter in each column. Which design decision fits?",
                        ["Retest after a change", "Define the fields", "Use consistent categories", "Summarise"], 1,
                        "Field names give each column a clear purpose."),
                    new("A tally splits Walk and Walking into different groups. Which design decision fits?",
                        ["Define the fields", "Use consistent categories", "Summarise", "Retest after a change"], 1,
                        "An agreed category list keeps equivalent answers together."),
                    new("You need the frequency of each travel mode. Which design decision fits?",
                        ["Use consistent categories", "Summarise", "Retest after a change", "Define the fields"], 1,
                        "A frequency counts records whose category matches."),
                    new("You append a new row and check that it is counted. Which design decision fits?",
                        ["Summarise", "Retest after a change", "Define the fields", "Use consistent categories"], 1,
                        "Rechecking after an addition reveals a summary range that is too short."),
                    new("Which question can these four records answer?",
                        ["How all children in the country travel", "How many of the four selected Walk?", "How far everyone travelled", "Each pupil’s street address"], 1,
                        "The table contains travel mode for these four responses only."),
                    new("Which case note sets out the meaning of each column?",
                        ["The headings are Response number and Travel mode.", "Both walking responses use the label Walk.", "The first three rows give Walk 2 and Bus 1.", "After Cycle is added the counts sum to four."], 0,
                        "Field names give each column a clear purpose. The headings are Response number and Travel mode."),
                    new("Which case note prevents accidental duplicate categories?",
                        ["Both walking responses use the label Walk.", "The first three rows give Walk 2 and Bus 1.", "After Cycle is added the counts sum to four.", "The headings are Response number and Travel mode."], 0,
                        "An agreed category list keeps equivalent answers together. Both walking responses use the label Walk."),
                    new("Which case note combines records into category counts?",
                        ["The first three rows give Walk 2 and Bus 1.", "After Cycle is added the counts sum to four.", "The headings are Response number and Travel mode.", "Both walking responses use the label Walk."], 0,
                        "A frequency counts records whose category matches. The first three rows give Walk 2 and Bus 1."),
                    new("Which case note checks whether the summary includes new records?",
                        ["After Cycle is added the counts sum to four.", "The headings are Response number and Travel mode.", "Both walking responses use the label Walk.", "The first three rows give Walk 2 and Bus 1."], 0,
                        "Rechecking after an addition reveals a summary range that is too short. After Cycle is added the counts sum to four."),
                    new("Which edit best protects privacy while preserving this tally?",
                        ["Keep response numbers and omit names", "Add home addresses", "Add birth dates", "Publish named routes"], 0,
                        "A mode count does not require personal identifiers.")
                ])
        ]);
}
