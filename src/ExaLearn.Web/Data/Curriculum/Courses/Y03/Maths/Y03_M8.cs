namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_M8
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 3, Code: "Y3-M8",
        Title: "Equal groups in a market", DisplayOrder: 8,
        Lessons:
        [
            new LessonSpec(
                Code: "8.1",
                Title: "Draw an array to find a total",
                SpecRef: "ExaLearn · Year 3 Maths · Equal rows",
                ConceptSummary: "A stallholder sets apples out in tidy rows. Every row has the same number of apples. You can count the first row and the rows down the side rather than counting each apple separately. Turning the tray changes which side you call a row. Keep the unit apples when describing the product. Each of the 3 rows holds 4 apples. Multiplying gives 12 apples.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Each of the 3 rows holds 4 apples. Multiplying gives 12 apples.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">total = rows × apples per row</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Each of the 3 rows holds 4 apples.</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Multiplying gives 12 apples.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">12</text>
                    </svg>
                    """,
                DiagramCaption: "Each of the 3 rows holds 4 apples. Multiplying gives 12 apples.",
                KeyRuleLabel: "Equal rows",
                KeyRuleFormula: "total = rows × apples per row",
                KeyRuleNote: "Keep the unit apples when describing the product.",
                ExamplePrompt: "A tray has 3 rows of 4 apples. How many apples are on it?",
                Steps:
                [
                    new("Identify the quantities", "A tray has 3 rows of 4 apples. How many apples are on it?"),
                    new("Choose a rule", "total = rows × apples per row. Keep the unit apples when describing the product."),
                    new("Calculate and interpret", "Each of the 3 rows holds 4 apples. Multiplying gives 12 apples.")
                ],
                CommonPitfall: "Adding the two side counts gives neither the number of apples nor the number of equal groups.",
                Questions:
                [
                    new("What must be the same in each row to multiply directly?",
                        ["Number of apples", "Colour of tray", "Length of apple stalk", "Price of tray"], 0,
                        "A single row count can stand for every row only when those counts agree."),
                    new("A tray has 5 rows of 6 apples. How many apples are on it?",
                        ["5", "6", "31", "30"], 3,
                        "Each of the 5 rows holds 6 apples. Multiplying gives 30 apples."),
                    new("A tray has 2 rows of 7 apples. How many apples are on it?",
                        ["2", "7", "14", "9"], 2,
                        "Each of the 2 rows holds 7 apples. Multiplying gives 14 apples."),
                    new("What happens to the total when you turn the tray through a quarter turn?",
                        ["It grows by one", "It stays the same", "It halves", "It doubles"], 1,
                        "Turning a tray moves the same apples into a new orientation."),
                    new("There are 4 rows of 3 apples. How many apples would one extra full row add?",
                        ["3", "4", "5", "2"], 0,
                        "One extra row holds exactly 3 apples, regardless of the original 4 rows."),
                    new("A tray has 8 rows of 3 apples. How many apples are on it?",
                        ["8", "3", "25", "24"], 3,
                        "Each of the 8 rows holds 3 apples. Multiplying gives 24 apples."),
                    new("Three rows hold 2, 4 and 6 apples. Which method definitely works?",
                        ["Multiply 3 by 6", "Add 3 + 6", "Add 2 + 4 + 6", "Multiply 3 by 2"], 2,
                        "These rows have different sizes, so add their individual counts."),
                    new("There are 7 rows of 5 apples. How many apples would one extra full row add?",
                        ["35", "5", "2", "12"], 1,
                        "One extra row holds exactly 5 apples, regardless of the original 7 rows."),
                    new("A tray has 4 rows of 9 apples. How many apples are on it?",
                        ["36", "13", "4", "9"], 0,
                        "Each of the 4 rows holds 9 apples. Multiplying gives 36 apples."),
                    new("There are 9 rows of 2 apples. How many apples would one extra full row add?",
                        ["9", "3", "4", "2"], 3,
                        "One extra row holds exactly 2 apples, regardless of the original 9 rows.")
                ]),
            new LessonSpec(
                Code: "8.2",
                Title: "Give change at a stall",
                SpecRef: "ExaLearn · Year 3 Maths · Change",
                ConceptSummary: "Count change by finding the gap between the price and the money handed over. Working in pence keeps both amounts in the same unit. A good till check is to add the change back to the price and see if it matches the payment. Convert pounds into pence before subtracting. Subtract the price of 32p from the payment of 50p to get 18p.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="Subtract the price of 32p from the payment of 50p to get 18p.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">change = payment − price</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Subtract the price of 32p from the</text>
                    <text x="178" y="132" fill="#182845" font-size="13">payment of 50p to get 18p.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">18</text>
                    </svg>
                    """,
                DiagramCaption: "Subtract the price of 32p from the payment of 50p to get 18p.",
                KeyRuleLabel: "Change",
                KeyRuleFormula: "change = payment − price",
                KeyRuleNote: "Convert pounds into pence before subtracting.",
                ExamplePrompt: "A shopper pays 50p for an item costing 32p. How many pence change?",
                Steps:
                [
                    new("Identify the quantities", "A shopper pays 50p for an item costing 32p. How many pence change?"),
                    new("Choose a rule", "change = payment − price. Convert pounds into pence before subtracting."),
                    new("Calculate and interpret", "Subtract the price of 32p from the payment of 50p to get 18p.")
                ],
                CommonPitfall: "Subtracting the payment from the price reverses the gap.",
                Questions:
                [
                    new("How many pence are in £1?",
                        ["10", "50", "1", "100"], 3,
                        "One hundred pennies have the same value as one pound."),
                    new("A shopper pays 100p for an item costing 68p. How many pence change?",
                        ["6800", "100", "32", "168"], 2,
                        "Subtract the price of 68p from the payment of 100p to get 32p."),
                    new("A shopper pays 50p for an item costing 50p. How many pence change?",
                        ["50", "0", "100", "2500"], 1,
                        "Subtract the price of 50p from the payment of 50p to get 0p."),
                    new("How can you check the change?",
                        ["Add it back to the price", "Double the price", "Count the coins only", "Subtract the price again"], 0,
                        "Price and change together must equal the payment."),
                    new("An item costs 4p and the change is 3p. How many pence did the shopper hand over?",
                        ["4", "3", "8", "7"], 3,
                        "Putting the 3p change back with the 4p price makes the payment of 7p."),
                    new("A shopper pays 20p for an item costing 7p. How many pence change?",
                        ["7", "14", "13", "20"], 2,
                        "Subtract the price of 7p from the payment of 20p to get 13p."),
                    new("Two coins give 10p change. What matters?",
                        ["Their sizes", "Their combined value", "Their combined weight", "Their colours"], 1,
                        "Different combinations of denominations can give the same total."),
                    new("An item costs 7p and the change is 5p. How many pence did the shopper hand over?",
                        ["12", "2", "35", "7"], 0,
                        "Putting the 5p change back with the 7p price makes the payment of 12p."),
                    new("A shopper pays 100p for an item costing 9p. How many pence change?",
                        ["109", "900", "100", "91"], 3,
                        "Subtract the price of 9p from the payment of 100p to get 91p."),
                    new("An item costs 9p and the change is 2p. How many pence did the shopper hand over?",
                        ["2", "12", "11", "9"], 2,
                        "Putting the 2p change back with the 9p price makes the payment of 11p.")
                ])
        ]);
}
