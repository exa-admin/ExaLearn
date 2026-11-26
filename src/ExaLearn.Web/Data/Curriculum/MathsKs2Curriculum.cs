namespace ExaLearn.Web.Data.Curriculum;

public static class MathsKs2Curriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== YEAR 3 MATHS (6 Topics, 14 Lessons) ====================
        new("MATHS", 3, "Y3-M1", "Number & Place Value (to 1,000)", 1,
        [
            new("1.1", "Place Value in 3-Digit Numbers (Hundreds, Tens, Ones)", "UK NC Y3-N1",
                "Every 3-digit number is built from Hundreds (H), Tens (T), and Ones (O). Understanding the value of each digit lets you partition numbers in flexible ways for fast mental calculation.",
                DiagramLibrary.PlaceValueGrid, "Place value columns show how each step to the left multiplies digit value by 10.",
                "Place Value Partition", "H T O  =  (H × 100) + (T × 10) + O", "A zero holds a place empty — never drop a middle zero.",
                "Partition 748 and state the value of the digit 4.",
                [new("Step 1 · Label columns", "7 Hundreds, 4 Tens, 8 Ones"), new("Step 2 · Expand", "700 + 40 + 8 = 748"), new("Step 3 · Digit value", "The digit 4 represents 40 (four tens).")],
                "Do not confuse the face value (4) with its place value (40).",
                [
                    new("What is the value of the digit 6 in 649?", ["600", "60", "6", "64"], 0, "6 sits in the Hundreds column, so its value is 600."),
                    new("Which number equals 500 + 80 + 3?", ["583", "538", "853", "5083"], 0, "5 hundreds, 8 tens, 3 ones gives 583."),
                    new("What is 100 more than 472?", ["572", "482", "473", "372"], 0, "Adding 100 increases the Hundreds digit by 1: 472 → 572."),
                    new("Which number has 3 hundreds, 0 tens, and 9 ones?", ["309", "39", "390", "903"], 0, "Use 0 as a placeholder in the tens column: 309.")
                ]),
            new("1.2", "Comparing, Ordering & Counting in 4s, 8s, 50s & 100s", "UK NC Y3-N2",
                "To compare 3-digit numbers, start from the leftmost column (Hundreds). If Hundreds match, compare Tens, then Ones. Counting in steps of 4, 8, 50, and 100 builds fluency for scales and multiplication.",
                DiagramLibrary.NumberLineRounding, "Number lines order values from smallest (left) to largest (right) cleanly.",
                "Comparison Symbols", "< (less than)   |   > (greater than)   |   = (equal to)", "The wide open mouth of < or > always points to the larger number.",
                "Order 419, 398, 491, 409 from smallest to largest.",
                [new("Step 1 · Check Hundreds", "398 has 3 hundreds → smallest"), new("Step 2 · Compare Tens in 400s", "409 (0 tens) < 419 (1 ten) < 491 (9 tens)"), new("Step 3 · Ordered list", "398, 409, 419, 491")],
                "Always read whether the question asks for ascending (smallest first) or descending (largest first).",
                [
                    new("Which symbol belongs between 485 ___ 458?", [">", "<", "=", "+"], 0, "485 has 8 tens while 458 has 5 tens, so 485 > 458."),
                    new("Continue the sequence counting in 50s: 250, 300, 350, ___", ["400", "360", "450", "355"], 0, "350 + 50 = 400."),
                    new("What is the next multiple of 8 after 48?", ["56", "54", "64", "52"], 0, "48 + 8 = 56 (7 × 8)."),
                    new("Which number is smallest?", ["207", "270", "702", "217"], 0, "207 has 2 hundreds and 0 tens, smaller than 217 and 270.")
                ])
        ]),
        new("MATHS", 3, "Y3-M2", "Addition & Subtraction (3-Digit Column Methods)", 2,
        [
            new("2.1", "Formal Column Addition with Regrouping", "UK NC Y3-A1",
                "In column addition, align Ones under Ones, Tens under Tens, and Hundreds under Hundreds. Always add starting from the Ones column; whenever a column sums to 10 or more, carry (regroup) into the next column left.",
                DiagramLibrary.ColumnArithmetic, "Aligned column addition with carries shown clearly beneath the line and checked by partitioning.",
                "Regrouping Rule", "10 Ones = 1 Ten   |   10 Tens = 1 Hundred", "Write carried digits neatly so you never forget to add them.",
                "Calculate 368 + 257 using the formal column method.",
                [new("Step 1 · Ones", "8 + 7 = 15 → write 5, carry 1 ten"), new("Step 2 · Tens", "6 + 5 + 1 = 12 tens → write 2, carry 1 hundred"), new("Step 3 · Hundreds", "3 + 2 + 1 = 6 → Answer: 625")],
                "Never add left-to-right in column addition — regrouping flows strictly right-to-left.",
                [
                    new("Calculate 247 + 135.", ["382", "372", "392", "381"], 0, "7+5=12 (carry 1); 4+3+1=8; 2+1=3 → 382."),
                    new("Calculate 486 + 259.", ["745", "635", "735", "755"], 0, "6+9=15 (carry 1); 8+5+1=14 (carry 1); 4+2+1=7 → 745."),
                    new("What is 390 + 40?", ["430", "420", "394", "440"], 0, "390 + 10 = 400, plus remaining 30 = 430."),
                    new("If 528 + ___ = 600, what is the missing number?", ["72", "82", "62", "78"], 0, "528 + 2 = 530; 530 + 70 = 600 → 72.")
                ]),
            new("2.2", "Formal Column Subtraction with Exchanging", "UK NC Y3-A2",
                "When subtracting in columns, if the top digit is smaller than the bottom digit, exchange 1 Ten for 10 Ones (or 1 Hundred for 10 Tens) from the column to the left before subtracting.",
                DiagramLibrary.ColumnArithmetic, "Column alignment ensures place values stay matched during subtraction and inverse checks.",
                "Inverse Check", "If A - B = C, then C + B must equal A", "Always verify subtraction by mentally adding your answer back to the smaller number.",
                "Calculate 542 - 167.",
                [new("Step 1 · Ones", "2 < 7 → exchange 1 ten: 12 - 7 = 5 (3 tens remain)"), new("Step 2 · Tens", "3 < 6 → exchange 1 hundred: 13 - 6 = 7 (4 hundreds remain)"), new("Step 3 · Hundreds", "4 - 1 = 3 → Answer: 375")],
                "Never flip digits upside down to subtract smaller from larger (2 - 7 is NOT 5!).",
                [
                    new("Calculate 435 - 128.", ["307", "313", "317", "297"], 0, "15 - 8 = 7; 2 - 2 = 0; 4 - 1 = 3 → 307."),
                    new("Calculate 600 - 245.", ["355", "445", "365", "345"], 0, "245 + 55 = 300; + 300 = 600 → 355."),
                    new("A book has 320 pages. Maya reads 145 pages. How many pages remain?", ["175", "185", "225", "165"], 0, "320 - 145 = 175 pages."),
                    new("Which calculation checks 512 - 238 = 274?", ["274 + 238 = 512", "512 + 274 = 238", "274 - 238 = 512", "238 - 274 = 512"], 0, "Addition is the inverse of subtraction: 274 + 238 = 512.")
                ])
        ]),
        new("MATHS", 3, "Y3-M3", "Multiplication & Division (3, 4 & 8 Tables)", 3,
        [
            new("3.1", "3, 4 & 8 Times Tables & Partition Multiplication", "UK NC Y3-MD1",
                "Year 3 focuses on fluent recall of the 3, 4, and 8 times tables (noticing that 8× is double 4×, and 4× is double 2×), then using the grid/area method to multiply 2-digit numbers by 1-digit numbers.",
                DiagramLibrary.MultiplicationArray, "Area grid model splits 24 × 6 into easy tens (20 × 6 = 120) and ones (4 × 6 = 24).",
                "Distributive Law", "24 × 6  =  (20 × 6) + (4 × 6)  =  120 + 24 = 144", "Double-and-double-again gives ×4; double a third time gives ×8.",
                "Calculate 37 × 4 using the partition method.",
                [new("Step 1 · Partition 37", "37 = 30 + 7"), new("Step 2 · Multiply each part by 4", "30 × 4 = 120;  7 × 4 = 28"), new("Step 3 · Recombine", "120 + 28 = 148")],
                "Remember 30 × 4 = 120 (not 12!) — keep track of the zero in the tens part.",
                [
                    new("What is 8 × 7?", ["56", "54", "64", "48"], 0, "7 × 8 = 56."),
                    new("Calculate 26 × 3.", ["78", "68", "88", "618"], 0, "(20 × 3) + (6 × 3) = 60 + 18 = 78."),
                    new("Calculate 45 × 4.", ["180", "160", "200", "170"], 0, "(40 × 4) + (5 × 4) = 160 + 20 = 180."),
                    new("If 4 × 9 = 36, what is 8 × 9?", ["72", "64", "81", "45"], 0, "8 is double 4, so double 36 = 72.")
                ]),
            new("3.2", "Division with Grouping & Remainders", "UK NC Y3-MD2",
                "Division splits a total into equal groups and is the exact inverse of multiplication. When a number does not divide evenly, the leftover amount smaller than the divisor is the remainder.",
                DiagramLibrary.MultiplicationArray, "Grouping links division directly back to known multiplication facts.",
                "Division Check", "Divisor × Quotient + Remainder = Dividend", "The remainder must ALWAYS be smaller than the number you divide by.",
                "Calculate 53 ÷ 4.",
                [new("Step 1 · Largest easy multiple of 4", "40 ÷ 4 = 10 (13 left)"), new("Step 2 · Divide remainder", "12 ÷ 4 = 3 (1 left)"), new("Step 3 · Combine", "13 remainder 1 (check: 13 × 4 + 1 = 53)")],
                "Check context in word problems: sometimes you must round up (e.g. number of minibuses needed).",
                [
                    new("What is 64 ÷ 8?", ["8", "7", "9", "6"], 0, "8 × 8 = 64."),
                    new("Calculate 38 ÷ 4.", ["9 r 2", "8 r 6", "9 r 1", "10 r 2"], 0, "4 × 9 = 36 with 2 left over → 9 r 2."),
                    new("30 apples are packed into bags of 4. How many FULL bags can be made?", ["7", "8", "6", "7.5"], 0, "30 ÷ 4 = 7 r 2, so 7 full bags."),
                    new("What is 84 ÷ 4?", ["21", "22", "24", "19"], 0, "80 ÷ 4 = 20 and 4 ÷ 4 = 1 → 21.")
                ])
        ]),
        new("MATHS", 3, "Y3-M4", "Fractions (Bar Models & Same-Denominator Ops)", 4,
        [
            new("4.1", "Equivalent Fractions Using Bar Models", "UK NC Y3-F1",
                "Equivalent fractions look different but occupy the exact same portion of a whole. Multiplying or dividing both numerator and denominator by the same number creates an equivalent fraction.",
                DiagramLibrary.FractionBarModel, "Bar model showing 1/2 = 2/4 = 4/8 lining up along the exact same vertical cut.",
                "Equivalence Rule", "a/b = (a × k) / (b × k)", "Never add the same number to top and bottom — only multiply or divide.",
                "Find the missing numerator: 2/3 = ?/9.",
                [new("Step 1 · Compare denominators", "3 × 3 = 9 (scale factor 3)"), new("Step 2 · Multiply numerator by 3", "2 × 3 = 6"), new("Step 3 · Result", "2/3 = 6/9")],
                "Always check that you applied the exact same multiplier to both numerator and denominator.",
                [
                    new("Which fraction is equivalent to 1/3?", ["3/9", "2/5", "3/6", "1/6"], 0, "(1 × 3) / (3 × 3) = 3/9."),
                    new("Find ? in 3/4 = ?/8.", ["6", "7", "5", "4"], 0, "4 × 2 = 8, so 3 × 2 = 6."),
                    new("What is 1/4 of 28?", ["7", "6", "8", "14"], 0, "Divide by the denominator: 28 ÷ 4 = 7."),
                    new("What is 3/5 of 35?", ["21", "15", "7", "25"], 0, "1/5 of 35 = 7, so 3/5 = 3 × 7 = 21.")
                ]),
            new("4.2", "Adding & Subtracting Fractions with Same Denominator", "UK NC Y3-F2",
                "When fractions share the same denominator, the pieces are already the same size. Keep the denominator unchanged and simply add or subtract the numerators.",
                DiagramLibrary.FractionBarModel, "Pieces of the same denominator combine directly along a shared fraction strip.",
                "Same-Denominator Rule", "a/d + b/d = (a + b) / d", "NEVER add the denominators together!",
                "Calculate 3/8 + 4/8.",
                [new("Step 1 · Check denominators", "Both are 8 (eighths)"), new("Step 2 · Add numerators", "3 + 4 = 7"), new("Step 3 · Keep denominator", "7/8")],
                "Writing 3/8 + 4/8 = 7/16 is the #1 Year 3 mistake — the size of each slice stays eighths!",
                [
                    new("Calculate 2/7 + 3/7.", ["5/7", "5/14", "6/7", "1/7"], 0, "2 + 3 = 5, denominator stays 7 → 5/7."),
                    new("Calculate 7/9 - 4/9.", ["3/9 (or 1/3)", "3/0", "11/9", "4/9"], 0, "7 - 4 = 3 → 3/9 = 1/3."),
                    new("What must be added to 5/12 to make 1 whole?", ["7/12", "5/12", "6/12", "8/12"], 0, "1 whole = 12/12; 12/12 - 5/12 = 7/12."),
                    new("Calculate 4/10 + 5/10.", ["9/10", "9/20", "1/10", "10/10"], 0, "4 + 5 = 9 tenths → 9/10.")
                ])
        ]),
        new("MATHS", 3, "Y3-M5", "Measurement, Perimeter & Time", 5,
        [
            new("5.1", "Metric Lengths (mm, cm, m) & Perimeter", "UK NC Y3-ME1",
                "Metric lengths convert cleanly in powers of 10: 10 mm = 1 cm and 100 cm = 1 m. The perimeter of any 2D polygon is the total distance all the way around its outside edges.",
                DiagramLibrary.AreaPerimeter, "Perimeter traces every outer edge around the rectangle: 8 + 5 + 8 + 5 = 26 cm.",
                "Perimeter & Units", "1 m = 100 cm  |  1 cm = 10 mm  |  Perimeter = Sum of all sides", "Convert mixed units (e.g. m and cm) to the same unit before adding.",
                "Find the perimeter of a rectangle 9 cm long and 4 cm wide.",
                [new("Step 1 · List all 4 sides", "9 cm, 4 cm, 9 cm, 4 cm"), new("Step 2 · Add opposite pairs", "(9 + 4) × 2 = 13 × 2"), new("Step 3 · Total", "26 cm")],
                "Do not add only 2 sides of a rectangle — always include all 4 edges!",
                [
                    new("Convert 3 m 45 cm into centimetres.", ["345 cm", "3045 cm", "34.5 cm", "75 cm"], 0, "3 m = 300 cm; 300 + 45 = 345 cm."),
                    new("What is the perimeter of a square with side 7 cm?", ["28 cm", "49 cm", "14 cm", "21 cm"], 0, "4 equal sides: 4 × 7 = 28 cm."),
                    new("How many millimetres are in 6.5 cm?", ["65 mm", "650 mm", "6.5 mm", "605 mm"], 0, "Multiply by 10: 6.5 × 10 = 65 mm."),
                    new("A triangle has sides 8 cm, 6 cm, and 5 cm. What is its perimeter?", ["19 cm", "24 cm", "14 cm", "18 cm"], 0, "8 + 6 + 5 = 19 cm.")
                ]),
            new("5.2", "Telling Time to the Minute & 24-Hour Clock", "UK NC Y3-ME2",
                "There are 60 minutes in 1 hour and 24 hours in a day. Afternoon (pm) times convert to 24-hour clock by adding 12 to the hour (from 1:00 pm → 13:00 up to 11:59 pm → 23:59).",
                DiagramLibrary.NumberLineRounding, "Time durations are easiest to compute by jumping to the next whole hour on a time number line.",
                "Time Facts", "1 hour = 60 min  |  1 day = 24 hours  |  pm → +12 hours", "Always jump to the next whole hour first when calculating elapsed duration.",
                "A train departs at 14:35 and arrives at 16:10. How long is the journey?",
                [new("Step 1 · Jump to 15:00", "14:35 → 15:00 = 25 minutes"), new("Step 2 · Jump to 16:00", "15:00 → 16:00 = 1 hour"), new("Step 3 · Add final 10 min", "1 hour 35 minutes (95 minutes)")],
                "Never use base-10 subtraction for time (there are 60 minutes in an hour, not 100!).",
                [
                    new("Write 4:25 pm in 24-hour clock time.", ["16:25", "14:25", "04:25", "18:25"], 0, "4 + 12 = 16 → 16:25."),
                    new("How many minutes are in 2 hours 15 minutes?", ["135 min", "115 min", "215 min", "125 min"], 0, "2 × 60 = 120; 120 + 15 = 135 minutes."),
                    new("A film starts at 13:45 and lasts 1 hour 30 minutes. When does it end?", ["15:15", "14:75", "15:25", "14:15"], 0, "13:45 + 1h = 14:45; + 30 min = 15:15."),
                    new("Which month has 30 days?", ["April", "July", "August", "January"], 0, "30 days have September, April, June, and November.")
                ])
        ]),
        new("MATHS", 3, "Y3-M6", "Geometry (Angles & Lines) & Statistics", 6,
        [
            new("6.1", "Right, Acute & Obtuse Angles; Parallel & Perpendicular Lines", "UK NC Y3-G1",
                "An angle measures turn. A right angle is a quarter turn (90°). Acute angles are smaller than 90°, while obtuse angles are between 90° and 180°. Parallel lines stay the exact same distance apart forever; perpendicular lines meet at 90°.",
                DiagramLibrary.AnglesParallel, "Parallel arrows show lines that never meet, while right-angle boxes mark 90° perpendicular joins.",
                "Angle & Line Rules", "Acute < 90°  |  Right = 90°  |  90° < Obtuse < 180°", "Check the square corner box to identify perpendicular 90° angles.",
                "Classify angles of 42°, 90°, and 135°.",
                [new("Step 1 · Compare to 90°", "42° < 90° → Acute"), new("Step 2 · Exact quarter turn", "90° → Right angle"), new("Step 3 · Between 90° and 180°", "135° → Obtuse")],
                "A straight line is 180° (two right angles) — it is NOT an obtuse angle.",
                [
                    new("Which angle is obtuse?", ["118°", "89°", "90°", "45°"], 0, "Obtuse angles lie strictly between 90° and 180°."),
                    new("How many right angles make a full turn (360°)?", ["4", "2", "3", "6"], 0, "4 × 90° = 360°."),
                    new("Lines that cross at an exact 90° right angle are called:", ["Perpendicular", "Parallel", "Diagonal", "Curved"], 0, "Perpendicular lines meet at 90°."),
                    new("Railway tracks staying equally spaced apart are an example of:", ["Parallel lines", "Perpendicular lines", "Acute angles", "Vertices"], 0, "Parallel lines never intersect and keep constant distance.")
                ]),
            new("6.2", "Interpreting Bar Charts, Pictograms & Tables", "UK NC Y3-S1",
                "Charts summarise categorical data visually. Always inspect the scale on the vertical axis (or the pictogram key) first — one grid square or symbol often represents 2, 5, or 10 items.",
                DiagramLibrary.StatsChart, "Bar chart reading values accurately against a numbered vertical scale.",
                "Chart Reading Habit", "1. Read Title → 2. Check Axis Scale/Key → 3. Compare Bars", "Watch out for half-symbols in pictograms (half of a key of 10 = 5).",
                "In a pictogram where 1 circle = 4 books, how many books do 3 and a half circles represent?",
                [new("Step 1 · Full circles", "3 × 4 = 12 books"), new("Step 2 · Half circle", "Half of 4 = 2 books"), new("Step 3 · Total", "12 + 2 = 14 books")],
                "Forgetting to multiply by the key scale is the most common statistics error.",
                [
                    new("If 1 symbol = 10 pupils, what do 4.5 symbols represent?", ["45", "4.5", "50", "40"], 0, "4 × 10 = 40 plus half of 10 (5) = 45."),
                    new("A bar reaches halfway between 12 and 16 on the y-axis. What is its value?", ["14", "13", "15", "12.5"], 0, "The midpoint of 12 and 16 is 14."),
                    new("Class A read 34 books and Class B read 19 books. How many MORE did Class A read?", ["15", "53", "25", "14"], 0, "Difference = 34 - 19 = 15 books."),
                    new("Which axis normally displays the numerical frequency scale on a vertical bar chart?", ["Vertical (y) axis", "Horizontal (x) axis", "Title bar", "Legend box"], 0, "Frequency/count is plotted vertically on a standard bar chart.")
                ])
        ]),

        // ==================== YEAR 4 MATHS (5 Topics, 12 Lessons) ====================
        new("MATHS", 4, "Y4-M1", "Place Value (to 10,000), Rounding & Negatives", 1,
        [
            new("1.1", "4-Digit Place Value & Rounding to 10, 100 and 1,000", "UK NC Y4-N1",
                "Year 4 extends place value to Thousands (up to 10,000). To round any number, inspect the digit immediately to the right of your target place: 0–4 rounds down, 5–9 rounds up.",
                DiagramLibrary.NumberLineRounding, "Midpoint rounding rule visualised on a clean number line.",
                "Rounding Rule", "Look right: 0–4 stay down | 5–9 round up", "Replace every digit to the right of your rounded place with 0.",
                "Round 4,672 to the nearest 100 and nearest 1,000.",
                [new("Step 1 · Nearest 100", "Tens digit is 7 (≥5) → rounds up to 4,700"), new("Step 2 · Nearest 1,000", "Hundreds digit is 6 (≥5) → rounds up to 5,000")],
                "Only look at the single digit immediately to the right of your target place.",
                [
                    new("Round 3,482 to the nearest 100.", ["3,500", "3,400", "3,480", "4,000"], 0, "Tens digit is 8 (≥5), so 3,482 rounds up to 3,500."),
                    new("Round 7,499 to the nearest 1,000.", ["7,000", "8,000", "7,500", "7,400"], 0, "Hundreds digit is 4 (<5), so it rounds down to 7,000."),
                    new("What is 1,000 less than 6,204?", ["5,204", "6,104", "7,204", "5,104"], 0, "Reduce the Thousands digit by 1: 5,204."),
                    new("What is the value of the digit 8 in 8,319?", ["8,000", "800", "80", "8"], 0, "8 is in the Thousands column → 8,000.")
                ]),
            new("1.2", "Negative Numbers & Roman Numerals (I to C)", "UK NC Y4-N2",
                "Numbers below zero are negative (e.g. -5°C is colder than -2°C). Roman numerals combine I (1), V (5), X (10), L (50), and C (100): placing a smaller value before a larger value subtracts it (IV = 4, XC = 90).",
                DiagramLibrary.NumberLineRounding, "Counting backwards past zero moves into negative numbers (-1, -2, -3...).",
                "Roman Key", "I=1 · V=5 · X=10 · L=50 · C=100", "Never write more than three identical Roman symbols in a row (4 is IV, not IIII).",
                "The temperature is 3°C and drops by 8°C. What is the new temperature?",
                [new("Step 1 · Jump down to zero", "3°C - 3°C = 0°C"), new("Step 2 · Subtract remaining 5°C", "0°C - 5°C = -5°C")],
                "Remember -8 is LESS than -3 (further left on the number line).",
                [
                    new("What is 4 - 9?", ["-5", "5", "-4", "-6"], 0, "4 down to 0 is 4; 5 more below zero reaches -5."),
                    new("Write 49 in Roman numerals.", ["XLIX", "IL", "XXXXIX", "LXIX"], 0, "40 = XL and 9 = IX → XLIX."),
                    new("Which temperature is coldest?", ["-9°C", "-2°C", "0°C", "-5°C"], 0, "-9°C is furthest below zero."),
                    new("Convert LXXIV to standard digits.", ["74", "64", "84", "76"], 0, "L(50) + XX(20) + IV(4) = 74.")
                ])
        ]),
        new("MATHS", 4, "Y4-M2", "Multiplication Tables Check (12×12) & Short Multiplication", 2,
        [
            new("2.1", "Times Tables to 12×12 & Factor Pairs", "UK NC Y4-MD1",
                "Year 4 pupils take the UK statutory Multiplication Tables Check (MTC) up to 12 × 12. Factor pairs are two whole numbers that multiply together to give a target product.",
                DiagramLibrary.MultiplicationArray, "Rectangular arrays reveal factor pairs visually.",
                "Commutative & Factor Law", "a × b = b × a   |   Every factor divides with 0 remainder", "Find factor pairs systematically starting from 1×, 2×, 3× until pairs repeat.",
                "List all factor pairs of 24.",
                [new("Step 1 · Start at 1", "1 × 24 = 24"), new("Step 2 · Test 2, 3, 4", "2 × 12,  3 × 8,  4 × 6"), new("Step 3 · Stop at 5", "5 doesn't divide; 6 repeats → 8 total factors")],
                "Don't forget 1 and the number itself when listing all factors.",
                [
                    new("What is 7 × 9?", ["63", "56", "72", "64"], 0, "7 × 9 = 63."),
                    new("What is 12 × 8?", ["96", "88", "104", "84"], 0, "(10 × 8) + (2 × 8) = 80 + 16 = 96."),
                    new("Which pair is NOT a factor pair of 36?", ["5 and 7", "4 and 9", "3 and 12", "6 and 6"], 0, "5 × 7 = 35, not 36."),
                    new("What is 6 × 11?", ["66", "61", "72", "55"], 0, "6 × 11 = 66.")
                ]),
            new("2.2", "Formal Short Multiplication (3-Digit × 1-Digit)", "UK NC Y4-MD2",
                "Short multiplication multiplies the single digit by Ones, then Tens, then Hundreds in order, carrying any tens over into the next column.",
                DiagramLibrary.ColumnArithmetic, "Aligned short multiplication carries digits cleanly across place-value columns.",
                "Short Multiplication", "Multiply Ones → Tens → Hundreds; add carries AFTER multiplying", "Always multiply first, THEN add the carried digit!",
                "Calculate 247 × 6.",
                [new("Step 1 · Ones", "7 × 6 = 42 → write 2, carry 4"), new("Step 2 · Tens", "4 × 6 = 24; 24 + 4 = 28 → write 8, carry 2"), new("Step 3 · Hundreds", "2 × 6 = 12; 12 + 2 = 14 → 1,482")],
                "Never add the carry BEFORE multiplying — multiply first, add carry second.",
                [
                    new("Calculate 134 × 4.", ["536", "526", "436", "546"], 0, "4×4=16 (c1); 3×4+1=13 (c1); 1×4+1=5 → 536."),
                    new("Calculate 308 × 5.", ["1,540", "1,504", "1,440", "1,545"], 0, "8×5=40 (c4); 0×5+4=4; 3×5=15 → 1,540."),
                    new("Calculate 425 × 3.", ["1,275", "1,265", "1,375", "1,215"], 0, "400×3=1200 + 25×3=75 → 1,275."),
                    new("What is 60 × 7?", ["420", "42", "4,200", "490"], 0, "6 × 7 = 42, × 10 = 420.")
                ])
        ]),
        new("MATHS", 4, "Y4-M3", "Fractions & Decimals (Tenths & Hundredths)", 3,
        [
            new("3.1", "Tenths, Hundredths & Dividing by 10 and 100", "UK NC Y4-F1",
                "The decimal point separates whole numbers from fractional parts: the first place right is Tenths (1/10 = 0.1) and the second is Hundredths (1/100 = 0.01). Dividing by 10 shifts digits 1 place right; dividing by 100 shifts 2 places right.",
                DiagramLibrary.PlaceValueGrid, "Dividing by 10 or 100 shifts digits right across the fixed decimal point.",
                "Decimal Shift Law", "÷ 10 shifts 1 place right  |  ÷ 100 shifts 2 places right", "The decimal point NEVER moves — the digits shift!",
                "Calculate 47 ÷ 10 and 47 ÷ 100.",
                [new("Step 1 · Divide by 10", "Shift 1 column right → 4.7"), new("Step 2 · Divide by 100", "Shift 2 columns right → 0.47")],
                "Write a leading zero before the decimal point (0.47, not .47).",
                [
                    new("What is 35 ÷ 100?", ["0.35", "3.5", "0.035", "350"], 0, "Shift 2 places right: 35 → 0.35."),
                    new("Write 7/100 as a decimal.", ["0.07", "0.7", "0.70", "7.00"], 0, "0 tenths and 7 hundredths = 0.07."),
                    new("Which decimal equals 1/4?", ["0.25", "0.4", "0.5", "0.75"], 0, "1/4 = 25/100 = 0.25."),
                    new("Round 6.7 to the nearest whole number.", ["7", "6", "6.5", "8"], 0, "Tenths digit is 7 (≥5), so 6.7 rounds up to 7.")
                ]),
            new("3.2", "Equivalent Fractions & Adding Beyond 1 Whole", "UK NC Y4-F2",
                "Fractions whose numerator exceeds the denominator are improper fractions (greater than 1 whole) and can be converted to mixed numbers by dividing numerator by denominator.",
                DiagramLibrary.FractionBarModel, "Fraction strips make equivalence and wholes crystal clear.",
                "Whole Equivalence", "n/n = 1 whole   |   e.g. 8/8 = 1,  11/8 = 1 3/8", "Convert improper results into mixed numbers when requested.",
                "Calculate 5/6 + 4/6 as a mixed number.",
                [new("Step 1 · Add numerators", "5 + 4 = 9 → 9/6"), new("Step 2 · Extract 1 whole", "6/6 = 1 with 3/6 left"), new("Step 3 · Simplify", "1 3/6 = 1 1/2")],
                "Remember to simplify the fractional remainder where possible (3/6 = 1/2).",
                [
                    new("Calculate 7/8 + 5/8 as a mixed number.", ["1 1/2", "12/16", "1 1/4", "2"], 0, "12/8 = 1 4/8 = 1 1/2."),
                    new("Simplify 8/12 to lowest terms.", ["2/3", "4/6", "3/4", "1/2"], 0, "Divide top and bottom by 4: 2/3."),
                    new("What is 3/4 as a decimal?", ["0.75", "0.34", "0.25", "0.8"], 0, "3/4 = 75/100 = 0.75."),
                    new("Find 5/6 of 42.", ["35", "30", "7", "36"], 0, "42 ÷ 6 = 7; 7 × 5 = 35.")
                ])
        ]),
        new("MATHS", 4, "Y4-M4", "Area, Unit Conversions & Geometry", 4,
        [
            new("4.1", "Area of Rectangles & Metric Unit Conversions", "UK NC Y4-ME1",
                "Area measures the amount of 2D surface inside a shape in square units (cm², m²). For rectangles, Area = Length × Width. Metric conversions use 1,000 for kilo (1 km = 1,000 m, 1 kg = 1,000 g, 1 L = 1,000 ml).",
                DiagramLibrary.AreaPerimeter, "Grid inside rectangle proves 8 × 5 = 40 unit squares (40 cm²).",
                "Area & Kilo Rules", "Area = L × W   |   1 km = 1,000 m   |   1 L = 1,000 ml", "Area is measured in cm² or m²; perimeter is measured in cm or m.",
                "A playground is 14 m long and 9 m wide. Find its area.",
                [new("Step 1 · Area formula", "Area = Length × Width"), new("Step 2 · Multiply", "14 × 9 = (10×9) + (4×9) = 90 + 36"), new("Step 3 · Units", "126 m²")],
                "Do not confuse area (multiply sides) with perimeter (add all 4 sides).",
                [
                    new("What is the area of a 11 cm × 6 cm rectangle?", ["66 cm²", "34 cm²", "17 cm²", "60 cm²"], 0, "11 × 6 = 66 cm²."),
                    new("Convert 2.4 km into metres.", ["2,400 m", "240 m", "24,000 m", "2,040 m"], 0, "2.4 × 1,000 = 2,400 m."),
                    new("How many millilitres are in 3.5 litres?", ["3,500 ml", "350 ml", "35,000 ml", "3,050 ml"], 0, "3.5 × 1,000 = 3,500 ml."),
                    new("A square has area 49 cm². What is its side length?", ["7 cm", "12.25 cm", "14 cm", "6 cm"], 0, "7 × 7 = 49, so side = 7 cm.")
                ]),
            new("4.2", "Triangles, Quadrilaterals, Symmetry & First-Quadrant Coordinates", "UK NC Y4-G1",
                "Triangles are classified as equilateral (3 equal sides), isosceles (2 equal sides), or scalene (0 equal sides). Coordinates are always read (x, y) — 'along the corridor, then up the stairs'.",
                DiagramLibrary.LinearGraph, "Reading (x, y) positions accurately on a coordinate grid.",
                "Coordinate Order", "(x, y) = (Horizontal first, Vertical second)", "Every point on the x-axis has y = 0; every point on the y-axis has x = 0.",
                "Point A is at (2, 3). Translate A by 4 units right and 2 units up. What are its new coordinates?",
                [new("Step 1 · Shift x (right = +)", "2 + 4 = 6"), new("Step 2 · Shift y (up = +)", "3 + 2 = 5"), new("Step 3 · New coordinate", "(6, 5)")],
                "Never swap x and y — (2, 5) and (5, 2) are completely different locations!",
                [
                    new("A triangle with exactly TWO equal sides and TWO equal angles is:", ["Isosceles", "Equilateral", "Scalene", "Right-trapezium"], 0, "Isosceles triangles have 2 equal sides and 2 equal base angles."),
                    new("How many lines of symmetry does a square have?", ["4", "2", "1", "8"], 0, "2 through opposite midpoints + 2 diagonals = 4."),
                    new("Point (5, 2) moves 3 left and 4 up. Where does it land?", ["(2, 6)", "(8, 6)", "(2, -2)", "(9, -1)"], 0, "x: 5 - 3 = 2; y: 2 + 4 = 6 → (2, 6)."),
                    new("Which quadrilateral has 4 equal sides but NO right angles (usually)?", ["Rhombus", "Rectangle", "Kite", "Trapezium"], 0, "A rhombus has 4 equal sides with opposite acute and obtuse angles.")
                ])
        ]),

        // ==================== YEAR 5 MATHS (5 Topics, 12 Lessons) ====================
        new("MATHS", 5, "Y5-M1", "Numbers to 1,000,000, Primes, Squares & Cubes", 1,
        [
            new("1.1", "Place Value to 1,000,000 & Powers of 10", "UK NC Y5-N1",
                "Year 5 masters numbers up to one million (1,000,000) and multiplying/dividing by 10, 100, and 1,000 across whole numbers and decimals.",
                DiagramLibrary.PlaceValueGrid, "Each place value column increases by a factor of 10 moving left.",
                "Powers of 10", "×10 (1 left) · ×100 (2 left) · ×1,000 (3 left)", "Group large numbers in threes with commas (e.g. 450,200) for clarity.",
                "Calculate 3.45 × 1,000.",
                [new("Step 1 · Count zeros", "1,000 has 3 zeros → shift 3 places left"), new("Step 2 · Fill placeholder", "3.45 → 34.5 → 345 → 3,450")],
                "Do not simply 'add zeros' to decimals (3.45 × 10 is 34.5, NOT 3.450!).",
                [
                    new("What is 4.08 × 100?", ["408", "40.8", "4,080", "4.0800"], 0, "Shift 2 places left: 4.08 → 408."),
                    new("Round 648,390 to the nearest 10,000.", ["650,000", "640,000", "600,000", "648,000"], 0, "Thousands digit is 8 (≥5) → 650,000."),
                    new("What is 25,600 ÷ 1,000?", ["25.6", "2.56", "256", "0.256"], 0, "Shift 3 places right → 25.6."),
                    new("Which digit is in the Ten-Thousands place of 784,219?", ["8", "7", "4", "2"], 0, "7(HTh), 8(TTh), 4(Th) → 8.")
                ]),
            new("1.2", "Prime, Square & Cube Numbers", "UK NC Y5-N2",
                "A prime number has EXACTLY two distinct factors: 1 and itself (so 1 is NOT prime, and 2 is the only even prime). Square numbers are n² = n × n, and cube numbers are n³ = n × n × n.",
                DiagramLibrary.MultiplicationArray, "Square numbers form exact n × n square grids.",
                "Special Number Definitions", "Primes: 2, 3, 5, 7, 11, 13, 17, 19...  |  n² = n×n  |  n³ = n×n×n", "Memorise squares up to 12² (144) and cubes up to 5³ (125).",
                "Evaluate 6² + 3³.",
                [new("Step 1 · Square 6", "6² = 6 × 6 = 36"), new("Step 2 · Cube 3", "3³ = 3 × 3 × 3 = 27"), new("Step 3 · Sum", "36 + 27 = 63")],
                "3³ is 3 × 3 × 3 = 27, NEVER 3 × 3 = 9!",
                [
                    new("Which of these numbers is PRIME?", ["19", "1", "15", "21"], 0, "19 has only two factors: 1 and 19. (1 has only one factor.)"),
                    new("What is 4³?", ["64", "12", "16", "48"], 0, "4 × 4 × 4 = 64."),
                    new("What is 9² - 5²?", ["56", "16", "4", "64"], 0, "81 - 25 = 56."),
                    new("What is the ONLY even prime number?", ["2", "4", "0", "6"], 0, "2 has factors 1 and 2; every larger even number is divisible by 2.")
                ])
        ]),
        new("MATHS", 5, "Y5-M2", "Long Multiplication & Short Division (Bus Stop)", 2,
        [
            new("2.1", "Long Multiplication (Up to 4-Digit × 2-Digit)", "UK NC Y5-MD1",
                "When multiplying by a 2-digit number, multiply by the Ones digit on row 1, write a placeholder 0 on row 2 before multiplying by the Tens digit, then add both partial products.",
                DiagramLibrary.ColumnArithmetic, "Align partial products carefully with a zero placeholder on the tens row.",
                "Long Multiplication Key", "Row 1: × Ones  |  Row 2: Place 0, then × Tens  |  Add rows", "Estimate first (e.g. 240 × 30 ≈ 7,200) to catch place-value slips.",
                "Calculate 143 × 24.",
                [new("Step 1 · Multiply by 4", "143 × 4 = 572"), new("Step 2 · Multiply by 20", "Place 0, then 143 × 2 = 286 → 2,860"), new("Step 3 · Add rows", "572 + 2,860 = 3,432")],
                "Forgetting the placeholder 0 on the second row is the #1 Year 5/6 arithmetic mistake.",
                [
                    new("Calculate 124 × 15.", ["1,860", "1,760", "744", "1,850"], 0, "(124×5=620) + (124×10=1,240) = 1,860."),
                    new("Calculate 231 × 23.", ["5,313", "5,213", "1,155", "5,323"], 0, "(231×3=693) + (231×20=4,620) = 5,313."),
                    new("Estimate 398 × 21.", ["8,000", "800", "12,000", "6,000"], 0, "400 × 20 = 8,000."),
                    new("Calculate 450 × 12.", ["5,400", "4,950", "5,200", "5,600"], 0, "450×10 = 4,500; 450×2 = 900 → 5,400.")
                ]),
            new("2.2", "Short Division (Bus Stop) with Remainders & Fractions", "UK NC Y5-MD2",
                "In short division, divide left-to-right from the largest place value, carrying any remainder directly onto the next digit to the right.",
                DiagramLibrary.MultiplicationArray, "Short division decomposes large totals place-by-place cleanly.",
                "Bus Stop Rule", "Divide → Write quotient on top → Carry remainder to next digit", "Express leftovers as remainder, fraction (r/divisor), or decimal as asked.",
                "Calculate 748 ÷ 4.",
                [new("Step 1 · Hundreds", "7 ÷ 4 = 1 r 3 (carry 3 → 34)"), new("Step 2 · Tens", "34 ÷ 4 = 8 r 2 (carry 2 → 28)"), new("Step 3 · Ones", "28 ÷ 4 = 7 → Answer: 187")],
                "If the divisor goes in 0 times, you MUST write 0 on the quotient line before carrying!",
                [
                    new("Calculate 824 ÷ 4.", ["206", "26", "216", "204"], 0, "8÷4=2; 2÷4=0 r 2; 24÷4=6 → 206."),
                    new("Calculate 945 ÷ 5.", ["189", "179", "199", "185"], 0, "9÷5=1 r4; 44÷5=8 r4; 45÷5=9 → 189."),
                    new("Calculate 615 ÷ 3.", ["205", "25", "215", "203"], 0, "6÷3=2; 1÷3=0 r1; 15÷3=5 → 205."),
                    new("Write 29 ÷ 4 as a mixed number.", ["7 1/4", "7 1/2", "6 3/4", "7 1/3"], 0, "4 × 7 = 28, remainder 1 over 4 → 7 1/4.")
                ])
        ]),
        new("MATHS", 5, "Y5-M3", "Fractions, Decimals & Percentages", 3,
        [
            new("3.1", "Adding & Subtracting Fractions with Different Denominators", "UK NC Y5-F1",
                "Before adding or subtracting fractions with different denominators, convert them to equivalent fractions sharing a Common Denominator (lowest common multiple).",
                DiagramLibrary.FractionBarModel, "Converting 1/2 to 2/4 aligns slice sizes so numerators add cleanly.",
                "Common Denominator Rule", "Convert to same denominator FIRST → then add/subtract numerators", "Never add numerators until denominators match.",
                "Calculate 2/3 + 1/6.",
                [new("Step 1 · Common denominator", "LCM of 3 and 6 is 6"), new("Step 2 · Convert 2/3", "2/3 = 4/6"), new("Step 3 · Add", "4/6 + 1/6 = 5/6")],
                "Always simplify your final fraction if top and bottom share a factor.",
                [
                    new("Calculate 1/2 + 3/8.", ["7/8", "4/10", "5/8", "4/8"], 0, "1/2 = 4/8; 4/8 + 3/8 = 7/8."),
                    new("Calculate 5/6 - 1/3.", ["1/2", "4/3", "2/6", "4/6"], 0, "1/3 = 2/6; 5/6 - 2/6 = 3/6 = 1/2."),
                    new("Convert 17/5 to a mixed number.", ["3 2/5", "2 7/5", "3 1/5", "4 2/5"], 0, "17 ÷ 5 = 3 r 2 → 3 2/5."),
                    new("Convert 2 3/4 to an improper fraction.", ["11/4", "9/4", "10/4", "14/4"], 0, "(2 × 4) + 3 = 11 → 11/4.")
                ]),
            new("3.2", "Percentages as Fractions & Decimals", "UK NC Y5-F2",
                "'Per cent' means 'out of 100'. Therefore 35% = 35/100 = 0.35. Key benchmark equivalences (50% = 1/2, 25% = 1/4, 20% = 1/5, 10% = 1/10) let you solve percentage problems rapidly.",
                DiagramLibrary.FractionBarModel, "Percentages, fractions, and decimals are three ways of expressing the same proportion.",
                "FDP Conversions", "% → Decimal: ÷ 100  |  Decimal → %: × 100", "To convert a fraction to %, scale the denominator to 100.",
                "Convert 3/20 to a percentage and decimal.",
                [new("Step 1 · Scale denominator to 100", "20 × 5 = 100"), new("Step 2 · Multiply numerator", "3 × 5 = 15 → 15/100 = 15%"), new("Step 3 · Decimal", "15 ÷ 100 = 0.15")],
                "0.6 is 60% (NOT 6% — 6% is 0.06!).",
                [
                    new("Write 7/25 as a percentage.", ["28%", "7%", "14%", "35%"], 0, "Multiply top and bottom by 4: 28/100 = 28%."),
                    new("Which decimal equals 8%?", ["0.08", "0.8", "8.0", "0.008"], 0, "8 ÷ 100 = 0.08."),
                    new("What is 20% of 150?", ["30", "20", "15", "45"], 0, "10% is 15, so 20% = 30."),
                    new("Write 0.45 as a simplified fraction.", ["9/20", "45/10", "4/5", "9/25"], 0, "45/100 divided by 5 = 9/20.")
                ])
        ]),
        new("MATHS", 5, "Y5-M4", "Compound Area, Volume & Angles", 4,
        [
            new("4.1", "Area of Compound Shapes & Cuboid Volume", "UK NC Y5-ME1",
                "Split L-shaped compound polygons into two simple rectangles, find any missing edge lengths by subtracting opposite parallel edges, then add both areas. Volume of a cuboid = Length × Width × Height (cm³).",
                DiagramLibrary.AreaPerimeter, "Decompose compound rectilinear shapes into non-overlapping rectangles.",
                "Volume Formula", "Cuboid Volume = Length × Width × Height (cm³)", "Volume uses cubic units (cm³); area uses square units (cm²).",
                "Find the volume of a cuboid measuring 6 cm × 4 cm × 5 cm.",
                [new("Step 1 · Base area", "6 × 4 = 24 cm²"), new("Step 2 · Multiply by height", "24 × 5 = 120"), new("Step 3 · Units", "120 cm³")],
                "Always check all 3 dimensions use the same unit before multiplying.",
                [
                    new("Find the volume of a 5 cm × 3 cm × 4 cm cuboid.", ["60 cm³", "12 cm³", "47 cm³", "30 cm³"], 0, "5 × 3 × 4 = 60 cm³."),
                    new("What is the volume of a cube of side 4 cm?", ["64 cm³", "16 cm³", "48 cm³", "12 cm³"], 0, "4 × 4 × 4 = 64 cm³."),
                    new("An L-shape splits into a 6×4 cm rectangle and a 3×2 cm rectangle. Total area?", ["30 cm²", "24 cm²", "36 cm²", "15 cm²"], 0, "24 + 6 = 30 cm²."),
                    new("Approximately how many centimetres are in 1 inch (imperial)?", ["2.5 cm", "10 cm", "1 cm", "5 cm"], 0, "1 inch ≈ 2.54 cm (2.5 cm in KS2 UK curriculum).")
                ]),
            new("4.2", "Angles on a Straight Line (180°) & Around a Point (360°)", "UK NC Y5-G1",
                "Angles meeting on a straight line always sum to 180°. Angles meeting around a single full point always sum to 360°. Use subtraction from 180° or 360° to calculate missing angles without a protractor.",
                DiagramLibrary.AnglesParallel, "Straight-line supplementary pairs sum to 180°.",
                "Key Angle Sums", "Straight Line = 180°   |   Full Turn (Point) = 360°", "Never measure exam diagrams marked 'Not drawn accurately' — always calculate!",
                "Three angles meet on a straight line: 48°, 75°, and x. Find x.",
                [new("Step 1 · Add known angles", "48° + 75° = 123°"), new("Step 2 · Subtract from 180°", "180° - 123° = 57°")],
                "Double-check whether the line is straight (180°) or a full point (360°).",
                [
                    new("Two angles lie on a straight line. One is 127°. What is the other?", ["53°", "63°", "233°", "43°"], 0, "180° - 127° = 53°."),
                    new("Three angles meet at a point: 140°, 110°, and y. Find y.", ["110°", "70°", "90°", "120°"], 0, "360° - (140° + 110°) = 360° - 250° = 110°."),
                    new("A right angle (90°) is split into 34° and a. Find a.", ["56°", "66°", "146°", "46°"], 0, "90° - 34° = 56°."),
                    new("An angle between 180° and 360° is called:", ["Reflex", "Obtuse", "Acute", "Straight"], 0, "Reflex angles measure strictly between 180° and 360°.")
                ])
        ]),

        // ==================== YEAR 6 MATHS — SATs MASTERY (5 Topics, 13 Lessons) ====================
        new("MATHS", 6, "Y6-M1", "BIDMAS, Long Division & Arithmetic (SATs Paper 1)", 1,
        [
            new("1.1", "Order of Operations (BIDMAS)", "UK NC Y6-N1",
                "Mathematical expressions must be evaluated in strict priority order: Brackets, Indices (squares/cubes), Division & Multiplication (left-to-right), Addition & Subtraction (left-to-right).",
                DiagramLibrary.ColumnArithmetic, "Working one operation per line prevents BIDMAS errors in SATs Paper 1.",
                "BIDMAS Priority", "B (Brackets) → I (Indices) → D/M (Left-to-Right) → A/S (Left-to-Right)", "Division and Multiplication share equal priority — work left to right!",
                "Evaluate 4 + 3 × (10 - 6)².",
                [new("Step 1 · Brackets", "10 - 6 = 4 → 4 + 3 × 4²"), new("Step 2 · Indices", "4² = 16 → 4 + 3 × 16"), new("Step 3 · Multiply then Add", "3 × 16 = 48;  4 + 48 = 52")],
                "Do NOT add 4 + 3 first! Multiplication ALWAYS beats addition.",
                [
                    new("Calculate 5 + 4 × 6.", ["29", "54", "34", "24"], 0, "Multiply first: 4 × 6 = 24; 5 + 24 = 29."),
                    new("Calculate (18 - 6) ÷ 3 + 2.", ["6", "18", "4", "10"], 0, "Brackets: 12 ÷ 3 = 4; 4 + 2 = 6."),
                    new("Calculate 30 - 2 × 3².", ["12", "252", "18", "24"], 0, "Indices: 3² = 9; Multiply: 2×9 = 18; 30 - 18 = 12."),
                    new("Calculate 20 - 8 + 3.", ["15", "9", "11", "17"], 0, "Add & Subtract have equal priority — work left to right: 12 + 3 = 15.")
                ]),
            new("1.2", "Long Division by 2-Digit Numbers", "UK NC Y6-N2",
                "In UK Year 6 SATs, dividing by a 2-digit divisor (e.g. 16 or 23) is quickest when you first jot down a mini list of multiples of the divisor (1×, 2×, 4×, 5×, 10×) before subtracting chunks.",
                DiagramLibrary.MultiplicationArray, "Listing multiples of the divisor eliminates trial-and-error in long division.",
                "Long Division Method", "1. List divisor multiples → 2. Subtract largest fit → 3. Bring down next digit", "Check your answer with Quotient × Divisor = Dividend.",
                "Calculate 768 ÷ 24.",
                [new("Step 1 · Key multiples of 24", "1×24=24, 2×24=48, 3×24=72"), new("Step 2 · Divide 76 by 24", "3 × 24 = 72; remainder 4; bring down 8 → 48"), new("Step 3 · Divide 48 by 24", "48 ÷ 24 = 2 → Answer: 32")],
                "Always check the remainder after subtracting is strictly smaller than the divisor.",
                [
                    new("Calculate 576 ÷ 18.", ["32", "34", "28", "36"], 0, "18 × 30 = 540; 36 ÷ 18 = 2 → 32."),
                    new("Calculate 875 ÷ 25.", ["35", "34", "36", "33"], 0, "4 twenty-fives make 100 → 800÷25 = 32; 75÷25 = 3 → 35."),
                    new("Calculate 912 ÷ 16.", ["57", "56", "58", "54"], 0, "16 × 50 = 800; 112 ÷ 16 = 7 → 57."),
                    new("A school orders 432 pencils in packs of 12. How many packs?", ["36", "34", "38", "32"], 0, "12 × 30 = 360; 72 ÷ 12 = 6 → 36 packs.")
                ])
        ]),
        new("MATHS", 6, "Y6-M2", "Fractions, Ratio & Proportion", 2,
        [
            new("2.1", "Multiplying & Dividing Fractions", "UK NC Y6-F1",
                "To multiply two fractions, multiply numerators together and denominators together. To divide a fraction by a whole number (or another fraction), Keep-Change-Flip (multiply by the reciprocal).",
                DiagramLibrary.FractionBarModel, "Multiplying fractions finds a fraction OF a fraction.",
                "Fraction Ops", "a/b × c/d = (a×c)/(b×d)   |   a/b ÷ n = a / (b×n)", "Always simplify your answer by dividing top and bottom by their HCF.",
                "Calculate 3/4 × 2/5 and 4/5 ÷ 2.",
                [new("Step 1 · Multiply", "(3 × 2) / (4 × 5) = 6/20 = 3/10"), new("Step 2 · Divide by 2", "4/5 ÷ 2 = 4/10 = 2/5")],
                "When dividing by a whole number, NEVER multiply the numerator — multiply the denominator!",
                [
                    new("Calculate 2/3 × 3/5.", ["2/5", "6/8", "5/8", "1/5"], 0, "(2×3)/(3×5) = 6/15 = 2/5."),
                    new("Calculate 3/4 ÷ 3.", ["1/4", "9/4", "3/7", "1/12"], 0, "3/4 ÷ 3 = 3/12 = 1/4."),
                    new("Calculate 5/6 ÷ 2.", ["5/12", "10/6", "5/3", "3/6"], 0, "5/(6×2) = 5/12."),
                    new("Calculate 1/2 × 4/7.", ["2/7", "4/9", "5/14", "1/7"], 0, "4/14 simplifies to 2/7.")
                ]),
            new("2.2", "Ratio Sharing & Scale Factors", "UK NC Y6-R1",
                "A ratio compares parts to parts (e.g. 2 : 3 means 5 total parts). Divide the total quantity by the sum of ratio parts to find the value of 1 part, then multiply to find each share.",
                DiagramLibrary.RatioBarModel, "Bar model clearly splits £45 into 5 equal parts of £9 each (2:3 → £18 and £27).",
                "Unitary Ratio Method", "1 part = Total ÷ Sum of Ratio Parts", "Read carefully whether the given number is the TOTAL or ONE person's share!",
                "Share £72 in the ratio 5 : 3.",
                [new("Step 1 · Total parts", "5 + 3 = 8 parts"), new("Step 2 · Value of 1 part", "£72 ÷ 8 = £9"), new("Step 3 · Multiply shares", "5×£9 = £45  and  3×£9 = £27")],
                "Check your shares add back to the original total (£45 + £27 = £72).",
                [
                    new("Share £40 in the ratio 3 : 5.", ["£15 and £25", "£12 and £28", "£16 and £24", "£10 and £30"], 0, "8 parts → £5 each → £15 and £25."),
                    new("Red : Blue paint is 2 : 5. If there are 10 litres of Red, how much Blue?", ["25 litres", "14 litres", "20 litres", "35 litres"], 0, "2 parts = 10 L → 1 part = 5 L → 5 parts = 25 L."),
                    new("A shape is enlarged by scale factor 3. A side of 4.5 cm becomes:", ["13.5 cm", "7.5 cm", "12.5 cm", "1.5 cm"], 0, "4.5 × 3 = 13.5 cm."),
                    new("Simplify the ratio 18 : 24 fully.", ["3 : 4", "6 : 8", "9 : 12", "2 : 3"], 0, "Divide both sides by HCF 6 → 3 : 4.")
                ])
        ]),
        new("MATHS", 6, "Y6-M3", "Percentages & Introduction to Algebra", 3,
        [
            new("3.1", "SATs Percentages of Amounts (10%, 5%, 1% Building Blocks)", "UK NC Y6-P1",
                "Every non-calculator SATs percentage can be built quickly from 10% (÷10), 5% (half of 10%), 25% (÷4), and 1% (÷100).",
                DiagramLibrary.RatioBarModel, "Chunking percentages into 10%, 5%, and 1% makes mental checks effortless.",
                "Percentage Building Blocks", "10% = ÷10  |  5% = half of 10%  |  1% = ÷100", "Check reasonableness: 35% must be less than half (50%) of the amount!",
                "Find 35% of 240.",
                [new("Step 1 · Find 10%", "240 ÷ 10 = 24"), new("Step 2 · Find 30% and 5%", "30% = 3 × 24 = 72;  5% = half of 24 = 12"), new("Step 3 · Sum", "72 + 12 = 84")],
                "Don't confuse 15% with dividing by 15 — always build from 10% + 5%.",
                [
                    new("Find 15% of 320.", ["48", "32", "54", "42"], 0, "10% = 32; 5% = 16; 32 + 16 = 48."),
                    new("Find 25% of 180.", ["45", "36", "50", "40"], 0, "180 ÷ 4 = 45."),
                    new("Find 99% of 400.", ["396", "399", "360", "390"], 0, "1% of 400 = 4; 400 - 4 = 396."),
                    new("A £60 jacket has 20% off. What is the sale price?", ["£48", "£12", "£40", "£50"], 0, "20% of £60 = £12; £60 - £12 = £48.")
                ]),
            new("3.2", "Algebraic Expressions & Solving 2-Step Equations", "UK NC Y6-A1",
                "In algebra, letters represent unknown values (e.g. 3n means 3 × n). To solve an equation, apply the exact same inverse operation to BOTH sides to isolate the unknown.",
                DiagramLibrary.LinearGraph, "Balancing both sides keeps the equals sign true at every step.",
                "Balancing Method", "Undo + / - first, then undo × / ÷ on both sides", "Always substitute your answer back into the original equation to verify!",
                "Solve 4x + 7 = 35.",
                [new("Step 1 · Subtract 7 from both sides", "4x = 28"), new("Step 2 · Divide both sides by 4", "x = 7"), new("Step 3 · Check", "4(7) + 7 = 28 + 7 = 35 ✓")],
                "Remember 2a + 3a = 5a, and 4x means 4 × x (not 4 + x).",
                [
                    new("Solve 3x - 5 = 16.", ["x = 7", "x = 11", "x = 4", "x = 21"], 0, "Add 5 → 3x = 21; ÷ 3 → x = 7."),
                    new("If a = 4 and b = 5, find the value of 3a + 2b.", ["22", "19", "27", "14"], 0, "3(4) + 2(5) = 12 + 10 = 22."),
                    new("Solve y/4 + 2 = 7.", ["y = 20", "y = 36", "y = 9", "y = 12"], 0, "Subtract 2 → y/4 = 5; × 4 → y = 20."),
                    new("Write '5 less than twice n' algebraically.", ["2n - 5", "5 - 2n", "2(n - 5)", "n² - 5"], 0, "Twice n is 2n; 5 less is 2n - 5.")
                ])
        ]),
        new("MATHS", 6, "Y6-M4", "Triangles, Parallelograms, Angles & Mean Average", 4,
        [
            new("4.1", "Area of Triangles & Parallelograms; Angles in Polygons", "UK NC Y6-G1",
                "A parallelogram has Area = Base × Perpendicular Height. Every triangle is half a parallelogram, so Area = ½ × Base × Perpendicular Height. Interior angles of a triangle always sum to 180°, and a quadrilateral to 360°.",
                DiagramLibrary.AnglesParallel, "Use perpendicular height (at 90° to the base) — NEVER the slanted side!",
                "Geometry Formulae", "Triangle Area = ½ × b × h  |  Triangle angles = 180°  |  Quad = 360°", "Vertically opposite angles where two straight lines cross are always equal.",
                "Find the area of a triangle with base 12 cm and perpendicular height 7 cm.",
                [new("Step 1 · Formula", "Area = ½ × base × height"), new("Step 2 · Compute", "½ × 12 × 7 = 6 × 7 = 42 cm²")],
                "Forgetting to halve (÷2) for a triangle is the #1 Year 6 geometry error.",
                [
                    new("Find the area of a triangle with base 10 cm and height 9 cm.", ["45 cm²", "90 cm²", "19 cm²", "40 cm²"], 0, "½ × 10 × 9 = 45 cm²."),
                    new("Find the missing angle in a triangle with angles 64° and 52°.", ["64°", "74°", "54°", "116°"], 0, "180° - (64° + 52°) = 180° - 116° = 64°."),
                    new("What is the sum of interior angles in ANY quadrilateral?", ["360°", "180°", "540°", "270°"], 0, "Any quadrilateral splits into 2 triangles: 2 × 180° = 360°."),
                    new("A parallelogram has base 8 cm, slant edge 6 cm, perpendicular height 5 cm. Area?", ["40 cm²", "48 cm²", "30 cm²", "28 cm²"], 0, "Base × perpendicular height = 8 × 5 = 40 cm².")
                ]),
            new("4.2", "The Mean Average & Interpreting Pie Charts", "UK NC Y6-S1",
                "The mean is calculated by adding all data values together and dividing by how many values there are. In a pie chart, the full circle represents 360° (100% of the data).",
                DiagramLibrary.StatsChart, "Mean represents the fair-share level across all bars.",
                "Mean Formula", "Mean = (Sum of all values) ÷ (Count of values)", "To find a missing value from a known mean: Total = Mean × Count!",
                "Find the mean of 8, 12, 15, 9, and 16.",
                [new("Step 1 · Sum values", "8 + 12 + 15 + 9 + 16 = 60"), new("Step 2 · Divide by 5", "60 ÷ 5 = 12")],
                "Always count carefully how many numbers are in the list (including zeros!).",
                [
                    new("Find the mean of 6, 10, 14, and 18.", ["12", "14", "10", "48"], 0, "(6+10+14+18) ÷ 4 = 48 ÷ 4 = 12."),
                    new("The mean of 4 numbers is 9. Three of them are 7, 8, and 10. What is the 4th?", ["11", "9", "12", "10"], 0, "Total = 4 × 9 = 36; 36 - (7+8+10) = 11."),
                    new("In a pie chart of 40 pupils, a 90° sector represents how many pupils?", ["10", "9", "20", "15"], 0, "90° / 360° = 1/4; 1/4 of 40 = 10 pupils."),
                    new("What angle represents 20% on a pie chart?", ["72°", "20°", "90°", "36°"], 0, "20% of 360° = 0.2 × 360° = 72°.")
                ])
        ])
    ];
}
