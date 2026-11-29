namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y11_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 11, Code: "Y11-C2",
        Title: "Design and test a booking system", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Audit a booking ledger",
                SpecRef: "ExaLearn · Year 11 Computing · State invariant",
                ConceptSummary: "A booking system has a state and an invariant. Available seats must always lie between zero and capacity. Compute a candidate balance, decide whether it is valid, and only then update the stored state. A rejected request must leave the previous value intact. Check at the point of update so one transaction cannot leave the ledger in an impossible state. Compare the request of 4 with the 9 available. The all-or-nothing rule leaves 5 seats.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Compare the request of 4 with the 9 available. The all-or-nothing rule leaves 5 seats.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">accept a booking only if 0 &lt; requested ≤</text>
                    <text x="178" y="98" fill="#182845" font-size="13">available</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Compare the request of 4 with the 9</text>
                    <text x="178" y="149" fill="#182845" font-size="13">available. The all-or-nothing rule</text>
                    <text x="178" y="166" fill="#182845" font-size="13">leaves 5 seats.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">5</text>
                    </svg>
                    """,
                DiagramCaption: "Compare the request of 4 with the 9 available. The all-or-nothing rule leaves 5 seats.",
                KeyRuleLabel: "State invariant",
                KeyRuleFormula: "accept a booking only if 0 < requested ≤ available",
                KeyRuleNote: "Check at the point of update so one transaction cannot leave the ledger in an impossible state.",
                ExamplePrompt: "There are 9 seats available. A group requests 4. Accept the whole request only if it fits. How many seats remain?",
                Steps:
                [
                    new("Identify the quantities", "There are 9 seats available. A group requests 4. Accept the whole request only if it fits. How many seats remain?"),
                    new("Choose a rule", "accept a booking only if 0 < requested ≤ available. Check at the point of update so one transaction cannot leave the ledger in an impossible state."),
                    new("Calculate and interpret", "Compare the request of 4 with the 9 available. The all-or-nothing rule leaves 5 seats.")
                ],
                CommonPitfall: "Subtracting first and forgetting to undo a rejected request creates a negative balance.",
                Questions:
                [
                    new("Which is a useful invariant?",
                        ["Available is between zero and capacity", "Every request must succeed", "All bookings are the same size", "Available always decreases"], 0,
                        "A valid state cannot be negative or exceed the system’s capacity."),
                    new("There are 5 seats available. A group requests 5. Accept the whole request only if it fits. How many seats remain?",
                        ["25", "5", "1", "0"], 3,
                        "Compare the request of 5 with the 5 available. The all-or-nothing rule leaves 0 seats."),
                    new("There are 5 seats available. A group requests 6. Accept the whole request only if it fits. How many seats remain?",
                        ["7", "4", "5", "6"], 2,
                        "Compare the request of 6 with the 5 available. The all-or-nothing rule leaves 5 seats."),
                    new("Which is a boundary test for a booking of five seats?",
                        ["Changing the date only", "Exactly five available", "A random user name", "A different font"], 1,
                        "Equality exercises the distinction between less than and less than or equal."),
                    new("Capacity is 30 and 7 seats are currently available. How many are booked?",
                        ["23", "37", "210", "30"], 0,
                        "The booked and available counts add to capacity 30, so 23 seats are booked."),
                    new("There are 0 seats available. A group requests 1. Accept the whole request only if it fits. How many seats remain?",
                        ["1", "2", "3", "0"], 3,
                        "Compare the request of 1 with the 0 available. The all-or-nothing rule leaves 0 seats."),
                    new("Which property should hold after a rejected request?",
                        ["A seat is silently removed", "A refund is always issued", "The old booking state remains intact", "Capacity doubles"], 2,
                        "An all-or-nothing rejection must not partially change the stored state."),
                    new("Capacity is 14 and 14 seats are currently available. How many are booked?",
                        ["14", "0", "28", "196"], 1,
                        "The booked and available counts add to capacity 14, so 0 seats are booked."),
                    new("There are 12 seats available. A group requests 3. Accept the whole request only if it fits. How many seats remain?",
                        ["9", "12", "3", "10"], 0,
                        "Compare the request of 3 with the 12 available. The all-or-nothing rule leaves 9 seats."),
                    new("Capacity is 9 and 0 seats are currently available. How many are booked?",
                        ["0", "10", "11", "9"], 3,
                        "The booked and available counts add to capacity 9, so 9 seats are booked.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Relate tables and test database results",
                SpecRef: "ExaLearn · Year 11 Computing · Computational thinking",
                ConceptSummary: "Separate tables describe different kinds of entity. A primary key distinguishes rows within one table and a foreign key relates records across tables. A query can select matching rows and choose which columns to display without altering the stored records. Use a club system with Members(MemberID, Name) and Bookings(BookingID, MemberID, Seats). Two members may share the same name. Work out how a report can link each booking to exactly the intended member.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Identify the entity, link by stable keys and test the result with ambiguous names.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Primary key</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Give every booking its own unique</text>
                    <text x="178" y="98" fill="#182845" font-size="13">BookingID.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Foreign key</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Store the member’s MemberID in the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">booking row.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Join</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Match Bookings.MemberID to</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Members.MemberID.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Filter</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Keep only rows whose Seats value is at</text>
                    <text x="178" y="251" fill="#182845" font-size="13">least 3.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Identify the entity, link by stable keys and test the result with ambiguous names.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Identify the entity, link by stable keys and test the result with ambiguous names.",
                KeyRuleNote: "Use a club system with Members(MemberID, Name) and Bookings(BookingID, MemberID, Seats). Two members may share the same name. Work out how a report can link each booking to exactly the intended member.",
                ExamplePrompt: "Use a club system with Members(MemberID, Name) and Bookings(BookingID, MemberID, Seats). Two members may share the same name. Work out how a report can link each booking to exactly the intended member.",
                Steps:
                [
                    new("Primary key", "Give every booking its own unique BookingID. A primary key uniquely identifies its row independently of changeable descriptive fields."),
                    new("Foreign key", "Store the member’s MemberID in the booking row. The foreign key refers to the corresponding member record."),
                    new("Join", "Match Bookings.MemberID to Members.MemberID. Matching the shared identifier links a booking to the correct member even when names repeat."),
                    new("Filter", "Keep only rows whose Seats value is at least 3. Filtering selects records by a predicate without changing their stored data.")
                ],
                CommonPitfall: "A person’s name is not a reliable unique identifier for joining records.",
                Questions:
                [
                    new("Which design distinguishes two bookings with identical seat counts?",
                        ["Foreign key", "Join", "Filter", "Primary key"], 3,
                        "A primary key uniquely identifies its row independently of changeable descriptive fields."),
                    new("Which design records who made each booking without copying their name?",
                        ["Join", "Filter", "Primary key", "Foreign key"], 3,
                        "The foreign key refers to the corresponding member record."),
                    new("Which operation brings the correct member name into a booking report?",
                        ["Filter", "Primary key", "Foreign key", "Join"], 3,
                        "Matching the shared identifier links a booking to the correct member even when names repeat."),
                    new("Which operation restricts the result to larger bookings?",
                        ["Primary key", "Foreign key", "Join", "Filter"], 3,
                        "Filtering selects records by a predicate without changing their stored data."),
                    new("Which SQL condition includes a booking of exactly three seats?",
                        ["WHERE Seats > 3", "WHERE Seats < 3", "WHERE Seats <> 3", "WHERE Seats >= 3"], 3,
                        "Greater than or equal includes the boundary value three."),
                    new("Which action gives each booking a stable identity?",
                        ["Match Bookings.MemberID to Members.MemberID.", "Keep only rows whose Seats value is at least 3.", "Give every booking its own unique BookingID.", "Store the member’s MemberID in the booking row."], 2,
                        "A primary key uniquely identifies its row independently of changeable descriptive fields. Give every booking its own unique BookingID."),
                    new("Which action represents the relationship from booking to member?",
                        ["Keep only rows whose Seats value is at least 3.", "Give every booking its own unique BookingID.", "Store the member’s MemberID in the booking row.", "Match Bookings.MemberID to Members.MemberID."], 2,
                        "The foreign key refers to the corresponding member record. Store the member’s MemberID in the booking row."),
                    new("Which action combines related rows from the two tables?",
                        ["Give every booking its own unique BookingID.", "Store the member’s MemberID in the booking row.", "Match Bookings.MemberID to Members.MemberID.", "Keep only rows whose Seats value is at least 3."], 2,
                        "Matching the shared identifier links a booking to the correct member even when names repeat. Match Bookings.MemberID to Members.MemberID."),
                    new("Which action changes which matching rows appear according to a condition?",
                        ["Store the member’s MemberID in the booking row.", "Match Bookings.MemberID to Members.MemberID.", "Keep only rows whose Seats value is at least 3.", "Give every booking its own unique BookingID."], 2,
                        "Filtering selects records by a predicate without changing their stored data. Keep only rows whose Seats value is at least 3."),
                    new("Why test the report with two members named Alex?",
                        ["It guarantees no other bugs", "It removes the need for keys", "It can expose a mistaken join on name", "It makes every key duplicate"], 2,
                        "A join by name may match the wrong records when names are not unique.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Write acceptance tests for a booking ledger",
                SpecRef: "ExaLearn · Year 11 Computing · Project brief",
                ConceptSummary: "An acceptance test describes a starting state, an action and an observable result. Include a sequence in which valid and rejected requests are mixed, then verify that each rejected request leaves the balance intact. Checking only the last balance can hide intermediate errors. A hall has three free seats. A positive request books seats and a negative request returns them. Trace requests +2, +2, −1, −3. Reject an update if the new free count is outside 0 to 3. Write the expected balance and rejection count after every request.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Record both the balance and the rejection count after each operation.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Initial acceptance</text>
                    <text x="178" y="81" fill="#182845" font-size="13">After +2 the ledger shows 1 free and 0</text>
                    <text x="178" y="98" fill="#182845" font-size="13">rejected.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Overbooking</text>
                    <text x="14" y="149" fill="#182845" font-size="13">rejection</text>
                    <text x="178" y="132" fill="#182845" font-size="13">After the second +2 it still shows 1</text>
                    <text x="178" y="149" fill="#182845" font-size="13">free and now 1 rejected.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Valid return</text>
                    <text x="178" y="183" fill="#182845" font-size="13">After −1 the ledger shows 2 free and 1</text>
                    <text x="178" y="200" fill="#182845" font-size="13">rejected.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Excess return</text>
                    <text x="14" y="251" fill="#182845" font-size="13">rejection</text>
                    <text x="178" y="234" fill="#182845" font-size="13">After −3 it still shows 2 free and now 2</text>
                    <text x="178" y="251" fill="#182845" font-size="13">rejected.</text>
                    </svg>
                    """,
                DiagramCaption: "Record both the balance and the rejection count after each operation.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Record both the balance and the rejection count after each operation.",
                KeyRuleNote: "Record both the balance and the rejection count after each operation.",
                ExamplePrompt: "A hall has three free seats. A positive request books seats and a negative request returns them. Trace requests +2, +2, −1, −3. Reject an update if the new free count is outside 0 to 3. Write the expected balance and rejection count after every request.",
                Steps:
                [
                    new("Initial acceptance", "After +2 the ledger shows 1 free and 0 rejected. Three free seats minus two leaves one free seat."),
                    new("Overbooking rejection", "After the second +2 it still shows 1 free and now 1 rejected. The proposed negative balance is invalid, so only the rejection count rises."),
                    new("Valid return", "After −1 the ledger shows 2 free and 1 rejected. Returning one seat increases availability by one."),
                    new("Excess return rejection", "After −3 it still shows 2 free and now 2 rejected. The proposed balance exceeds capacity and must be discarded.")
                ],
                CommonPitfall: "Changing the balance before validating it can leave a rejected request in the ledger.",
                Questions:
                [
                    new("A first request fits inside the available capacity. Which test checkpoint fits?",
                        ["Valid return", "Excess return rejection", "Initial acceptance", "Overbooking rejection"], 2,
                        "Three free seats minus two leaves one free seat."),
                    new("A request for two arrives with only one free. Which test checkpoint fits?",
                        ["Excess return rejection", "Initial acceptance", "Overbooking rejection", "Valid return"], 2,
                        "The proposed negative balance is invalid, so only the rejection count rises."),
                    new("One booked seat is returned while one seat is free. Which test checkpoint fits?",
                        ["Initial acceptance", "Overbooking rejection", "Valid return", "Excess return rejection"], 2,
                        "Returning one seat increases availability by one."),
                    new("A return would put five free seats into a hall with capacity three. Which test checkpoint fits?",
                        ["Overbooking rejection", "Valid return", "Excess return rejection", "Initial acceptance"], 2,
                        "The proposed balance exceeds capacity and must be discarded."),
                    new("Which fresh test reaches the lower bound exactly?",
                        ["Start with 3 free and return 1", "Start with 2 free and book 1", "Start with 3 free and book 3", "Start with 1 free and book 2"], 2,
                        "Booking exactly the available seats should succeed and leave zero."),
                    new("Which case note checks a straightforward successful booking?",
                        ["After −3 it still shows 2 free and now 2 rejected.", "After +2 the ledger shows 1 free and 0 rejected.", "After the second +2 it still shows 1 free and now 1 rejected.", "After −1 the ledger shows 2 free and 1 rejected."], 1,
                        "Three free seats minus two leaves one free seat. After +2 the ledger shows 1 free and 0 rejected."),
                    new("Which case note checks an invalid booking without a balance change?",
                        ["After +2 the ledger shows 1 free and 0 rejected.", "After the second +2 it still shows 1 free and now 1 rejected.", "After −1 the ledger shows 2 free and 1 rejected.", "After −3 it still shows 2 free and now 2 rejected."], 1,
                        "The proposed negative balance is invalid, so only the rejection count rises. After the second +2 it still shows 1 free and now 1 rejected."),
                    new("Which case note checks recovery after a rejected request?",
                        ["After the second +2 it still shows 1 free and now 1 rejected.", "After −1 the ledger shows 2 free and 1 rejected.", "After −3 it still shows 2 free and now 2 rejected.", "After +2 the ledger shows 1 free and 0 rejected."], 1,
                        "Returning one seat increases availability by one. After −1 the ledger shows 2 free and 1 rejected."),
                    new("Which case note checks the upper capacity limit?",
                        ["After −1 the ledger shows 2 free and 1 rejected.", "After −3 it still shows 2 free and now 2 rejected.", "After +2 the ledger shows 1 free and 0 rejected.", "After the second +2 it still shows 1 free and now 1 rejected."], 1,
                        "The proposed balance exceeds capacity and must be discarded. After −3 it still shows 2 free and now 2 rejected."),
                    new("Why check the rejection count as well as the balance?",
                        ["A return is always invalid", "A rejected request must be reported even though the balance stays fixed", "The balance has no value", "Rejections always change capacity"], 1,
                        "Observing both outputs tests the full acceptance contract.")
                ])
        ]);
}
