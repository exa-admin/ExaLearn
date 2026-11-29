namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 4, Code: "Y4-C2",
        Title: "Loops, lights and repeating patterns", DisplayOrder: 2,
        Lessons:
    [
        new LessonSpec(
            Code: "2.1",
            Title: "Program a model lighthouse",
            SpecRef: "National Curriculum KS2 · Year 4 · Programming · repetition",
            ConceptSummary: """
                A lighthouse model needs a repeated light signal. Its program has a loop containing two instructions. The first switches the lamp on for one beat. The second switches it off for one beat. Repeat the loop three times and you get three full light signals in six beats.

                A count-controlled loop runs its body a set number of times. The body is the little group of instructions inside the loop. Changing the repeat count lets you change the length of the signal without copying the same two instructions over and over.
                """,
            DiagramSvg: LighthouseLoop,
            DiagramCaption: "Choose how many signals to repeat, then step the lamp one beat at a time. Compare the repeat count with the number of beats.",
            KeyRuleLabel: "Count-controlled loop",
            KeyRuleFormula: "Total beats = repeats × beats in the loop body",
            KeyRuleNote: "One full ON, OFF pair makes one signal.",
            ExamplePrompt: "The controller repeats ON, OFF four times. How many beats pass, and what is the final lamp state?",
            Steps:
            [
                new("Step 1 · Read the body", "There are two beats in each pair."),
                new("Step 2 · Count all beats", "4 × 2 = 8 beats."),
                new("Step 3 · Inspect the last command", "Every pair ends with OFF, so the lamp ends off.")
            ],
            CommonPitfall: "A repeat count of three runs the whole pair three times. It does not stop after three individual instructions.",
            Questions:
            [
                new("What does a loop do?", ["Repeats a group of instructions", "Deletes every instruction", "Moves all lights at once", "Makes a program run only once"], 0,
                    "A loop runs the commands inside its body repeatedly."),
                new("What is the loop body?", ["The name of the device", "The instructions being repeated", "The number at the top only", "A lamp outside the program"], 1,
                    "The loop body contains the actions for each repetition."),
                new("What does Repeat 2 around ON, OFF produce?", ["ON, ON, OFF, OFF", "ON, OFF, OFF", "ON, OFF, ON, OFF", "Only ON"], 2,
                    "The full pair runs once and then runs again in the same order."),
                new("How many beats are in five repeats of ON, OFF?", ["5", "7", "25", "10"], 3,
                    "Each repeat contains two beats, so five repeats contain ten."),
                new("After one full ON, OFF pair, what state is the lamp in?", ["Off", "On", "Both at once", "Permanently broken"], 0,
                    "The last command in each complete pair sets the lamp off."),
                new("What is beat three of ON, OFF repeated?", ["Off", "On", "Finished already in every case", "Neither on nor off"], 1,
                    "If the sequence continues, the third beat starts the second pair with on."),
                new("A signal body is ON, OFF, OFF. How many beats do two repeats take?", ["5", "3", "6", "2"], 2,
                    "Two repeats of a three-beat body take six beats altogether."),
                new("How many full ON, OFF signals fit into 12 beats?", ["12", "24", "3", "6"], 3,
                    "Divide the twelve beats by two beats in each complete pair."),
                new("Why use a repeat command for ten identical signals?", ["One body and a count describe the whole pattern", "It makes the lamp ten times brighter", "It removes the need for a lamp", "It changes the order every time"], 0,
                    "A loop expresses repeated instructions without writing out every copy."),
                new("A three-repeat program ends after six beats. How could it run for eight with the same body?", ["Set repeats to eight", "Set repeats to four", "Remove OFF", "Add a different lamp"], 1,
                    "Four complete pairs each take two beats, making eight beats.")
            ],
            ModelKey: "y4-lighthouse-loop"),
        new LessonSpec(
            Code: "2.2",
            Title: "Print a border from a short pattern",
            SpecRef: "National Curriculum KS2 · Year 4 · Programming · repetition and sequence",
            ConceptSummary: """
                A pattern printer stamps one shape, moves one space right and waits for the next instruction. Instead of typing a whole border, give it a motif. A motif is the short sequence that repeats. A star followed by a dot makes the repeating border star, dot, star, dot.

                A printer can repeat a longer motif too. Compare star, dot with star, dot, dot. In the first border, position five is a star. In the second border, position five is a dot. Count from position one and restart at the beginning of the motif each time its last shape is printed.
                """,
            DiagramSvg: StampBorder,
            DiagramCaption: "Set a motif and step the printer. Predict the shape at position five before the printer reaches it.",
            KeyRuleLabel: "Repeating motif",
            KeyRuleFormula: "After the final stamp of a motif, start again with its first stamp.",
            KeyRuleNote: "The motif length controls where each new copy begins.",
            ExamplePrompt: "A printer repeats star, dot, dot. Which shape appears at position seven?",
            Steps:
            [
                new("Step 1 · Count one motif", "Positions 1–3 are star, dot, dot."),
                new("Step 2 · Repeat it", "Positions 4–6 are star, dot, dot."),
                new("Step 3 · Begin the next copy", "Position 7 is the first shape again, a star.")
            ],
            CommonPitfall: "Two matching stamps in a row do not always mark the end of a motif. Read the whole repeat body before predicting the next position.",
            Questions:
            [
                new("What is a motif in this printer?", ["The entire page size", "The short sequence repeated", "The colour of the printer", "The last space only"], 1,
                    "A motif is the unit copied again and again to make a pattern."),
                new("A motif is dot, star. Which stamp comes first?", ["Star", "Both together", "Dot", "An empty space"], 2,
                    "The printer follows the order given in its motif."),
                new("What follows star, dot, star, dot in a repeating two-shape motif?", ["Two stars at once", "An empty space", "The printer must stop", "Star"], 3,
                    "The last dot completes a pair, so the next pair starts with a star."),
                new("Repeat dot, dot, star twice. How many stamps are printed?", ["6", "3", "5", "2"], 0,
                    "There are three stamps per motif and two copies."),
                new("A motif is star, star, dot. What is position four?", ["Dot", "Star", "Blank", "Both shapes"], 1,
                    "Positions one to three are the first copy. Four starts the next copy."),
                new("A two-stamp motif is repeated four times. What is the last position number?", ["6", "4", "8", "2"], 2,
                    "Four copies of two stamps fill eight positions."),
                new("Which motif would produce dot, star, star, dot, star, star?", ["Star, dot", "Dot, dot, star", "Star, star, dot", "Dot, star, star"], 3,
                    "The first three stamps repeat in the same order in the second group."),
                new("A program prints each motif correctly but the strip stops too early. What might need increasing?", ["The repeat count", "The size of every dot", "The number of printer names", "The gap between the shapes"], 0,
                    "More repeats add complete copies of the same motif."),
                new("Repeat star, dot, dot four times. How many dots appear?", ["4", "8", "12", "6"], 1,
                    "Each copy has two dots and four copies contain eight dots."),
                new("Two programs both print six stamps. Must they give the same pattern?", ["Yes, six determines the shapes", "Yes, all loops print stars first", "No, their motifs or order may differ", "No, a program can never repeat a shape"], 2,
                    "The total count alone does not tell you which shapes are printed or their order.")
            ],
            ModelKey: "y4-pattern-printer")
    ]);

    private const string LighthouseLoop = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A lighthouse with a lamp and six timeline boxes shows a repeat-three program of alternating on and off beats.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">One signal has two beats</text>
          <path d="M64 133l9-65h34l9 65Z" fill="#FFFFFF" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <rect x="71" y="47" width="38" height="20" rx="0" fill="#FEF3C7" stroke="#B45309" stroke-width="2" data-part="lamp"/>
          <path d="M66 46l24-15 24 15Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M58 134h63" fill="none" stroke="#64748B" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <text x="86" y="160" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Lamp</text>
          <text x="250" y="57" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Repeat the pair</text>
          <g data-part="beats">
            <rect x="162" y="80" width="23" height="25" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <rect x="189" y="80" width="23" height="25" rx="3" fill="#FFFFFF" stroke="#64748B" stroke-width="2"/>
            <rect x="216" y="80" width="23" height="25" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <rect x="243" y="80" width="23" height="25" rx="3" fill="#FFFFFF" stroke="#64748B" stroke-width="2"/>
            <rect x="270" y="80" width="23" height="25" rx="3" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
            <rect x="297" y="80" width="23" height="25" rx="3" fill="#FFFFFF" stroke="#64748B" stroke-width="2"/>
          </g>
          <text x="240" y="132" text-anchor="middle" font-size="11" font-weight="600" fill="#0F766E" data-part="pattern">ON, OFF  ·  ON, OFF  ·  ON, OFF</text>
          <text x="200" y="186" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A" data-part="out">3 signals = 6 beats</text>
        </svg>
        """;

    private const string StampBorder = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="An eight-space strip shows a star-dot motif printed twice. Each space is numbered so the next stamp can be predicted.">
          <text x="200" y="27" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Pattern printer</text>
          <g data-part="strip">
            <g>
              <rect x="31" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="49" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#B45309">★</text>
              <text x="49" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">1</text>
            </g>
            <g>
              <rect x="73" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="91" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#0F766E">●</text>
              <text x="91" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">2</text>
            </g>
            <g>
              <rect x="115" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="133" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#B45309">★</text>
              <text x="133" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">3</text>
            </g>
            <g>
              <rect x="157" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="175" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#0F766E">●</text>
              <text x="175" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">4</text>
            </g>
            <g>
              <rect x="199" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="217" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#B45309"/>
              <text x="217" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">5</text>
            </g>
            <g>
              <rect x="241" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="259" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#0F766E"/>
              <text x="259" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">6</text>
            </g>
            <g>
              <rect x="283" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="301" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#B45309"/>
              <text x="301" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">7</text>
            </g>
            <g>
              <rect x="325" y="76" width="36" height="36" rx="4" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="2"/>
              <text x="343" y="100" text-anchor="middle" font-size="18" font-weight="600" fill="#0F766E"/>
              <text x="343" y="135" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">8</text>
            </g>
          </g>
          <text x="200" y="179" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Motif: star, dot</text>
        </svg>
        """;
}
