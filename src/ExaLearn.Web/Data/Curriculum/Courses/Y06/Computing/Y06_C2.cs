namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 6, Code: "Y6-C2",
        Title: "Build a reliable spreadsheet", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Trace a spreadsheet formula",
                SpecRef: "ExaLearn · Year 6 Computing · Cell reference",
                ConceptSummary: "A spreadsheet formula reads the values stored in other cells. A formula such as =B2*C2 calculates cost by multiplying quantity and unit price. When an input changes the result should recalculate, so test the formula with a simple value you can check mentally. Keep all prices in one unit and label the result. The references retrieve 4 and 12. Multiplying those cell values gives 48 pence.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="The references retrieve 4 and 12. Multiplying those cell values gives 48 pence.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">line cost = quantity × unit price</text>
                    <rect x="4" y="96" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The references retrieve 4 and 12.</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Multiplying those cell values gives 48</text>
                    <text x="178" y="149" fill="#182845" font-size="13">pence.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">48</text>
                    </svg>
                    """,
                DiagramCaption: "The references retrieve 4 and 12. Multiplying those cell values gives 48 pence.",
                KeyRuleLabel: "Cell reference",
                KeyRuleFormula: "line cost = quantity × unit price",
                KeyRuleNote: "Keep all prices in one unit and label the result.",
                ExamplePrompt: "B2 contains quantity 4. C2 contains price 12 pence. What does =B2*C2 return in pence?",
                Steps:
                [
                    new("Identify the quantities", "B2 contains quantity 4. C2 contains price 12 pence. What does =B2*C2 return in pence?"),
                    new("Choose a rule", "line cost = quantity × unit price. Keep all prices in one unit and label the result."),
                    new("Calculate and interpret", "The references retrieve 4 and 12. Multiplying those cell values gives 48 pence.")
                ],
                CommonPitfall: "Typing the current total as a number will not update it when a referenced input changes.",
                Questions:
                [
                    new("Which expression recalculates with B2 and C2?",
                        ["A cell colour", "=B2*C2", "A typed number 36", "The text Total"], 1,
                        "The formula uses references so it reads the current contents of the cells."),
                    new("B2 contains quantity 2. C2 contains price 25 pence. What does =B2*C2 return in pence?",
                        ["50", "2", "25", "51"], 0,
                        "The references retrieve 2 and 25. Multiplying those cell values gives 50 pence."),
                    new("B2 contains quantity 7. C2 contains price 10 pence. What does =B2*C2 return in pence?",
                        ["17", "7", "10", "70"], 3,
                        "The references retrieve 7 and 10. Multiplying those cell values gives 70 pence."),
                    new("Where does =B2*C2 normally point after copying it down one row using relative references?",
                        ["=B2*C2 always", "=C2*D2", "=B3*C3", "=A2*B2"], 2,
                        "Relative references move one row down with the copied formula."),
                    new("B2 is changed from 4 to one more. C2 remains 12 pence. How many pence does =B2*C2 increase by?",
                        ["48", "12", "8", "16"], 1,
                        "One additional item adds exactly its unit price of 12 pence, giving an increase of 12 pence."),
                    new("B2 contains quantity 0. C2 contains price 35 pence. What does =B2*C2 return in pence?",
                        ["0", "35", "1", "2"], 0,
                        "The references retrieve 0 and 35. Multiplying those cell values gives 0 pence."),
                    new("Why test with a quantity of zero?",
                        ["It proves every formula correct", "It increases the price", "It changes the headings", "The expected line cost is easy to predict"], 3,
                        "Zero items should cost zero, providing a useful check of the formula."),
                    new("B2 is changed from 9 to one more. C2 remains 20 pence. How many pence does =B2*C2 increase by?",
                        ["180", "9", "20", "29"], 2,
                        "One additional item adds exactly its unit price of 20 pence, giving an increase of 20 pence."),
                    new("B2 contains quantity 3. C2 contains price 18 pence. What does =B2*C2 return in pence?",
                        ["18", "54", "21", "3"], 1,
                        "The references retrieve 3 and 18. Multiplying those cell values gives 54 pence."),
                    new("B2 is changed from 0 to one more. C2 remains 7 pence. How many pence does =B2*C2 increase by?",
                        ["7", "0", "8", "9"], 0,
                        "One additional item adds exactly its unit price of 7 pence, giving an increase of 7 pence.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Check data before drawing a chart",
                SpecRef: "ExaLearn · Year 6 Computing · Computational thinking",
                ConceptSummary: "Wrong units, duplicated rows and missing values can distort a chart even when the formula is correct. A spreadsheet check should distinguish a real zero from an unknown reading. Keep notes about any corrections so the original observation can be traced. A group records daily walking distances. Inspect each described problem and choose the action that fixes the specific issue while preserving a record of where the value came from.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Check units, uniqueness, missing entries and unusual values before analysis.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Units</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Convert all distances to metres before</text>
                    <text x="178" y="98" fill="#182845" font-size="13">calculating totals.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Duplicates</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Compare repeated date-and-walk IDs</text>
                    <text x="178" y="149" fill="#182845" font-size="13">against the original log.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Missing data</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Flag the unrecorded distance and ask the</text>
                    <text x="178" y="200" fill="#182845" font-size="13">observer.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Unusual values</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Verify a very long walk against the</text>
                    <text x="178" y="251" fill="#182845" font-size="13">original record.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Check units, uniqueness, missing entries and unusual values before analysis.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Check units, uniqueness, missing entries and unusual values before analysis.",
                KeyRuleNote: "A group records daily walking distances. Inspect each described problem and choose the action that fixes the specific issue while preserving a record of where the value came from.",
                ExamplePrompt: "A group records daily walking distances. Inspect each described problem and choose the action that fixes the specific issue while preserving a record of where the value came from.",
                Steps:
                [
                    new("Units", "Convert all distances to metres before calculating totals. Using a single unit prevents different scales being added as if equal."),
                    new("Duplicates", "Compare repeated date-and-walk IDs against the original log. Matching identifiers can reveal repeat entries that inflate a total."),
                    new("Missing data", "Flag the unrecorded distance and ask the observer. A blank may mean no measurement was made and needs investigation."),
                    new("Unusual values", "Verify a very long walk against the original record. An outlier may be a mistake or an unusual valid measurement.")
                ],
                CommonPitfall: "A blank, a zero and an implausible value require different checks.",
                Questions:
                [
                    new("Which check resolves a mix of kilometres and metres?",
                        ["Units", "Duplicates", "Missing data", "Unusual values"], 0,
                        "Using a single unit prevents different scales being added as if equal."),
                    new("Which check investigates a walk accidentally entered twice?",
                        ["Duplicates", "Missing data", "Unusual values", "Units"], 0,
                        "Matching identifiers can reveal repeat entries that inflate a total."),
                    new("How should a blank value be handled before substitution?",
                        ["Missing data", "Unusual values", "Units", "Duplicates"], 0,
                        "A blank may mean no measurement was made and needs investigation."),
                    new("Which check investigates a surprising result without assuming it is false?",
                        ["Unusual values", "Units", "Duplicates", "Missing data"], 0,
                        "An outlier may be a mistake or an unusual valid measurement."),
                    new("Why keep a copy of the original sheet?",
                        ["To trace corrections", "To double every total", "To avoid checking units", "To make duplicates permanent"], 0,
                        "A preserved original helps explain how the cleaned values were obtained."),
                    new("Which action makes measurements comparable in one column?",
                        ["Compare repeated date-and-walk IDs against the original log.", "Flag the unrecorded distance and ask the observer.", "Verify a very long walk against the original record.", "Convert all distances to metres before calculating totals."], 3,
                        "Using a single unit prevents different scales being added as if equal. Convert all distances to metres before calculating totals."),
                    new("Which action would prevent double counting a repeated record?",
                        ["Flag the unrecorded distance and ask the observer.", "Verify a very long walk against the original record.", "Convert all distances to metres before calculating totals.", "Compare repeated date-and-walk IDs against the original log."], 3,
                        "Matching identifiers can reveal repeat entries that inflate a total. Compare repeated date-and-walk IDs against the original log."),
                    new("Which action distinguishes an unknown distance from a genuine zero?",
                        ["Verify a very long walk against the original record.", "Convert all distances to metres before calculating totals.", "Compare repeated date-and-walk IDs against the original log.", "Flag the unrecorded distance and ask the observer."], 3,
                        "A blank may mean no measurement was made and needs investigation. Flag the unrecorded distance and ask the observer."),
                    new("Which action keeps an extreme but genuine observation possible?",
                        ["Convert all distances to metres before calculating totals.", "Compare repeated date-and-walk IDs against the original log.", "Flag the unrecorded distance and ask the observer.", "Verify a very long walk against the original record."], 3,
                        "An outlier may be a mistake or an unusual valid measurement. Verify a very long walk against the original record."),
                    new("Which feature best explains chart units?",
                        ["An extra background colour", "A hidden heading", "A random picture", "A labelled axis"], 3,
                        "An axis label names the quantity and unit that readers are comparing.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Build a tuck-shop spreadsheet and catch a faulty total",
                SpecRef: "ExaLearn · Year 6 Computing · Project brief",
                ConceptSummary: "A working spreadsheet should update derived values when inputs change. Keep quantities and prices in separate columns, use one money unit throughout and predict a result before testing the formula. A correct displayed number may still be a typed constant. Make columns for item, quantity, price in pence and cost. Put 3 pencils at 20p and 2 cards at 35p in rows 2 and 3. Calculate each row cost and the combined total. Change the pencil quantity to zero and predict the result.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Multiply each quantity by its price and add the resulting costs.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Calculate one row</text>
                    <text x="178" y="81" fill="#182845" font-size="13">D2 uses =B2*C2 and displays 60.</text>
                    <rect x="4" y="96" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Fill the next row</text>
                    <text x="178" y="115" fill="#182845" font-size="13">D3 uses =B3*C3 and displays 70.</text>
                    <rect x="4" y="130" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="149" fill="#182845" font-size="13">Combine the costs</text>
                    <text x="178" y="149" fill="#182845" font-size="13">The total uses =SUM(D2:D3) and displays</text>
                    <text x="178" y="166" fill="#182845" font-size="13">130.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Test an update</text>
                    <text x="178" y="200" fill="#182845" font-size="13">Changing B2 to zero changes the total to</text>
                    <text x="178" y="217" fill="#182845" font-size="13">70.</text>
                    </svg>
                    """,
                DiagramCaption: "Multiply each quantity by its price and add the resulting costs.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Multiply each quantity by its price and add the resulting costs.",
                KeyRuleNote: "Multiply each quantity by its price and add the resulting costs.",
                ExamplePrompt: "Make columns for item, quantity, price in pence and cost. Put 3 pencils at 20p and 2 cards at 35p in rows 2 and 3. Calculate each row cost and the combined total. Change the pencil quantity to zero and predict the result.",
                Steps:
                [
                    new("Calculate one row", "D2 uses =B2*C2 and displays 60. Quantity multiplied by unit price gives the line cost in pence."),
                    new("Fill the next row", "D3 uses =B3*C3 and displays 70. Relative references move with the row when copied."),
                    new("Combine the costs", "The total uses =SUM(D2:D3) and displays 130. The line costs are 60p and 70p, giving 130p."),
                    new("Test an update", "Changing B2 to zero changes the total to 70. The pencil line becomes zero and only the 70p card line remains.")
                ],
                CommonPitfall: "Typing 130 into the total cell passes the first check but fails when a quantity changes.",
                Questions:
                [
                    new("You need the cost of three items at 20p. Which step fits?",
                        ["Fill the next row", "Combine the costs", "Test an update", "Calculate one row"], 3,
                        "Quantity multiplied by unit price gives the line cost in pence."),
                    new("A copied formula must refer to the card’s row. Which step fits?",
                        ["Combine the costs", "Test an update", "Calculate one row", "Fill the next row"], 3,
                        "Relative references move with the row when copied."),
                    new("You need the total cost of both lines before edits. Which step fits?",
                        ["Test an update", "Calculate one row", "Fill the next row", "Combine the costs"], 3,
                        "The line costs are 60p and 70p, giving 130p."),
                    new("You want to distinguish a formula from a typed original total. Which step fits?",
                        ["Calculate one row", "Fill the next row", "Combine the costs", "Test an update"], 3,
                        "The pencil line becomes zero and only the 70p card line remains."),
                    new("Card price changes from 35p to 40p with the ORIGINAL quantities. What total is expected?",
                        ["130p", "80p", "100p", "140p"], 3,
                        "Three pencils cost 60p and two cards now cost 80p, giving 140p."),
                    new("Which case note derives the pencil cost from its inputs?",
                        ["The total uses =SUM(D2:D3) and displays 130.", "Changing B2 to zero changes the total to 70.", "D2 uses =B2*C2 and displays 60.", "D3 uses =B3*C3 and displays 70."], 2,
                        "Quantity multiplied by unit price gives the line cost in pence. D2 uses =B2*C2 and displays 60."),
                    new("Which case note uses the second row’s inputs?",
                        ["Changing B2 to zero changes the total to 70.", "D2 uses =B2*C2 and displays 60.", "D3 uses =B3*C3 and displays 70.", "The total uses =SUM(D2:D3) and displays 130."], 2,
                        "Relative references move with the row when copied. D3 uses =B3*C3 and displays 70."),
                    new("Which case note adds both calculated costs?",
                        ["D2 uses =B2*C2 and displays 60.", "D3 uses =B3*C3 and displays 70.", "The total uses =SUM(D2:D3) and displays 130.", "Changing B2 to zero changes the total to 70."], 2,
                        "The line costs are 60p and 70p, giving 130p. The total uses =SUM(D2:D3) and displays 130."),
                    new("Which case note provides a predicted result after an edit?",
                        ["D3 uses =B3*C3 and displays 70.", "The total uses =SUM(D2:D3) and displays 130.", "Changing B2 to zero changes the total to 70.", "D2 uses =B2*C2 and displays 60."], 2,
                        "The pencil line becomes zero and only the 70p card line remains. Changing B2 to zero changes the total to 70."),
                    new("Why enter 35 rather than £0.35 in the price-in-pence column?",
                        ["To make numbers larger for display", "To count each card twice", "To keep all prices in the same unit", "To remove the need for formulas"], 2,
                        "Mixing pounds and pence would give inconsistent line costs.")
                ])
        ]);
}
