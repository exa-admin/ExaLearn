---
name: exalearn-quiz
description: Regenerate a downloaded ExaLearn quiz or IQ question set into a named JSON upload with fresh numbers, reasoning puzzles or a requested practice focus. Also known as ExaLearnQuiz.
---

Read the exported JSON, including item diagrams, then the [upload format](../../../docs/lesson-import.md). Use the parent's requested set types, focus, revision name and difficulty. Preserve the underlying learning objective and the range appropriate to the learner. Vary numbers, contexts and reasoning; independently solve each new item, then generate plausible wrong answers. Eliminate alternative correct answers and repeated prompts. An older exported lesson may contain fewer than ten questions; a fresh quiz contains ten.

For IQ practice retain the appropriate reasoning types. A request can focus on one type. Redraw visual puzzles and answer tiles so the geometry, options, correct index and explanation agree. Preserve the order of visual answers. For a combined request return one quiz and one IQ set in the same file. Put short revised teaching notes or a worked example in the set's optional refresher.

Create a separate UTF-8 JSON file with formatVersion 1 and sets. The parent chooses the lesson, name and append/overwrite action in the website. Run --check-import from the format guide, return the file and summarise its focus. Use the signed-in session for generation.
