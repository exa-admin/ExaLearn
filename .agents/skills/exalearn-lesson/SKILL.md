---
name: exalearn-lesson
description: Convert a lesson PDF or selected pages into an ExaLearn full-lesson JSON upload, with diagrams, worked steps and a ten-question quiz.
---

Use the signed-in Codex session to read the supplied PDF. Inspect its page images for diagrams, labels and units, and match the answer key to the questions. For multiple lessons, produce a separate JSON file for each so the parent can place each in an existing course.

Read the shared [upload format](../../../docs/lesson-import.md) and the [authoring guide](../../../docs/content-authoring.md). Follow the supplied lesson, its reading level and UK terminology. Recreate the actual worked example as a scalable diagram with a caption and accessible description. Use fractionBars for equivalent strips or static SVG for other visuals. Keep source page references in source. Preserve an English passage or Science practical when present.

Supply ten self-contained questions with four distinct choices. Verify each answer and explanation independently. If the source leaves gaps, identify additions to the parent and record their question numbers under source.generatedQuestions. Flag unreadable text or uncertain answers before treating an output as ready. The upload screen supplies placement.

Deliver a UTF-8 JSON file and run the project's --check-import command from the format guide. Return the file and note any additions or unresolved source issues.
