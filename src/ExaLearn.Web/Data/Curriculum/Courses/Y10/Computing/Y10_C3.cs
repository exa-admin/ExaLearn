namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 10, Code: "Y10-C3",
        Title: "Journey planner workshop", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Model a directed service network",
                SpecRef: "ExaLearn · Year 10 Computing · Project rule",
                ConceptSummary: "A timetable connection goes from a particular start to a particular destination. Do not assume the reverse journey exists. Several services may connect the same two stops at different costs. A direct-fare query matches both endpoints in order and takes the least matching price. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Journey planner test table. A direct-fare query matches both endpoints in order and takes the least matching price.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">2 ↵ P Q 8 ↵ P Q 3</text>
                    <text x="14" y="98" fill="#182845" font-size="13">↵ P Q</text>
                    <text x="178" y="81" fill="#182845" font-size="13">3</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">1 ↵ Q P 4 ↵ P Q</text>
                    <text x="178" y="132" fill="#182845" font-size="13">-1</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">1 ↵ R S 7 ↵ R S</text>
                    <text x="178" y="166" fill="#182845" font-size="13">7</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">2 ↵ A B 1 ↵ B C 2</text>
                    <text x="14" y="217" fill="#182845" font-size="13">↵ A C</text>
                    <text x="178" y="200" fill="#182845" font-size="13">-1</text>
                    </svg>
                    """,
                DiagramCaption: "Journey planner test table. A direct-fare query matches both endpoints in order and takes the least matching price.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A direct-fare query matches both endpoints in order and takes the least matching price.",
                KeyRuleNote: "Read a connection count, then origin destination positive-cost lines, then one origin destination query. Print the minimum direct cost or -1 if there is no such directed service.",
                ExamplePrompt: "Draw a directed map from a short table of origin, destination and fare. Include two prices for the same direction and a differently priced reverse service. Use the map to predict direct fares before implementing the lookup.",
                Steps:
                [
                    new("Has two direct services with different fares", "2 ↵ P Q 8 ↵ P Q 3 ↵ P Q gives 3. Both services match the ordered pair so the lower fare is selected."),
                    new("Has only a service in the reverse direction", "1 ↵ Q P 4 ↵ P Q gives -1. The sole service starts at Q and cannot fulfil a P-to-Q query."),
                    new("Has a single matching direct connection", "1 ↵ R S 7 ↵ R S gives 7. A single matching directed service supplies its own fare."),
                    new("Has a two-leg connection but no direct service", "2 ↵ A B 1 ↵ B C 2 ↵ A C gives -1. The direct-only lookup does not combine multiple legs.")
                ],
                CommonPitfall: "Treating a route as undirected can return a fare for a service that does not run in that direction.",
                Questions:
                [
                    new("What should the program print for this input? 2 ↵ A B 8 ↵ B A 6 ↵ B A",
                        ["7", "6", "3", "-1"], 1,
                        "The reverse-direction service has its own six-unit fare."),
                    new("What should the program print for this input? 3 ↵ A C 4 ↵ A C 7 ↵ A C 2 ↵ A C",
                        ["2", "3", "-1", "7"], 0,
                        "The least of the three matching direct fares is two."),
                    new("What should the program print for this input? 2 ↵ A B 5 ↵ B C 4 ↵ A C",
                        ["3", "7", "8", "-1"], 3,
                        "A transfer is outside this direct-only lookup."),
                    new("What should the program print for this input? 1 ↵ X Y 11 ↵ X Y",
                        ["-1", "7", "11", "3"], 2,
                        "The sole matching connection sets the direct price."),
                    new("What identifies the key for a fare table?",
                        ["Only the origin", "An ordered origin–destination pair", "An unordered pair of stop initials", "Only the fare"], 1,
                        "Both endpoint identity and direction are needed for a direct connection."),
                    new("Which of the four test inputs has two direct services with different fares?",
                        ["2 ↵ P Q 8 ↵ P Q 3 ↵ P Q", "1 ↵ Q P 4 ↵ P Q", "1 ↵ R S 7 ↵ R S", "2 ↵ A B 1 ↵ B C 2 ↵ A C"], 0,
                        "Both services match the ordered pair so the lower fare is selected."),
                    new("Which of the four test inputs has only a service in the reverse direction?",
                        ["1 ↵ Q P 4 ↵ P Q", "1 ↵ R S 7 ↵ R S", "2 ↵ A B 1 ↵ B C 2 ↵ A C", "2 ↵ P Q 8 ↵ P Q 3 ↵ P Q"], 0,
                        "The sole service starts at Q and cannot fulfil a P-to-Q query."),
                    new("Which of the four test inputs has a single matching direct connection?",
                        ["1 ↵ R S 7 ↵ R S", "2 ↵ A B 1 ↵ B C 2 ↵ A C", "2 ↵ P Q 8 ↵ P Q 3 ↵ P Q", "1 ↵ Q P 4 ↵ P Q"], 0,
                        "A single matching directed service supplies its own fare."),
                    new("Which of the four test inputs has a two-leg connection but no direct service?",
                        ["2 ↵ A B 1 ↵ B C 2 ↵ A C", "2 ↵ P Q 8 ↵ P Q 3 ↵ P Q", "1 ↵ Q P 4 ↵ P Q", "1 ↵ R S 7 ↵ R S"], 0,
                        "The direct-only lookup does not combine multiple legs."),
                    new("Which test exposes a lookup that takes the first matching fare?",
                        ["An expensive direct service followed by a cheaper one.", "A single matching connection.", "Two missing stops.", "Two equal fares."], 0,
                        "The expected minimum differs from the first observed fare.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Validate every leg of an itinerary",
                SpecRef: "ExaLearn · Year 10 Computing · Project rule",
                ConceptSummary: "A proposed trip is valid only when every successive pair of stops has a service. Sum the cheapest direct cost for each leg. A one-stop itinerary needs no service and has cost zero. A valid itinerary contains a service for every adjacent pair of stops. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Journey planner test table. A valid itinerary contains a service for every adjacent pair of stops.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">0 ↵ Q</text>
                    <text x="178" y="81" fill="#182845" font-size="13">0</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">3 ↵ P Q 9 ↵ P Q 4</text>
                    <text x="14" y="132" fill="#182845" font-size="13">↵ Q R 6 ↵ P Q R</text>
                    <text x="178" y="115" fill="#182845" font-size="13">10</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">1 ↵ A B 3 ↵ A B C</text>
                    <text x="178" y="166" fill="#182845" font-size="13">-1</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">2 ↵ A B 2 ↵ B A 5</text>
                    <text x="14" y="217" fill="#182845" font-size="13">↵ A B A</text>
                    <text x="178" y="200" fill="#182845" font-size="13">7</text>
                    </svg>
                    """,
                DiagramCaption: "Journey planner test table. A valid itinerary contains a service for every adjacent pair of stops.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "A valid itinerary contains a service for every adjacent pair of stops.",
                KeyRuleNote: "Read a count and directed origin destination positive-cost lines, then one line of one or more stops in travel order. Print the total cheapest direct cost along those legs, or -1 if any leg is missing.",
                ExamplePrompt: "Draw the legs implied by a sequence of stops. Cross-reference each ordered pair with a service table, choose its cheapest fare and keep a running trip total. Mark a proposed trip invalid as soon as a required leg has no service.",
                Steps:
                [
                    new("Has a single stop and no legs", "0 ↵ Q gives 0. No travel is required when the itinerary contains only one stop."),
                    new("Has two valid legs with a choice of first-leg fare", "3 ↵ P Q 9 ↵ P Q 4 ↵ Q R 6 ↵ P Q R gives 10. The first leg costs four and the second costs six."),
                    new("Is missing the final leg", "1 ↵ A B 3 ↵ A B C gives -1. The valid first leg cannot complete an itinerary that lacks B to C."),
                    new("Returns to its starting point on valid services", "2 ↵ A B 2 ↵ B A 5 ↵ A B A gives 7. Both directed legs must be paid for even though the trip ends where it started.")
                ],
                CommonPitfall: "Looking up only the first and last stops can price a different journey from the proposed itinerary.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ X Y 2 ↵ Y Z 5 ↵ X Z 1 ↵ X Y Z",
                        ["7", "0", "10", "-1"], 0,
                        "The stated itinerary must visit Y so the cheaper X–Z service is irrelevant."),
                    new("What should the program print for this input? 1 ↵ X Y 3 ↵ X Y X",
                        ["0", "10", "7", "-1"], 3,
                        "The return leg is missing even though the outward leg exists."),
                    new("What should the program print for this input? 2 ↵ A B 4 ↵ B A 2 ↵ A B A B",
                        ["-1", "7", "10", "0"], 2,
                        "The itinerary uses the four-unit outward leg twice and the two-unit return leg once."),
                    new("What should the program print for this input? 1 ↵ A B 4 ↵ B",
                        ["7", "0", "10", "-1"], 1,
                        "The one-stop itinerary has no adjacent pair that requires a fare."),
                    new("A trip lists five stops. How many leg lookups are needed?",
                        ["4", "5", "6", "10"], 0,
                        "Each leg connects two adjacent entries, giving one fewer leg than stops."),
                    new("Which of the four test inputs has a single stop and no legs?",
                        ["3 ↵ P Q 9 ↵ P Q 4 ↵ Q R 6 ↵ P Q R", "1 ↵ A B 3 ↵ A B C", "2 ↵ A B 2 ↵ B A 5 ↵ A B A", "0 ↵ Q"], 3,
                        "No travel is required when the itinerary contains only one stop."),
                    new("Which of the four test inputs has two valid legs with a choice of first-leg fare?",
                        ["1 ↵ A B 3 ↵ A B C", "2 ↵ A B 2 ↵ B A 5 ↵ A B A", "0 ↵ Q", "3 ↵ P Q 9 ↵ P Q 4 ↵ Q R 6 ↵ P Q R"], 3,
                        "The first leg costs four and the second costs six."),
                    new("Which of the four test inputs is missing the final leg?",
                        ["2 ↵ A B 2 ↵ B A 5 ↵ A B A", "0 ↵ Q", "3 ↵ P Q 9 ↵ P Q 4 ↵ Q R 6 ↵ P Q R", "1 ↵ A B 3 ↵ A B C"], 3,
                        "The valid first leg cannot complete an itinerary that lacks B to C."),
                    new("Which of the four test inputs returns to its starting point on valid services?",
                        ["0 ↵ Q", "3 ↵ P Q 9 ↵ P Q 4 ↵ Q R 6 ↵ P Q R", "1 ↵ A B 3 ↵ A B C", "2 ↵ A B 2 ↵ B A 5 ↵ A B A"], 3,
                        "Both directed legs must be paid for even though the trip ends where it started."),
                    new("Which change can invalidate a previously valid itinerary?",
                        ["Adding a cheaper parallel service.", "Reordering rows in the fare table.", "Adding an unrelated stop.", "Removing its only service for one required leg."], 3,
                        "Every required adjacent pair needs at least one directed connection.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Enumerate one-change alternatives",
                SpecRef: "ExaLearn · Year 10 Computing · Project rule",
                ConceptSummary: "An indirect journey can beat a direct service. To test one change, match the destination of a first leg to the origin of the second. Limit the number of legs explicitly so that the answer matches the advertised service. At most one change means at most two legs, with a shared transfer stop. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Journey planner test table. At most one change means at most two legs, with a shared transfer stop.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">3 ↵ P Q 12 ↵ P X 3</text>
                    <text x="14" y="98" fill="#182845" font-size="13">↵ X Q 4 ↵ P Q</text>
                    <text x="178" y="81" fill="#182845" font-size="13">7</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">3 ↵ P Q 4 ↵ P X 5</text>
                    <text x="14" y="149" fill="#182845" font-size="13">↵ X Q 2 ↵ P Q</text>
                    <text x="178" y="132" fill="#182845" font-size="13">4</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2 ↵ P X 1 ↵ Y Q 1</text>
                    <text x="14" y="200" fill="#182845" font-size="13">↵ P Q</text>
                    <text x="178" y="183" fill="#182845" font-size="13">-1</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">2 ↵ A B 6 ↵ B C 5</text>
                    <text x="14" y="251" fill="#182845" font-size="13">↵ A C</text>
                    <text x="178" y="234" fill="#182845" font-size="13">11</text>
                    </svg>
                    """,
                DiagramCaption: "Journey planner test table. At most one change means at most two legs, with a shared transfer stop.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "At most one change means at most two legs, with a shared transfer stop.",
                KeyRuleNote: "Read a count and directed origin destination positive-cost lines, then two distinct stops. Print the cheapest cost using one or two legs, or -1 if neither works. Multiple services per connection are allowed.",
                ExamplePrompt: "Draw a branching diagram of journeys from a chosen origin. For each first leg, find second legs that begin at its destination and end at the target. Cross out routes requiring a second change, then compare allowed routes with the direct option.",
                Steps:
                [
                    new("Finds a cheaper indirect journey than the direct one", "3 ↵ P Q 12 ↵ P X 3 ↵ X Q 4 ↵ P Q gives 7. The valid two-leg route costs seven, less than twelve direct."),
                    new("Has a cheaper direct journey than its transfer option", "3 ↵ P Q 4 ↵ P X 5 ↵ X Q 2 ↵ P Q gives 4. The direct fare beats the seven-unit transfer fare."),
                    new("Contains disconnected cheap legs", "2 ↵ P X 1 ↵ Y Q 1 ↵ P Q gives -1. X and Y differ so the two legs cannot be joined."),
                    new("Has exactly two legs and no direct service", "2 ↵ A B 6 ↵ B C 5 ↵ A C gives 11. One change at B is permitted and combines both fares.")
                ],
                CommonPitfall: "Joining two low fares with different transfer stops produces a fictitious journey.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ A T 8 ↵ A B 2 ↵ B T 4 ↵ A T",
                        ["7", "4", "-1", "6"], 3,
                        "One change at B beats the direct service by two units."),
                    new("What should the program print for this input? 3 ↵ A T 5 ↵ A B 6 ↵ B T 3 ↵ A T",
                        ["4", "-1", "5", "7"], 2,
                        "Here the five-unit direct fare beats the nine-unit transfer route."),
                    new("What should the program print for this input? 3 ↵ A B 1 ↵ B C 1 ↵ C T 1 ↵ A T",
                        ["11", "-1", "7", "4"], 1,
                        "The only route needs three legs so it violates the change limit."),
                    new("What should the program print for this input? 2 ↵ X Y 4 ↵ Y Z 3 ↵ X Z",
                        ["7", "4", "-1", "11"], 0,
                        "Two connected services can be joined for a total of seven."),
                    new("Which condition joins two directed services?",
                        ["The two fares agree.", "The two origins agree.", "The first origin equals the second destination only.", "The first destination equals the second origin."], 3,
                        "A passenger must be at the starting stop of the next leg."),
                    new("Which of the four test inputs finds a cheaper indirect journey than the direct one?",
                        ["2 ↵ P X 1 ↵ Y Q 1 ↵ P Q", "2 ↵ A B 6 ↵ B C 5 ↵ A C", "3 ↵ P Q 12 ↵ P X 3 ↵ X Q 4 ↵ P Q", "3 ↵ P Q 4 ↵ P X 5 ↵ X Q 2 ↵ P Q"], 2,
                        "The valid two-leg route costs seven, less than twelve direct."),
                    new("Which of the four test inputs has a cheaper direct journey than its transfer option?",
                        ["2 ↵ A B 6 ↵ B C 5 ↵ A C", "3 ↵ P Q 12 ↵ P X 3 ↵ X Q 4 ↵ P Q", "3 ↵ P Q 4 ↵ P X 5 ↵ X Q 2 ↵ P Q", "2 ↵ P X 1 ↵ Y Q 1 ↵ P Q"], 2,
                        "The direct fare beats the seven-unit transfer fare."),
                    new("Which of the four test inputs contains disconnected cheap legs?",
                        ["3 ↵ P Q 12 ↵ P X 3 ↵ X Q 4 ↵ P Q", "3 ↵ P Q 4 ↵ P X 5 ↵ X Q 2 ↵ P Q", "2 ↵ P X 1 ↵ Y Q 1 ↵ P Q", "2 ↵ A B 6 ↵ B C 5 ↵ A C"], 2,
                        "X and Y differ so the two legs cannot be joined."),
                    new("Which of the four test inputs has exactly two legs and no direct service?",
                        ["3 ↵ P Q 4 ↵ P X 5 ↵ X Q 2 ↵ P Q", "2 ↵ P X 1 ↵ Y Q 1 ↵ P Q", "2 ↵ A B 6 ↵ B C 5 ↵ A C", "3 ↵ P Q 12 ↵ P X 3 ↵ X Q 4 ↵ P Q"], 2,
                        "One change at B is permitted and combines both fares."),
                    new("A three-leg route costs less than every two-leg option. What should this planner do?",
                        ["Charge for two legs only.", "Reverse one of the legs.", "Exclude it under the one-change rule.", "Return it because it is cheaper."], 2,
                        "The comparison must respect the advertised change limit.")
                ]),
            new LessonSpec(
                Code: "3.4",
                Title: "Audit the unrestricted fare planner",
                SpecRef: "ExaLearn · Year 10 Computing · Project rule",
                ConceptSummary: "With positive fares, the unsettled stop with the lowest current cost can be settled next. Relax its outgoing connections by replacing a recorded cost only when a cheaper route is found. A settled stop need not be expanded again. With positive fares, settle the cheapest reached, unsettled stop and relax its outgoing services. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 269" class="diagram-svg" role="img" aria-label="Journey planner test table. With positive fares, settle the cheapest reached, unsettled stop and relax its outgoing services.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="66" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">4 ↵ P T 20 ↵ P Q 2</text>
                    <text x="14" y="98" fill="#182845" font-size="13">↵ Q R 3 ↵ R T 4 ↵</text>
                    <text x="14" y="115" fill="#182845" font-size="13">P T</text>
                    <text x="178" y="81" fill="#182845" font-size="13">9</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">0 ↵ P P</text>
                    <text x="178" y="149" fill="#182845" font-size="13">0</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2 ↵ P Q 2 ↵ Q P 1</text>
                    <text x="14" y="200" fill="#182845" font-size="13">↵ P Z</text>
                    <text x="178" y="183" fill="#182845" font-size="13">-1</text>
                    <rect x="4" y="215" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">4 ↵ A B 9 ↵ A C 2</text>
                    <text x="14" y="251" fill="#182845" font-size="13">↵ C B 1 ↵ B D 2 ↵</text>
                    <text x="14" y="268" fill="#182845" font-size="13">A D</text>
                    <text x="178" y="234" fill="#182845" font-size="13">5</text>
                    </svg>
                    """,
                DiagramCaption: "Journey planner test table. With positive fares, settle the cheapest reached, unsettled stop and relax its outgoing services.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "With positive fares, settle the cheapest reached, unsettled stop and relax its outgoing services.",
                KeyRuleNote: "Read a count and directed origin destination positive-cost lines, then start and target. Allow any number of legs. Print the cheapest total, -1 if unreachable, or 0 when start equals target. At most 25 stops.",
                ExamplePrompt: "Trace a network where the cheapest fare uses three legs and where a more expensive route reaches the target early. Keep a tentative-cost table and circle each settled stop. Use it to explain why the first route discovered is not necessarily optimal.",
                Steps:
                [
                    new("Needs three cheap legs to beat a direct fare", "4 ↵ P T 20 ↵ P Q 2 ↵ Q R 3 ↵ R T 4 ↵ P T gives 9. The three-leg route totals nine and improves the initial direct estimate of twenty."),
                    new("Starts at the target without using a service", "0 ↵ P P gives 0. The empty journey costs zero before any connection is traversed."),
                    new("Has a cycle but no way to the target", "2 ↵ P Q 2 ↵ Q P 1 ↵ P Z gives -1. The reachable cycle cannot create a path to the disconnected stop Z."),
                    new("Revises the fare of an intermediate stop", "4 ↵ A B 9 ↵ A C 2 ↵ C B 1 ↵ B D 2 ↵ A D gives 5. The cost to B falls from nine to three before the final two-unit leg.")
                ],
                CommonPitfall: "Stopping as soon as a target is first discovered can miss a cheaper path that has not been expanded yet.",
                Questions:
                [
                    new("What should the program print for this input? 4 ↵ A D 14 ↵ A B 1 ↵ B C 2 ↵ C D 3 ↵ A D",
                        ["0", "-1", "6", "9"], 2,
                        "The three-leg route totals six and improves the direct estimate."),
                    new("What should the program print for this input? 2 ↵ A B 4 ↵ B A 1 ↵ B D",
                        ["5", "-1", "9", "0"], 1,
                        "The directed cycle reaches only A and B, not the requested D."),
                    new("What should the program print for this input? 1 ↵ Q P 8 ↵ Q Q",
                        ["0", "9", "-1", "5"], 0,
                        "Starting at the target already achieves the zero-leg journey."),
                    new("What should the program print for this input? 4 ↵ S X 2 ↵ X T 5 ↵ S Y 3 ↵ Y T 2 ↵ S T",
                        ["9", "0", "-1", "5"], 3,
                        "The route via Y costs five, beating the route via X at seven."),
                    new("Which tentative value belongs at the start stop initially?",
                        ["−1", "The highest fare", "0", "The cost of its first outgoing service"], 2,
                        "No service has been used at the starting stop."),
                    new("Which of the four test inputs needs three cheap legs to beat a direct fare?",
                        ["4 ↵ A B 9 ↵ A C 2 ↵ C B 1 ↵ B D 2 ↵ A D", "4 ↵ P T 20 ↵ P Q 2 ↵ Q R 3 ↵ R T 4 ↵ P T", "0 ↵ P P", "2 ↵ P Q 2 ↵ Q P 1 ↵ P Z"], 1,
                        "The three-leg route totals nine and improves the initial direct estimate of twenty."),
                    new("Which of the four test inputs starts at the target without using a service?",
                        ["4 ↵ P T 20 ↵ P Q 2 ↵ Q R 3 ↵ R T 4 ↵ P T", "0 ↵ P P", "2 ↵ P Q 2 ↵ Q P 1 ↵ P Z", "4 ↵ A B 9 ↵ A C 2 ↵ C B 1 ↵ B D 2 ↵ A D"], 1,
                        "The empty journey costs zero before any connection is traversed."),
                    new("Which of the four test inputs has a cycle but no way to the target?",
                        ["0 ↵ P P", "2 ↵ P Q 2 ↵ Q P 1 ↵ P Z", "4 ↵ A B 9 ↵ A C 2 ↵ C B 1 ↵ B D 2 ↵ A D", "4 ↵ P T 20 ↵ P Q 2 ↵ Q R 3 ↵ R T 4 ↵ P T"], 1,
                        "The reachable cycle cannot create a path to the disconnected stop Z."),
                    new("Which of the four test inputs revises the fare of an intermediate stop?",
                        ["2 ↵ P Q 2 ↵ Q P 1 ↵ P Z", "4 ↵ A B 9 ↵ A C 2 ↵ C B 1 ↵ B D 2 ↵ A D", "4 ↵ P T 20 ↵ P Q 2 ↵ Q R 3 ↵ R T 4 ↵ P T", "0 ↵ P P"], 1,
                        "The cost to B falls from nine to three before the final two-unit leg."),
                    new("Why is a reachable positive-cost cycle unnecessary in a cheapest route?",
                        ["Directed edges cannot form cycles.", "Removing the cycle returns to the same stop at a lower cost.", "All cycles disconnect the graph.", "Every cycle changes the destination."], 1,
                        "Traversing a positive-cost cycle increases cost without advancing the route.")
                ])
        ]);
}
