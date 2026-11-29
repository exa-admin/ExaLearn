---
name: exalearn-code-lab
description: Generate a Python lesson with runnable examples and automatically checked coding exercises as a JSON file for the ExaLearn Code Lab parent upload.
---

Create one UTF-8 Code Lab JSON per lesson. Match the learner's level, requested exercise count and Python topic. Use the [complete sample package](../../../docs/examples/code-lab-fair-shares.json) for the exact keys. The [built-in Python lessons](../../../src/ExaLearn.Web/wwwroot/code-lab/lessons.json) show how previously taught concepts build on each other.

Use `formatVersion` 1 and a `codeLesson` object. Give each new lesson a descriptive, stable lowercase hyphenated ID. Exercise IDs must be unique within the lesson. Position is chosen in the Parent Portal when uploading.

Write a short concept explanation and a runnable worked example with its exact standard output. For each of 1–12 exercises supply a concrete task, editable starter, a hint and 1–12 input/output cases. The learner sees the first case as the sample. Use fresh values, a boundary case when relevant, and make sure the instructions determine the expected labels, spacing and line breaks. For an input-driven exercise include a second input that a hard-coded sample answer would fail.

Use beginner Python supported by the site's browser runner. Read one line per input() and print text results. Use LF line breaks, omit the final print newline from expected output, and use an empty string for no input or no output. Keep reference solutions separate from the upload. Check your worked example and each reference solution against all its cases before delivering the JSON.

Validate the finished file from the project root:

```sh
dotnet run --project src/ExaLearn.Web -- --check-code-lab path/to/lesson.json
```

Return the file and a brief description of what the exercises teach. If the user requests a position, tell them which entry to choose in **Parent Portal → Code Lab lesson uploads → Position in Code Lab**. The same file can be placed first, before any existing lesson, or at the end.
