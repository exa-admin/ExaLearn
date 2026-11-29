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

    public async Task<List<Lesson>> GetAvailableLessonsForYearAsync(int yearGroup, int familyId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.LessonsForFamily(familyId)
            .Include(l => l.Topic).ThenInclude(t => t.Subject)
            .Where(l => l.Topic.YearGroup == yearGroup)
            .OrderBy(l => l.Topic.Subject.DisplayOrder)
            .ThenBy(l => l.Topic.DisplayOrder)
            .ThenBy(l => l.DisplayOrder)
            .ToListAsync();
    }

    public async Task SaveWeeklyPlanAsync(int childId, List<int> selectedLessonIds, int bonusPoints)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var existing = await db.WeeklyPlans
            .Where(w => w.ChildProfileId == childId && w.IsActive)
            .ToListAsync();

        foreach (var w in existing)
        {
            w.IsActive = false;
        }

        var plan = new WeeklyPlan
        {
            ChildProfileId = childId,
            Title = "This week's plan",
            WeekStartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            CompletionBonusPoints = bonusPoints,
            IsActive = true
        };

        int order = 1;
        foreach (var id in selectedLessonIds.Distinct())
        {
            plan.Items.Add(new WeeklyPlanItem { LessonId = id, OrderIndex = order++ });
        }

        db.WeeklyPlans.Add(plan);
        await db.SaveChangesAsync();
    }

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

        if (!subjectId.HasValue)
        {
            var quest = await db.BrainQuests.FindAsync(childId, yearGroup);
            if (quest is not null) db.BrainQuests.Remove(quest);
            var iqAttempts = await db.IqTestAttempts
                .Where(a => a.ChildProfileId == childId && a.YearGroup == yearGroup)
                .ToListAsync();
            db.IqTestAttempts.RemoveRange(iqAttempts);
        }

        if (clearUnpaidPoints)
        {
            var unpaid = await db.PointLedgerEntries
                .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
                .ToListAsync();
            db.PointLedgerEntries.RemoveRange(unpaid);
        }

        // Also re-open weekly plan bonus eligibility if plan lessons were reset
        var activePlan = await db.WeeklyPlans
            .Where(w => w.ChildProfileId == childId && w.IsActive)
            .FirstOrDefaultAsync();
        if (activePlan is not null)
        {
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
