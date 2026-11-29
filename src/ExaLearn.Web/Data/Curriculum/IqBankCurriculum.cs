using System.Text.Json;
using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum;

public static class IqBankCurriculum
{
    /// <summary>The whole IQ bank: these original questions plus every bank file in Data/Curriculum/Iq.</summary>
    public static List<IqQuestion> GetQuestions() =>
        [.. GetLegacyQuestions(), .. CourseRegistry.GetCourseIqQuestions()];

    public static List<IqQuestion> GetLegacyQuestions() =>
    [
        // --- KS2 (Years 3-6) — 8 questions (2 per battery) ---
        Q("KS2", "NonVerbal", "Look across each row of the 3×3 matrix. Which tile completes the bottom-right space?",
            DiagramLibrary.IqMatrixShapes,
            ["3 solid triangles", "Solid · Hollow · Solid triangles", "Hollow · Solid · Hollow triangles", "2 solid triangles + 1 square"], 1,
            "Each row adds one shape (1 → 2 → 3) and alternates shading (Solid, Hollow, Solid)."),
        Q("KS2", "Spatial", "Each tile rotates 90° clockwise from left to right. Which position matches tile 4?",
            DiagramLibrary.IqRotationSpatial,
            ["Arrow pointing West + dot Bottom-Left", "Arrow pointing North + dot Top-Left", "Arrow pointing East + dot Bottom-Left", "Arrow pointing West + dot Top-Right"], 0,
            "Rotating South 90° clockwise points West, and the amber dot moves Bottom-Right → Bottom-Left."),
        Q("KS2", "Quantitative", "Find the next number in the sequence:  3,  6,  12,  24,  ?", null,
            ["48", "36", "30", "42"], 0, "Each term doubles (×2): 24 × 2 = 48."),
        Q("KS2", "Quantitative", "Which number completes the pattern:  5,  9,  13,  17,  ?", null,
            ["21", "20", "23", "19"], 0, "Each step adds +4: 17 + 4 = 21."),
        Q("KS2", "Verbal", "Complete the analogy:  GLOVE is to HAND  as  BOOT is to  ___", null,
            ["FOOT", "LACE", "WALK", "SOCK"], 0, "A glove covers a hand; a boot covers a foot."),
        Q("KS2", "Verbal", "Find the odd one out:  TRIANGLE,  SQUARE,  PENTAGON,  SPHERE", null,
            ["SPHERE", "TRIANGLE", "SQUARE", "PENTAGON"], 0, "Sphere is a 3D solid; the other three are flat 2D polygons."),

        // --- KS3 (Years 7-9) — 6 questions ---
        Q("KS3", "NonVerbal", "Deduce the row and column rule in the 3×3 matrix to complete the missing bottom-right cell:",
            DiagramLibrary.IqMatrixShapes,
            ["3 solid triangles", "Solid · Hollow · Solid triangles", "Hollow · Solid · Hollow triangles", "2 solid triangles + 1 circle"], 1,
            "Count increments +1 per column and fill alternates Solid → Hollow → Solid."),
        Q("KS3", "Spatial", "Track both pointer rotation and corner marker across the sequence. What belongs in box 4?",
            DiagramLibrary.IqRotationSpatial,
            ["Arrow West + dot Bottom-Left", "Arrow West + dot Top-Left", "Arrow North + dot Bottom-Left", "Arrow East + dot Bottom-Right"], 0,
            "Both elements rotate 90° clockwise each step."),
        Q("KS3", "Quantitative", "Identify the second-order rule and find the missing term:  2,  6,  12,  20,  30,  ?", null,
            ["42", "40", "44", "38"], 0, "Differences increase by +2 each step (+4, +6, +8, +10, +12): 30 + 12 = 42."),
        Q("KS3", "Quantitative", "Find the missing middle number:  [3 (15) 5]   [4 (28) 7]   [6 (?) 8]", null,
            ["48", "14", "42", "54"], 0, "Middle number = Left × Right: 6 × 8 = 48."),
        Q("KS3", "Verbal", "Complete the logical relationship:  PERIMETER is to BOUNDARY  as  VOLUME is to  ___", null,
            ["CAPACITY", "LENGTH", "SURFACE", "ANGLE"], 0, "Perimeter measures outer boundary; volume measures 3D capacity."),
        Q("KS3", "Verbal", "Choose the pair that matches the relationship of  ARCHITECT : BLUEPRINT", null,
            ["COMPOSER : SCORE", "DRIVER : TRAFFIC", "PAINTER : WALL", "BAKER : HUNGER"], 0, "An architect designs a blueprint; a composer writes a musical score."),

        // --- KS4 / GCSE (Years 10-11) — 6 questions ---
        Q("KS4", "NonVerbal", "Apply dual-rule matrix deduction (quantity + alternating parity) to identify the missing tile:",
            DiagramLibrary.IqMatrixShapes,
            ["3 solid triangles", "Solid · Hollow · Solid triangles", "Hollow · Solid · Hollow triangles", "3 hollow triangles"], 1,
            "Rows progress 1 → 2 → 3 shapes with Solid-Hollow-Solid parity."),
        Q("KS4", "Spatial", "Determine the 4th state under a rigid 90° clockwise transformation about the tile centre:",
            DiagramLibrary.IqRotationSpatial,
            ["Arrow West + dot Bottom-Left", "Arrow West + dot Top-Right", "Arrow North + dot Bottom-Left", "Arrow South + dot Top-Left"], 0,
            "270° total clockwise rotation moves North → West and Top-Left → Bottom-Left."),
        Q("KS4", "Quantitative", "Solve the quantitative analogy:  [4 → 15],  [6 → 35],  [8 → 63],  [11 → ?]", null,
            ["120", "121", "110", "132"], 0, "Rule is n² - 1: 11² - 1 = 120."),
        Q("KS4", "Quantitative", "Find the next term in the alternating sequence:  3,  5,  9,  17,  33,  ?", null,
            ["65", "64", "49", "66"], 0, "Rule is 2n - 1 (differences double: +2, +4, +8, +16, +32): 33 + 32 = 65."),
        Q("KS4", "Verbal", "Identify the logical analogue:  HYPOTHESIS is to EXPERIMENT  as  THESIS is to  ___", null,
            ["ARGUMENT", "DICTIONARY", "FICTION", "SYNTAX"], 0, "A hypothesis is tested by experiment; a thesis is defended by structured argument."),
        Q("KS4", "Verbal", "If all P are Q, and some Q are R, which statement MUST be true?", null,
            ["Every P is inside Q", "All R are P", "Some P are definitely R", "No P can be R"], 0, "Only 'Every P is inside Q' follows with 100% logical certainty.")
    ];

    private static IqQuestion Q(string ks, string battery, string prompt, string? svg, string[] options, int correct, string explain) =>
        new()
        {
            KeyStage = ks,
            Battery = battery,
            Prompt = prompt,
            DiagramSvg = svg,
            OptionsJson = JsonSerializer.Serialize(options),
            CorrectIndex = correct,
            Explanation = explain
        };
}
