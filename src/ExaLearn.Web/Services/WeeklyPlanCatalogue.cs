using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Grammar;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed record PlanResource(string Key, string Title, string Group, string Topic, string Href,
    int FirstYear, int LastYear, int Points = 0, string Colour = "#49568c", int? LessonId = null)
{
    public string Years => FirstYear == LastYear ? $"Year {FirstYear}" : $"Years {FirstYear}–{LastYear}";
    public static PlanResource Curriculum(int id, string title, string subject, string topic, int year, int points, string colour) =>
        new($"lesson:{id}", title, subject, topic, $"/lesson/{id}", year, year, points, colour, id);
    public static string StageKey(string project, int stage) => $"project:{project}:{stage}";
    public static string PaperKey(string id) => $"paper:{id}";
    public static string PracticeKey(string kind, int lesson, string set) => $"practice:{kind}:{lesson}:{set}";
}

public sealed record PlannedActivity(PlanResource Resource, int OrderIndex, bool Complete = false);

public static class WeeklyPlanCatalogue
{
    public static List<PlannedActivity> Activities(WeeklyPlan plan) => plan.ActivitiesJson is null
        ? [] : JsonSerializer.Deserialize<List<PlannedActivity>>(plan.ActivitiesJson)!;

    public static async Task<List<PlanResource>> ReadAsync(ExaLearnDbContext db, int familyId)
    {
        var lessons = await db.LessonsForFamily(familyId).AsNoTracking()
            .OrderBy(l => l.Topic.Subject.DisplayOrder).ThenBy(l => l.Topic.DisplayOrder).ThenBy(l => l.DisplayOrder)
            .Select(l => new { l.Id, l.Title, Subject = l.Topic.Subject.Name, Topic = l.Topic.Title, l.Topic.YearGroup,
                l.PointsReward, l.Topic.Subject.AccentHex }).ToListAsync();
        var result = lessons.Select(l => PlanResource.Curriculum(l.Id, l.Title, l.Subject, l.Topic, l.YearGroup, l.PointsReward, l.AccentHex)).ToList();
        foreach (var project in SubjectProjects.All)
            AddStages(result, project, "Subject projects", $"{SubjectProjects.SubjectName(project.Subject)} · {project.Title}", "");
        foreach (var course in GrammarCatalogue.Courses)
        {
            var schools = new[] { "reading", "salisbury" }.Where(s => GrammarCatalogue.Track(course.Subject, s) == s).ToArray();
            var schoolNames = string.Join(" / ", schools.Select(GrammarCatalogue.SchoolName));
            AddStages(result, course, "Grammar School Prep", $"{course.Title} · {schoolNames}", $"?school={schools[0]}");
        }
        foreach (var paper in GrammarCatalogue.Papers)
            AddPaper(result, paper.Id, paper.Title, paper.Year, GrammarCatalogue.SchoolName(paper.School));
        var privatePapers = await db.FamilyGrammarPapers.Where(p => p.FamilyAccountId == familyId)
            .Select(p => new { p.Id, p.Title, p.Year, p.School }).ToListAsync();
        foreach (var p in privatePapers) AddPaper(result, p.Id, p.Title, p.Year, $"{GrammarCatalogue.SchoolName(p.School)} · Family library");

        foreach (var lesson in await CodeLabService.CourseAsync(db, familyId))
        {
            int year = lesson.Year!.Value;
            result.Add(new($"code:{lesson.Id}", lesson.Title, "Python Code Lab", lesson.Project ?? "Core lessons",
                $"/code-lab?year={year}&lesson={Uri.EscapeDataString(lesson.Id)}", year, year, lesson.Exercises.Length * 10));
        }
        foreach (var lab in ScienceExperimentsCatalog.GetAll())
        {
            var (first, last) = lab.KeyStage switch { "KS2" => (3, 6), "KS3" => (7, 9), _ => (10, 11) };
            result.Add(new($"experiment:{lab.Id}", lab.Title, "Science Lab", lab.Discipline,
                $"/experiments?experiment={lab.Id}", first, last, 40));
        }
        var revisions = await db.PracticeRevisions.AsNoTracking().Where(r => r.FamilyId == familyId)
            .OrderByDescending(r => r.Version).Select(r => new { r.Kind, r.Name, r.LessonId, r.SetKey }).ToListAsync();
        var sources = lessons.ToDictionary(l => l.Id);
        foreach (var set in revisions.DistinctBy(r => (r.LessonId, r.Kind, r.SetKey)))
        {
            if (!sources.TryGetValue(set.LessonId, out var l)) continue;
            var href = set.Kind == "quiz" ? $"/lesson/{l.Id}?set={set.SetKey}" : $"/iq-test?lessonId={l.Id}&set={set.SetKey}";
            result.Add(new(PlanResource.PracticeKey(set.Kind, l.Id, set.SetKey), set.Name, "Family practice sets",
                $"{l.Subject} · {l.Title}", href, l.YearGroup, l.YearGroup));
        }
        result.Add(new("globe", "World map quiz", "World Globe", "Geography", "/globe", 3, 11, 50));
        result.Add(new("brain", "Complete a Brain Quest round", "Brain Quest", "Reasoning", "/brain-quest", 3, 11));
        result.Add(new("iq", "Standalone IQ test", "IQ Test", "Reasoning", "/iq-test", 3, 11, 40));
        return result;
    }

    private static void AddStages(List<PlanResource> result, SubjectProject p, string group, string topic, string query)
    {
        for (int i = 0; i < p.Lessons.Length; i++)
            result.Add(new(PlanResource.StageKey(p.Id, i+1), p.Lessons[i].Title, group, topic,
                $"/project/{p.Id}/{i+1}{query}", p.Year, p.Year, ProjectNotebookService.StageRewardPoints));
    }

    private static void AddPaper(List<PlanResource> result, string id, string title, int year, string school)
    {
        var quiz = title.LastIndexOf(" · Quiz ", StringComparison.Ordinal);
        var topic = quiz < 0 ? school : $"{title[..quiz]} · {school}";
        result.Add(new(PlanResource.PaperKey(id), title, "Grammar School Prep · Quizzes and tests", topic,
            $"/grammar-schools/paper/{id}", year, year));
    }
}
