namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_C4
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 3, Code: "Y3-C4",
        Title: "Pattern postcard workshop", DisplayOrder: 4,
        Lessons:
        [
            new LessonSpec(
                Code: "4.1",
                Title: "Design a repeatable tile",
                SpecRef: "ExaLearn · Year 3 Computing · Repeating text patterns",
                ConceptSummary: "In Python, multiplying a piece of text (a string) by a whole number repeats that whole tile side by side! For example, 'ab' * 2 prints 'abab' and '+' * 4 prints '++++'. Storing the tile and the repeat count in variables lets the exact same short program print endless different borders — and multiplying any text by 0 prints a completely blank line!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Repeating pattern tile strips showing ab times 2 equals abab, plus times 4 equals four pluses, and Q times 0 equals blank">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Python String Multiplication: tile * count</text>
                    <g transform="translate(26,46)">
                      <rect x="0" y="0" width="96" height="36" rx="8" fill="#EEF2FF" stroke="#6366F1" stroke-width="1.8"/>
                      <text x="48" y="23" text-anchor="middle" fill="#3730A3" font-size="14" font-weight="800" font-family="monospace">"ab"</text>
                      <text x="122" y="24" text-anchor="middle" fill="#475569" font-size="15" font-weight="800">× 2 →</text>
                      <rect x="156" y="0" width="64" height="36" rx="7" fill="#6366F1"/><text x="188" y="23" text-anchor="middle" fill="#FFFFFF" font-size="14" font-weight="800" font-family="monospace">ab</text>
                      <rect x="224" y="0" width="64" height="36" rx="7" fill="#818CF8"/><text x="256" y="23" text-anchor="middle" fill="#FFFFFF" font-size="14" font-weight="800" font-family="monospace">ab</text>
                      <text x="312" y="23" fill="#0F172A" font-size="13" font-weight="700" font-family="monospace">abab</text>
                      <text x="380" y="22" fill="#64748B" font-size="11">(4 letters total)</text>
                    </g>
                    <g transform="translate(26,96)">
                      <rect x="0" y="0" width="96" height="36" rx="8" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/>
                      <text x="48" y="23" text-anchor="middle" fill="#065F46" font-size="14" font-weight="800" font-family="monospace">"+"</text>
                      <text x="122" y="24" text-anchor="middle" fill="#475569" font-size="15" font-weight="800">× 4 →</text>
                      <rect x="156" y="0" width="32" height="36" rx="6" fill="#10B981"/><text x="172" y="23" text-anchor="middle" fill="#FFFFFF" font-size="15" font-weight="800">+</text>
                      <rect x="192" y="0" width="32" height="36" rx="6" fill="#34D399"/><text x="208" y="23" text-anchor="middle" fill="#FFFFFF" font-size="15" font-weight="800">+</text>
                      <rect x="228" y="0" width="32" height="36" rx="6" fill="#10B981"/><text x="244" y="23" text-anchor="middle" fill="#FFFFFF" font-size="15" font-weight="800">+</text>
                      <rect x="264" y="0" width="32" height="36" rx="6" fill="#34D399"/><text x="280" y="23" text-anchor="middle" fill="#FFFFFF" font-size="15" font-weight="800">+</text>
                      <text x="312" y="23" fill="#0F172A" font-size="13" font-weight="700" font-family="monospace">++++</text>
                      <text x="380" y="22" fill="#64748B" font-size="11">(4 copies of +)</text>
                    </g>
                    <g transform="translate(26,146)">
                      <rect x="0" y="0" width="96" height="36" rx="8" fill="#FEF2F2" stroke="#F87171" stroke-width="1.8"/>
                      <text x="48" y="23" text-anchor="middle" fill="#991B1B" font-size="14" font-weight="800" font-family="monospace">"Q"</text>
                      <text x="122" y="24" text-anchor="middle" fill="#475569" font-size="15" font-weight="800">× 0 →</text>
                      <rect x="156" y="0" width="140" height="36" rx="7" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1.8" stroke-dasharray="5 4"/>
                      <text x="226" y="22" text-anchor="middle" fill="#94A3B8" font-size="11.5" font-style="italic">(blank line)</text>
                      <text x="312" y="22" fill="#64748B" font-size="11.5">Zero copies = empty!</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Multiplying a text tile by a number stamps out that many complete copies of the whole tile in order.",
                KeyRuleLabel: "Repeating a text tile",
                KeyRuleFormula: "print(tile * count)   — repeats the entire tile as one group",
                KeyRuleNote: "Remember: a 2-character tile repeated 3 times creates 6 characters in total (2 × 3 = 6), not 3!",
                ExamplePrompt: "Your pattern printer reads a tile (such as 'ab') and a whole number (such as 2), then prints that many copies on one line. What happens for counts of 2, 1, 0, and 4?",
                Steps:
                [
                    new("Repeat the whole tile together", "'ab' repeated 2 times keeps the pair together to make 'abab' (4 characters in total)."),
                    new("Try edge cases like 1 and 0", "'xy' × 1 prints 'xy' unchanged; 'Q' × 0 prints zero copies, leaving a completely blank line."),
                    new("Reuse with any symbol", "Using a variable for the tile means changing '+' to '*-' immediately creates a brand-new border pattern!")
                ],
                CommonPitfall: "Thinking 'ab' * 3 has length 3 — each copy of 'ab' has 2 letters, so 3 copies make 6 letters ('ababab').",
                Questions:
                [
                    new("What does Python print for '+-' * 3?",
                        ["+-+-+-", "+-+--", "+++---", "+-3"], 0,
                        "Three complete copies of the two-character tile '+-' appear in order: '+-+-+-' (6 symbols)."),
                    new("What does Python print when the tile 'hey' is repeated 2 times ('hey' * 2)?",
                        ["hey hey", "heyhey", "hheeyy", "hey2"], 1,
                        "String multiplication joins copies directly with no extra space, turning 'hey' * 2 into 'heyhey'."),
                    new("What does 'z' * 5 print on screen?",
                        ["z5", "z z z z z", "zzzzz", "5z"], 2,
                        "Repeating the single letter 'z' five times prints five z's in a row: 'zzzzz'."),
                    new("What appears on screen when you run print('go' * 0)?",
                        ["go", "0", "go0", "A completely blank line (zero copies)"], 3,
                        "Multiplying any text by 0 makes zero copies, so Python prints an empty blank line."),
                    new("How many characters long is the strip made by 'ab' * 3?",
                        ["6 characters", "3 characters", "5 characters", "2 characters"], 0,
                        "Each copy of 'ab' has 2 characters, so 3 copies give 3 × 2 = 6 characters ('ababab')."),
                    new("Which pair of inputs keeps the tile the SAME while making the printed strip longer?",
                        ["'ab' with 2, then 'cd' with 2", "'ab' with 2, then 'ab' with 3", "'ab' with 2, then 'a' with 2", "'xy' with 1, then 'pq' with 1"], 1,
                        "Keeping 'ab' fixed and raising the count from 2 to 3 changes only the length of the strip."),
                    new("What does 'xy' * 1 print?",
                        ["x", "y", "xy", "xyxy"], 2,
                        "Repeating a tile 1 time prints one single unchanged copy: 'xy'."),
                    new("Why is it useful to store the tile inside a variable instead of hard-coding 'ab' forever?",
                        ["Variables make every strip 10 letters long", "Python cannot print letters without variables", "Variables delete spaces automatically", "The exact same program can print any new tile the user types in"], 3,
                        "Storing inputs in variables lets one reusable program work for every pattern without rewriting the code."),
                    new("Maya wants to print '****' using a single-character tile. Which expression works?",
                        ["'*' * 4", "'*' + 4", "'****' * 4", "'*' * 1"], 0,
                        "Multiplying the single star '*' by 4 stamps out four stars in a row: '****'."),
                    new("What is the length of 'cat' * 2?",
                        ["2 characters", "6 characters", "3 characters", "5 characters"], 1,
                        "'cat' has 3 letters, so repeating it twice ('catcat') produces 3 × 2 = 6 characters.")
                ]),
            new LessonSpec(
                Code: "4.2",
                Title: "Make an underline fit the message",
                SpecRef: "ExaLearn · Year 3 Computing · Measuring text with len()",
                ConceptSummary: "Imagine printing a greeting like 'Hi Sam!' with a neat row of '=' signs right underneath it that matches its exact width! Python's len() function counts EVERY character in a message — letters, punctuation marks like '!', AND spaces between words. Save the greeting in a variable, print it first, and then print '=' * len(message) underneath so your underline fits every message automatically!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Squared paper character grid showing A space B takes 3 boxes with 3 equals signs underneath, and Hey! takes 4 boxes with 4 equals signs underneath">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">len(message) counts EVERY box — including spaces &amp; punctuation!</text>
                    <g transform="translate(36,52)">
                      <text x="84" y="14" text-anchor="middle" fill="#1D4ED8" font-size="12.5" font-weight="800">Message: "A B" (len = 3)</text>
                      <rect x="18" y="24" width="44" height="44" rx="6" fill="#EFF6FF" stroke="#3B82F6" stroke-width="2"/><text x="40" y="52" text-anchor="middle" fill="#1E3A8A" font-size="18" font-weight="800" font-family="monospace">A</text>
                      <rect x="66" y="24" width="44" height="44" rx="6" fill="#FEF3C7" stroke="#F59E0B" stroke-width="2" stroke-dasharray="4 3"/><text x="88" y="50" text-anchor="middle" fill="#B45309" font-size="10" font-weight="700">SPACE</text>
                      <rect x="114" y="24" width="44" height="44" rx="6" fill="#EFF6FF" stroke="#3B82F6" stroke-width="2"/><text x="136" y="52" text-anchor="middle" fill="#1E3A8A" font-size="18" font-weight="800" font-family="monospace">B</text>
                      <rect x="18" y="76" width="44" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="40" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <rect x="66" y="76" width="44" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="88" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <rect x="114" y="76" width="44" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="136" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <text x="88" y="136" text-anchor="middle" fill="#475569" font-size="11">3 boxes → 3 equals (===)</text>
                    </g>
                    <g transform="translate(274,52)">
                      <text x="108" y="14" text-anchor="middle" fill="#6D28D9" font-size="12.5" font-weight="800">Message: "Hey!" (len = 4)</text>
                      <rect x="18" y="24" width="42" height="44" rx="6" fill="#F5F3FF" stroke="#8B5CF6" stroke-width="2"/><text x="39" y="52" text-anchor="middle" fill="#5B21B6" font-size="18" font-weight="800" font-family="monospace">H</text>
                      <rect x="64" y="24" width="42" height="44" rx="6" fill="#F5F3FF" stroke="#8B5CF6" stroke-width="2"/><text x="85" y="52" text-anchor="middle" fill="#5B21B6" font-size="18" font-weight="800" font-family="monospace">e</text>
                      <rect x="110" y="24" width="42" height="44" rx="6" fill="#F5F3FF" stroke="#8B5CF6" stroke-width="2"/><text x="131" y="52" text-anchor="middle" fill="#5B21B6" font-size="18" font-weight="800" font-family="monospace">y</text>
                      <rect x="156" y="24" width="42" height="44" rx="6" fill="#FCE7F3" stroke="#EC4899" stroke-width="2"/><text x="177" y="52" text-anchor="middle" fill="#9D174D" font-size="18" font-weight="800" font-family="monospace">!</text>
                      <rect x="18" y="76" width="42" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="39" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <rect x="64" y="76" width="42" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="85" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <rect x="110" y="76" width="42" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="131" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <rect x="156" y="76" width="42" height="36" rx="6" fill="#ECFDF5" stroke="#10B981" stroke-width="1.8"/><text x="177" y="100" text-anchor="middle" fill="#047857" font-size="20" font-weight="800">=</text>
                      <text x="108" y="136" text-anchor="middle" fill="#475569" font-size="11">4 boxes → 4 equals (====)</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Every character — letter, space, or exclamation mark — occupies one square and needs one '=' mark underneath.",
                KeyRuleLabel: "Auto-fitting underline",
                KeyRuleFormula: "underline = '=' * len(message)",
                KeyRuleNote: "Save the message in a variable first so you can both print it and measure its exact length with len().",
                ExamplePrompt: "Write a greeting on squared paper with one character in every square (including spaces and '!'), then draw '=' underneath each filled square. How many '=' marks fit 'A B', 'Z', 'Hey!', and 'River'?",
                Steps:
                [
                    new("Count every single square", "'A B' fills 3 squares: A, space, and B — so len('A B') is 3 and it gets '==='."),
                    new("Include punctuation marks", "'Hey!' has 3 letters plus 1 exclamation mark = 4 characters, so it gets '===='."),
                    new("Use len() so any word fits", "Instead of guessing 5 marks every time, '=' * len(message) works automatically for 'Z' (1) or 'River' (5)!")
                ],
                CommonPitfall: "Forgetting to count spaces or punctuation makes the underline stop too early on phrases like 'Hi Al' or 'Hey!'.",
                Questions:
                [
                    new("How many '=' signs should go directly underneath the greeting 'Bye'?",
                        ["3 (===)", "2 (==)", "4 (++==)", "5 (=====)"], 0,
                        "'Bye' has 3 letters, so len('Bye') is 3 and the underline needs 3 equals signs: '==='."),
                    new("How many '=' signs fit underneath 'Hi Al' (including the space between the two words)?",
                        ["4 (====)", "5 (=====)", "2 (==)", "6 (======)"], 1,
                        "'Hi Al' fills 5 boxes: H, i, space, A, l — so it needs 5 equals signs ('=====')."),
                    new("What does len('OK?') return in Python?",
                        ["1", "2", "3", "4"], 2,
                        "len() counts every character including the question mark: O (1), K (2), ? (3) → 3."),
                    new("Which underline fits the word 'Panda'?",
                        ["===", "====", "======", "====="], 3,
                        "'Panda' has 5 letters (P-a-n-d-a), so it needs exactly 5 equals signs ('=====')."),
                    new("Why is '=' * len(message) better than always typing '====='?",
                        ["Because it automatically adjusts the underline to fit ANY message, short or long", "Because Python cannot print five equals signs", "Because len() deletes all the spaces", "Because it only works for five-letter words"], 0,
                        "Measuring the message at run time makes your program work neatly for 1-letter words or 20-letter sentences."),
                    new("What underline matches a single-letter message like 'Z'?",
                        ["==", "=", "===", "No underline"], 1,
                        "One character occupies one box, so len('Z') is 1 and prints a single '='."),
                    new("A message has 2 letters and 2 spaces inside it. How many '=' marks will '=' * len(message) print?",
                        ["2 marks", "3 marks", "4 marks", "0 marks"], 2,
                        "Both the 2 letters and the 2 spaces occupy character boxes, making 2 + 2 = 4 marks."),
                    new("In 'Hey!', which character is easy to forget if you only count letters?",
                        ["The letter H", "The letter e", "The letter y", "The exclamation mark (!)"], 3,
                        "Punctuation marks like '!' are characters too and must be included in the length."),
                    new("If message = 'River', what are the two lines printed by print(message) followed by print('=' * len(message))?",
                        ["Line 1: River  |  Line 2: =====", "Line 1: =====  |  Line 2: River", "Line 1: River=====  |  Line 2: (blank)", "Line 1: 5  |  Line 2: ====="], 0,
                        "First print(message) prints 'River', then the second print draws 5 equals signs directly beneath it."),
                    new("If someone counts only letters and skips spaces in 'Hi Bo', what goes wrong with the underline?",
                        ["The underline becomes too long", "The underline is 1 mark too short because the space was skipped", "The letters disappear", "Nothing goes wrong"], 1,
                        "Skipping the space gives 4 marks instead of 5, leaving the last letter 'o' without an underline!")
                ]),
            new LessonSpec(
                Code: "4.3",
                Title: "Sketch a frame with equal-width edges",
                SpecRef: "ExaLearn · Year 3 Computing · Building a text frame",
                ConceptSummary: "To put a neat box frame around a message — with '|' bars on both sides and '#' rows along the top and bottom — remember that the two side bars add 2 extra characters to the middle line! The cleverest trick is to build the middle line FIRST (`middle = '|' + word + '|'`), measure its full width with `len(middle)`, and reuse that exact border width on BOTH the top and bottom rows!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Framed text banner showing how vertical bars add 2 characters to Go to make a width of 4, and to Hazel to make a width of 7">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Frame Width = Message Length + 2 Side Bars!</text>
                    <g transform="translate(36,52)">
                      <rect width="198" height="148" rx="10" fill="#FFFFFF" stroke="#93C5FD" stroke-width="1.8"/>
                      <text x="99" y="23" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="800">Word: "Go" (2 letters)</text>
                      <rect x="39" y="36" width="120" height="78" rx="8" fill="#1E293B"/>
                      <text x="99" y="59" text-anchor="middle" fill="#34D399" font-size="17" font-weight="800" font-family="monospace">####</text>
                      <text x="99" y="81" text-anchor="middle" fill="#FFFFFF" font-size="17" font-weight="800" font-family="monospace">|Go|</text>
                      <text x="99" y="103" text-anchor="middle" fill="#34D399" font-size="17" font-weight="800" font-family="monospace">####</text>
                      <text x="99" y="134" text-anchor="middle" fill="#475569" font-size="11.5" font-weight="700">2 + 2 side bars = 4 wide</text>
                    </g>
                    <g transform="translate(264,52)">
                      <rect width="240" height="148" rx="10" fill="#FFFFFF" stroke="#A7F3D0" stroke-width="1.8"/>
                      <text x="120" y="23" text-anchor="middle" fill="#047857" font-size="12" font-weight="800">Word: "Hazel" (5 letters)</text>
                      <rect x="36" y="36" width="168" height="78" rx="8" fill="#1E293B"/>
                      <text x="120" y="59" text-anchor="middle" fill="#FBBF24" font-size="17" font-weight="800" font-family="monospace">#######</text>
                      <text x="120" y="81" text-anchor="middle" fill="#FFFFFF" font-size="17" font-weight="800" font-family="monospace">|Hazel|</text>
                      <text x="120" y="103" text-anchor="middle" fill="#FBBF24" font-size="17" font-weight="800" font-family="monospace">#######</text>
                      <text x="120" y="134" text-anchor="middle" fill="#475569" font-size="11.5" font-weight="700">5 + 2 side bars = 7 wide</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Building the middle line '|Go|' first makes its width 4 — so both top and bottom borders use 4 '#' marks.",
                KeyRuleLabel: "Framed box formula",
                KeyRuleFormula: "middle = '|' + word + '|'   →   border = '#' * len(middle)",
                KeyRuleNote: "Reuse the exact same border variable above and below the middle line so top and bottom always match.",
                ExamplePrompt: "You want to frame any message with '#' on top, '|message|' in the middle, and '#' on the bottom. How wide must the top and bottom edges be for 'Q', 'Go', 'I go', and 'Hazel'?",
                Steps:
                [
                    new("Build the middle row first", "Put a '|' bar on each side of the message: 'Go' becomes '|Go|' (width 4) and 'Hazel' becomes '|Hazel|' (width 7)."),
                    new("Count spaces inside the message", "'I go' has 4 characters (including the space), so '|I go|' is 4 + 2 = 6 characters wide."),
                    new("Reuse one border on top and bottom", "Calculate border = '#' * len(middle) once, then print border, middle, and border again!")
                ],
                CommonPitfall: "Setting border = '#' * len(word) forgets the two '|' side bars, making the top and bottom edges 2 characters too short!",
                Questions:
                [
                    new("How many '#' symbols are needed along the top border to frame the word 'Up!' as '|Up!|'?",
                        ["5 (#####)", "3 (###)", "4 (####)", "6 (######)"], 0,
                        "'Up!' has 3 characters, plus 2 vertical side bars makes 5 characters wide → '#####'."),
                    new("How wide is the middle line '|A to B|' (including both spaces and both side bars)?",
                        ["6 characters", "8 characters", "4 characters", "7 characters"], 1,
                        "'A to B' has 6 characters (including 2 spaces), plus 2 side bars gives 6 + 2 = 8 characters."),
                    new("Which three lines properly frame the single letter 'H'?",
                        ["# / |H| / #", "## / |H| / ##", "### / |H| / ###", "#### / |H| / ####"], 2,
                        "One letter 'H' plus two side bars '|H|' is 3 characters wide, so top and bottom each need '###'."),
                    new("Which value can your program compute ONCE and print twice so both edges always match?",
                        ["The user's name", "Only the left side bar", "The font colour", "The horizontal '#' border line (used on both top and bottom)"], 3,
                        "The top and bottom borders are identical strings of '#' marks, so saving border once avoids mistakes."),
                    new("If a message is 5 letters long ('Hazel'), why is a border of 5 '#' marks too short?",
                        ["Because the two '|' side bars add 2 extra characters, so the frame needs 7 '#' marks", "Because '#' symbols are narrower than letters", "Because 5 is an odd number", "Because 'Hazel' has 7 letters"], 0,
                        "The middle row '|Hazel|' is 7 characters wide (5 letters + 2 side bars), so 5 '#' marks leave the corners uncovered."),
                    new("How many '#' marks frame the word 'Me' when formatted as '|Me|'?",
                        ["2 (##)", "4 (####)", "3 (###)", "5 (#####)"], 1,
                        "Two letters plus two side bars equal 4 characters → '####'."),
                    new("How can you quickly check whether you forgot one of the '|' side bars?",
                        ["Check only the first letter", "Count the vowels in the word", "Compare the length of the middle row with the top and bottom border lengths", "Change '#' to '*'"], 2,
                        "In a tidy rectangular frame, all three rows must have the exact same character length."),
                    new("What is len('|I go|')?",
                        ["3", "4", "5", "6"], 3,
                        "Count every character inside '|I go|': |, I, space, g, o, | → 6 characters."),
                    new("In Python, which order of lines builds the frame cleanly?",
                        ["Build middle = '|' + msg + '|', then border = '#' * len(middle), then print border, middle, border", "Print border before reading msg", "Count only the consonants in msg", "Always print 10 '#' marks no matter what"], 0,
                        "Constructing the middle row first guarantees len(middle) automatically includes both side bars."),
                    new("What is the border width for the framed message '|Hi Sam|'?",
                        ["6", "8", "7", "5"], 1,
                        "'Hi Sam' has 6 characters (including the space), plus 2 side bars = 8 characters wide.")
                ]),
            new LessonSpec(
                Code: "4.4",
                Title: "Test a personalised postcard",
                SpecRef: "ExaLearn · Year 3 Computing · Designing & testing a postcard",
                ConceptSummary: "Now put everything together to build a personalised postcard printer! Your program reads three separate inputs: who the postcard is TO (recipient), who it is FROM (sender), and a decoration symbol (such as '+', '*', or '='). First build the greeting line `Hi RECIPIENT!`, measure THAT greeting line to make the matching top and bottom borders, and finish with `From SENDER` on the last line!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Personalised postcard showing inputs Sam, Elizabeth, and star producing a 7-star border above and below Hi Sam! followed by From Elizabeth">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#FEFCE8" stroke="#EAB308" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#713F12" font-size="14" font-weight="700">Personalised Postcard: Border Matches the Greeting Line!</text>
                    <g transform="translate(24,46)">
                      <rect width="186" height="160" rx="10" fill="#FFFFFF" stroke="#CBD5E1" stroke-width="1.5"/>
                      <text x="93" y="23" text-anchor="middle" fill="#1E293B" font-size="12.5" font-weight="800">3 User Inputs</text>
                      <rect x="14" y="36" width="158" height="32" rx="6" fill="#EFF6FF"/>
                      <text x="24" y="56" fill="#1D4ED8" font-size="11.5" font-weight="700">To: Sam</text>
                      <rect x="14" y="76" width="158" height="32" rx="6" fill="#F5F3FF"/>
                      <text x="24" y="96" fill="#6D28D9" font-size="11.5" font-weight="700">From: Elizabeth</text>
                      <rect x="14" y="116" width="158" height="32" rx="6" fill="#ECFDF5"/>
                      <text x="24" y="136" fill="#047857" font-size="11.5" font-weight="700">Symbol: *</text>
                    </g>
                    <path d="M 218 126 L 246 126" stroke="#D97706" stroke-width="3" stroke-linecap="round"/>
                    <polygon points="252,126 242,120 242,132" fill="#D97706"/>
                    <g transform="translate(260,46)">
                      <rect width="256" height="160" rx="10" fill="#FFFFFF" stroke="#0EA5E9" stroke-width="2"/>
                      <rect x="202" y="14" width="38" height="44" rx="4" fill="#E0F2FE" stroke="#0284C7" stroke-width="1.5" stroke-dasharray="3 2"/>
                      <text x="221" y="40" text-anchor="middle" fill="#0369A1" font-size="10" font-weight="700">STAMP</text>
                      <text x="22" y="46" fill="#047857" font-size="17" font-weight="800" font-family="monospace">*******</text>
                      <text x="22" y="74" fill="#1D4ED8" font-size="17" font-weight="800" font-family="monospace">Hi Sam!</text>
                      <text x="22" y="102" fill="#047857" font-size="17" font-weight="800" font-family="monospace">*******</text>
                      <text x="22" y="130" fill="#6D28D9" font-size="15" font-weight="700" font-family="monospace">From Elizabeth</text>
                      <text x="128" y="150" text-anchor="middle" fill="#64748B" font-size="10">len("Hi Sam!") = 7 → 7 stars (sender length doesn't change it!)</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "The greeting 'Hi Sam!' is 7 characters long, so both borders have 7 stars even though the sender name 'Elizabeth' is longer.",
                KeyRuleLabel: "Postcard layout rule",
                KeyRuleFormula: "greeting = 'Hi ' + recipient + '!'   →   border = symbol * len(greeting)",
                KeyRuleNote: "Only the greeting line sets the border width; the sender's name appears on the fourth line ('From ...').",
                ExamplePrompt: "A postcard reads Recipient = 'May', Sender = 'Elizabeth', and Symbol = '='. Predict all four lines of the postcard before running your code!",
                Steps:
                [
                    new("Build the greeting first", "'Hi ' + 'May' + '!' makes 'Hi May!' — count all 7 characters: H, i, space, M, a, y, !."),
                    new("Make the matching border", "Multiply the symbol '=' by 7 to get '=======' for both line 1 and line 3."),
                    new("Add the signature and test new cases", "Print 'From Elizabeth' on line 4 — then test with a 1-letter name, a name with a space, and a different symbol!")
                ],
                CommonPitfall: "Measuring the sender's name instead of the greeting line — remember, a long sender like 'Elizabeth' does NOT widen the greeting border!",
                Questions:
                [
                    new("For Recipient = 'Li', Sender = 'Mia', and Symbol = '+', how many '+' signs belong on the top border?",
                        ["6 (++++++), matching 'Hi Li!'", "2 (++), matching 'Li'", "8 (++++++++), matching 'From Mia'", "3 (+++), matching 'Mia'"], 0,
                        "Count every character in 'Hi Li!': H, i, space, L, i, ! = 6 characters → '++++++'."),
                    new("What is the exact greeting line and border for Recipient = 'Ali', Sender = 'J', and Symbol = '*'?",
                        ["Border '*****' with 'Hi Ali!'", "Border '*******' (7 stars) with 'Hi Ali!'", "Border '***' with 'Hi Ali!'", "Border '******' with 'Hi J!'"], 1,
                        "'Hi Ali!' has 7 characters (H-i-space-A-l-i-!), so the border needs 7 stars: '*******'."),
                    new("For Recipient = 'E', Sender = 'Tom', and Symbol = '#', how many '#' symbols appear on the top border?",
                        ["1 (#)", "3 (###)", "5 (#####)", "8 (########)"], 2,
                        "Even a 1-letter name makes 'Hi E!' which has 5 characters (H, i, space, E, !), giving '#####'."),
                    new("If you change ONLY the sender from 'Max' to 'Elizabeth', which line of the postcard changes?",
                        ["Only the top border", "All four lines", "The greeting line 'Hi May!'", "Only the final signature line ('From Elizabeth')"], 3,
                        "The sender is used only on the fourth line; the greeting and both borders stay completely unchanged."),
                    new("Recipient = 'Jo Li' has a space in the middle! How long is the greeting 'Hi Jo Li!'?",
                        ["9 characters", "7 characters", "5 characters", "8 characters"], 0,
                        "Count every box including both spaces and '!': H-i-space-J-o-space-L-i-! = 9 characters."),
                    new("What happens when the recipient and sender have the exact same name (both 'Jo') with symbol '#'?",
                        ["The program prints an error", "It prints '######', 'Hi Jo!', '######', and 'From Jo'", "It leaves out the 'From' line", "It combines them into 'Hi Jo Jo!'"], 1,
                        "Matching names still fill their two separate roles cleanly: 'Hi Jo!' in the greeting and 'From Jo' in the signature."),
                    new("Why is testing a LONG sender ('Elizabeth') with a SHORT recipient ('May') a smart test case?",
                        ["Because Elizabeth starts with E", "Because it makes the screen brighter", "It checks that your border wrongly measuring the sender would be caught immediately", "Because short names cannot use '='"], 2,
                        "Different lengths immediately reveal if your code accidentally measured the sender instead of the greeting!"),
                    new("In Python, which line correctly builds the greeting for a variable called recipient?",
                        ["greeting = 'Hi' + recipient", "greeting = recipient + '!'", "greeting = 'From ' + recipient", "greeting = 'Hi ' + recipient + '!'"], 3,
                        "Remember the space after 'Hi' and the exclamation mark at the end: 'Hi ' + recipient + '!'."),
                    new("After your postcard looks right for your first example, what is the best next test?",
                        ["Try a different name length, a name with a space, and a new symbol", "Run the exact same inputs four more times", "Delete the signature line", "Only check the colour of the keyboard"], 0,
                        "Testing varied inputs proves your code adapts dynamically instead of relying on hard-coded lengths or symbols."),
                    new("How many lines in total does the finished personalised postcard print?",
                        ["3 lines", "4 lines (top border, greeting, bottom border, signature)", "2 lines", "5 lines"], 1,
                        "The postcard prints exactly 4 lines: top border, 'Hi RECIPIENT!', matching bottom border, and 'From SENDER'.")
                ])
        ]);
}
