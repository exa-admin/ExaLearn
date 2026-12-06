# Writing ExaLearn lessons and quizzes

This guide is for anyone adding or upgrading course content. The site's pages and styles stay as they are;
this is about what goes *into* them: explanations, diagrams, worked examples and quizzes for the National
Curriculum for England, Years 3–11.

## How content is organised

- A **topic** is one unit of a year's course (for example *Y8 Maths · Pythagoras' theorem*). It has 2–4 **lessons**.
- Each lesson has: an explanation, a diagram drawn for that lesson, a key rule, a worked example, a common
  mistake, and a 10-question quiz. Some lessons also have a reading story (English) or an experiment (Science).
- After the quiz the child takes the IQ test, which draws reasoning puzzles from the bank in `Data/Curriculum/Iq`.

### One file per topic

```
src/ExaLearn.Web/Data/Curriculum/Courses/Y{yy}/{Subject}/Y{yy}_{L}{n}.cs
```

`{yy}` is the two-digit year, `{Subject}` is `Maths`, `English`, `Science`, `Geography`, `History` or `Computing`,
and `{L}{n}` is the topic code's letter and number. Topic `Y8-M4` lives in
`Courses/Y08/Maths/Y08_M4.cs` as `public static class Y08_M4`. The file is found automatically: there is no list
to edit.

| Subject   | SubjectCode | Letter |
|-----------|-------------|--------|
| Maths     | `MATHS`     | `M`    |
| English   | `ENGLISH`   | `E`    |
| Science   | `SCIENCE`   | `S`    |
| Geography | `GEOG`      | `G`    |
| History   | `HIST`      | `H`    |
| Computing | `COMP`      | `C`    |

### New topics and upgraded topics

- **Upgrading an original topic** (one defined in `Data/Curriculum/*Curriculum.cs`): use the **same topic code
  and DisplayOrder**, and keep **every original lesson code**. Children's progress is stored against these codes.
  You may improve titles and every word of content, and you may add lessons (`4.4`, `4.5`, …). Carry over any
  `StoryPassage`, `SummaryKeyPoints` and `Experiment` (improve them if you like). Replace shared library diagrams
  (`DiagramLibrary.*`) with a diagram drawn for the lesson.
- **A new topic** takes the next unused topic number and DisplayOrder for its subject and year. Its lessons are
  numbered `{DisplayOrder}.1`, `{DisplayOrder}.2`, …
- **Year 3's original topics are being reworked separately.** Never redefine them; Year 3 only gets new topics.

## The file

Use named arguments: it keeps the long `LessonSpec` readable and stops fields being swapped.

```csharp
namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Pythagoras' theorem.</summary>
public static class Y08_M9
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M9",
        Title: "Pythagoras' Theorem",
        DisplayOrder: 9,
        Lessons:
        [
            new LessonSpec(
                Code: "9.1",
                Title: "Finding the Hypotenuse",
                SpecRef: "National Curriculum KS3 · Geometry: Pythagoras' theorem",
                ConceptSummary: """
                    The hypotenuse is the longest side of a right-angled triangle. It is always the side opposite the right angle, so find the little square in the corner first and look straight across from it.

                    Pythagoras' theorem links the three sides. Draw a square on each side: the two smaller squares together have exactly the same area as the big square on the hypotenuse. For a triangle with sides 3, 4 and 5, that is 9 + 16 = 25.

                    So to find the hypotenuse: square the two shorter sides, add them, then take the square root. The answer must be longer than both of the sides you started with.
                    """,
                DiagramSvg: FindingTheHypotenuse,
                DiagramCaption: "Square the two shorter sides, add them, then square root: 36 + 64 = 100, so x = 10 cm.",
                KeyRuleLabel: "Pythagoras' theorem",
                KeyRuleFormula: "a² + b² = c²   (c is the hypotenuse)",
                KeyRuleNote: "Only works in right-angled triangles. c is always the side opposite the right angle.",
                ExamplePrompt: "A right-angled triangle has shorter sides of 6 cm and 8 cm. Find the length of the hypotenuse, x.",
                Steps:
                [
                    new("Step 1 · Label the sides", "a = 6, b = 8, and the hypotenuse c = x"),
                    new("Step 2 · Square and add", "x² = 6² + 8² = 36 + 64 = 100"),
                    new("Step 3 · Square root", "x = √100 = 10 cm"),
                    new("Step 4 · Check it makes sense", "10 cm is longer than 6 cm and 8 cm ✓")
                ],
                CommonPitfall: "Adding the sides before squaring: 6 + 8 = 14 is not the hypotenuse. Square each side first, add the squares, and take the square root last. If your answer is shorter than a side you were given, something has gone wrong.",
                Questions:
                [
                    new("In a right-angled triangle, which side is the hypotenuse?",
                        ["The side opposite the right angle", "The side along the bottom", "The shortest side", "Either side touching the right angle"], 0,
                        "The hypotenuse is always opposite the right angle, and it is the longest side. The bottom side is often one of the shorter sides."),
                    new("The shorter sides of a right-angled triangle are 6 cm and 8 cm. How long is the hypotenuse?",
                        ["10 cm", "14 cm", "100 cm", "48 cm"], 0,
                        "6² + 8² = 36 + 64 = 100 and √100 = 10 cm. 14 cm comes from adding the sides without squaring; 100 is c², not c."),
                    // …eight more, harder as they go (see "Quizzes" below).
                ]),
        ]);

    private const string FindingTheHypotenuse = """
        <svg viewBox="0 0 400 230" class="diagram-svg" role="img" aria-label="Right-angled triangle with shorter sides 6 cm and 8 cm and hypotenuse x, with the working 36 + 64 = 100 so x = 10 cm">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Finding the hypotenuse x</text>
          <polygon points="40,190 200,190 40,70" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M 40 178 H 52 V 190" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="32" y="134" text-anchor="end" fill="#1D4ED8" font-size="12" font-weight="700">6 cm</text>
          <text x="120" y="208" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">8 cm</text>
          <text x="128" y="118" fill="#B45309" font-size="14" font-weight="700">x</text>
          <text x="140" y="104" fill="#B45309" font-size="10.5">hypotenuse</text>
          <rect x="236" y="56" width="150" height="138" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g text-anchor="middle" font-size="12" fill="#0F172A">
            <text x="311" y="80" font-weight="700">a² + b² = c²</text>
            <text x="311" y="104">6² + 8² = x²</text>
            <text x="311" y="128">36 + 64 = 100</text>
            <text x="311" y="152">x = √100</text>
          </g>
          <text x="311" y="178" text-anchor="middle" fill="#047857" font-size="13" font-weight="700">x = 10 cm</text>
        </svg>
        """;
}
```

`TopicSpec`, `LessonSpec`, `QuestionSpec`, `ExperimentSpec` (in `ExaLearn.Web.Data.Curriculum`) and `WorkedStep`
(in `ExaLearn.Web.Data`) need no `using` lines. Keep diagrams as `private const string` fields in the same class.
Raw string literals (`"""`) keep line breaks; every content line must be indented at least as far as the closing
`"""`.

## Writing the lesson

### Field limits (the production database stores no more than this)

| Field | Limit | What it is |
|---|---|---|
| `Title` | 200 | Plain and specific: *Finding the Hypotenuse*, not *Pythagoras Part 2*. |
| `SpecRef` | 120 | Where it sits in the curriculum, in words: `National Curriculum KS2 · Year 4 · Fractions`, `GCSE Biology · Cell biology`. Never invent spec codes. |
| `ConceptSummary` | 250–1,200 chars | The explanation. 2–3 short paragraphs separated by a blank line. |
| `DiagramCaption` | 300 | One or two sentences telling the child what to look at in the diagram. |
| `KeyRuleLabel` | 120 | Name of the rule: *Pythagoras' theorem*, *Fronted adverbials*, *Ohm's law*. |
| `KeyRuleFormula` | 240 | The rule itself, short. Shown in bold monospace. |
| `KeyRuleNote` | 320 | When it applies, or the one condition to remember. |
| `ExamplePrompt` | – | A real, exam-style question. |
| `Steps` | 3–6 | `new("Step 1 · Short label", "the working")`. Shown in monospace, so keep each line short. |
| `CommonPitfall` | 400 | The specific mistake children make here, and how to avoid it. |
| `Questions` | exactly 10 | See *Quizzes*. |

### The explanation

- Open with the idea in plain words, then explain *why* it works or *how* to do it, then show it on a concrete
  example. A child who reads only the explanation should be able to attempt question 1.
- Use the numbers, names and words that appear in the diagram and worked example, so the three agree.
- Plain text only: no HTML, Markdown, bullet characters or emoji. Use a blank line between paragraphs.
- Last paragraph may be `Key words: hypotenuse (the longest side…), …` when there are new terms.

### Voice

- **Years 3–6:** short sentences, everyday words, talk to the child ("you"). Concrete British examples: pocket money
  in pounds and pence, a school trip, a football pitch, a recipe in grams.
- **Years 7–9:** clear and precise; introduce subject vocabulary and use it correctly.
- **Years 10–11:** GCSE language. Use command words (*describe*, *explain*, *evaluate*), mention how marks are earned,
  and point out exam traps.
- Always British spelling and units: colour, centre, metre, litre, £, °C, km. No "Let's dive in", no exclamation
  marks for excitement, no emoji.

### Accuracy

Every fact, number, date, quotation and definition must be right. Work every calculation out twice. If a fact is
disputed or varies by exam board, choose the version in the National Curriculum or that all major boards accept,
and do not over-specify. Quote only texts out of copyright (Shakespeare, Dickens, the Romantics, war poets who died
before 1956) or write your own passages.

## Diagrams

Every lesson draws its **own** diagram, about the lesson's actual example. The validator rejects a diagram copied
from another lesson.

```xml
<svg viewBox="0 0 400 220" class="diagram-svg" role="img" aria-label="What the picture shows, in a sentence">
```

- Width 400; height 160–320. No `width`/`height` attributes. Everything inside the viewBox, nothing overlapping.
- Plain SVG elements only: `rect`, `circle`, `ellipse`, `line`, `polyline`, `polygon`, `path`, `text`, `tspan`, `g`,
  `defs`, `marker`. No `<style>`, `<script>`, `<image>`, `<foreignObject>`, links or external fonts.
- It must be well-formed XML: write `&amp;` for &, `&lt;` for <. Use Unicode for symbols: × ÷ ² ³ √ ° π → ≤ ≥ ½.
- Set colours on each element with these values (they match the site):

| Use | Stroke / text | Fill |
|---|---|---|
| Ink (text, outlines) | `#0F172A` | – |
| Muted labels | `#64748B` | – |
| Grid lines, borders | `#CBD5E1` | `#F8FAFC` panel, `#FFFFFF` |
| Blue (main) | `#2563EB` stroke, `#1D4ED8` text | `#DBEAFE` |
| Teal | `#0D9488` stroke, `#0F766E` text | `#CCFBF1` |
| Amber (highlight) | `#D97706` stroke, `#B45309` text | `#FEF3C7` |
| Violet | `#7C3AED` stroke, `#6D28D9` text | `#EDE9FE` |
| Green (answer, correct) | `#059669` stroke, `#047857` text | `#ECFDF5` |
| Red (mistake, warning) | `#DC2626` stroke, `#B91C1C` text | `#FEF2F2` |

- Text: a bold title at the top (`font-size="12" font-weight="700"`), labels 10.5–13. Never smaller than 10.
  Dark text on light fills only.
- Good diagram types: labelled shapes with measurements, number lines, bar models, place-value charts, axes with
  gridlines and plotted points (draw them to scale), area models; sentence diagrams with colour-coded clauses,
  paragraph-structure flows, annotated quotations; labelled cells, circuits with standard symbols, particle
  models, food webs, results graphs; cross-sections, process cycles, climate graphs, sketch maps; timelines drawn to
  scale, cause-and-consequence maps, source annotations; flowcharts with standard shapes, logic gates with truth
  tables, binary place value, network topologies.
- The `aria-label` describes what the picture shows, so a child using a screen reader gets the same information.

### Interactive investigations

Keep a complete labelled drawing in `DiagramSvg`. Set the lesson's optional `ModelKey` to the key registered in
`wwwroot/js/models`. The seeder pairs the drawing with the activity. The Years 3–5 investigations use
`ui.diagram()` to animate the original drawing, with `data-part` attributes identifying movable parts.
Use ordinary buttons and labelled sliders, describe the result with `ui.say()` and use `ui.tween()` for movement
so reduced-motion settings are respected. Run `node tools/model-smoke/smoke.mjs` to exercise the registered
activities against the actual lesson diagrams and settings.

## Quizzes

Exactly 10 questions per lesson. Use `new(prompt, [four options], correctIndex, explanation)` for multiple choice. Use `QuestionSpec.Spelling(prompt, word, explanation)` for a word the learner types. A spelling prompt should identify the word from a sentence and a sound, letter or root-word clue. Teach the tricky letters in the explanation.

- **Build up:** questions 1–3 check the idea, 4–7 apply it, 8–10 are multi-step, worded problems or exam-style.
- **Self-contained:** the quiz page does not show the lesson's diagram, so put everything needed in the question.
- **One right answer, three wrong answers that come from real mistakes** (adding instead of squaring, mixing up
  *its/it's*, confusing weather with climate). Wrong answers are the same type and similar length as the right one.
- Options are shuffled on screen, so never write "all of the above", "both A and B" or anything that relies on order.
  `correctIndex` can be any position.
- **Explanation** (30+ characters, usually 1–3 sentences): show the working or the reason, then name the trap behind
  the most tempting wrong answer.
- Vary the question styles: calculate, choose the correct sentence, spot the mistake, which word/fact fits, what
  happens next, which conclusion does the evidence support.
- No two questions in a lesson may be the same, and do not repeat the worked example's numbers.

## Stories and experiments

- English reading lessons may include `StoryPassage:` (your own story, 150–450 words, raw string with blank lines
  between paragraphs) and `SummaryKeyPoints:` (3–6 entries, each a `|`-separated list of words a good summary would
  use, for example `"storm|gear|snapped|broke"`). The page then shows a "write this story in short" exercise.
- Science lessons with a practical may include `Experiment: new ExperimentSpec(Aim, Apparatus, IndependentVar,
  DependentVar, ControlVars, MethodSteps, ExpectedObservation, ScientificConclusion)` with safe, school-lab-realistic
  apparatus and at least 3 method steps.

## Checking your work

```bash
tools/content-check/check.sh src/ExaLearn.Web/Data/Curriculum/Courses/Y08/Maths/Y08_M9.cs
```

It compiles just your file with the shared code and prints `OK` or each problem. Fix everything it reports. It does
not judge whether the content is *right*; that is your job. Do not build the whole site to check a topic: other
people may be adding topics at the same time.

The whole site's content can be checked with:

```bash
dotnet run --project src/ExaLearn.Web -- --check-content --summary
```

## IQ bank

Reasoning questions live in `Data/Curriculum/Iq/{KeyStage}{Battery}.cs`, for example `Iq/Ks3NonVerbal.cs`:

```csharp
using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum.Iq;

public static class Ks3NonVerbal
{
    public static List<IqQuestion> Questions =>
    [
        IqItem.Q("KS3", "NonVerbal", "Shape matrix 1: which tile completes the grid?", Matrix1,
            ["Tile A", "Tile B", "Tile C", "Tile D"], 2,
            "Each row has one circle, square and triangle, and one white, grey and black shape; the missing tile is a white square."),
    ];

    private const string Matrix1 = """<svg …>…</svg>""";
}
```

- Batteries: `Verbal` (analogies, odd one out, word codes, missing letters), `Quantitative` (number series, number
  analogies, simple equations in words), `NonVerbal` (matrices, series of shapes, odd shape out), `Spatial` (rotation,
  reflection, nets folding into cubes, hidden shapes).
- NonVerbal and Spatial questions need a diagram. Draw the candidate answers inside it, labelled A–D, and use
  `"Tile A"`…`"Tile D"` (or similar) as the options. IQ options are shown in the order written.
- Each prompt is unique within its key stage. Pitch difficulty to the key stage: KS2 Years 3–6, KS3 Years 7–9,
  KS4 Years 10–11.
- The test shows 3 questions per battery, so every question must stand on its own. A child is given questions
  they have not met in their last 12 tests first, so each battery needs at least 12 questions per key stage to
  give four tests with no repeats.
- IQ options are not shuffled, so spread the right answer evenly over A, B, C and D within a file.
- The table in the database follows these files: a question whose prompt is edited or deleted here is replaced or
  removed the next time the app starts. Past attempts keep their own copy.

### Drawing puzzle pictures with `IqDraw`

Write `using static ExaLearn.Web.Data.Curriculum.IqDraw;` and build the picture instead of typing SVG:

```csharp
private const string Hook = "##./#../#..";   // rows split by /; # black, + grey, . white

IqItem.Q("KS2", "Spatial", "Turning shapes 3: the top grid makes a quarter turn clockwise. Which tile shows it now?",
    Study("A 3 by 3 grid with four black squares making an L shape, and four answer grids A to D",
        [Grid(Hook)], [Grid(Ccw(Hook)), Grid(FlipH(Hook)), Grid(Half(Hook)), Grid(Cw(Hook))]),
    Tiles, 3, "In a quarter turn clockwise the top row becomes the right-hand column…"),
```

- **Glyphs** go inside a tile and are joined with `+`: `Circle`, `Square`, `Box`, `Triangle`, `Polygon`, `Diamond`,
  `Arrow`, `Dot`, `Line`, `Letter`, `Spread` (1–6 copies), `Grid` (a pattern drawn as cells) and `Net` (only the
  filled cells, optionally lettered, for cube nets and jigsaw pieces). `Turn`, `Mirror`, `FlipUp` and `Scale` move
  a glyph.
- **Pattern maths** works out the answer for you: `Cw`, `Ccw`, `Half`, `FlipH`, `FlipV`, `Invert`, `Or`, `And`,
  `Xor`. Use them for the right answer *and* the wrong ones, so the distractors are real mistakes (turned the wrong
  way, flipped instead of turned, one step missed).
- **Layouts**: `Series`, `Matrix` (8 tiles for 3×3, 3 for 2×2), `Analogy`, `Reflection`, `Study` (tiles to look at,
  answers below), `Choices` (just the four tiles, for odd one out) and `Figure` (one large drawing when the options
  are words). The first argument is the aria-label: describe the picture without giving the answer away.
- A layout refuses to build if two answer tiles are identical, which usually means the pattern has a symmetry.
  Choose shapes with none (an L of four squares, the letters F, G, J, P, R) for turning and mirror puzzles.
- Odd-one-out questions need exactly one feature that splits the tiles three against one. Check that colour,
  shape and direction are split two against two, or are all different.
