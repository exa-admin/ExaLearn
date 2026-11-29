using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Grammar;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Services;
using Microsoft.EntityFrameworkCore;

internal static class WeeklyPlanChecks
{
    public static async Task RunAsync(Factory factory)
    {
        var parent = new ParentService(factory);
        var learning = new LearningService(factory);
        var practice = new PracticeService(factory, learning);
        var child = await parent.RegisterChildAsync(1, "Planner", 4, null);
        var catalogue = await parent.GetPlanCatalogueAsync(1);
        Check(catalogue.Select(r => r.Key).Distinct().Count() == catalogue.Count, "unique catalogue keys");
        var groups = catalogue.Select(r => r.Group).ToHashSet();
        Check(new[] { "Maths", "Subject projects", "Grammar School Prep", "Grammar School Prep · Quizzes and tests",
            "Python Code Lab", "Science Lab", "World Globe", "Brain Quest", "IQ Test", "Family practice sets" }.All(groups.Contains), "course coverage");
        var starter = await learning.GetDashboardAsync(child.Id);
        Check(starter.PlanItems.Count == 1 && starter.PlanItems[0].Resource.Key == "lesson:1", "legacy plan read");
        var project = GrammarCatalogue.Courses.First(p => p.Year == 3);
        var page = PlanResource.StageKey(project.Id, 1);
        var paper = GrammarCatalogue.Papers.First(p => p.Year == 4 && p.School == "salisbury");
        var test = PlanResource.PaperKey(paper.Id);
        var code = catalogue.First(r => r.Group == "Python Code Lab" && r.FirstYear == 4).Key;
        List<string> keys = [page, "lesson:1", test, code];
        await parent.SavePlanSelectionAsync(child.Id, [..keys, page], 250);
        var assigned = await learning.GetDashboardAsync(child.Id);
        Check(assigned.PlanItems.Select(i => i.Resource.Key).SequenceEqual(keys), "mixed order, cross-year and deduplication");
        Check(assigned.PlanItems[0].Resource.Href.StartsWith($"/project/{project.Id}/1") &&
            assigned.PlanItems[2].Resource.Href == $"/grammar-schools/paper/{paper.Id}", "exact learner destinations");

        var otherKeys = (await parent.GetPlanCatalogueAsync(2)).Select(r => r.Key).ToHashSet();
        var privateLesson = catalogue.First(r => r.LessonId.HasValue && !otherKeys.Contains(r.Key));
        try { await parent.SavePlanSelectionAsync(2, [privateLesson.Key], 250); throw new Exception("Other family's lesson was accepted."); }
        catch (InvalidDataException) { }

        await parent.SavePlanSelectionAsync(child.Id, keys.Where(k => k != code).ToList(), 250);
        var edited = await learning.GetDashboardAsync(child.Id);
        Check(edited.PlanItems.Count == 3 && edited.ActivePlan!.Id == assigned.ActivePlan!.Id, "edit and remove from the active plan");
        await parent.SavePlanSelectionAsync(child.Id, keys, 250);

        var quiz = await practice.OpenAsync(1, 1, 4, "quiz");
        await learning.SubmitQuizAsync(child.Id, quiz, Answers(quiz), null);
        var iq = await practice.OpenAsync(1, 1, 4, "iq");
        var iqResult = await learning.SubmitIqTestAsync(child.Id, iq, Answers(iq));
        Check(!iqResult.WeeklyBonusAwarded, "curriculum completion waits for assigned activities");
        await new ProjectNotebookService(factory).SaveAsync(child.Id, project, 1, new("My working", project.Lessons[0].Answer, true, 0));
        var exam = new GrammarExamService(factory, new GrammarLibraryService(factory));
        var examId = await exam.StartAsync(child.Id, paper, false);
        var during = await learning.GetDashboardAsync(child.Id);
        Check(during.PlanItems[0].IsCompleted && !during.PlanItems[2].IsCompleted, "notebook complete, open exam pending");
        await exam.ChangeAsync(child.Id, examId, finish:true);
        await parent.ConfirmCodeLessonAsync(child.Id, assigned.ActivePlan!.Id, code);
        await parent.ConfirmCodeLessonAsync(child.Id, assigned.ActivePlan.Id, code);
        await parent.SavePlanSelectionAsync(child.Id, keys, 250);
        var finished = await learning.GetDashboardAsync(child.Id);
        Check(finished.ActivePlan!.BonusAwarded && finished.PlanItems.All(i => i.IsCompleted), "all four completion paths");
        await using var db = factory.CreateDbContext();
        Check(await db.PointLedgerEntries.CountAsync(p => p.ChildProfileId == child.Id && p.Points == 250) == 1, "one mixed-plan bonus after retries");

        // Exercise a plan made up entirely of a non-curriculum paper.
        var another = await parent.RegisterChildAsync(1, "Paper planner", 3, null);
        await parent.SavePlanSelectionAsync(another.Id, [test], 100);
        await exam.ChangeAsync(another.Id, await exam.StartAsync(another.Id, paper, false), finish:true);
        Check((await learning.GetDashboardAsync(another.Id)).ActivePlan!.BonusAwarded, "paper can award the final bonus independently");
        await parent.ResetSubjectProgressAsync(another.Id, 6, null, false);
        await parent.SavePlanSelectionAsync(another.Id, [test], 100);
        Check(await db.PointLedgerEntries.CountAsync(p => p.ChildProfileId == another.Id && p.Points == 100) == 1,
            "resetting another year leaves the completed paper bonus paid");
        Console.WriteLine("Passed: full weekly catalogue, family visibility, mixed plan editing and links, notebook and test completion, and one wallet bonus.");
    }

    private static Dictionary<int,int> Answers(PracticeSession session) =>
        session.Content.Questions.Select((q,i) => (i, q.CorrectIndex)).ToDictionary(p => p.i, p => p.CorrectIndex);
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
