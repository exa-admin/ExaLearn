namespace ExaLearn.Web.Data.Curriculum;

public static class MathsKs2Curriculum
{
    public static List<TopicSpec> GetTopics() =>
    [
        // ==================== YEAR 3 MATHS (6 Topics, 14 Lessons) ====================
        new("MATHS", 3, "Y3-M1", "Number & Place Value (to 1,000)", 1,
        [
            new("1.1", "Hundreds, Tens and Ones: What Each Digit Is Worth", "UK NC Y3-N1",
                "Which would you rather have: 7 pence or 700 pence? Both use the digit 7! In a 3-digit number, each digit has its own place: hundreds, tens or ones. The place tells you how much the digit is worth. Splitting a number into its hundreds, tens and ones is called partitioning. It makes adding and taking away in your head much easier.",
                LessonModels.Model("place-value-builder", Year3MathsNumberDiagrams.PlaceValueHundredsTensOnes, new { start = 748, targets = new[] { 305, 462, 590, 127, 830 } }), "Try it: press + and − to add or take away blocks, and watch the number change. Then press Give me a number to make and build it.",
                "The place tells you the value", "748 = 7 hundreds + 4 tens + 8 ones = 700 + 40 + 8", "A zero means that place is empty, so keep it in. 305 has no tens. Without the 0 it would say 35!",
                "Split 748 into hundreds, tens and ones. What is the digit 4 worth?",
                [new("Step 1 · Name each place", "Read from the left. The 7 is in the hundreds, the 4 is in the tens and the 8 is in the ones."), new("Step 2 · Say what each digit is worth", "7 hundreds are 700. 4 tens are 40. 8 ones are 8."), new("Step 3 · Check by adding", "700 + 40 + 8 = 748. That is the number we started with, so the 4 is worth 40.")],
                "Watch out: the 4 in 748 is not worth 4. It sits in the tens place, so it is worth 40.",
                [
                    new("What is the digit 6 worth in 649?", ["600", "60", "6", "64"], 0, "The 6 is in the hundreds place. 6 hundreds are 600."),
                    new("Which number is 500 + 80 + 3?", ["583", "538", "853", "5083"], 0, "5 hundreds, 8 tens and 3 ones make 583."),
                    new("What is 100 more than 472?", ["572", "482", "473", "372"], 0, "Adding 100 gives one more hundred. 4 hundreds become 5 hundreds: 572."),
                    new("Which number has 3 hundreds, 0 tens and 9 ones?", ["309", "39", "390", "903"], 0, "The 0 shows there are no tens. Keep it in the middle: 309."),
                    new("What is 10 more than 364?", ["374", "464", "365", "354"], 0, "Adding 10 gives one more ten. 6 tens become 7 tens: 374."),
                    new("In 925, which digit is in the tens place?", ["2", "9", "5", "0"], 0, "The places go hundreds, tens, ones. The middle digit, 2, is in the tens place.")
                ]),
            new("1.2", "Comparing and Ordering Numbers, and Counting in 4s, 8s, 50s and 100s", "UK NC Y3-N2",
                "Who has more football stickers: you with 485, or your friend with 458? To find out, compare the hundreds first. If they match, look at the tens, and then at the ones. You can also count in jumps of 4, 8, 50 or 100 by adding the same amount each time. Jump counting helps with times tables, money and measuring.",
                LessonModels.Model("y3-number-line-frog", Year3MathsNumberDiagrams.NumberLineCountingInEights, new { step = 8, pair = new[] { 485, 458 } }), "Try it: pick a jump size and hop the frog along the line. Guess each number before you land! Then choose Bigger or smaller? and tap the right number.",
                "Compare from the left: hundreds, then tens, then ones", "< means is less than     > means is greater than     = means is equal to", "The wide, open end of < and > always faces the bigger number: 485 > 458 and 458 < 485.",
                "Put 419, 398, 491 and 409 in order, smallest first.",
                [new("Step 1 · Look at the hundreds", "398 has 3 hundreds. The others all have 4 hundreds. So 398 is the smallest."), new("Step 2 · The hundreds match, so look at the tens", "409 has 0 tens, 419 has 1 ten and 491 has 9 tens. Fewer tens means a smaller number."), new("Step 3 · Write them in order", "398, 409, 419, 491. Check: each number is bigger than the one before it.")],
                "Watch out: do not start with the last digit. 458 ends in 8, but 485 is bigger, because its tens are bigger.",
                [
                    new("Which sign goes in the gap?  485 ___ 458", [">", "<", "=", "+"], 0, "Both have 4 hundreds. 485 has 8 tens and 458 has only 5 tens, so 485 is greater: 485 > 458."),
                    new("Count in 50s: 250, 300, 350, ___", ["400", "360", "450", "355"], 0, "Each jump adds 50. 350 + 50 = 400."),
                    new("Count in 8s: 32, 40, 48, ___", ["56", "54", "58", "52"], 0, "Each jump adds 8. 48 + 8 = 56."),
                    new("Which number is the smallest?", ["207", "270", "702", "217"], 0, "207, 217 and 270 all have 2 hundreds. 207 has 0 tens, the fewest, so it is the smallest."),
                    new("Count in 4s: 12, 16, 20, ___", ["24", "22", "28", "21"], 0, "Each jump adds 4. 20 + 4 = 24."),
                    new("Count in 100s: 340, 440, 540, ___", ["640", "550", "600", "541"], 0, "Each jump adds 100. Only the hundreds digit changes: 540 becomes 640.")
                ])
        ]),
        new("MATHS", 3, "Y3-M2", "Addition & Subtraction (3-Digit Column Methods)", 2,
        [
            new("2.1", "Column Addition: Swapping Ten Ones for One Ten", "UK NC Y3-A1",
                "You have 368 marbles and win 257 more. How many do you have now? Big sums like this are easier in columns. Write ones under ones, tens under tens and hundreds under hundreds. Add the ones first. If a column makes 10 or more, swap ten of them for 1 in the next column. This swap is called regrouping.",
                LessonModels.Model("y3-column-add", Year3MathsNumberDiagrams.ColumnAdditionRegrouping, new { a = 368, b = 257 }), "Try it: count the blocks in the blue column. If there are 10 or more, press Swap 10 for 1. If not, press Write the digit. Work from the ones to the hundreds.",
                "Regrouping: swap ten for one", "10 ones = 1 ten          10 tens = 1 hundred", "Write the little carried 1 in the next column straight away. Then you will not forget to add it.",
                "Work out 368 + 257 in columns.",
                [new("Step 1 · Add the ones", "8 + 7 = 15 ones. That is 1 ten and 5 ones. Write 5 and carry the 1 ten."), new("Step 2 · Add the tens", "6 + 5 = 11, and the carried 1 makes 12 tens. That is 1 hundred and 2 tens. Write 2 and carry the 1 hundred."), new("Step 3 · Add the hundreds", "3 + 2 = 5, and the carried 1 makes 6 hundreds. Write 6."), new("Step 4 · Read and check", "368 + 257 = 625. Check: 370 + 260 is 630, so 625 looks about right.")],
                "Watch out: always start with the ones, on the right. If you start with the hundreds, the swaps get in a muddle.",
                [
                    new("Work out 247 + 135.", ["382", "372", "3712", "392"], 0, "7 + 5 = 12, so write 2 and carry 1. Then 4 + 3 + 1 = 8 tens, and 2 + 1 = 3 hundreds. The answer is 382."),
                    new("Work out 486 + 259.", ["745", "635", "735", "645"], 0, "6 + 9 = 15: write 5, carry 1. 8 + 5 + 1 = 14: write 4, carry 1. 4 + 2 + 1 = 7. The answer is 745."),
                    new("You add the ones in 247 + 135 and get 12. What do you do?", ["Write 2 and carry 1 ten", "Write 12 in the ones column", "Write 1 and carry 2", "Write 2 and leave out the 1"], 0, "12 ones are 1 ten and 2 ones. The 2 stays in the ones column and the ten moves to the tens."),
                    new("A school has 356 girls and 327 boys. How many children is that?", ["683", "673", "783", "693"], 0, "6 + 7 = 13: write 3, carry 1. 5 + 2 + 1 = 8 tens. 3 + 3 = 6 hundreds. That makes 683 children."),
                    new("What is 390 + 40?", ["430", "330", "394", "790"], 0, "9 tens + 4 tens = 13 tens. That is 1 hundred and 3 tens, so 390 + 40 = 430."),
                    new("528 + ___ = 600. What is the missing number?", ["72", "82", "172", "78"], 0, "528 + 2 = 530, and 530 + 70 = 600. Altogether you added 72.")
                ]),
            new("2.2", "Column Subtraction: Exchanging a Ten for Ten Ones", "UK NC Y3-A2",
                "You have 542 stickers and give 167 away. How many are left? Write the numbers in columns and take away the ones first. Sometimes the top digit is too small. Then you exchange: break 1 ten into 10 ones, or 1 hundred into 10 tens. The number is still worth the same, but now you can take away.",
                LessonModels.Model("y3-column-subtract", Year3MathsNumberDiagrams.ColumnSubtractionExchange, new { a = 542, b = 167 }), "Try it: look at the blue column. If you have enough blocks, press Take away. If you do not, press Exchange and watch one ten break into ten ones.",
                "Exchange when the top digit is too small", "1 ten = 10 ones          1 hundred = 10 tens", "Check by adding. Your answer plus the number you took away should make the number you started with.",
                "Work out 542 − 167 in columns.",
                [new("Step 1 · Take away the ones", "2 is smaller than 7, so exchange 1 ten for 10 ones. Now 12 − 7 = 5. There are 3 tens left."), new("Step 2 · Take away the tens", "3 is smaller than 6, so exchange 1 hundred for 10 tens. Now 13 − 6 = 7. There are 4 hundreds left."), new("Step 3 · Take away the hundreds", "4 − 1 = 3. The answer is 375."), new("Step 4 · Check by adding", "375 + 167 = 542. That is the number we started with, so the answer is right.")],
                "Watch out: do not turn the digits round. For 2 − 7 you cannot do 7 − 2 instead. Exchange first.",
                [
                    new("Work out 435 − 128.", ["307", "313", "317", "297"], 0, "5 is smaller than 8, so exchange a ten: 15 − 8 = 7. Then 2 − 2 = 0 tens and 4 − 1 = 3 hundreds. The answer is 307."),
                    new("Work out 563 − 281.", ["282", "322", "382", "844"], 0, "3 − 1 = 2. 6 tens is smaller than 8 tens, so exchange a hundred: 16 − 8 = 8. Then 4 − 2 = 2. The answer is 282."),
                    new("A book has 320 pages. Maya has read 145 pages. How many pages are left?", ["175", "225", "185", "275"], 0, "320 has no ones and too few tens, so you exchange twice. 10 − 5 = 5 ones, then 11 − 4 = 7 tens, then 2 − 1 = 1 hundred. 175 pages are left."),
                    new("Which adding sum checks 512 − 238 = 274?", ["274 + 238 = 512", "512 + 274 = 238", "512 + 238 = 274", "274 + 512 = 238"], 0, "Add the answer to the number you took away. You should get back to the start: 274 + 238 = 512."),
                    new("In 453 − 126, which column needs an exchange?", ["The ones", "The tens", "The hundreds", "None of them"], 0, "In the ones, 3 is smaller than 6, so you exchange a ten. The tens and hundreds have enough.")
                ])
        ]),
        new("MATHS", 3, "Y3-M3", "Multiplication & Division (3, 4 & 8 Tables)", 3,
        [
            new("3.1", "The 3, 4 and 8 Times Tables, and Multiplying Bigger Numbers", "UK NC Y3-MD1",
                "A spider has 8 legs. How many legs do 6 spiders have? You could count every leg, but times tables are much quicker. Multiplying means adding equal groups: 6 × 8 is 6 groups of 8. Here is a trick: 4 times is double 2 times, and 8 times is double 4 times. For a bigger number like 23 × 4, split it into tens and ones and multiply each part.",
                LessonModels.Model("y3-times-array", Year3MathsNumberDiagrams.TimesTableArray, new { table = 4, rows = 3 }), "Try it: choose a times table and add rows of dots. Count on each time you add a row. In the 8 times table, spot the two lots of 4.",
                "Doubling links the 2, 4 and 8 times tables", "6 × 2 = 12          6 × 4 = 24          6 × 8 = 48", "Double the 2 times answer to get 4 times. Double again to get 8 times. And 3 × 4 gives the same answer as 4 × 3.",
                "Work out 23 × 4 by splitting 23 into tens and ones.",
                [new("Step 1 · Split the number", "23 is 20 and 3. Two small parts are easier to multiply than one big number."), new("Step 2 · Multiply the tens", "20 is 2 tens. 2 tens × 4 = 8 tens, so 20 × 4 = 80."), new("Step 3 · Multiply the ones", "3 × 4 = 12. Use your 4 times table for this small part."), new("Step 4 · Add the two answers", "80 + 12 = 92. So 23 × 4 = 92.")],
                "Watch out: 20 × 4 is 80, not 8. The 2 means 2 tens, so the answer is 8 tens.",
                [
                    new("What is 7 × 8?", ["56", "54", "64", "48"], 0, "7 × 4 = 28, and double 28 is 56. So 7 × 8 = 56."),
                    new("If 4 × 9 = 36, what is 8 × 9?", ["72", "45", "40", "63"], 0, "8 is double 4, so double the answer. Double 36 is 72."),
                    new("Each box holds 4 cakes. How many cakes are in 7 boxes?", ["28", "11", "24", "32"], 0, "7 boxes of 4 is 7 × 4. Count in 4s seven times: 4, 8, 12, 16, 20, 24, 28."),
                    new("What is 3 × 8?", ["24", "11", "21", "32"], 0, "3 groups of 8 are 8 + 8 + 8 = 24."),
                    new("Work out 26 × 3.", ["78", "618", "68", "29"], 0, "Split 26 into 20 and 6. 20 × 3 = 60 and 6 × 3 = 18. Then 60 + 18 = 78."),
                    new("Work out 45 × 4.", ["180", "160", "1620", "49"], 0, "Split 45 into 40 and 5. 40 × 4 = 160 and 5 × 4 = 20. Then 160 + 20 = 180.")
                ]),
            new("3.2", "Dividing into Equal Groups, and Remainders", "UK NC Y3-MD2",
                "You have 14 sweets and each party bag holds 4. How many bags can you fill? Dividing means splitting into equal groups. It is the opposite of multiplying, so your times tables help. Sometimes a few are left over and cannot make a full group. The part left over is called the remainder.",
                LessonModels.Model("y3-sweet-bags", Year3MathsNumberDiagrams.SweetsInBagsRemainder, new { total = 14, size = 4 }), "Try it: press Fill a bag to put sweets into equal bags. When you cannot fill another bag, press No more full bags. The sweets left in the pile are the remainder.",
                "Check a division by multiplying", "14 ÷ 4 = 3 remainder 2     because     3 × 4 = 12     and     12 + 2 = 14", "The remainder is always smaller than the group size. If it is not, you can make another group!",
                "22 children get into teams of 4. How many full teams are there? How many children are left over?",
                [new("Step 1 · Count in 4s", "4, 8, 12, 16, 20. The next number, 24, is more than 22. So stop at 20."), new("Step 2 · Count the groups", "You said five numbers, so 20 is 5 lots of 4. There are 5 full teams."), new("Step 3 · Find the left-overs", "22 − 20 = 2. Two children are left over, so the remainder is 2."), new("Step 4 · Check by multiplying", "5 × 4 = 20, and 20 + 2 = 22. So 22 ÷ 4 = 5 remainder 2.")],
                "Watch out: if your remainder is as big as the group size, you can make one more group. Keep going!",
                [
                    new("What is 24 ÷ 3?", ["8", "6", "9", "21"], 0, "Count in 3s until you reach 24. That takes 8 jumps, because 8 × 3 = 24."),
                    new("What is 64 ÷ 8?", ["8", "7", "9", "56"], 0, "8 × 8 = 64, so 64 shared into groups of 8 makes 8 groups."),
                    new("What is 38 ÷ 4?", ["9 r 2", "8 r 6", "9 r 1", "10 r 2"], 0, "9 × 4 = 36, and 38 − 36 = 2 left over. The answer is 9 remainder 2."),
                    new("30 apples are packed into bags of 4. How many FULL bags can you make?", ["7", "8", "6", "2"], 0, "7 × 4 = 28, with 2 apples left over. 2 apples cannot fill a bag, so there are 7 full bags."),
                    new("Which times table fact helps you work out 32 ÷ 4?", ["8 × 4 = 32", "32 × 4 = 128", "4 + 28 = 32", "32 − 4 = 28"], 0, "Dividing is the opposite of multiplying. 8 lots of 4 make 32, so 32 ÷ 4 = 8."),
                    new("17 sweets are shared into bags of 3. How many sweets are left over?", ["2", "5", "3", "1"], 0, "5 × 3 = 15, and 17 − 15 = 2. Two sweets are left over.")
                ])
        ]),
        new("MATHS", 3, "Y3-M4", "Fractions (Bar Models & Same-Denominator Ops)", 4,
        [
            new("4.1", "Equivalent Fractions: Same Amount, Different Pieces", "UK NC Y3-F1",
                "Would you rather have half a pizza, or two quarters of the same pizza? It is a trick question: they are the same amount! A fraction tells you how much of a whole you have. The bottom number, the denominator, says how many equal pieces the whole is cut into. The top number, the numerator, says how many of those pieces you have. Fractions that look different but cover the same amount are called equivalent fractions.",
                LessonModels.Model("y3-fraction-wall", Year3MathsShapeDiagrams.FractionWallHalvesQuartersEighths, new { top = new[] { 1, 2 }, bottom = 4 }), "Try it: tap pieces to shade them, and press − or + to change how many pieces a bar has. When both shadings stop at the red line, the fractions are equal. Then press Give me one to try.",
                "Equivalent fractions cover the same amount", "1/2 = 2/4 = 4/8          1/3 = 2/6", "Cut every piece in half and you get twice as many pieces, and twice as many shaded. The amount stays the same.",
                "Use a bar to find the missing number: 1/3 = ?/6.",
                [new("Step 1 · Draw a bar in thirds", "Cut a bar into 3 equal pieces and shade 1 of them. That shows 1/3."), new("Step 2 · Cut every piece in half", "Now the bar has 6 equal pieces. Each third has become 2 sixths."), new("Step 3 · Count the shaded pieces", "2 of the 6 pieces are shaded. So 1/3 = 2/6."), new("Step 4 · Check with the numbers", "The bottom number doubled from 3 to 6. The top number doubled from 1 to 2. Both doubled, so the amount is the same.")],
                "Watch out: adding 1 to the top and the bottom does not work. 1/2 and 2/3 are not equal. Check with a bar!",
                [
                    new("Which fraction is equal to 1/2?", ["2/4", "1/4", "2/3", "1/3"], 0, "Cut each half into 2 and you get quarters. So 1 half is the same as 2 quarters."),
                    new("Find the missing number: 1/4 = ?/8", ["2", "1", "5", "4"], 0, "Cut each quarter into 2 and you get eighths. So 1 quarter is 2 eighths: 1/4 = 2/8."),
                    new("Find the missing number: 2/3 = ?/6", ["4", "2", "5", "3"], 0, "Each third cuts into 2 sixths. So 2 thirds make 4 sixths: 2/3 = 4/6."),
                    new("Which two fractions are equal?", ["2/6 and 1/3", "2/6 and 1/2", "1/3 and 1/6", "2/6 and 2/3"], 0, "Cut each third into 2 and you get sixths. 1 third is 2 sixths, so 2/6 = 1/3."),
                    new("Mia eats 1/2 of a pizza cut into 8 equal slices. How many slices does she eat?", ["4", "2", "1", "8"], 0, "Half of 8 slices is 4 slices. So 1/2 of the pizza is 4/8 of it.")
                ]),
            new("4.2", "Adding and Taking Away Fractions with the Same Denominator", "UK NC Y3-F2",
                "A chocolate bar snaps into 8 equal pieces. You eat 3 pieces, then 2 more. How much have you eaten? Each piece is one eighth, so you have eaten 5 eighths, or 5/8. When fractions have the same denominator (bottom number), the pieces are all the same size. So you add or take away the top numbers, and the bottom number stays the same.",
                LessonModels.Model("y3-chocolate-fractions", Year3MathsShapeDiagrams.ChocolateBarAddingEighths, new { parts = 8, first = 3, second = 2, mode = "add" }), "Try it: press + and − to add orange pieces to the blue ones, and watch the sum change. Choose Take away to eat some pieces instead. Then press Give me one to try and find the missing part.",
                "Same bottom number? Add or take away the top numbers", "3/8 + 2/8 = 5/8          7/9 − 4/9 = 3/9", "The bottom number tells you the size of the pieces. Adding or eating pieces does not change their size, so the bottom number stays the same.",
                "Work out 3/8 + 4/8.",
                [new("Step 1 · Check the bottom numbers", "Both fractions are eighths. The pieces are the same size, so you can add them."), new("Step 2 · Add the top numbers", "3 eighths and 4 more eighths make 7 eighths, because 3 + 4 = 7."), new("Step 3 · Keep the bottom number", "The pieces are still eighths, so 8 stays at the bottom. 3/8 + 4/8 = 7/8."), new("Step 4 · Check with a picture", "Shade 3 pieces of a bar of 8, then 4 more. You have shaded 7 of the 8 pieces.")],
                "Watch out: do not add the bottom numbers. 3/8 + 4/8 is not 7/16. The pieces are still eighths, so the answer is 7/8.",
                [
                    new("Work out 2/7 + 3/7.", ["5/7", "5/14", "6/7", "1/7"], 0, "2 sevenths and 3 more sevenths make 5 sevenths. The bottom number stays 7."),
                    new("Work out 7/9 − 4/9.", ["3/9", "11/9", "4/9", "3/18"], 0, "Take 4 ninths away from 7 ninths. 7 − 4 = 3, so 3/9 is left."),
                    new("What must you add to 5/8 to make one whole?", ["3/8", "5/8", "8/8", "3/16"], 0, "One whole bar is 8/8. 5 + 3 = 8, so you need 3/8 more."),
                    new("Sam has 4/10 of a cake. He is given 5/10 more. How much cake does he have now?", ["9/10", "9/20", "1/10", "20/10"], 0, "4 tenths and 5 more tenths make 9 tenths: 9/10."),
                    new("A pizza has 6 equal slices. You eat 2/6 of it. How much is left?", ["4/6", "2/6", "6/6", "3/6"], 0, "The whole pizza is 6/6. Take away 2/6 and 4/6 is left, because 6 − 2 = 4.")
                ])
        ]),
        new("MATHS", 3, "Y3-M5", "Measurement, Perimeter & Time", 5,
        [
            new("5.1", "Measuring Length in mm, cm and m, and Perimeter", "UK NC Y3-ME1",
                "How long is your pencil, and how far is it round the playground? We measure length in millimetres (mm), centimetres (cm) and metres (m). A millimetre is tiny: it is the smallest gap on your ruler. 10 mm make 1 cm, and 100 cm make 1 m. The perimeter of a shape is the distance all the way round its edge. You find it by adding up the lengths of all its sides.",
                LessonModels.Model("y3-fence-ruler", Year3MathsShapeDiagrams.FencePerimeterRectangle, new { length = 5, width = 3, ribbon = 34 }), "Try it: press − and + to change the field, then press Count round the edge and count the fence with the red dot. Choose Measure a ribbon to make a ribbon in cm and mm. Press Give me one to try for a challenge.",
                "Perimeter means all the way round", "10 mm = 1 cm          100 cm = 1 m          Perimeter = add up every side", "A rectangle has 4 sides, and opposite sides are the same length. Add all 4 sides, even if only 2 lengths are written on it.",
                "Find the perimeter of a rectangle 9 cm long and 4 cm wide.",
                [new("Step 1 · List all 4 sides", "A rectangle has two long sides and two short sides. So the sides are 9 cm, 4 cm, 9 cm and 4 cm."), new("Step 2 · Add the long sides", "9 + 9 = 18 cm. Adding in pairs keeps the sum easy."), new("Step 3 · Add the short sides", "4 + 4 = 8 cm."), new("Step 4 · Add the two totals", "18 + 8 = 26. The perimeter is 26 cm.")],
                "Watch out: a rectangle has 4 sides, even when only 2 lengths are written on it. Add all 4!",
                [
                    new("How many centimetres is 3 m 45 cm?", ["345 cm", "3045 cm", "48 cm", "75 cm"], 0, "1 m is 100 cm, so 3 m is 300 cm. 300 + 45 = 345 cm."),
                    new("What is the perimeter of a square with sides of 7 cm?", ["28 cm", "49 cm", "14 cm", "21 cm"], 0, "A square has 4 equal sides. 7 + 7 + 7 + 7 = 28 cm."),
                    new("How many millimetres are in 6 cm?", ["60 mm", "6 mm", "600 mm", "16 mm"], 0, "1 cm is 10 mm. So 6 cm is 6 lots of 10 mm, which is 60 mm."),
                    new("A triangle has sides of 8 cm, 6 cm and 5 cm. What is its perimeter?", ["19 cm", "14 cm", "13 cm", "11 cm"], 0, "A triangle has 3 sides, so add all 3: 8 + 6 + 5 = 19 cm."),
                    new("A ribbon is 1 m long. You cut off 30 cm. How much ribbon is left?", ["70 cm", "130 cm", "20 cm", "7 cm"], 0, "1 m is 100 cm. 100 − 30 = 70, so 70 cm is left.")
                ]),
            new("5.2", "Telling the Time to the Minute, and the 24-Hour Clock", "UK NC Y3-ME2",
                "What time does your school day end? On a clock, the short hand points to the hour and the long hand shows the minutes. There are 60 minutes in 1 hour and 24 hours in a day. Times from midnight to midday are am, and times after midday are pm. The 24-hour clock keeps counting after 12 midday, so 1 pm is 13:00 and 4:25 pm is 16:25.",
                LessonModels.Model("y3-clock", Year3MathsShapeDiagrams.ClockTwentyFivePastFour, new { start = 985 }), "Try it: press the minute and hour buttons and watch both hands move. Read the time in words, as 12-hour time and as 24-hour time. Then press Give me one to try and set the clock.",
                "For pm times from 1 pm, add 12 to the hour", "1 hour = 60 minutes     1 day = 24 hours     4:25 pm = 16:25     12:30 pm = 12:30", "To read the minutes, count in 5s round the clock to the long hand: 5, 10, 15... Then count on in 1s for the small marks.",
                "A film starts at 14:35 and ends at 16:10. How long is the film?",
                [new("Step 1 · Jump to the next o'clock", "From 14:35 to 15:00 is 25 minutes, because 35 + 25 = 60."), new("Step 2 · Jump the whole hours", "From 15:00 to 16:00 is 1 hour."), new("Step 3 · Jump the last minutes", "From 16:00 to 16:10 is 10 minutes."), new("Step 4 · Add up the jumps", "25 minutes + 1 hour + 10 minutes = 1 hour and 35 minutes.")],
                "Watch out: an hour has 60 minutes, not 100. So do not take away times like normal numbers. Count on to the next o'clock instead.",
                [
                    new("What is 4:25 pm on the 24-hour clock?", ["16:25", "14:25", "04:25", "18:25"], 0, "4:25 pm is after 1 pm, so add 12 to the hour. 4 + 12 = 16, so it is 16:25."),
                    new("How many minutes are in 2 hours 15 minutes?", ["135 minutes", "215 minutes", "115 minutes", "35 minutes"], 0, "2 hours are 60 + 60 = 120 minutes. 120 + 15 = 135 minutes."),
                    new("The long hand points to 4 and the short hand is just past 7. What time is it?", ["20 minutes past 7", "4 minutes past 7", "20 minutes past 8", "7 minutes past 4"], 0, "The long hand on 4 means 4 lots of 5 minutes, which is 20 minutes. The short hand is just past 7, so it is 20 minutes past 7."),
                    new("A film starts at 13:45 and lasts 1 hour 30 minutes. When does it end?", ["15:15", "14:75", "15:25", "14:15"], 0, "13:45 plus 1 hour is 14:45. 30 more minutes takes you past 15:00 to 15:15."),
                    new("What time is 19:00 on the 12-hour clock?", ["7 pm", "9 pm", "7 am", "1 pm"], 0, "Take 12 away from the hour: 19 − 12 = 7. It is after midday, so it is 7 pm."),
                    new("Which month has 30 days?", ["April", "July", "August", "January"], 0, "April, June, September and November have 30 days. July, August and January have 31.")
                ])
        ]),
        new("MATHS", 3, "Y3-M6", "Geometry (Angles & Lines) & Statistics", 6,
        [
            new("6.1", "Right, Acute and Obtuse Angles; Parallel and Perpendicular Lines", "UK NC Y3-G1",
                "Look at the corner of a book. It makes a square corner, called a right angle. An angle is the amount of turn between two lines that meet. An angle smaller than a right angle is acute, and an angle bigger than a right angle is obtuse. Lines that never meet, like train tracks, are parallel. Lines that meet at a right angle are perpendicular.",
                LessonModels.Model("y3-angle-maker", Year3MathsShapeDiagrams.AnglesAndLines, new { angle = 60 }), "Try it: press Open wider and Close a bit to move the blue arm. Use the orange square to check for a right angle. Then choose Sort the lines and tap each pair to find parallel and perpendicular lines.",
                "Compare every angle with a right angle", "Acute: smaller than a right angle     Right angle: a square corner     Obtuse: bigger than a right angle", "A right angle is a quarter turn. 2 right angles make a half turn, 3 make three quarters of a turn, and 4 make a whole turn.",
                "Sort these into acute, right and obtuse: the corner of a door, the tip of a pizza slice, and a laptop opened wide.",
                [new("Step 1 · Make a right-angle checker", "Fold a scrap of paper in half. Fold it again so the fold lies on top of itself. The new corner is a right angle."), new("Step 2 · Check the door", "The checker fits the corner of the door exactly. So it is a right angle."), new("Step 3 · Check the pizza tip", "The pizza tip is narrower than the checker. Smaller than a right angle means acute."), new("Step 4 · Check the laptop", "The laptop opens wider than the checker. Bigger than a right angle means obtuse.")],
                "Watch out: longer arms do not make a bigger angle. An angle's size is how far the arms are opened, not how long they are.",
                [
                    new("Which of these describes an obtuse angle?", ["Bigger than a right angle", "Smaller than a right angle", "A square corner", "Two lines that never meet"], 0, "Obtuse angles are opened wider than a right angle. Angles smaller than a right angle are acute."),
                    new("How many right angles make a whole turn?", ["4", "2", "3", "1"], 0, "Each right angle is a quarter turn. 4 quarter turns make a whole turn."),
                    new("Lines that meet at a right angle are called:", ["Perpendicular lines", "Parallel lines", "Acute lines", "Curved lines"], 0, "Perpendicular lines meet or cross at a square corner, like two edges of a book."),
                    new("Railway tracks stay the same distance apart and never meet. They are:", ["Parallel lines", "Perpendicular lines", "An acute angle", "A right angle"], 0, "Lines that always stay the same distance apart and never meet are parallel."),
                    new("You make a half turn. How many right angles have you turned?", ["2", "1", "4", "3"], 0, "A half turn is 2 quarter turns, so it is 2 right angles. You end up facing the other way.")
                ]),
            new("6.2", "Reading Bar Charts, Pictograms and Tables", "UK NC Y3-S1",
                "Your class votes for its favourite pet. How can you show everyone the results? A table lists each pet with its number of votes. A pictogram uses little pictures, and a key tells you how many each picture stands for. A bar chart uses bars: the taller the bar, the more votes. Always read the key or the scale first, so you count the right amount.",
                LessonModels.Model("y3-pet-chart", Year3MathsShapeDiagrams.PetPictogramAndBarChart, new { counts = new[] { 6, 4, 3, 5 }, view = "pictogram" }), "Try it: press + and − to change the votes, and watch the chart and the table change. Switch between Pictogram and Bar chart. Then press Give me one to try to copy a table or answer a question.",
                "Read the key or the scale first", "Key: 1 circle = 2 pets, so half a circle = 1 pet", "A picture or a square on a chart does not always stand for 1. Check what one stands for, then count in that number.",
                "In a pictogram, 1 book picture stands for 4 books. Class 3 has 3 and a half pictures. How many books is that?",
                [new("Step 1 · Read the key", "One picture stands for 4 books, so count in 4s."), new("Step 2 · Count the whole pictures", "3 whole pictures are 4, 8, 12. That is 12 books."), new("Step 3 · Work out the half picture", "Half of 4 is 2, so the half picture stands for 2 books."), new("Step 4 · Add them together", "12 + 2 = 14. Class 3 has 14 books.")],
                "Watch out: do not just count the pictures. 3 pictures are not 3 books when each picture stands for 4.",
                [
                    new("In a pictogram, 1 smiley stands for 10 children. There are 4 and a half smileys. How many children is that?", ["45", "4", "50", "40"], 0, "4 smileys are 40 children. Half of 10 is 5. 40 + 5 = 45."),
                    new("A bar stops halfway between 12 and 16 on the scale. What number does it show?", ["14", "13", "15", "12"], 0, "Halfway between 12 and 16 is 14. It is 2 more than 12 and 2 less than 16."),
                    new("Class A read 34 books and Class B read 19 books. How many more books did Class A read?", ["15", "53", "25", "14"], 0, "Take the smaller number from the bigger one: 34 − 19 = 15."),
                    new("A table shows Dogs 6, Cats 4 and Fish 3. How many pets is that altogether?", ["13", "10", "7", "12"], 0, "Add all three numbers: 6 + 4 + 3 = 13 pets."),
                    new("On a bar chart of votes, the cats bar is the tallest. What does that tell you?", ["Cats got the most votes", "Cats got the fewest votes", "Cats are the biggest pets", "Every pet got the same votes"], 0, "The taller the bar, the bigger the number. So the tallest bar shows the most votes.")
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
