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
                ConceptSummary: "A market stallholder arranges apples in neat rows on a wooden tray so every row holds the exact same number. This tidy grid is called an array. Instead of counting every single apple one by one, count how many rows go down the side and how many apples sit across one row, then multiply the two numbers. Turning the tray sideways swaps the rows and columns, yet the total number of apples stays exactly the same!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Wooden market tray showing 3 equal rows of 4 red apples making 12 apples in total">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="31" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">3 rows × 4 apples in each row = 12 apples</text>
                    <rect x="96" y="56" width="234" height="142" rx="12" fill="#FEF3C7" stroke="#D97706" stroke-width="2.5"/>
                    <line x1="112" y1="48" x2="314" y2="48" stroke="#2563EB" stroke-width="2"/>
                    <text x="213" y="44" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="700">4 apples across each row</text>
                    <line x1="84" y1="68" x2="84" y2="186" stroke="#059669" stroke-width="2"/>
                    <text x="44" y="122" text-anchor="middle" fill="#047857" font-size="11.5" font-weight="700">3 rows</text>
                    <text x="44" y="137" text-anchor="middle" fill="#047857" font-size="11.5" font-weight="700">down</text>
                    <g fill="#EF4444" stroke="#991B1B" stroke-width="1.5">
                      <circle cx="132" cy="84" r="14"/><circle cx="186" cy="84" r="14"/><circle cx="240" cy="84" r="14"/><circle cx="294" cy="84" r="14"/>
                      <circle cx="132" cy="127" r="14"/><circle cx="186" cy="127" r="14"/><circle cx="240" cy="127" r="14"/><circle cx="294" cy="127" r="14"/>
                      <circle cx="132" cy="170" r="14"/><circle cx="186" cy="170" r="14"/><circle cx="240" cy="170" r="14"/><circle cx="294" cy="170" r="14"/>
                    </g>
                    <g fill="#16A34A">
                      <ellipse cx="137" cy="69" rx="5" ry="2.5"/><ellipse cx="191" cy="69" rx="5" ry="2.5"/><ellipse cx="245" cy="69" rx="5" ry="2.5"/><ellipse cx="299" cy="69" rx="5" ry="2.5"/>
                      <ellipse cx="137" cy="112" rx="5" ry="2.5"/><ellipse cx="191" cy="112" rx="5" ry="2.5"/><ellipse cx="245" cy="112" rx="5" ry="2.5"/><ellipse cx="299" cy="112" rx="5" ry="2.5"/>
                      <ellipse cx="137" cy="155" rx="5" ry="2.5"/><ellipse cx="191" cy="155" rx="5" ry="2.5"/><ellipse cx="245" cy="155" rx="5" ry="2.5"/><ellipse cx="299" cy="155" rx="5" ry="2.5"/>
                    </g>
                    <rect x="352" y="58" width="164" height="138" rx="10" fill="#EFF6FF" stroke="#93C5FD" stroke-width="1.5"/>
                    <text x="434" y="82" text-anchor="middle" fill="#1E3A8A" font-size="12.5" font-weight="700">Count by rows</text>
                    <text x="434" y="106" text-anchor="middle" fill="#334155" font-size="12">Row 1: 4 apples</text>
                    <text x="434" y="126" text-anchor="middle" fill="#334155" font-size="12">Row 2: 8 apples</text>
                    <text x="434" y="146" text-anchor="middle" fill="#334155" font-size="12">Row 3: 12 apples</text>
                    <text x="434" y="176" text-anchor="middle" fill="#047857" font-size="14" font-weight="800">3 × 4 = 12</text>
                    </svg>
                    """,
                DiagramCaption: "A 3-by-4 array of apples shows 3 equal rows of 4, giving 4 + 4 + 4 = 12 apples.",
                KeyRuleLabel: "Array multiplication rule",
                KeyRuleFormula: "total = number of equal rows × items in each row",
                KeyRuleNote: "Every row must hold the exact same number of objects before you multiply.",
                ExamplePrompt: "A fruit tray has 3 equal rows with 4 apples in each row. How many apples are on the tray altogether?",
                Steps:
                [
                    new("Check the rows are equal", "Look across each row of the tray: Row 1 has 4 apples, Row 2 has 4 apples, and Row 3 has 4 apples."),
                    new("Write the multiplication", "Because there are 3 equal rows of 4 apples, write 3 × 4 (or count in fours: 4, 8, 12)."),
                    new("State the total with units", "3 × 4 = 12, so there are 12 apples on the tray altogether.")
                ],
                CommonPitfall: "Adding the sides (3 + 4 = 7) only counts one row and one column instead of all the apples inside the tray.",
                Questions:
                [
                    new("What must be true about every row in an array before you multiply rows × items per row?",
                        ["Every row has the exact same number of items", "All items are the same colour", "The tray must be a square", "Every row has a different number of items"], 0,
                        "Multiplication works as repeated addition only when every single row holds the same number of items."),
                    new("A stallholder puts out 5 equal rows of 6 apples. How many apples are on the tray?",
                        ["11 apples", "25 apples", "30 apples", "36 apples"], 2,
                        "Five equal rows of 6 apples make 5 × 6 = 30 apples (counting in sixes: 6, 12, 18, 24, 30)."),
                    new("A small basket holds 2 rows of 7 pears. How many pears are there altogether?",
                        ["9 pears", "14 pears", "12 pears", "16 pears"], 1,
                        "Two equal rows of 7 pears equal 2 × 7 = 14 pears."),
                    new("You turn a tray of 3 rows of 4 apples a quarter turn so it now shows 4 rows of 3 apples. What happens to the total?",
                        ["It grows to 16 apples", "It shrinks to 9 apples", "It stays 12 apples", "It doubles to 24 apples"], 2,
                        "Turning the tray rearranges the same apples without adding or removing any, so 3 × 4 and 4 × 3 both equal 12."),
                    new("A crate already holds 4 rows of 3 oranges. How many extra oranges are needed to add one more full row?",
                        ["3 oranges", "4 oranges", "7 oranges", "12 oranges"], 0,
                        "Each full row in this array holds 3 oranges, so adding one more full row adds 3 oranges."),
                    new("Eight equal rows each contain 3 plums. How many plums are there in total?",
                        ["11 plums", "21 plums", "27 plums", "24 plums"], 3,
                        "Multiply the 8 rows by 3 plums per row: 8 × 3 = 24 plums."),
                    new("Three rows hold 2, 4, and 6 lemons. Which calculation finds the exact total?",
                        ["Multiply 3 × 6", "Add 2 + 4 + 6", "Multiply 3 × 2", "Add 3 + 6"], 1,
                        "Because the rows are unequal (2, 4, and 6), you cannot multiply directly — add the three row counts: 2 + 4 + 6 = 12."),
                    new("There are 7 rows of 5 peaches on a table. If the stallholder adds one extra full row, how many peaches are added?",
                        ["7 peaches", "12 peaches", "5 peaches", "35 peaches"], 2,
                        "Every full row holds 5 peaches, so one extra full row adds 5 more peaches."),
                    new("A baker lays out 4 rows of 9 buns on a cooling rack. How many buns are on the rack?",
                        ["36 buns", "13 buns", "32 buns", "40 buns"], 0,
                        "Four rows of 9 buns make 4 × 9 = 36 buns."),
                    new("A box has 20 strawberries arranged in 4 equal rows. How many strawberries are in each row?",
                        ["4 strawberries", "6 strawberries", "16 strawberries", "5 strawberries"], 3,
                        "Share 20 strawberries equally into 4 rows: 20 ÷ 4 = 5 strawberries in each row (check: 4 × 5 = 20).")
                ]),
            new LessonSpec(
                Code: "8.2",
                Title: "Give change at a stall",
                SpecRef: "ExaLearn · Year 3 Maths · Change",
                ConceptSummary: "When you buy something at a market stall and hand over more money than the price, the stallholder gives you change. Change is the gap between the price and the amount you paid. Always turn pounds into pence first (£1 = 100p) so both numbers use the same unit. You can find change either by subtracting (payment − price) or by counting up from the price to the payment, then check by adding price + change!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Counting up on a number line from 32p to 50p gives 8p plus 10p equals 18p change shown with UK coins">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Price: 32p · Paid: 50p · Count up to find the change!</text>
                    <line x1="65" y1="110" x2="475" y2="110" stroke="#334155" stroke-width="3" stroke-linecap="round"/>
                    <circle cx="85" cy="110" r="6" fill="#2563EB"/>
                    <circle cx="245" cy="110" r="6" fill="#7C3AED"/>
                    <circle cx="455" cy="110" r="6" fill="#059669"/>
                    <text x="85" y="132" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="700">32p</text>
                    <text x="85" y="147" text-anchor="middle" fill="#64748B" font-size="10.5">Price</text>
                    <text x="245" y="132" text-anchor="middle" fill="#6D28D9" font-size="13" font-weight="700">40p</text>
                    <text x="245" y="147" text-anchor="middle" fill="#64748B" font-size="10.5">Next ten</text>
                    <text x="455" y="132" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">50p</text>
                    <text x="455" y="147" text-anchor="middle" fill="#64748B" font-size="10.5">Paid</text>
                    <path d="M 88 103 Q 165 44 242 103" fill="none" stroke="#2563EB" stroke-width="2.5"/>
                    <text x="165" y="64" text-anchor="middle" fill="#1D4ED8" font-size="13" font-weight="800">+8p</text>
                    <path d="M 248 103 Q 351 40 452 103" fill="none" stroke="#059669" stroke-width="2.5"/>
                    <text x="351" y="62" text-anchor="middle" fill="#047857" font-size="13" font-weight="800">+10p</text>
                    <rect x="34" y="162" width="472" height="42" rx="9" fill="#ECFDF5" stroke="#6EE7B7" stroke-width="1.5"/>
                    <text x="155" y="188" text-anchor="middle" fill="#065F46" font-size="13" font-weight="800">Change: 8p + 10p = 18p</text>
                    <circle cx="308" cy="183" r="14" fill="#E2E8F0" stroke="#64748B" stroke-width="1.5"/>
                    <text x="308" y="187" text-anchor="middle" fill="#0F172A" font-size="10" font-weight="700">10p</text>
                    <circle cx="344" cy="183" r="12" fill="#E2E8F0" stroke="#64748B" stroke-width="1.5"/>
                    <text x="344" y="187" text-anchor="middle" fill="#0F172A" font-size="9.5" font-weight="700">5p</text>
                    <circle cx="377" cy="183" r="12" fill="#FED7AA" stroke="#B45309" stroke-width="1.5"/>
                    <text x="377" y="187" text-anchor="middle" fill="#78350F" font-size="9.5" font-weight="700">2p</text>
                    <circle cx="408" cy="183" r="10.5" fill="#FED7AA" stroke="#B45309" stroke-width="1.5"/>
                    <text x="408" y="187" text-anchor="middle" fill="#78350F" font-size="9" font-weight="700">1p</text>
                    <text x="462" y="187" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">32+18=50 ✓</text>
                    </svg>
                    """,
                DiagramCaption: "Counting up from 32p to 40p (+8p) and 40p to 50p (+10p) shows 18p change — easily made with 10p + 5p + 2p + 1p.",
                KeyRuleLabel: "Finding and checking change",
                KeyRuleFormula: "change = payment − price   (check: price + change = payment)",
                KeyRuleNote: "Always change £1 into 100p before subtracting pence, and add change back to the price to double-check.",
                ExamplePrompt: "A shopper buys a mango for 32p and pays with a 50p coin. How much change should they get?",
                Steps:
                [
                    new("Check the units match", "Both amounts are already in pence: price = 32p and payment = 50p."),
                    new("Count up to the next ten, then to 50p", "From 32p up to 40p is +8p. From 40p up to 50p is +10p. Together: 8p + 10p = 18p."),
                    new("Check by adding back", "Add the change to the price: 32p + 18p = 50p, which matches the coin handed over!")
                ],
                CommonPitfall: "Forgetting to change £1 into 100p, or subtracting the smaller number from the larger digit-by-digit without regrouping.",
                Questions:
                [
                    new("How many pence are equal to £1?",
                        ["10p", "50p", "100p", "200p"], 2,
                        "One pound (£1) is always equal to 100 pence (100p)."),
                    new("A melon slice costs 68p and a shopper pays with £1 (100p). How much change should they receive?",
                        ["22p", "32p", "42p", "38p"], 1,
                        "Count up from 68p to 70p (+2p), then from 70p to 100p (+30p): 2p + 30p = 32p change."),
                    new("A punnet of berries costs 50p and a shopper pays with a 50p coin. How much change do they get?",
                        ["0p", "50p", "10p", "100p"], 0,
                        "Because the payment equals the exact price (50p − 50p = 0p), no change is needed."),
                    new("What is the best till check to make sure you gave the right change?",
                        ["Double the price", "Count how many coins you used", "Subtract the price twice", "Add the change back to the price to see if it equals the payment"], 3,
                        "Price plus change must always add back up to the exact amount the customer handed over."),
                    new("An apple costs 18p and the customer gets 32p change. How much money did the customer hand over?",
                        ["14p", "40p", "50p", "60p"], 2,
                        "Add the price and change together: 18p + 32p = 50p handed over."),
                    new("A banana costs 7p and a shopper pays with a 20p coin. How much change is due?",
                        ["13p", "17p", "27p", "12p"], 0,
                        "Subtract 7p from 20p (or count up: 7p + 3p = 10p, then +10p = 20p) to get 13p change."),
                    new("One stallholder gives 10p change as a single 10p coin, while another gives two 5p coins. Which statement is true?",
                        ["Two 5p coins are worth more because there are two coins", "Both give the exact same value of 10p", "One 10p coin is worth more because it is bigger", "Only bronze coins can be used for change"], 1,
                        "Two 5p coins total 5p + 5p = 10p, so different coin combinations can give the exact same value."),
                    new("A customer buys a plum for 24p and receives 26p change. What coin did they pay with?",
                        ["20p", "£1", "10p", "50p"], 3,
                        "Add price and change: 24p + 26p = 50p, so they paid with a 50p coin."),
                    new("A pear costs 39p and Mina pays with £1 (100p). How much change should Mina get?",
                        ["71p", "61p", "51p", "69p"], 1,
                        "Count up from 39p to 40p (+1p) and from 40p to 100p (+60p): 1p + 60p = 61p change."),
                    new("Which set of UK coins makes exactly 37p change?",
                        ["20p + 10p + 5p + 2p", "20p + 10p + 5p + 1p", "20p + 20p + 2p", "10p + 10p + 5p + 2p"], 0,
                        "Add the coin values: 20p + 10p + 5p + 2p = 37p.")
                ])
        ]);
}
