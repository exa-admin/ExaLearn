namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y05_M5
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS", YearGroup: 5, Code: "Y5-M5",
        Title: "Moving shapes on a coordinate grid", DisplayOrder: 5,
        Lessons:
    [
        new LessonSpec(
            Code: "5.1",
            Title: "Translate a triangle",
            SpecRef: "National Curriculum KS2 · Year 5 · Position and direction",
            ConceptSummary: """
                A translation slides a shape across a flat grid. Every corner moves the same distance in the same direction. The shape keeps its size and the way it faces. Pick one corner as a landmark and use the same corner when you compare the two positions.

                On this grid the right-angled corner starts at (1, 1). The first number tells you how far across and the second how far up. Sliding three squares right and one up moves that corner to (4, 2). Apply the same move to the other two corners to place the whole triangle.
                """,
            DiagramSvg: TranslateGrid,
            DiagramCaption: "Change the horizontal and vertical slide. Follow the right-angled corner, then check the other two vertices.",
            KeyRuleLabel: "Translation",
            KeyRuleFormula: "Apply the same horizontal and vertical move to every point.",
            KeyRuleNote: "Read coordinates across first and up second.",
            ExamplePrompt: "A corner starts at (2, 1). Where is it after moving four squares right and two up?",
            Steps:
            [
                new("Step 1 · Move across", "2 + 4 = 6."),
                new("Step 2 · Move up", "1 + 2 = 3."),
                new("Step 3 · Write the coordinate", "The new corner is at (6, 3).")
            ],
            CommonPitfall: "Count spaces crossed, rather than counting the starting grid line as the first move.",
            Questions:
            [
                new("What does a translation do?", ["Slides a shape", "Turns a shape", "Flips a shape", "Stretches a shape"], 0,
                    "Every point slides by the same move in a translation."),
                new("Which number gives the horizontal position in (5, 2)?", ["2", "5", "7", "3"], 1,
                    "The first coordinate measures the distance across."),
                new("Which feature stays the same after a translation?", ["The position of every point", "All coordinate numbers always", "The direction the shape faces", "The distance from the origin always"], 2,
                    "Sliding keeps size and orientation, although positions change."),
                new("Move (1, 3) two squares right. Where does it land?", ["(1, 5)", "(3, 5)", "(2, 3)", "(3, 3)"], 3,
                    "Add two to the first number and leave the height unchanged."),
                new("Move (4, 2) three squares up. What is the result?", ["(4, 5)", "(7, 2)", "(4, 3)", "(1, 2)"], 0,
                    "A vertical move changes only the second coordinate."),
                new("What slide takes (2, 1) to (5, 3)?", ["Two right and three up", "Three right and two up", "Three left and two down", "Five right and three up"], 1,
                    "The horizontal increase is three and the vertical increase is two."),
                new("Move (6, 4) two left and one down. Where is the image?", ["(8, 5)", "(5, 2)", "(4, 3)", "(4, 5)"], 2,
                    "Subtract two from the horizontal coordinate and one from the vertical."),
                new("One corner slides four right. How far right must the other corners slide?", ["One square each", "Different amounts", "Twice as far as the first", "Four squares each"], 3,
                    "Every corresponding point has the same displacement."),
                new("A corner ends at (7, 4) after moving two right and three up. Where did it start?", ["(5, 1)", "(9, 7)", "(4, 2)", "(5, 7)"], 0,
                    "Undo the slide by subtracting two across and three up."),
                new("A triangle finishes pointing the other way. Could a single translation do this?", ["Yes, if it slides far enough", "No, a slide preserves orientation", "Yes, if it moves up first", "Yes, if the grid is square"], 1,
                    "An orientation change needs a different transformation from a translation.")
            ],
            ModelKey: "y5-translate-shape"),
        new LessonSpec(
            Code: "5.2",
            Title: "Reflect a flag across a mirror line",
            SpecRef: "National Curriculum KS2 · Year 5 · Position and direction",
            ConceptSummary: """
                A reflection flips a shape across a mirror line. Imagine folding the paper along that line. The original flag and its image should meet exactly. Each corner lands on the other side at the same distance from the line, measured straight across at a right angle.

                The dashed mirror line on this grid is vertical at x = 4. A point at (1, 1) is three squares to its left. Its reflection is three squares to its right at (7, 1). The height stays the same. Move the original flag and see how its reflection follows.
                """,
            DiagramSvg: ReflectGrid,
            DiagramCaption: "Move the original flag towards the vertical mirror. Compare the horizontal gaps between matching corners and the mirror.",
            KeyRuleLabel: "Reflection",
            KeyRuleFormula: "Equal perpendicular distances on opposite sides of the mirror line",
            KeyRuleNote: "A point directly on the mirror line stays in place.",
            ExamplePrompt: "A flag corner at (2, 3) is reflected across the vertical line x = 4. Where is its image?",
            Steps:
            [
                new("Step 1 · Count to the mirror", "From x = 2 to x = 4 is two squares."),
                new("Step 2 · Count beyond it", "Two squares past x = 4 gives x = 6."),
                new("Step 3 · Keep the height", "The image is (6, 3).")
            ],
            CommonPitfall: "Measuring from the edge of the page gives the wrong image. Count from the mirror line to each matching point.",
            Questions:
            [
                new("What does a reflection do?", ["Slides a shape without turning it", "Flips a shape across a line", "Changes its size", "Removes its corners"], 1,
                    "A reflection makes a mirror image across a line."),
                new("How far from a mirror line is a reflected point?", ["Always one square", "Twice as far as the original", "The same perpendicular distance as the original", "Half as far as the original"], 2,
                    "Folding along the line brings equally distant corresponding points together."),
                new("Which coordinate stays the same across a vertical mirror?", ["The horizontal coordinate always", "Both always", "Neither ever", "The vertical coordinate"], 3,
                    "A vertical mirror changes horizontal position and preserves height."),
                new("A point is one square left of a vertical mirror. Where is its image?", ["One square right at the same height", "One square higher", "Two squares right of the mirror", "On the mirror line"], 0,
                    "Corresponding points have equal gaps on opposite sides."),
                new("Reflect (3, 2) across x = 4. Where is it?", ["(4, 2)", "(5, 2)", "(3, 4)", "(5, 4)"], 1,
                    "It is one square left of x = 4, so its image is one square right."),
                new("Where does a point on the mirror line land?", ["One square away", "On the opposite page edge", "At the same point", "At the origin always"], 2,
                    "Its distance from the mirror is zero before and after reflection."),
                new("Reflect (1, 4) across x = 3. What is the image?", ["(4, 1)", "(3, 4)", "(6, 4)", "(5, 4)"], 3,
                    "Two squares left of x = 3 becomes two squares right at x = 5."),
                new("An arrow points right towards a vertical mirror. Which way does its reflected arrow point?", ["Left", "Right", "Up", "Down"], 0,
                    "Reflection in a vertical line reverses the horizontal direction."),
                new("Two matching points are (2, 1) and (8, 1). Where is their vertical mirror?", ["x = 6", "x = 5", "x = 4", "x = 3"], 1,
                    "The midpoint between 2 and 8 is 5, three squares from each point."),
                new("Reflect a flag twice in the very same line. What is the result?", ["It doubles in size", "It moves further away each time", "It returns to its starting position", "It turns through a quarter turn"], 2,
                    "The second flip undoes the first, point by point.")
            ],
            ModelKey: "y5-reflect-shape")
    ]);

    private const string TranslateGrid = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A triangle with right angle at (1,1) is translated three squares right and one up. Its corresponding corner lands at (4,2).">
          <g>
            <g>
              <path d="M88 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="88" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">0</text>
            </g>
            <g>
              <path d="M112 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="112" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">1</text>
            </g>
            <g>
              <path d="M136 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="136" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">2</text>
            </g>
            <g>
              <path d="M160 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="160" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">3</text>
            </g>
            <g>
              <path d="M184 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="184" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">4</text>
            </g>
            <g>
              <path d="M208 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="208" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">5</text>
            </g>
            <g>
              <path d="M232 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="232" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">6</text>
            </g>
            <g>
              <path d="M256 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="256" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">7</text>
            </g>
            <g>
              <path d="M280 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="280" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">8</text>
            </g>
            <g>
              <path d="M88 155H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="159" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">0</text>
            </g>
            <g>
              <path d="M88 131H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="135" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">1</text>
            </g>
            <g>
              <path d="M88 107H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="111" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">2</text>
            </g>
            <g>
              <path d="M88 83H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="87" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">3</text>
            </g>
            <g>
              <path d="M88 59H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="63" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">4</text>
            </g>
            <g>
              <path d="M88 35H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="39" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">5</text>
            </g>
            <path d="M88 35V155H280" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="298" y="160" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">x</text>
            <text x="88" y="26" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">y</text>
          </g>
          <path d="M112 131h48l-48-24Z" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="original"/>
          <path d="M184 107h48l-48-24Z" fill="#CCFBF1" stroke="#0F766E" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="image"/>
          <text x="200" y="195" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Right-angled corner: (1, 1) → (4, 2)</text>
        </svg>
        """;

    private const string ReflectGrid = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A flag triangle is mirrored across the vertical line x equals 4. The corners at (1,1) and (7,1) are equally far from the line.">
          <g>
            <g>
              <path d="M88 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="88" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">0</text>
            </g>
            <g>
              <path d="M112 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="112" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">1</text>
            </g>
            <g>
              <path d="M136 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="136" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">2</text>
            </g>
            <g>
              <path d="M160 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="160" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">3</text>
            </g>
            <g>
              <path d="M184 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="184" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">4</text>
            </g>
            <g>
              <path d="M208 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="208" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">5</text>
            </g>
            <g>
              <path d="M232 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="232" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">6</text>
            </g>
            <g>
              <path d="M256 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="256" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">7</text>
            </g>
            <g>
              <path d="M280 35V155" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="280" y="172" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">8</text>
            </g>
            <g>
              <path d="M88 155H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="159" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">0</text>
            </g>
            <g>
              <path d="M88 131H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="135" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">1</text>
            </g>
            <g>
              <path d="M88 107H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="111" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">2</text>
            </g>
            <g>
              <path d="M88 83H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="87" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">3</text>
            </g>
            <g>
              <path d="M88 59H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="63" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">4</text>
            </g>
            <g>
              <path d="M88 35H280" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
              <text x="73" y="39" text-anchor="middle" font-size="11" font-weight="600" fill="#64748B">5</text>
            </g>
            <path d="M88 35V155H280" fill="none" stroke="#64748B" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            <text x="298" y="160" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">x</text>
            <text x="88" y="26" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">y</text>
          </g>
          <path d="M184 28V156" stroke="#B45309" stroke-width="2" stroke-dasharray="4 3"/>
          <path d="M112 131h48l-48-24Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="original"/>
          <path d="M256 131h-48l48-24Z" fill="#CCFBF1" stroke="#0F766E" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" data-part="image"/>
          <text x="200" y="195" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Mirror line x = 4  ·  Equal gaps on both sides</text>
        </svg>
        """;
}
