using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Curriculum;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public class ParentService(IDbContextFactory<ExaLearnDbContext> dbFactory)
{
    public async Task<ChildProfile> RegisterChildAsync(
        int familyAccountId,
        string name,
        int registeredYear,
        string? newParentPin = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        var family = await db.FamilyAccounts
            .Include(f => f.Children)
            .FirstAsync(f => f.Id == familyAccountId);

        if (!string.IsNullOrWhiteSpace(newParentPin) && newParentPin.Trim().Length >= 4)
        {
            family.ParentPinHash = PinHasher.Hash(newParentPin.Trim());
            family.IsDefaultPin = false;
        }

        foreach (var existing in family.Children)
        {
            existing.IsDefaultActive = false;
        }

        var child = new ChildProfile
        {
            FamilyAccountId = familyAccountId,
            Name = name.Trim(),
            RegisteredYear = Math.Clamp(registeredYear, 3, 11),
            IsDefaultActive = true
        };

        db.ChildProfiles.Add(child);
        await db.SaveChangesAsync();

        // Automatically create a balanced cross-subject starter weekly plan for their registered year
        await CreateStarterWeeklyPlanAsync(db, child.Id, child.RegisteredYear);
        return child;
    }

    private static async Task CreateStarterWeeklyPlanAsync(ExaLearnDbContext db, int childId, int yearGroup)
    {
        var coreSubjects = new[] { "MATHS", "ENGLISH", "SCIENCE", "GEOG" };
        var starterLessons = new List<Lesson>();

        foreach (var code in coreSubjects)
        {
            var lesson = await db.Lessons
                .Include(l => l.Topic).ThenInclude(t => t.Subject)
                .Where(l => l.Topic.YearGroup == yearGroup && l.Topic.Subject.Code == code && l.OwnerFamilyId == null)
                .OrderBy(l => l.Topic.DisplayOrder).ThenBy(l => l.DisplayOrder)
                .FirstOrDefaultAsync();

            if (lesson is not null)
            {
                starterLessons.Add(lesson);
            }
        }

        if (starterLessons.Count == 0) return;

        var plan = new WeeklyPlan
        {
            ChildProfileId = childId,
            Title = "This week's plan",
            WeekStartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            CompletionBonusPoints = 150,
            IsActive = true
        };

        int idx = 1;
        foreach (var l in starterLessons)
        {
            plan.Items.Add(new WeeklyPlanItem { LessonId = l.Id, OrderIndex = idx++ });
        }

        db.WeeklyPlans.Add(plan);
        await db.SaveChangesAsync();
    }

    public async Task UpdateChildYearAsync(int childId, int newYear)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var child = await db.ChildProfiles.FindAsync(childId);
        if (child is null) return;

        child.RegisteredYear = Math.Clamp(newYear, 3, 11);
        await db.SaveChangesAsync();
    }

    public async Task<bool> VerifyPinAsync(int familyId, string pin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var family = await db.FamilyAccounts.FindAsync(familyId);
        return family is not null && PinHasher.Verify(pin, family.ParentPinHash);
    }

    public async Task UpdatePinAsync(int familyId, string newPin)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var family = await db.FamilyAccounts.FindAsync(familyId);
        if (family is null) return;
        family.ParentPinHash = PinHasher.Hash(newPin);
        family.IsDefaultPin = false;
        await db.SaveChangesAsync();
    }

    public async Task<List<PlanResource>> GetPlanCatalogueAsync(int familyId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await WeeklyPlanCatalogue.ReadAsync(db, familyId);
    }

    // Code Lab checks run on the learner's device. The PIN-unlocked planner records the parent's completion check.
    public Task ConfirmCodeLessonAsync(int childId, int planId, string codeKey) =>
        PracticeService.AtomicAsync(dbFactory, async db =>
        {
            if (!codeKey.StartsWith("code:", StringComparison.Ordinal)
                || !await db.WeeklyPlans.AnyAsync(p => p.Id == planId && p.IsActive && p.ChildProfileId == childId))
                throw new InvalidDataException("Reopen the active weekly plan to confirm this coding lesson.");
            return await WeeklyPlanProgress.CheckAsync(db, childId, codeKey, onlyIfAssigned: true);
        });

    public Task SaveWeeklyPlanAsync(int childId, List<int> selectedLessonIds, int bonusPoints) =>
        SavePlanSelectionAsync(childId, selectedLessonIds.Select(id => $"lesson:{id}").ToList(), bonusPoints);

    public Task SavePlanSelectionAsync(int childId, List<string> selectedKeys, int bonusPoints) =>
        PracticeService.AtomicAsync(dbFactory, async db =>
        {
            var familyId = await db.ChildProfiles.Where(c => c.Id == childId).Select(c => c.FamilyAccountId).SingleAsync();
            var catalogue = (await WeeklyPlanCatalogue.ReadAsync(db, familyId)).ToDictionary(r => r.Key);
            var keys = selectedKeys.Distinct().ToList();
            if (keys.Any(k => !catalogue.ContainsKey(k)))
                throw new InvalidDataException("One of the selected activities is no longer available. Remove it and save again.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var monday = today.AddDays(-((int)today.DayOfWeek + 6) % 7);
            var active = await db.WeeklyPlans.Include(p => p.Items).Where(p => p.ChildProfileId == childId && p.IsActive)
                .OrderByDescending(p => p.CreatedAtUtc).ToListAsync();
            var plan = active.FirstOrDefault(p => p.WeekStartDate >= monday);
            foreach (var other in active.Where(p => p != plan)) other.IsActive = false;
            if (plan is null)
            {
                plan = new WeeklyPlan { ChildProfileId = childId, WeekStartDate = monday };
                db.WeeklyPlans.Add(plan);
            }
            plan.CompletionBonusPoints = bonusPoints;
            var previous = WeeklyPlanCatalogue.Activities(plan).ToDictionary(a => a.Resource.Key);
            var activities = new List<PlannedActivity>();
            var lessons = plan.Items.ToDictionary(i => i.LessonId);
            foreach (var (key, index) in keys.Select((key, index) => (key, index)))
            {
                var resource = catalogue[key];
                if (resource.LessonId is int id)
                {
                    if (lessons.Remove(id, out var item)) item.OrderIndex = index + 1;
                    else plan.Items.Add(new WeeklyPlanItem { LessonId = id, OrderIndex = index + 1 });
                }
                else activities.Add(new(resource, index + 1, previous.GetValueOrDefault(key)?.Complete ?? false));
            }
            db.WeeklyPlanItems.RemoveRange(lessons.Values);
            plan.ActivitiesJson = activities.Count == 0 ? null : System.Text.Json.JsonSerializer.Serialize(activities);
            await db.SaveChangesAsync();
            await WeeklyPlanProgress.CheckAsync(db, childId);
            return plan.Id;
        });

    public async Task<List<PointLedgerEntry>> GetLedgerAsync(int childId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Take(25)
            .ToListAsync();
    }

    public async Task<int> ApprovePayoutAsync(int childId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var pending = await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
            .ToListAsync();

        int total = pending.Sum(e => e.Points);
        var now = DateTime.UtcNow;
        foreach (var entry in pending)
        {
            entry.IsPaidOut = true;
            entry.PaidOutAtUtc = now;
        }

        await db.SaveChangesAsync();
        return total;
    }

    public async Task ResetSubjectProgressAsync(int childId, int yearGroup, int? subjectId, bool clearUnpaidPoints)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        var query = db.LessonProgresses
            .Include(p => p.Lesson).ThenInclude(l => l.Topic).ThenInclude(t => t.Subject)
            .Where(p => p.ChildProfileId == childId && p.Lesson.Topic.YearGroup == yearGroup);

        string scopeLabel = $"Year {yearGroup} (All Subjects)";
        if (subjectId.HasValue)
        {
            query = query.Where(p => p.Lesson.Topic.SubjectId == subjectId.Value);
            var subj = await db.Subjects.FindAsync(subjectId.Value);
            scopeLabel = $"{subj?.Name ?? "Subject"} · Year {yearGroup}";
        }

        var scopeSubjects = db.Subjects.Where(s => !subjectId.HasValue || s.Id == subjectId);
        var subjectCodes = await scopeSubjects.Select(s => s.Code).ToListAsync();
        var projectIds = subjectCodes.SelectMany(code => SubjectProjects.ForCourse(yearGroup, code)).Select(p => p.Id).ToList();
        var completedPages = await db.ProjectNotebooks.Where(n => n.ChildProfileId == childId && n.Complete && projectIds.Contains(n.ProjectId))
            .ToListAsync();
        foreach (var page in completedPages)
        {
            page.Complete = false;
            page.Revision++;
            page.UpdatedUtc = DateTime.UtcNow;
        }

        var rows = await query.ToListAsync();
        db.LessonProgresses.RemoveRange(rows);
        var resetLessons = db.Lessons.Where(l => l.Topic.YearGroup == yearGroup && (!subjectId.HasValue || l.Topic.SubjectId == subjectId)).Select(l => l.Id);
        var practiceAttempts = await db.PracticeAttempts.Where(a => a.ChildId == childId && a.LessonId.HasValue && resetLessons.Contains(a.LessonId.Value)).ToListAsync();
        db.PracticeAttempts.RemoveRange(practiceAttempts);

        var resetActivityKeys = completedPages.Select(n => PlanResource.StageKey(n.ProjectId, n.Stage))
            .Concat(practiceAttempts.Select(a => PlanResource.PracticeKey(a.Kind, a.LessonId!.Value, a.SetKey))).ToHashSet();
        if (!subjectId.HasValue)
        {
            var quest = await db.BrainQuests.FindAsync(childId, yearGroup);
            if (quest is not null)
            {
                resetActivityKeys.Add("brain");
                db.BrainQuests.Remove(quest);
            }
            var iqAttempts = await db.IqTestAttempts
                .Where(a => a.ChildProfileId == childId && a.YearGroup == yearGroup)
                .ToListAsync();
            if (iqAttempts.Any(a => a.LessonId == null)) resetActivityKeys.Add("iq");
            db.IqTestAttempts.RemoveRange(iqAttempts);

            var activities = await db.ActivityCompletions
                .Where(a => a.ChildProfileId == childId)
                .ToListAsync();
            db.ActivityCompletions.RemoveRange(activities);
        }

        if (clearUnpaidPoints)
        {
            var unpaid = await db.PointLedgerEntries
                .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
                .ToListAsync();
            db.PointLedgerEntries.RemoveRange(unpaid);
        }

        // Also re-open weekly plan bonus eligibility if plan lessons were reset
        var activePlan = await db.WeeklyPlans.Include(p => p.Items)
            .Where(w => w.ChildProfileId == childId && w.IsActive)
            .FirstOrDefaultAsync();
        if (activePlan is not null)
        {
            var activities = WeeklyPlanCatalogue.Activities(activePlan);
            var affected = activities.Any(a => resetActivityKeys.Contains(a.Resource.Key));
            if (affected)
                activePlan.ActivitiesJson = System.Text.Json.JsonSerializer.Serialize(activities.Select(a =>
                    resetActivityKeys.Contains(a.Resource.Key) ? a with { Complete = false } : a));
            if (affected || activePlan.Items.Any(i => rows.Any(p => p.LessonId == i.LessonId)))
                activePlan.BonusAwarded = false;
        }

        db.ProgressResetLogs.Add(new ProgressResetLog
        {
            ChildProfileId = childId,
            Scope = scopeLabel,
            Details = $"Cleared {rows.Count} lesson progress record(s).",
            PointsCleared = clearUnpaidPoints
        });

        await db.SaveChangesAsync();
    }

    public async Task<List<ProgressResetLog>> GetResetLogsAsync(int childId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.ProgressResetLogs
            .Where(r => r.ChildProfileId == childId)
            .OrderByDescending(r => r.ResetAtUtc)
            .Take(10)
            .ToListAsync();
    }
}
