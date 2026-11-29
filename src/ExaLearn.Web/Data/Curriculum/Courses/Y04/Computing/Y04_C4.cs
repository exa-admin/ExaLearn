namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_C4
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 4, Code: "Y4-C4",
        Title: "Fairground till workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Model the price of a basket",
                SpecRef: "ExaLearn · Year 4 Computing · Project rule",
                ConceptSummary: "Different ticket types can have different prices. Work out each line cost then add them. Keeping all amounts in tokens avoids mixing money units in a calculation. Cost in tokens = 3 × rides + 2 × games. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Fairground till test table. Cost in tokens = 3 × rides + 2 × games.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">4 ↵ 0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">12</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">0 ↵ 3</text>
                    <text x="178" y="115" fill="#182845" font-size="13">6</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">1 ↵ 1</text>
                    <text x="178" y="149" fill="#182845" font-size="13">5</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">0 ↵ 0</text>
                    <text x="178" y="183" fill="#182845" font-size="13">0</text>
                    </svg>
                    """,
                DiagramCaption: "Fairground till test table. Cost in tokens = 3 × rides + 2 × games.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Cost in tokens = 3 × rides + 2 × games.",
                KeyRuleNote: "Read counts of ride and game tickets on two lines. A ride costs 3 tokens and a game costs 2. Print the total as one integer.",
                ExamplePrompt: "Make a price table with one row for rides and one for games. Use counters to represent each ticket and work out each line cost before adding. Compare your model with the till for an empty basket as well as mixed baskets.",
                Steps:
                [
                    new("Contains only ride tickets", "4 ↵ 0 gives 12. Four rides cost three tokens each and no games are added."),
                    new("Contains only game tickets", "0 ↵ 3 gives 6. Three games at two tokens give six tokens."),
                    new("Contains one of each ticket", "1 ↵ 1 gives 5. One ride adds three and one game adds two tokens."),
                    new("Contains no tickets", "0 ↵ 0 gives 0. Both line costs are zero for the empty basket.")
                ],
                CommonPitfall: "Adding the counts before multiplying treats two differently priced ticket types as the same.",
                Questions:
                [
                    new("What should the program print for this input? 3 ↵ 2",
                        ["12", "6", "5", "13"], 3,
                        "Three rides cost nine and two games cost four, giving thirteen tokens."),
                    new("What should the program print for this input? 1 ↵ 4",
                        ["6", "5", "11", "12"], 2,
                        "Add three tokens for the ride to eight tokens for the games."),
                    new("What should the program print for this input? 0 ↵ 6",
                        ["0", "12", "6", "5"], 1,
                        "All six tickets are games at two tokens each in this basic till."),
                    new("What should the program print for this input? 5 ↵ 0",
                        ["15", "12", "6", "5"], 0,
                        "At this stage the basic basket charges three tokens for every ride."),
                    new("Which edit tests just the ride price?",
                        ["Add a ride and remove a game.", "Double both counts.", "Change both ticket prices.", "Add one ride and leave games unchanged."], 3,
                        "Changing only ride quantity should add exactly three tokens."),
                    new("Which of the four test inputs contains only ride tickets?",
                        ["1 ↵ 1", "0 ↵ 0", "4 ↵ 0", "0 ↵ 3"], 2,
                        "Four rides cost three tokens each and no games are added."),
                    new("Which of the four test inputs contains only game tickets?",
                        ["0 ↵ 0", "4 ↵ 0", "0 ↵ 3", "1 ↵ 1"], 2,
                        "Three games at two tokens give six tokens."),
                    new("Which of the four test inputs contains one of each ticket?",
                        ["4 ↵ 0", "0 ↵ 3", "1 ↵ 1", "0 ↵ 0"], 2,
                        "One ride adds three and one game adds two tokens."),
                    new("Which of the four test inputs contains no tickets?",
                        ["0 ↵ 3", "1 ↵ 1", "0 ↵ 0", "4 ↵ 0"], 2,
                        "Both line costs are zero for the empty basket."),
                    new("A till adds five tokens when one game is added. What should you inspect?",
                        ["The number of output lines", "The order of the two coins", "The multiplier used for games", "The spelling of the customer’s name"], 2,
                        "A single game should add two tokens to the total.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Draw the discount decision",
                SpecRef: "ExaLearn · Year 4 Computing · Project rule",
                ConceptSummary: "An offer can depend on quantity rather than price. Read the rule carefully at its boundary. Here a single reward applies once to a qualifying basket, however many tickets are bought. When combined ticket count is at least five, subtract two tokens once. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Fairground till test table. When combined ticket count is at least five, subtract two tokens once.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">4 ↵ 0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">12</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">0 ↵ 5</text>
                    <text x="178" y="115" fill="#182845" font-size="13">8</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">2 ↵ 4</text>
                    <text x="178" y="149" fill="#182845" font-size="13">12</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">10 ↵ 0</text>
                    <text x="178" y="183" fill="#182845" font-size="13">28</text>
                    </svg>
                    """,
                DiagramCaption: "Fairground till test table. When combined ticket count is at least five, subtract two tokens once.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "When combined ticket count is at least five, subtract two tokens once.",
                KeyRuleNote: "Read ride and game counts. Keep prices at 3 and 2 tokens. If there are at least 5 tickets in total, subtract exactly 2 tokens once. Print the final price.",
                ExamplePrompt: "Make a two-column table showing ticket count and whether an offer applies. Fill it for four, five and six tickets. For one mixed basket calculate the usual cost and the discounted cost, then test the till against your table.",
                Steps:
                [
                    new("Is one ride below the offer threshold", "4 ↵ 0 gives 12. Four rides reach only four tickets so the normal twelve-token cost applies."),
                    new("Reaches the threshold with games alone", "0 ↵ 5 gives 8. Five games cost ten tokens before the single two-token discount."),
                    new("Mixes rides and games above the threshold", "2 ↵ 4 gives 12. Two rides and four games cost fourteen tokens before the discount."),
                    new("Contains enough tickets for two groups of five", "10 ↵ 0 gives 28. Ten rides cost thirty tokens but the single basket still receives only two tokens off.")
                ],
                CommonPitfall: "Applying the discount per ticket or per group of five changes the offer.",
                Questions:
                [
                    new("What should the program print for this input? 4 ↵ 1",
                        ["28", "10", "12", "8"], 2,
                        "The usual fourteen tokens are reduced by two at five tickets."),
                    new("What should the program print for this input? 1 ↵ 3",
                        ["28", "9", "12", "8"], 1,
                        "Four tickets fall below the offer, so three plus six stays nine."),
                    new("What should the program print for this input? 6 ↵ 0",
                        ["16", "12", "8", "28"], 0,
                        "Six rides cost eighteen before the single two-token offer."),
                    new("What should the program print for this input? 1 ↵ 9",
                        ["12", "8", "28", "19"], 3,
                        "Ten tickets still receive only one discount from the usual twenty-one."),
                    new("Which input should the decision diamond inspect?",
                        ["The ride price alone", "The cost minus change", "Rides plus games", "Tokens paid"], 2,
                        "The offer depends on ticket count rather than the amount paid."),
                    new("Which of the four test inputs is one ride below the offer threshold?",
                        ["10 ↵ 0", "4 ↵ 0", "0 ↵ 5", "2 ↵ 4"], 1,
                        "Four rides reach only four tickets so the normal twelve-token cost applies."),
                    new("Which of the four test inputs reaches the threshold with games alone?",
                        ["4 ↵ 0", "0 ↵ 5", "2 ↵ 4", "10 ↵ 0"], 1,
                        "Five games cost ten tokens before the single two-token discount."),
                    new("Which of the four test inputs mixes rides and games above the threshold?",
                        ["0 ↵ 5", "2 ↵ 4", "10 ↵ 0", "4 ↵ 0"], 1,
                        "Two rides and four games cost fourteen tokens before the discount."),
                    new("Which of the four test inputs contains enough tickets for two groups of five?",
                        ["2 ↵ 4", "10 ↵ 0", "4 ↵ 0", "0 ↵ 5"], 1,
                        "Ten rides cost thirty tokens but the single basket still receives only two tokens off."),
                    new("Which pair isolates the exact boundary for game-only baskets?",
                        ["1 game and 3 games", "4 games and 5 games", "0 games and 2 games", "6 games and 8 games"], 1,
                        "Consecutive values on each side of the threshold reveal an off-by-one error.")
                ]),
            new LessonSpec(
                Code: "4.3",
                Title: "Design the receipt decisions",
                SpecRef: "ExaLearn · Year 4 Computing · Project rule",
                ConceptSummary: "The same subtraction can represent change or a shortage, depending on which value is larger. Compare the payment with the discounted price. An exact payment is a success with zero change. Compare payment with the discounted total. An exact payment gives Change 0. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Fairground till test table. Compare payment with the discounted total. An exact payment gives Change 0.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">1 ↵ 0 ↵ 3</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Change 0</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">0 ↵ 2 ↵ 7</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Change 3</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">1 ↵ 1 ↵ 2</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Short 3</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">0 ↵ 5 ↵ 8</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Change 0</text>
                    </svg>
                    """,
                DiagramCaption: "Fairground till test table. Compare payment with the discounted total. An exact payment gives Change 0.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Compare payment with the discounted total. An exact payment gives Change 0.",
                KeyRuleNote: "Read ride count, game count and tokens paid. Rides cost 3, games 2. Subtract 2 once for at least 5 tickets. Print Change N if paid in full or Short N if more is needed.",
                ExamplePrompt: "Draw two paths after the amount due has been found. One path prints change and one prints the missing amount. Place an exact payment on one path and explain your choice by predicting the receipt text.",
                Steps:
                [
                    new("Pays exactly for one ride", "1 ↵ 0 ↵ 3 gives Change 0. Three tokens meet the full three-token price of one ride."),
                    new("Overpays for two games", "0 ↵ 2 ↵ 7 gives Change 3. The customer gives seven tokens for a basket costing four."),
                    new("Underpays for one ride and one game", "1 ↵ 1 ↵ 2 gives Short 3. The five-token basket is three tokens above the payment."),
                    new("Pays the discounted price for five games", "0 ↵ 5 ↵ 8 gives Change 0. Five games cost eight after the discount, matching the payment.")
                ],
                CommonPitfall: "Comparing payment with the original price can report a shortage on a fully paid discounted basket.",
                Questions:
                [
                    new("What should the program print for this input? 1 ↵ 2 ↵ 10",
                        ["Change 2", "Change 3", "Change 0", "Short 3"], 1,
                        "The three-ticket basket costs seven, leaving three tokens change."),
                    new("What should the program print for this input? 4 ↵ 1 ↵ 10",
                        ["Short 2", "Change 0", "Change 3", "Short 3"], 0,
                        "The five-ticket discounted price is twelve and the customer paid ten."),
                    new("What should the program print for this input? 2 ↵ 0 ↵ 6",
                        ["Change 3", "Short 3", "Change 2", "Change 0"], 3,
                        "The two rides cost exactly the six tokens paid."),
                    new("What should the program print for this input? 0 ↵ 0 ↵ 4",
                        ["Change 3", "Short 3", "Change 4", "Change 0"], 2,
                        "With nothing due, the entire four-token payment is returned."),
                    new("When should the program subtract payment from the bill?",
                        ["Before pricing the tickets", "When payment is short", "When the bill is already paid in full", "For every basket"], 1,
                        "The amount still owed is the positive difference between the bill and a smaller payment."),
                    new("Which of the four test inputs pays exactly for one ride?",
                        ["1 ↵ 0 ↵ 3", "0 ↵ 2 ↵ 7", "1 ↵ 1 ↵ 2", "0 ↵ 5 ↵ 8"], 0,
                        "Three tokens meet the full three-token price of one ride."),
                    new("Which of the four test inputs overpays for two games?",
                        ["0 ↵ 2 ↵ 7", "1 ↵ 1 ↵ 2", "0 ↵ 5 ↵ 8", "1 ↵ 0 ↵ 3"], 0,
                        "The customer gives seven tokens for a basket costing four."),
                    new("Which of the four test inputs underpays for one ride and one game?",
                        ["1 ↵ 1 ↵ 2", "0 ↵ 5 ↵ 8", "1 ↵ 0 ↵ 3", "0 ↵ 2 ↵ 7"], 0,
                        "The five-token basket is three tokens above the payment."),
                    new("Which of the four test inputs pays the discounted price for five games?",
                        ["0 ↵ 5 ↵ 8", "1 ↵ 0 ↵ 3", "0 ↵ 2 ↵ 7", "1 ↵ 1 ↵ 2"], 0,
                        "Five games cost eight after the discount, matching the payment."),
                    new("Which line belongs on a receipt for 11 tokens due and 15 paid?",
                        ["Change 4", "Short 4", "Change 26", "Short 15"], 0,
                        "Subtracting the price from the payment gives four tokens of change.")
                ]),
            new LessonSpec(
                Code: "4.4",
                Title: "Audit a whole day of sales",
                SpecRef: "ExaLearn · Year 4 Computing · Project rule",
                ConceptSummary: "A running total can track several separate baskets. Recalculate the offer for each customer before adding their price. Reset the basket variables each time, while keeping the daily total outside the loop. Apply offers to individual baskets, then add their final prices. Trace a case on paper before comparing it with the predicted output. In the test table, ↵ starts a new line and ⟨empty⟩ represents a blank line.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Fairground till test table. Apply offers to individual baskets, then add their final prices.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Input lines</text>
                    <text x="178" y="47" fill="white" font-size="13">Expected output</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">0</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Total 0</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">1 ↵ 5 ↵ 0</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Total 13</text>
                    <rect x="4" y="130" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">2 ↵ 0 ↵ 3 ↵ 0 ↵ 2</text>
                    <text x="178" y="149" fill="#182845" font-size="13">Total 10</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">2 ↵ 0 ↵ 5 ↵ 5 ↵ 0</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Total 21</text>
                    </svg>
                    """,
                DiagramCaption: "Fairground till test table. Apply offers to individual baskets, then add their final prices.",
                KeyRuleLabel: "Project rule",
                KeyRuleFormula: "Apply offers to individual baskets, then add their final prices.",
                KeyRuleNote: "Read a basket count. For each basket read ride count and game count on separate lines. Price each basket at 3 per ride and 2 per game, less 2 once if it has at least 5 tickets. Print Total N for the day.",
                ExamplePrompt: "Draw a ledger with a line for each basket and a running day total. Include two small baskets that would qualify for a discount if combined. Use the ledger to check that each basket is priced by itself before its value reaches the daily total.",
                Steps:
                [
                    new("Contains a day without customers", "0 gives Total 0. The running total starts at zero and receives no basket values."),
                    new("Has one qualifying ride-only basket", "1 ↵ 5 ↵ 0 gives Total 13. Five rides cost fifteen tokens before their two-token discount."),
                    new("Has two separate small game-only baskets", "2 ↵ 0 ↵ 3 ↵ 0 ↵ 2 gives Total 10. Three games and two games are separate baskets so neither earns the offer."),
                    new("Has two qualifying baskets", "2 ↵ 0 ↵ 5 ↵ 5 ↵ 0 gives Total 21. The game basket costs eight and the ride basket costs thirteen after their individual offers.")
                ],
                CommonPitfall: "Combining ticket counts for the whole day can wrongly give a discount to separate customers.",
                Questions:
                [
                    new("What should the program print for this input? 1 ↵ 1 ↵ 3",
                        ["Total 9", "Total 0", "Total 13", "Total 10"], 0,
                        "The four-ticket basket costs three plus six with no offer."),
                    new("What should the program print for this input? 2 ↵ 3 ↵ 2 ↵ 0 ↵ 2",
                        ["Total 0", "Total 13", "Total 10", "Total 15"], 3,
                        "The first basket costs eleven after the offer; the second adds four."),
                    new("What should the program print for this input? 3 ↵ 1 ↵ 0 ↵ 0 ↵ 1 ↵ 0 ↵ 0",
                        ["Total 13", "Total 10", "Total 5", "Total 0"], 2,
                        "The ride adds three, the game adds two and the empty basket adds zero."),
                    new("What should the program print for this input? 2 ↵ 5 ↵ 1 ↵ 1 ↵ 4",
                        ["Total 10", "Total 24", "Total 0", "Total 13"], 1,
                        "The basket prices after their individual discounts are fifteen and nine."),
                    new("Which variable should be initialised just once for the day?",
                        ["Daily revenue", "Rides in the current basket", "Games in the current basket", "Discount on the current basket"], 0,
                        "Daily revenue must carry across the full list of customers."),
                    new("Which of the four test inputs contains a day without customers?",
                        ["1 ↵ 5 ↵ 0", "2 ↵ 0 ↵ 3 ↵ 0 ↵ 2", "2 ↵ 0 ↵ 5 ↵ 5 ↵ 0", "0"], 3,
                        "The running total starts at zero and receives no basket values."),
                    new("Which of the four test inputs has one qualifying ride-only basket?",
                        ["2 ↵ 0 ↵ 3 ↵ 0 ↵ 2", "2 ↵ 0 ↵ 5 ↵ 5 ↵ 0", "0", "1 ↵ 5 ↵ 0"], 3,
                        "Five rides cost fifteen tokens before their two-token discount."),
                    new("Which of the four test inputs has two separate small game-only baskets?",
                        ["2 ↵ 0 ↵ 5 ↵ 5 ↵ 0", "0", "1 ↵ 5 ↵ 0", "2 ↵ 0 ↵ 3 ↵ 0 ↵ 2"], 3,
                        "Three games and two games are separate baskets so neither earns the offer."),
                    new("Which of the four test inputs has two qualifying baskets?",
                        ["0", "1 ↵ 5 ↵ 0", "2 ↵ 0 ↵ 3 ↵ 0 ↵ 2", "2 ↵ 0 ↵ 5 ↵ 5 ↵ 0"], 3,
                        "The game basket costs eight and the ride basket costs thirteen after their individual offers."),
                    new("Why include two baskets in an acceptance test?",
                        ["To require every basket to qualify.", "To eliminate the need to count games.", "To make the input shorter.", "To expose totals accidentally reset between customers."], 3,
                        "A single-basket test cannot show that earlier revenue was lost.")
                ])
        ]);
}
