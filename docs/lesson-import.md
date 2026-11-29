# Lesson and practice imports

In the project’s signed-in Codex session, use `$exalearn-lesson` with a source PDF or `$exalearn-quiz` with questions exported from ExaLearn. Both create UTF-8 JSON locally. The application accepts files up to 2 MB. Validate the finished file from the project root.

```sh
dotnet run --project src/ExaLearn.Web -- --check-import path/to/file.json
```

Open **Parent Portal**, unlock with the family PIN, and expand **Lesson uploads and practice sets**. Choose the year and existing course. For a full lesson, choose an available number within the topic. For practice, select an existing lesson. Imported lessons and set changes belong to your family.

Choose **Download questions** for the current quiz, a named IQ set, a fresh sample from the original IQ bank, or an exact question set from a recorded lesson attempt. Older results that predate question snapshots retain their scores. After uploading, preview the questions, type a set name, then append or select the specific set to overwrite. Set changes apply to new starts. An open attempt is marked against the questions it displayed. Earned rewards, prior scores, and weekly-plan completion carry forward.

## Full lesson

The [worked example](../output/pdf/lesson-import-example/matching-fractions.json) is a complete valid file. The envelope has `formatVersion: 1`, an optional `source` object for provenance, and one `lesson`. The website supplies the destination. The lesson requires:

- `title`, `specRef`, `conceptSummary`, `commonPitfall`
- `keyRule` with `label`, `formula`, `note`
- `workedExample` with `prompt` and 3–6 `steps`, each with `label` and `detail`
- `diagram` with `kind`, `caption`, `altText`. Use `fractionBars` with `equalWholeLengths: true` and bars with label, equalParts, shadedParts. For other subjects use `kind: "svg"` plus an `svg` string containing a static, self-contained labelled drawing and viewBox. Use primitive shapes, paths, text and groups with presentation attributes.
- `questions` with exactly ten self-contained questions. A quiz can mix typed spellings and multiple-choice questions.
- Optional `storyPassage` and `summaryKeyPoints` together, or `experiment` with aim, apparatus, independentVar, dependentVar, controlVars, methodSteps, expectedObservation and scientificConclusion.

## Practice sets

Use an envelope with `formatVersion: 1` and a `sets` array containing one quiz, one IQ set, or one of each. Each set has `kind` (quiz or iq), `name`, `questions` and optionally a short plain-text `refresher`. A new quiz contains ten questions. An IQ set can contain 1–48 puzzles, including a single reasoning type. Set names are editable on upload. An optional `source` object can record source pages or items generated from scratch.

Every question has `prompt`, `options`, `correctIndex` and `explanation`. For typed spelling, put the target word alone in `options` and use `correctIndex: 0`. For example:

```json
{"prompt":"Add -ing to swim. The duck is ___ across the pond.","options":["swimming"],"correctIndex":0,"explanation":"Double the m after the short vowel before adding -ing."}
```

The learner gets a text box and a button to hear the word. Give a written clue that works without sound. Marking ignores capitalisation, surrounding spaces and the difference between straight and curly apostrophes. Each correct answer earns one mark. A quiz containing spelling earns a proportion of the lesson’s quiz points, rounded down to whole points. Later attempts can earn the rest.

Choice questions use four distinct options and a zero-based correctIndex. IQ questions always use four choices and also have a battery (Verbal, Quantitative, NonVerbal or Spatial). Include diagramSvg for NonVerbal and Spatial questions. IQ answer options retain their order, so visual answer tiles can be labelled A–D. The website shuffles lesson quiz choices.

A complete IQ-only file looks like this:

```json
{
  "formatVersion": 1,
  "sets": [{
    "kind": "iq",
    "name": "Number patterns",
    "questions": [{
      "battery": "Quantitative",
      "prompt": "What comes next: 4, 9, 14, 19, ...?",
      "options": ["21", "23", "24", "25"],
      "correctIndex": 2,
      "explanation": "Add five each time. Nineteen plus five is twenty-four."
    }]
  }]
}
```
