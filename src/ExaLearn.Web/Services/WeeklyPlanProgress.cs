using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public static class WeeklyPlanProgress
{
    // Notebook checkpoints and exam attempts already have profile-backed completion records.
    // Read those records so an existing pass or a later notebook reset is reflected in the plan.
    public static async Task<HashSet<string>> CompletedAsync(ExaLearnDbContext db, int childId, List<PlannedActivity> activities)
    {
        var completed = activities.Where(a => a.Complete).Select(a => a.Resource.Key).ToHashSet();
        if (activities.Any(a => a.Resource.Key.StartsWith("project:")))
        {
            var pages = await db.ProjectNotebooks.Where(p => p.ChildProfileId == childId && p.Complete)
                .Select(p => new { p.ProjectId, p.Stage }).ToListAsync();
            completed.UnionWith(pages.Select(p => PlanResource.StageKey(p.ProjectId, p.Stage)));
        }
        if (activities.Any(a => a.Resource.Key.StartsWith("paper:")))
        {
            var papers = await db.GrammarAttempts.Where(a => a.ChildProfileId == childId && a.FinishedUtc != null)
                .Select(a => a.PaperId).Distinct().ToListAsync();
            completed.UnionWith(papers.Select(PlanResource.PaperKey));
        }
        return completed;
    }

    public static Task RecordAsync(IDbContextFactory<ExaLearnDbContext> factory, int childId, string key) =>
        PracticeService.AtomicAsync(factory, db => CheckAsync(db, childId, key, onlyIfAssigned: true));

    // Call inside the same serializable transaction as the wallet update.
    public static async Task<(bool Awarded, int Points)> CheckAsync(ExaLearnDbContext db, int childId,
        string? key = null, bool onlyIfAssigned = false)
    {
        var plan = await db.WeeklyPlans.Include(p => p.Items).Where(p => p.ChildProfileId == childId && p.IsActive)
            .OrderByDescending(p => p.CreatedAtUtc).FirstOrDefaultAsync();
        if (plan is null) return (false, 0);
        var activities = WeeklyPlanCatalogue.Activities(plan);
        var index = activities.FindIndex(a => a.Resource.Key == key);
        if (index < 0 && onlyIfAssigned) return (false, 0);
        if (index >= 0 && !activities[index].Complete && !key!.StartsWith("project:") && !key.StartsWith("paper:"))
        {
            activities[index] = activities[index] with { Complete = true };
            plan.ActivitiesJson = JsonSerializer.Serialize(activities);
        }
        int total = plan.Items.Count + activities.Count;
        if (plan.BonusAwarded || total == 0) return (false, 0);
        if (plan.Items.Count != 0)
        {
            var ids = plan.Items.Select(i => i.LessonId).ToList();
            var mastered = await db.LessonProgresses.CountAsync(p => p.ChildProfileId == childId && ids.Contains(p.LessonId) && p.QuizPassed && p.IqPassed);
            if (mastered != ids.Count) return (false, 0);
        }
        var done = await CompletedAsync(db, childId, activities);
        if (activities.Any(a => !done.Contains(a.Resource.Key))) return (false, 0);
        plan.BonusAwarded = true;
        db.PointLedgerEntries.Add(new PointLedgerEntry
        {
            ChildProfileId = childId, Description = $"This week's plan completed ({total}/{total} activities bonus)",
            Points = plan.CompletionBonusPoints
        });
        return (true, plan.CompletionBonusPoints);
    }
}
