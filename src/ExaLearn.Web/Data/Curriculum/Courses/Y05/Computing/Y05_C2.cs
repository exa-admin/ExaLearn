namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 5, Code: "Y5-C2",
        Title: "Program a school greenhouse", DisplayOrder: 2,
        Lessons:
    [
        new LessonSpec(
            Code: "2.1",
            Title: "Use a temperature sensor to control a fan",
            SpecRef: "National Curriculum KS2 · Year 5 · Programming · selection and input",
            ConceptSummary: """
                A temperature sensor gives a greenhouse controller a number. Its program checks a condition. If the temperature is greater than 25 °C, it turns the fan on. Otherwise it turns the fan off. Choosing one action or another after a test is called selection.

                An exact boundary can matter. At 25 °C the reading is equal to 25, so the condition “greater than 25” is false. At 26 °C the condition is true. Change the threshold in the model and test a value below it, the exact threshold and a value just above it. Those three tests can reveal a mistake that an ordinary warm-day test misses.
                """,
            DiagramSvg: GreenhouseFan,
            DiagramCaption: "Adjust the sensor reading and the threshold separately. Check which branch runs at the exact boundary.",
            KeyRuleLabel: "Selection",
            KeyRuleFormula: "If reading > threshold, turn fan on. Otherwise turn it off.",
            KeyRuleNote: "The greater-than sign excludes the exact threshold.",
            ExamplePrompt: "A greenhouse should start cooling only above 25 °C. What do tests at 24, 25 and 26 °C show?",
            Steps:
            [
                new("Step 1 · Below the threshold", "24 > 25 is false. Fan off."),
                new("Step 2 · At the boundary", "25 > 25 is false. Fan off."),
                new("Step 3 · Above the threshold", "26 > 25 is true. Fan on.")
            ],
            CommonPitfall: "“Greater than” and “at least” differ at exactly one boundary value. Read the condition before predicting the output.",
            Questions:
            [
                new("Which part provides the input in this greenhouse?", ["The temperature sensor", "The fan blades", "The window frame", "The fan light"], 0,
                    "The sensor supplies the temperature reading to the controller."),
                new("Which part is an output?", ["The temperature sample", "The fan being switched on", "The threshold number on paper", "The name of the greenhouse"], 1,
                    "The controller changes the fan state as its output."),
                new("What is a condition in a program?", ["Always a motor", "Only a stored picture", "A test with a true or false result", "A name for a wire"], 2,
                    "The result of a condition decides which branch is followed."),
                new("A fan starts above 20 °C. What happens at 21 °C?", ["Fan off", "Both branches run", "The sensor stops", "Fan on"], 3,
                    "Twenty-one is greater than twenty, so the on branch runs."),
                new("A fan starts above 18 °C. What happens at exactly 18 °C?", ["Fan off", "Fan on", "The fan changes every second", "The threshold becomes 19"], 0,
                    "Equality does not satisfy the strict greater-than condition."),
                new("What does otherwise mean in this program?", ["Run both branches in turn", "Run this branch when the test is false", "Stop taking readings forever", "Increase the temperature by one"], 1,
                    "The otherwise branch handles readings that fail the test."),
                new("The reading stays at 24 °C. The threshold changes from 22 to 26. What changes?", ["The fan goes from off to on", "The reading becomes 26", "The fan goes from on to off", "Both tests remain true"], 2,
                    "24 is above 22 but is below 26, so the branch changes."),
                new("Which readings best test a strict threshold of 30 °C with whole numbers?", ["5, 10 and 15", "35, 36 and 37", "30, 30 and 30", "29, 30 and 31"], 3,
                    "Testing either side and the exact boundary checks both branches and equality."),
                new("“Start at 23 °C or higher” needs which condition?", ["Reading ≥ 23", "Reading > 23", "Reading < 23", "Reading = 23 only"], 0,
                    "At least 23 includes the exact value as well as higher readings."),
                new("A fan stays on at 27, 25 and 20 °C with a threshold of 25. Which result is correct?", ["On at 25 only", "On at 27 only", "On at all three", "Off at 27 only"], 1,
                    "Only 27 exceeds the threshold, so the lower two results suggest a fault.")
            ],
            ModelKey: "y5-greenhouse-fan"),
        new LessonSpec(
            Code: "2.2",
            Title: "Count rain with a variable",
            SpecRef: "National Curriculum KS2 · Year 5 · Programming · variables and input",
            ConceptSummary: """
                A tipping rain gauge sends one signal whenever it collects a fixed small amount of rain. In this model one tip represents 1 mm of rainfall. The controller keeps a named value called total. At the start of a new day it sets total to zero. Every tip runs the instruction total ← total + 1.

                The arrow means store a new value. Read the old total, add one, then store the result under the same name. Between tips the number stays in memory. A reset is a separate instruction. If the program reset before every tip, it would lose its earlier count.
                """,
            DiagramSvg: RainCounter,
            DiagramCaption: "Send one tip or a group of tips. Watch the stored total, then start a new day and compare what changes.",
            KeyRuleLabel: "Counter variable",
            KeyRuleFormula: "Start at 0. For each tip, store the old total plus 1.",
            KeyRuleNote: "Reset once at the start of the counting period.",
            ExamplePrompt: "The counter holds 4 mm. Three more tip signals arrive. What will the display show?",
            Steps:
            [
                new("Step 1 · Read the old value", "Start with total = 4."),
                new("Step 2 · Apply each signal", "After each tip the values are 5, 6, 7."),
                new("Step 3 · Read the memory", "The gauge displays 7 mm until another tip or reset.")
            ],
            CommonPitfall: "Setting total to 1 on every tip remembers only the latest event. Adding 1 to the old value counts them all.",
            Questions:
            [
                new("What is a variable in this program?", ["Only the metal bucket", "A named value the program can change", "A kind of rainfall", "A number that can never change"], 1,
                    "The name total refers to a stored value that the controller updates."),
                new("What value should a new daily counter start with?", ["One", "Yesterday’s final value", "Zero", "The day of the month"], 2,
                    "Starting at zero means no rain has yet been counted for this day."),
                new("Which event increases the count?", ["Looking at the display", "Moving the label", "Reading yesterday’s notes", "A tip signal"], 3,
                    "Each tip reports one measured amount of rain to the controller."),
                new("The counter is 2. One tip arrives. What is stored?", ["3", "1", "2", "4"], 0,
                    "The update reads two, adds one and stores three."),
                new("The counter is 6 and no tips arrive. What happens?", ["It returns to 0 at once", "It stays at 6", "It keeps rising by itself", "It changes to 1"], 1,
                    "A stored value persists until an instruction changes it."),
                new("What does total ← total + 1 mean?", ["Replace the total with zero", "Double the total every time", "Add one to the old total and save it", "Send the number to the bucket only"], 2,
                    "The expression uses the old value and stores the updated number."),
                new("A gauge starts at 0, gets two tips and then four more. What does it show?", ["4 mm", "2 mm", "8 mm", "6 mm"], 3,
                    "All six one-millimetre tips count towards the daily total."),
                new("What would happen if total were set to 1 after every tip?", ["It would show 1 even after several tips", "It would count correctly", "It would always display zero", "It would count twice as much"], 0,
                    "Replacing the value with one loses all information about previous tips."),
                new("After five tips, a new-day reset and two more tips, what is displayed?", ["7 mm", "2 mm", "5 mm", "0 mm"], 1,
                    "The reset clears the first day, then the next two tips build a new total."),
                new("Another gauge represents 2 mm per tip. What update measures millimetres correctly?", ["Add 1 per signal", "Reset to 2 per signal", "Add 2 per signal", "Subtract 2 per signal"], 2,
                    "The update must add the amount represented by each input event.")
            ],
            ModelKey: "y5-rain-counter")
    ]);

    private const string GreenhouseFan = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A greenhouse controller compares a temperature reading with a threshold to choose between fan on and fan off.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Greenhouse fan controller</text>
          <rect x="16" y="66" width="85" height="52" rx="6" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="59" y="86" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Sensor</text>
          <text x="59" y="106" text-anchor="middle" font-size="13" font-weight="600" fill="#2563EB" data-part="reading">24 °C</text>
          <path d="M105 92h23m-7-6 7 6-7 6" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M132 92l68-38 68 38-68 38Z" fill="#EDE9FE" stroke="#6D28D9" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="200" y="89" text-anchor="middle" font-size="13" font-weight="600" fill="#6D28D9">Reading &gt;</text>
          <text x="200" y="107" text-anchor="middle" font-size="13" font-weight="600" fill="#6D28D9" data-part="threshold">25 °C?</text>
          <path d="M272 92h25m-6-6 6 6-6 6" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="332" cy="91" r="25" fill="#FFFFFF" stroke="#0F766E" stroke-width="2"/>
          <g data-part="fan">
            <path d="M332 91q-5-22 4-19 9 3-4 19Z" fill="#0F766E" transform="rotate(0 332 91)"/>
            <path d="M332 91q-5-22 4-19 9 3-4 19Z" fill="#0F766E" transform="rotate(90 332 91)"/>
            <path d="M332 91q-5-22 4-19 9 3-4 19Z" fill="#0F766E" transform="rotate(180 332 91)"/>
            <path d="M332 91q-5-22 4-19 9 3-4 19Z" fill="#0F766E" transform="rotate(270 332 91)"/>
          </g>
          <text x="332" y="141" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="state">Fan off</text>
          <text x="200" y="183" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">24 &gt; 25 is false</text>
        </svg>
        """;

    private const string RainCounter = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A tipping bucket sends one pulse to a counter. A box named total holds the stored rainfall, initially zero millimetres.">
          <text x="200" y="24" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Tipping rain gauge</text>
          <path d="M58 55h84l-30 34v14H91V89Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <g data-part="bucket">
            <path d="M73 112l24 14 26-14" fill="none" stroke="#0F766E" stroke-width="5" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <circle cx="98" cy="126" r="4" fill="#64748B" stroke="#0F172A" stroke-width="2"/>
          <path d="M145 100h68m-8-6 8 6-8 6" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="180" y="85" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">Tip signal</text>
          <rect x="230" y="58" width="114" height="79" rx="7" fill="#CCFBF1" stroke="#0F766E" stroke-width="2"/>
          <text x="287" y="83" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">total</text>
          <text x="287" y="116" text-anchor="middle" font-size="21" font-weight="600" fill="#0F766E" data-part="total">0 mm</text>
          <text x="200" y="175" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="out">On each tip: total ← total + 1</text>
        </svg>
        """;
}
