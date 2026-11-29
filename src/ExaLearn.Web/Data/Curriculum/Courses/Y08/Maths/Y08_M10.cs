namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Statistics: frequency tables, pie charts and scatter graphs.</summary>
public static class Y08_M10
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M10",
        Title: "Statistics: Frequency Tables, Pie Charts & Scatter Graphs",
        DisplayOrder: 10,
        Lessons:
        [
            new LessonSpec(
                Code: "10.1",
                Title: "Averages and Range from Frequency Tables",
                SpecRef: "National Curriculum KS3 · Statistics: mean, median, mode and range from frequency tables",
                ConceptSummary: """
                    A frequency table records repeated values neatly. Each row gives a value x and its frequency f, the number of times that value occurs. In a table of goals scored in 20 matches, the row 1 | 7 means seven matches ended with exactly 1 goal, so that single row stands for seven separate data values.

                    For the mean, multiply each value by its frequency to get fx, add these to get Σfx (the total of all the data), then divide by Σf (how many data values there are). Here Σfx = 0 + 7 + 10 + 9 + 4 = 30, so the mean is 30 ÷ 20 = 1.5 goals. For the median, find its position, (n + 1) ÷ 2 = 10.5, then keep a running total of the frequencies (4, 11, 16, 19, 20): the 10th and 11th values are both 1, so the median is 1. The mode is the value with the highest frequency, 1 goal, and the range is the largest value minus the smallest, 4 − 0 = 4.

                    Key words: frequency (how often a value occurs), Σ (the sum of), running total (the frequencies added up row by row).
                    """,
                DiagramSvg: GoalsFrequencyTable,
                DiagramCaption: "Each row stands for several matches: multiply across to get f × x, then add down. The running total reaches 11 in the highlighted row, so the 10th and 11th values are both 1 goal.",
                KeyRuleLabel: "Averages from a frequency table",
                KeyRuleFormula: "Mean = Σfx ÷ Σf     Median position = (n + 1) ÷ 2",
                KeyRuleNote: "n = Σf, the total frequency. The mode is the value with the highest frequency, not the frequency itself. Range = largest value − smallest value.",
                ExamplePrompt: "A football team recorded the goals it scored in 20 matches: 0 goals in 4 matches, 1 goal in 7, 2 goals in 5, 3 goals in 3 and 4 goals in 1. Find the mean, median, mode and range.",
                Steps:
                [
                    new("Step 1 · Total frequency", "Σf = 4 + 7 + 5 + 3 + 1 = 20 matches"),
                    new("Step 2 · Find Σfx", "fx = 0, 7, 10, 9, 4  so  Σfx = 30"),
                    new("Step 3 · Mean", "30 ÷ 20 = 1.5 goals"),
                    new("Step 4 · Median", "(20 + 1) ÷ 2 = 10.5; totals 4, 11, so the 10th and 11th are 1: median = 1"),
                    new("Step 5 · Mode and range", "Mode = 1 goal (f = 7); range = 4 − 0 = 4 goals")
                ],
                CommonPitfall: "Dividing Σfx by the number of rows (30 ÷ 5 = 6) instead of by the number of matches (30 ÷ 20 = 1.5). A mean of 6 goals is bigger than any value in the table, which shows it must be wrong. Also, the mode is the value with the highest frequency (1 goal), not that frequency (7).",
                Questions:
                [
                    new("In a frequency table with columns x, f and fx, what does Σfx tell you?",
                        ["The total of all the data values", "How many data values there are", "The mean of the data", "The number of rows in the table"], 0,
                        "Each fx is a value multiplied by how often it occurs, so adding them gives the total of every data value. How many values there are is Σf, not Σfx."),
                    new("Pupils were asked how many pets they own: 0 pets (6 pupils), 1 pet (9 pupils), 2 pets (4 pupils), 3 pets (1 pupil). What is the mode?",
                        ["9 pets", "1 pet", "3 pets", "0 pets"], 1,
                        "The highest frequency is 9, and it belongs to the value 1 pet, so the mode is 1 pet. Giving 9 is the classic trap: 9 is how many pupils, not how many pets."),
                    new("To find the mean from a frequency table, you divide Σfx by...",
                        ["the number of rows in the table", "the largest frequency", "the total frequency, Σf", "the largest data value"], 2,
                        "The mean is the total of the data divided by how many data values there are, and that count is Σf. Dividing by the number of rows treats every row as one value, when each row may hold many."),
                    new("Pupils recorded how many books they read in a term: 1 book (3 pupils), 2 books (7), 3 books (9), 4 books (5), 5 books (1). What is the range?",
                        ["8 books", "5 books", "2 books", "4 books"], 3,
                        "Range = largest value − smallest value = 5 − 1 = 4 books. 8 comes from subtracting the frequencies (9 − 1), but the range is about the values in the x column."),
                    new("A survey counted the people in 30 cars: 1 person (12 cars), 2 people (9 cars), 3 people (6 cars), 4 people (3 cars). What is the mean number of people per car?",
                        ["2 people", "15 people", "7.5 people", "2.5 people"], 0,
                        "Σfx = 12 + 18 + 18 + 12 = 60 and Σf = 30, so the mean is 60 ÷ 30 = 2 people. 15 comes from dividing by the 4 rows; 2.5 is just the average of 1, 2, 3 and 4, ignoring the frequencies."),
                    new("Hours of homework done by 23 pupils: 0 hours (2 pupils), 1 hour (3), 2 hours (5), 3 hours (4), 4 hours (9). What is the median?",
                        ["4 hours", "2 hours", "3 hours", "12 hours"], 2,
                        "The median is the (23 + 1) ÷ 2 = 12th value. Running totals are 2, 5, 10, 14, so the 11th to 14th values are 3 hours. 4 hours is the mode, 2 hours is just the middle row, and 12 is the position, not the value."),
                    new("A table has values x = 2, 3, 4, 5 with frequencies 1, 4, 10, 5. Sam says the mean is (2 + 3 + 4 + 5) ÷ 4 = 3.5. What is the correct mean?",
                        ["19.75", "3.95", "3.5", "5"], 1,
                        "Σf = 20 and Σfx = 2 + 12 + 40 + 25 = 79, so the mean is 79 ÷ 20 = 3.95. Sam ignored the frequencies; 19.75 comes from dividing 79 by the 4 rows instead of by 20."),
                    new("25 households were asked how many cars they own. 3 own no car, 10 own 1 car, 8 own 2 cars and the rest own 3 cars. What is the mean number of cars per household?",
                        ["1.52", "1.5", "9.5", "6.25"], 0,
                        "The rest is 25 − 21 = 4 households. Σfx = 0 + 10 + 16 + 12 = 38, so the mean is 38 ÷ 25 = 1.52. 9.5 divides by the 4 rows; 1.5 is the average of 0, 1, 2 and 3 without the frequencies."),
                    new("A group of 20 pupils sent these numbers of texts in an hour: 3 texts (2 pupils), 4 (5), 5 (3), 6 (6), 7 (4). What is the median?",
                        ["5", "6", "5.5", "10.5"], 2,
                        "The median is halfway between the 10th and 11th values. Running totals are 2, 7, 10, 16, so the 10th value is 5 and the 11th is 6, giving (5 + 6) ÷ 2 = 5.5. 6 is the mode; 10.5 is the position, not the value."),
                    new("A team's goals in 20 matches were: 0 goals (2 matches), 1 goal (5), 2 goals (6), 3 goals (4), 4 goals (3). Which statement is correct?",
                        ["The mean is 8.2 goals", "The mode is 6 goals", "The median is 10.5 goals", "The mean, 2.05, is just above the median, 2"], 3,
                        "Σfx = 0 + 5 + 12 + 12 + 12 = 41, so the mean is 41 ÷ 20 = 2.05. Running totals 2, 7, 13 show the 10th and 11th values are 2, so the median is 2. 8.2 divides by the 5 rows; 6 is the highest frequency, not the mode.")
                ]),

            new LessonSpec(
                Code: "10.2",
                Title: "Grouped Data: Modal Class and Estimated Mean",
                SpecRef: "National Curriculum KS3 · Statistics: grouped data, modal class and estimated mean",
                ConceptSummary: """
                    When data can take many different values, such as times or heights, it is grouped into classes. The class 10 < t ≤ 20 holds every time greater than 10 minutes, up to and including 20 minutes, so a time of exactly 20 goes in this class and a time of exactly 10 goes in the class below. The modal class is the class with the highest frequency, and the class containing the median is found with a running total, just as for ungrouped data.

                    Once data is grouped, the exact values are lost, so the mean can only be estimated. Assume every value sits at the midpoint of its class, multiply each midpoint by its frequency, add the results and divide by the total frequency. For puzzle times in the classes 0–10, 10–20 and 20–30 minutes with frequencies 5, 8 and 7, the midpoints are 5, 15 and 25, so the estimate is (25 + 120 + 175) ÷ 20 = 320 ÷ 20 = 16 minutes.

                    Always check: an estimated mean must lie between the smallest and largest possible values (here 0 and 30), and is usually near the classes with the biggest frequencies.
                    """,
                DiagramSvg: PuzzleTimesGrouped,
                DiagramCaption: "Multiply each class midpoint by its frequency, add, and divide by 20. The highlighted modal class also holds the median (the 10th and 11th times), and the estimate of 16 minutes sits inside the range 0 to 30.",
                KeyRuleLabel: "Estimated mean of grouped data",
                KeyRuleFormula: "Estimated mean = Σ(f × midpoint) ÷ Σf",
                KeyRuleNote: "Midpoint = (lower bound + upper bound) ÷ 2. It is only an estimate because the exact values are unknown; it must lie within the range of the data.",
                ExamplePrompt: "The times taken by 20 pupils to finish a puzzle are grouped: 0 < t ≤ 10 (5 pupils), 10 < t ≤ 20 (8 pupils), 20 < t ≤ 30 (7 pupils). Write down the modal class and work out an estimate of the mean time.",
                Steps:
                [
                    new("Step 1 · Midpoints", "(0 + 10) ÷ 2 = 5, then 15 and 25"),
                    new("Step 2 · f × midpoint", "5 × 5 = 25, 8 × 15 = 120, 7 × 25 = 175"),
                    new("Step 3 · Add", "Σf = 20 and Σ(f × midpoint) = 320"),
                    new("Step 4 · Estimate the mean", "320 ÷ 20 = 16 minutes"),
                    new("Step 5 · Modal class", "10 < t ≤ 20 (highest frequency, 8)"),
                    new("Step 6 · Check", "0 ≤ 16 ≤ 30, inside the data range ✓")
                ],
                CommonPitfall: "Dividing by the number of classes instead of the total frequency: 320 ÷ 3 ≈ 107 minutes, which is far beyond the longest possible time of 30, so the check catches it. Use midpoints, not upper bounds, and give the modal class as an interval (10 < t ≤ 20), not its frequency (8).",
                Questions:
                [
                    new("Which values belong in the class 10 < t ≤ 20?",
                        ["Values from 10 up to but not including 20", "Values greater than 10, up to and including 20", "Only the whole numbers 11 to 19", "Values from 10 to 20, including both"], 1,
                        "10 < t means t is greater than 10, so 10 itself is not included, and t ≤ 20 means t is less than or equal to 20, so 20 is included. Reading the signs the other way round is the usual slip."),
                    new("The classes are 10 < t ≤ 20 and 20 < t ≤ 30. A time of exactly 20 minutes is recorded. Which class does it go in?",
                        ["10 < t ≤ 20", "20 < t ≤ 30", "Both classes", "Neither class"], 0,
                        "20 fits t ≤ 20 but not 20 < t, so it belongs only in 10 < t ≤ 20. Inequalities are used so that every value has exactly one class, never two."),
                    new("What is the midpoint of the class 20 < h ≤ 35?",
                        ["15", "35", "27.5", "7.5"], 2,
                        "Midpoint = (20 + 35) ÷ 2 = 55 ÷ 2 = 27.5. 15 is the class width (35 − 20) and 7.5 is half the width, not the middle of the class."),
                    new("Heights of 30 pupils: 140 < h ≤ 150 (6 pupils), 150 < h ≤ 160 (11), 160 < h ≤ 170 (9), 170 < h ≤ 180 (4). What is the modal class?",
                        ["11", "150 < h ≤ 160", "170 < h ≤ 180", "155 cm"], 1,
                        "The modal class is the class with the highest frequency, 11, which is 150 < h ≤ 160. Answering '11' gives the frequency instead of the class; 155 is only the midpoint."),
                    new("Masses of 25 parcels (kg): 0 < m ≤ 5 (9 parcels), 5 < m ≤ 10 (6), 10 < m ≤ 15 (5), 15 < m ≤ 20 (5). Which class contains the median?",
                        ["0 < m ≤ 5", "10 < m ≤ 15", "5 < m ≤ 10", "15 < m ≤ 20"], 2,
                        "The median is the (25 + 1) ÷ 2 = 13th value. Running totals are 9, 15, so the 10th to 15th values are in 5 < m ≤ 10. 0 < m ≤ 5 is the modal class, which is a different thing."),
                    new("Distances cycled by 10 pupils (km): 0 < d ≤ 4 (3 pupils), 4 < d ≤ 8 (5), 8 < d ≤ 12 (2). Estimate the mean distance.",
                        ["7.6 km", "18.7 km", "3.3 km", "5.6 km"], 3,
                        "Midpoints 2, 6, 10 give 6 + 30 + 20 = 56, and 56 ÷ 10 = 5.6 km. 7.6 km comes from using the upper bounds; 18.7 km divides by the 3 classes instead of the 10 pupils."),
                    new("Why is a mean worked out from grouped data only an estimate?",
                        ["The frequencies have been rounded", "Midpoints are always bigger than the real values", "The exact values are unknown, so each is assumed to be at its class midpoint", "Grouped data does not have a true mean"], 2,
                        "Grouping hides the exact values, so we pretend each one is at the middle of its class. The real values could sit anywhere in the class, above or below the midpoint, so the answer is close but not exact."),
                    new("Data in the classes 0 < x ≤ 10, 10 < x ≤ 20 and 20 < x ≤ 30 has frequencies 4, 9 and 7. The correct estimate of the mean is 16.5, but Priya gets 110. What mistake has she made?",
                        ["She divided by 3, the number of classes, instead of 20", "She used the upper bounds instead of the midpoints", "She used the class widths instead of the midpoints", "She forgot to multiply by the frequencies"], 0,
                        "Σ(f × midpoint) = 20 + 135 + 175 = 330, and 330 ÷ 3 = 110, while 330 ÷ 20 = 16.5. Using upper bounds would give 21.5, so that is not her error. 110 is outside 0 to 30, so a quick check shows it is wrong."),
                    new("Ages of 40 people at a concert: 0 < a ≤ 20 (6 people), 20 < a ≤ 40 (14), 40 < a ≤ 60 (12), 60 < a ≤ 80 (8). Estimate the mean age.",
                        ["51 years", "41 years", "40 years", "410 years"], 1,
                        "Midpoints 10, 30, 50, 70 give 60 + 420 + 600 + 560 = 1640, and 1640 ÷ 40 = 41 years. 51 uses the upper bounds; 40 is the average of the midpoints without frequencies; 410 divides by the 4 classes."),
                    new("Times for 30 runners (seconds): 10 < t ≤ 20 (3), 20 < t ≤ 30 (7), 30 < t ≤ 40 (12), 40 < t ≤ 50 (8). Which statement is correct?",
                        ["The estimated mean is 250 s", "The median class is 20 < t ≤ 30", "The modal class is 40 < t ≤ 50", "The estimated mean is about 33.3 s"], 3,
                        "Σ(f × midpoint) = 45 + 175 + 420 + 360 = 1000, and 1000 ÷ 30 ≈ 33.3 s. Running totals 3, 10, 22 put the 15th and 16th times in 30 < t ≤ 40, which is also the modal class. 250 s divides by the 4 classes.")
                ]),

            new LessonSpec(
                Code: "10.3",
                Title: "Drawing and Interpreting Pie Charts",
                SpecRef: "National Curriculum KS3 · Statistics: pie charts for categorical data",
                ConceptSummary: """
                    A pie chart shows how a whole is shared between categories. The full circle, 360°, stands for the total frequency, so each sector's angle is its share of 360°: angle = frequency ÷ total × 360°. It is quickest to find the angle for one item first. When 40 pupils choose a favourite fruit, each pupil is worth 360° ÷ 40 = 9°, so the 14 who chose apples get 14 × 9° = 126°, bananas (10) get 90°, grapes (9) get 81° and oranges (7) get 63°. The angles must add up to 360°.

                    To draw the chart, draw a circle and one radius, place the protractor's centre on the centre of the circle and measure each angle from the line you have just drawn, working round the circle. To work backwards, divide an angle by the degrees per item: a 90° sector in this chart stands for 90 ÷ 9 = 10 pupils.

                    Pie charts suit categorical data when you want to show proportions of a whole; a bar chart is better for comparing actual frequencies. Two pie charts with different totals cannot be compared by sector size alone: a quarter of 40 pupils is 10, but a quarter of 400 pupils is 100.
                    """,
                DiagramSvg: FruitPieChart,
                DiagramCaption: "Each pupil is worth 360° ÷ 40 = 9°, so multiply each frequency by 9. The four angles, 126°, 90°, 81° and 63°, fill the whole circle.",
                KeyRuleLabel: "Pie chart angles",
                KeyRuleFormula: "Angle = frequency ÷ total frequency × 360°",
                KeyRuleNote: "Find the degrees for one item first (360° ÷ total). The angles must add up to 360°. To work backwards: frequency = angle ÷ degrees per item.",
                ExamplePrompt: "40 pupils chose their favourite fruit: apples 14, bananas 10, grapes 9, oranges 7. Work out the angle of each sector of a pie chart and describe how to draw it.",
                Steps:
                [
                    new("Step 1 · Degrees per pupil", "360° ÷ 40 = 9°"),
                    new("Step 2 · Apples", "14 × 9° = 126°"),
                    new("Step 3 · The rest", "10 × 9° = 90°, 9 × 9° = 81°, 7 × 9° = 63°"),
                    new("Step 4 · Check the total", "126 + 90 + 81 + 63 = 360° ✓"),
                    new("Step 5 · Draw", "Draw a radius, measure 126° from it, then 90° from the new line, and so on")
                ],
                CommonPitfall: "Using the frequency as the angle (14° for apples), or dividing 360 by the frequency instead of by the total. Find the degrees for one item, 360° ÷ 40 = 9°, then multiply. When drawing, measure each new angle from the last line you drew, not from the starting radius, and check the angles total 360°.",
                Questions:
                [
                    new("A pie chart shows the answers of 60 people. How many degrees represent one person?",
                        ["60°", "6°", "300°", "0.17°"], 1,
                        "The whole circle, 360°, is shared between 60 people: 360 ÷ 60 = 6° each. 0.17° comes from dividing the wrong way round, 60 ÷ 360."),
                    new("Mia has drawn a 126° sector. Her next sector is 90°. Where should she measure the 90° from?",
                        ["From the starting radius again", "From the horizontal line through the centre", "From the edge of the 126° sector she has just drawn", "From any point on the edge of the circle"], 2,
                        "Each new sector starts where the last one finished, so she measures from the line she has just drawn. Measuring from the starting radius again would make the sectors overlap."),
                    new("Which of these sets of data is best shown in a pie chart?",
                        ["The favourite type of film of 30 pupils", "The temperature at noon each day for a month", "The number of visitors to a park each year from 2015 to 2024", "How long 30 pupils take to run 100 m, to the nearest 0.1 s"], 0,
                        "Film type is categorical data that makes up a whole, so a pie chart shows each share clearly. Temperatures or visitors over time suit a line graph, and running times are continuous data better shown in grouped tables or charts."),
                    new("24 pupils were surveyed and 5 of them walk to school. What angle should the 'walk' sector have?",
                        ["72°", "120°", "5°", "75°"], 3,
                        "Each pupil is 360° ÷ 24 = 15°, so 5 pupils get 5 × 15° = 75°. 72° comes from 360 ÷ 5, dividing by the frequency instead of the total."),
                    new("A pie chart shows the favourite sports of 72 pupils. The sector for swimming is 100°. How many pupils chose swimming?",
                        ["20", "500", "100", "1.4"], 0,
                        "Each pupil is 360° ÷ 72 = 5°, so 100° stands for 100 ÷ 5 = 20 pupils. 500 comes from multiplying by 5 instead of dividing."),
                    new("A pie chart has three sectors of 110°, 85° and 95°. What is the angle of the fourth sector?",
                        ["290°", "90°", "70°", "250°"], 2,
                        "All the angles add up to 360°: 110 + 85 + 95 = 290, so the last sector is 360 − 290 = 70°. 290° is the total of the three, not the missing angle."),
                    new("Class 8A (30 pupils) and the whole of Year 8 (180 pupils) each have a pie chart of favourite sport. Football has a 120° sector in both. Which statement is correct?",
                        ["The same number of pupils chose football in both", "10 pupils in 8A and 60 in Year 8 chose football", "120 pupils chose football in each group", "Football was a bigger share of 8A than of Year 8"], 1,
                        "120° is one third of 360°. One third of 30 is 10 and one third of 180 is 60. The sectors look the same size because the share is the same, but the totals are different, so the numbers are not."),
                    new("A pie chart shows how 90 pupils travel to school: bus 120°, car 80°, walk 100°, and the rest cycle. How many pupils cycle?",
                        ["60", "15", "30", "240"], 1,
                        "The cycle sector is 360 − (120 + 80 + 100) = 60°. Each pupil is 360 ÷ 90 = 4°, so 60 ÷ 4 = 15 pupils. 60 is the angle, not the number of pupils."),
                    new("Josh surveyed 45 people: 18 chose tea, 15 coffee and 12 water. He drew sectors of 18°, 15° and 12°. What angle should the tea sector be?",
                        ["40°", "162°", "18°", "144°"], 3,
                        "Each person is 360° ÷ 45 = 8°, so tea is 18 × 8° = 144°. Josh used the frequencies as angles, which only fill 45° of the circle; 162° wrongly uses 9° per person, which only works for 40 people."),
                    new("In a pie chart, the 15 pupils who chose rugby are shown by a 54° sector. How many pupils were surveyed altogether?",
                        ["24", "810", "100", "54"], 2,
                        "Each pupil is 54 ÷ 15 = 3.6°, so the whole circle stands for 360 ÷ 3.6 = 100 pupils. 24 comes from 360 ÷ 15, which treats each rugby pupil as a whole sector.")
                ]),

            new LessonSpec(
                Code: "10.4",
                Title: "Scatter Graphs and Correlation",
                SpecRef: "National Curriculum KS3 · Statistics: scatter graphs and bivariate data",
                ConceptSummary: """
                    A scatter graph shows bivariate data: two measurements for each person or item, such as hours of revision and test score. Each pair is plotted as one point. If the points slope upwards (as one variable increases, so does the other) there is positive correlation; if they slope downwards there is negative correlation; if there is no pattern there is no correlation. Points close to a straight line show strong correlation; loosely scattered points show weak correlation. A point well away from the pattern is an outlier.

                    A line of best fit is one straight line through the middle of the points, following the trend with roughly as many points above it as below; ignore outliers when drawing it. Use it to estimate within the range of the data (interpolation): for the revision data, 4.5 hours gives about 57 marks. Estimating beyond the data (extrapolation) is unreliable because the pattern may not continue: the same line predicts 130 out of 100 for 15 hours.

                    Correlation does not prove causation. In a primary school, shoe size and reading score are positively correlated, but big feet do not improve reading: older children have both.
                    """,
                DiagramSvg: RevisionScatterGraph,
                DiagramCaption: "The eight blue points show strong positive correlation; the red point (6 hours, 30 marks) is an outlier. The dashed green line reads the line of best fit at 4.5 hours: about 57 marks.",
                KeyRuleLabel: "Describing correlation",
                KeyRuleFormula: "Up to the right: positive · Down to the right: negative · No pattern: none",
                KeyRuleNote: "Close to a line means strong; spread out means weak. Use a line of best fit only to estimate inside the data range. Correlation shows a link, not that one variable causes the other.",
                ExamplePrompt: "Eight pupils recorded hours of revision and test score out of 100: (1, 32), (2, 40), (3, 48), (4, 50), (5, 62), (6, 66), (7, 75), (8, 82). A ninth pupil revised for 6 hours and scored 30. Describe the correlation, identify the outlier, and use a line of best fit to estimate the score for 4.5 hours. Why would an estimate for 15 hours be unreliable?",
                Steps:
                [
                    new("Step 1 · Describe", "More revision goes with higher scores, close to a line: strong positive correlation"),
                    new("Step 2 · Outlier", "(6, 30) is far below the pattern; ignore it for the line"),
                    new("Step 3 · Line of best fit", "Straight, through the middle: passes near (2, 39) and (8, 81)"),
                    new("Step 4 · Estimate", "Up from 4.5 h to the line, across: about 57 marks"),
                    new("Step 5 · Extrapolation", "15 h is outside 1–8 h; the line gives 130 > 100, so unreliable")
                ],
                CommonPitfall: "Saying that correlation proves one thing causes the other. Another slip is joining the points dot to dot or forcing the line through (0, 0): a line of best fit is one straight line through the middle of the points. Only estimate inside the data range; going far beyond it, like 15 hours of revision, can give impossible answers.",
                Questions:
                [
                    new("As the outside temperature rises, the number of ice creams sold rises too. What type of correlation is this?",
                        ["Negative correlation", "No correlation", "Positive correlation", "Inverse correlation"], 2,
                        "Both variables increase together, so the points slope upwards: positive correlation. Negative correlation would mean one goes up while the other goes down."),
                    new("Which pair of variables is most likely to show negative correlation?",
                        ["The age of a car and its value", "Height and shoe size of adults", "Hours of sunshine and ice-cream sales", "Shoe size and maths score of Year 8 pupils"], 0,
                        "As a car gets older its value usually falls, so one goes up as the other goes down. Height and shoe size go up together, as do sunshine and ice-cream sales (positive), and for pupils of the same age shoe size has no link to maths scores (no correlation)."),
                    new("The points on a scatter graph lie close to a straight line that slopes down from left to right. How should the correlation be described?",
                        ["Weak negative correlation", "Strong negative correlation", "Strong positive correlation", "No correlation"], 1,
                        "Sloping down means negative, and lying close to a straight line means strong. 'Weak' would describe points loosely scattered around the trend."),
                    new("Temperature (°C) and ice creams sold on six days: (15, 40), (18, 52), (21, 61), (24, 70), (27, 30), (30, 90). Which point is an outlier?",
                        ["(30, 90)", "(15, 40)", "(24, 70)", "(27, 30)"], 3,
                        "Sales rise by about 10 for every 3 °C, so at 27 °C you would expect about 80 sales, not 30. (30, 90) is the highest point, but it fits the pattern, so it is not an outlier."),
                    new("A town finds strong positive correlation between ice-cream sales and the number of sunburn cases. Which conclusion is best?",
                        ["Eating ice cream causes sunburn", "Hot, sunny weather probably causes both, so one does not cause the other", "Sunburn makes people buy more ice cream", "The correlation must be a mistake"], 1,
                        "Correlation shows the two rise together, not that one causes the other. A third factor, hot sunny weather, increases both. Jumping from correlation to cause is the trap here."),
                    new("A line of best fit for hours of practice against score passes through (2, 32) and (8, 68). Use it to estimate the score for 5 hours of practice.",
                        ["50", "36", "100", "30"], 0,
                        "5 hours is halfway between 2 and 8, so the score is halfway between 32 and 68: (32 + 68) ÷ 2 = 50. 100 adds the two scores without halving, and 36 is the difference between them."),
                    new("A line of best fit was drawn from the heights of children aged 4 to 11. Which estimate made from it is most reliable?",
                        ["The height of a 16-year-old", "The height of a 30-year-old", "The height of a 7-year-old", "The height of a 1-year-old"], 2,
                        "Age 7 is inside the data range of 4 to 11, so this is interpolation. The other ages are outside the range (extrapolation), and growth does not continue in a straight line, so those estimates could be badly wrong."),
                    new("Which of these describes a good line of best fit?",
                        ["A line joining every point from left to right", "A straight line that must pass through (0, 0)", "A line from the lowest point to the highest point", "A straight line following the trend, with points balanced either side"], 3,
                        "A line of best fit is a single straight line through the middle of the points, with about as many above as below. It does not have to pass through any point, including the origin, and it never joins the dots."),
                    new("For cars aged 1 to 8 years, a line of best fit gives value = £15 000 − £1500 × age. What does it predict for a car aged 12 years, and is the prediction reliable?",
                        ["£3000; reliable, because it comes from the line", "−£3000; impossible, so it is unreliable", "£0; the car is worth nothing at 12 years", "−£3000; reliable, because the line keeps going"], 1,
                        "15 000 − 1500 × 12 = 15 000 − 18 000 = −£3000. A car cannot have a negative value: 12 years is outside the data range, so this extrapolation is unreliable. £3000 drops the minus sign."),
                    new("Maths and science marks for six pupils: (35, 40), (50, 48), (62, 70), (70, 66), (81, 85), (90, 88). Which statement is correct?",
                        ["Pupils with higher maths marks tend to have higher science marks", "There is negative correlation because some science marks go down", "Doing well in maths causes pupils to do well in science", "There is no correlation because no two pupils have the same marks"], 0,
                        "The points rise from left to right, so there is positive correlation. One small dip, (70, 66), does not make it negative, and the correlation alone does not show that maths causes science success.")
                ]),
        ]);

    private const string GoalsFrequencyTable = """
        <svg viewBox="0 0 400 232" class="diagram-svg" role="img" aria-label="Frequency table of goals scored in 20 matches with columns goals x, frequency f, f times x and running total. Rows: 0 goals 4 matches, 1 goal 7, 2 goals 5, 3 goals 3, 4 goals 1. Totals: 20 matches and 30 goals. The row for 1 goal is highlighted. Results: mean 30 divided by 20 equals 1.5, median 1, mode 1, range 4.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Goals scored in 20 matches</text>
          <rect x="16" y="32" width="230" height="30" fill="#DBEAFE" stroke="#2563EB"/>
          <rect x="16" y="62" width="230" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="16" y="114" width="230" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="16" y="140" width="230" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="16" y="166" width="230" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="16" y="192" width="230" height="26" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="16" y="88" width="230" height="26" fill="#FEF3C7" stroke="#D97706"/>
          <line x1="66" y1="32" x2="66" y2="218" stroke="#CBD5E1"/>
          <line x1="121" y1="32" x2="121" y2="218" stroke="#CBD5E1"/>
          <line x1="176" y1="32" x2="176" y2="218" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="11" fill="#1D4ED8" font-weight="700">
            <text x="41" y="51">Goals x</text>
            <text x="93.5" y="51">Freq. f</text>
            <text x="148.5" y="51">f × x</text>
            <text x="211" y="44">Running</text>
            <text x="211" y="57">total</text>
          </g>
          <g text-anchor="middle" font-size="12" fill="#0F172A">
            <text x="41" y="79">0</text><text x="93.5" y="79">4</text><text x="148.5" y="79">0</text><text x="211" y="79">4</text>
            <text x="41" y="105" font-weight="700">1</text><text x="93.5" y="105" font-weight="700">7</text><text x="148.5" y="105">7</text><text x="211" y="105" font-weight="700">11</text>
            <text x="41" y="131">2</text><text x="93.5" y="131">5</text><text x="148.5" y="131">10</text><text x="211" y="131">16</text>
            <text x="41" y="157">3</text><text x="93.5" y="157">3</text><text x="148.5" y="157">9</text><text x="211" y="157">19</text>
            <text x="41" y="183">4</text><text x="93.5" y="183">1</text><text x="148.5" y="183">4</text><text x="211" y="183">20</text>
            <text x="41" y="209" font-weight="700">Total</text><text x="93.5" y="209" font-weight="700">20</text><text x="148.5" y="209" font-weight="700">30</text>
          </g>
          <rect x="258" y="32" width="132" height="186" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="11">
            <text x="324" y="52" fill="#1D4ED8" font-weight="700">Mean</text>
            <text x="324" y="68" fill="#0F172A">30 ÷ 20 = 1.5</text>
            <text x="324" y="92" fill="#B45309" font-weight="700">Median</text>
            <text x="324" y="108" fill="#0F172A">position 10.5</text>
            <text x="324" y="124" fill="#0F172A">10th and 11th = 1</text>
            <text x="324" y="148" fill="#B45309" font-weight="700">Mode</text>
            <text x="324" y="164" fill="#0F172A">1 goal (f = 7)</text>
            <text x="324" y="188" fill="#047857" font-weight="700">Range</text>
            <text x="324" y="204" fill="#0F172A">4 − 0 = 4</text>
          </g>
        </svg>
        """;

    private const string PuzzleTimesGrouped = """
        <svg viewBox="0 0 400 270" class="diagram-svg" role="img" aria-label="Grouped frequency table of puzzle times for 20 pupils. Class 0 to 10 minutes: frequency 5, midpoint 5, product 25. Class 10 to 20 minutes: frequency 8, midpoint 15, product 120, highlighted as the modal class. Class 20 to 30 minutes: frequency 7, midpoint 25, product 175. Totals 20 and 320. Estimated mean 320 divided by 20 equals 16 minutes, marked on a number line from 0 to 30 inside the middle class.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Puzzle times for 20 pupils</text>
          <rect x="20" y="30" width="360" height="26" fill="#DBEAFE" stroke="#2563EB"/>
          <rect x="20" y="56" width="360" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="20" y="108" width="360" height="26" fill="#FFFFFF" stroke="#CBD5E1"/>
          <rect x="20" y="134" width="360" height="26" fill="#F8FAFC" stroke="#CBD5E1"/>
          <rect x="20" y="82" width="360" height="26" fill="#FEF3C7" stroke="#D97706"/>
          <line x1="140" y1="30" x2="140" y2="160" stroke="#CBD5E1"/>
          <line x1="200" y1="30" x2="200" y2="160" stroke="#CBD5E1"/>
          <line x1="280" y1="30" x2="280" y2="160" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="11" fill="#1D4ED8" font-weight="700">
            <text x="80" y="47">Time t (min)</text>
            <text x="170" y="47">f</text>
            <text x="240" y="47">Midpoint</text>
            <text x="330" y="47">f × midpoint</text>
          </g>
          <g text-anchor="middle" font-size="12" fill="#0F172A">
            <text x="80" y="73">0 &lt; t ≤ 10</text><text x="170" y="73">5</text><text x="240" y="73">5</text><text x="330" y="73">25</text>
            <text x="80" y="99" font-weight="700">10 &lt; t ≤ 20</text><text x="170" y="99" font-weight="700">8</text><text x="240" y="99">15</text><text x="330" y="99">120</text>
            <text x="80" y="125">20 &lt; t ≤ 30</text><text x="170" y="125">7</text><text x="240" y="125">25</text><text x="330" y="125">175</text>
            <text x="80" y="151" font-weight="700">Total</text><text x="170" y="151" font-weight="700">20</text><text x="330" y="151" font-weight="700">320</text>
          </g>
          <text x="200" y="182" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">Estimated mean = 320 ÷ 20 = 16 minutes</text>
          <rect x="50" y="192" width="100" height="20" fill="#DBEAFE" stroke="#2563EB"/>
          <rect x="150" y="192" width="100" height="20" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="250" y="192" width="100" height="20" fill="#DBEAFE" stroke="#2563EB"/>
          <g text-anchor="middle" font-size="10.5" fill="#0F172A">
            <text x="100" y="206">f = 5</text>
            <text x="200" y="206">f = 8</text>
            <text x="300" y="206">f = 7</text>
          </g>
          <line x1="40" y1="212" x2="360" y2="212" stroke="#0F172A" stroke-width="1.5"/>
          <g stroke="#0F172A" stroke-width="1.5">
            <line x1="50" y1="212" x2="50" y2="218"/>
            <line x1="150" y1="212" x2="150" y2="218"/>
            <line x1="250" y1="212" x2="250" y2="218"/>
            <line x1="350" y1="212" x2="350" y2="218"/>
          </g>
          <g text-anchor="middle" font-size="10.5" fill="#64748B">
            <text x="50" y="230">0</text>
            <text x="150" y="230">10</text>
            <text x="250" y="230">20</text>
            <text x="350" y="230">30</text>
          </g>
          <polygon points="210,214 204,224 216,224" fill="#059669"/>
          <text x="210" y="237" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">16</text>
          <text x="200" y="258" text-anchor="middle" fill="#0F172A" font-size="11">Check: 0 ≤ 16 ≤ 30, so the estimate is sensible ✓</text>
        </svg>
        """;

    private const string FruitPieChart = """
        <svg viewBox="0 0 400 230" class="diagram-svg" role="img" aria-label="Pie chart of the favourite fruit of 40 pupils. Each pupil is worth 9 degrees. Apples 14 pupils, 126 degrees; bananas 10 pupils, 90 degrees; grapes 9 pupils, 81 degrees; oranges 7 pupils, 63 degrees. The angles add up to 360 degrees.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Favourite fruit of 40 pupils</text>
          <path d="M 110 125 L 110 45 A 80 80 0 0 1 174.72 172.02 Z" fill="#DBEAFE" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 125 L 174.72 172.02 A 80 80 0 0 1 62.98 189.72 Z" fill="#FEF3C7" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 125 L 62.98 189.72 A 80 80 0 0 1 38.72 88.68 Z" fill="#EDE9FE" stroke="#0F172A" stroke-width="1.5"/>
          <path d="M 110 125 L 38.72 88.68 A 80 80 0 0 1 110 45 Z" fill="#CCFBF1" stroke="#0F172A" stroke-width="1.5"/>
          <g text-anchor="middle" font-size="12" font-weight="700">
            <text x="154.6" y="106.3" fill="#1D4ED8">126°</text>
            <text x="117.8" y="178.4" fill="#B45309">90°</text>
            <text x="61.4" y="140.7" fill="#6D28D9">81°</text>
            <text x="83.9" y="86.4" fill="#0F766E">63°</text>
          </g>
          <rect x="212" y="40" width="180" height="168" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="302" y="62" text-anchor="middle" fill="#0F172A" font-size="11" font-weight="700">360° ÷ 40 pupils = 9° each</text>
          <rect x="222" y="78" width="12" height="12" fill="#DBEAFE" stroke="#2563EB"/>
          <rect x="222" y="102" width="12" height="12" fill="#FEF3C7" stroke="#D97706"/>
          <rect x="222" y="126" width="12" height="12" fill="#EDE9FE" stroke="#7C3AED"/>
          <rect x="222" y="150" width="12" height="12" fill="#CCFBF1" stroke="#0D9488"/>
          <g font-size="11" fill="#0F172A">
            <text x="242" y="88">Apples: 14 × 9° = 126°</text>
            <text x="242" y="112">Bananas: 10 × 9° = 90°</text>
            <text x="242" y="136">Grapes: 9 × 9° = 81°</text>
            <text x="242" y="160">Oranges: 7 × 9° = 63°</text>
          </g>
          <text x="302" y="190" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">126 + 90 + 81 + 63 = 360° ✓</text>
        </svg>
        """;

    private const string RevisionScatterGraph = """
        <svg viewBox="0 0 400 300" class="diagram-svg" role="img" aria-label="Scatter graph of hours of revision from 0 to 9 against test score from 0 to 100. Eight blue points rise steadily from 1 hour and 32 marks to 8 hours and 82 marks, showing strong positive correlation. A red outlier sits at 6 hours and 30 marks. An amber line of best fit runs through the middle of the blue points, and a dashed green line reads it at 4.5 hours, giving about 57 marks.">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Revision time and test score</text>
          <g stroke="#CBD5E1" stroke-width="1">
            <line x1="85" y1="40" x2="85" y2="260"/><line x1="120" y1="40" x2="120" y2="260"/><line x1="155" y1="40" x2="155" y2="260"/>
            <line x1="190" y1="40" x2="190" y2="260"/><line x1="225" y1="40" x2="225" y2="260"/><line x1="260" y1="40" x2="260" y2="260"/>
            <line x1="295" y1="40" x2="295" y2="260"/><line x1="330" y1="40" x2="330" y2="260"/><line x1="365" y1="40" x2="365" y2="260"/>
            <line x1="50" y1="40" x2="365" y2="40"/><line x1="50" y1="84" x2="365" y2="84"/><line x1="50" y1="128" x2="365" y2="128"/>
            <line x1="50" y1="172" x2="365" y2="172"/><line x1="50" y1="216" x2="365" y2="216"/>
          </g>
          <line x1="50" y1="260" x2="365" y2="260" stroke="#0F172A" stroke-width="1.5"/>
          <line x1="50" y1="260" x2="50" y2="40" stroke="#0F172A" stroke-width="1.5"/>
          <g text-anchor="middle" font-size="10.5" fill="#64748B">
            <text x="50" y="274">0</text><text x="85" y="274">1</text><text x="120" y="274">2</text><text x="155" y="274">3</text><text x="190" y="274">4</text>
            <text x="225" y="274">5</text><text x="260" y="274">6</text><text x="295" y="274">7</text><text x="330" y="274">8</text><text x="365" y="274">9</text>
          </g>
          <g text-anchor="end" font-size="10.5" fill="#64748B">
            <text x="44" y="264">0</text><text x="44" y="220">20</text><text x="44" y="176">40</text>
            <text x="44" y="132">60</text><text x="44" y="88">80</text><text x="44" y="44">100</text>
          </g>
          <text x="207" y="293" text-anchor="middle" fill="#0F172A" font-size="11">Hours of revision</text>
          <text x="14" y="150" transform="rotate(-90 14 150)" text-anchor="middle" fill="#0F172A" font-size="11">Test score (out of 100)</text>
          <line x1="67.5" y1="197.3" x2="347.5" y2="74.1" stroke="#D97706" stroke-width="2"/>
          <text x="362" y="62" text-anchor="end" fill="#B45309" font-size="10.5">line of best fit</text>
          <polyline points="207.5,260 207.5,135.7 50,135.7" fill="none" stroke="#059669" stroke-width="1.5" stroke-dasharray="4 3"/>
          <circle cx="207.5" cy="135.7" r="3.5" fill="#059669"/>
          <g fill="#DBEAFE" stroke="#2563EB" stroke-width="1.5">
            <circle cx="85" cy="189.6" r="4"/><circle cx="120" cy="172" r="4"/><circle cx="155" cy="154.4" r="4"/><circle cx="190" cy="150" r="4"/>
            <circle cx="225" cy="123.6" r="4"/><circle cx="260" cy="114.8" r="4"/><circle cx="295" cy="95" r="4"/><circle cx="330" cy="79.6" r="4"/>
          </g>
          <circle cx="260" cy="194" r="5" fill="#FEF2F2" stroke="#DC2626" stroke-width="2"/>
          <rect x="58" y="46" width="184" height="58" rx="6" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g font-size="10.5">
            <text x="66" y="62" fill="#1D4ED8" font-weight="700">Strong positive correlation</text>
            <text x="66" y="78" fill="#B91C1C">Outlier: 6 h, 30 marks</text>
            <text x="66" y="94" fill="#047857">4.5 h → about 57 marks</text>
          </g>
        </svg>
        """;
}
