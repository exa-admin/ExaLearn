using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public record SubjectProgressSummary(
    Subject Subject,
    int TotalLessons,
    int MasteredLessons,
    int MasteryPct,
    int? AvgQuizPct,
    int? LatestSas);

public record PlanItemStatus(
    WeeklyPlanItem Item,
    LessonProgress? Progress,
    bool IsCompleted);

public record DashboardSnapshot(
    ChildProfile Child,
    int UnpaidPoints,
    int WeeklyPointsEarned,
    WeeklyPlan? ActivePlan,
    List<PlanItemStatus> PlanItems,
    List<SubjectProgressSummary> Subjects,
    int? AvgExamScorePct,
    int? LatestSas,
    IqTestAttempt? LatestIqAttempt);

public record QuizSubmissionResult(
    int ScorePct,
    int CorrectCount,
    int TotalCount,
    bool Passed,
    int PointsAwarded,
    bool WeeklyBonusAwarded,
    int WeeklyBonusPoints);

public record IqSubmissionResult(
    IqTestAttempt Attempt,
    int PointsAwarded,
    bool WeeklyBonusAwarded,
    int WeeklyBonusPoints);

public class LearningService(IDbContextFactory<ExaLearnDbContext> dbFactory)
{
    public async Task<DashboardSnapshot> GetDashboardAsync(int childId, int? overrideYear = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var child = await db.ChildProfiles.FirstAsync(c => c.Id == childId);
        int year = overrideYear ?? child.RegisteredYear;

        var unpaidPoints = await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
            .SumAsync(e => (int?)e.Points) ?? 0;

        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var weeklyPoints = await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && e.CreatedAtUtc >= weekAgo)
            .SumAsync(e => (int?)e.Points) ?? 0;

        var subjects = await db.Subjects.OrderBy(s => s.DisplayOrder).ToListAsync();
        var yearLessons = await db.Lessons
            .Include(l => l.Topic)
            .Where(l => l.Topic.YearGroup == year)
            .ToListAsync();

        var progresses = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId)
            .ToDictionaryAsync(p => p.LessonId);

        var latestIq = await db.IqTestAttempts
            .Where(a => a.ChildProfileId == childId)
            .OrderByDescending(a => a.CompletedAtUtc)
            .FirstOrDefaultAsync();

        var subjectSummaries = new List<SubjectProgressSummary>();
        foreach (var subj in subjects)
        {
            var sLessons = yearLessons.Where(l => l.Topic.SubjectId == subj.Id).ToList();
            int mastered = 0;
            var quizScores = new List<int>();
            var sasScores = new List<int>();

            foreach (var l in sLessons)
            {
                if (progresses.TryGetValue(l.Id, out var p))
                {
                    if (p.IsFullyMastered || p.QuizPassed) mastered++;
                    if (p.BestQuizScorePct.HasValue) quizScores.Add(p.BestQuizScorePct.Value);
                    if (p.BestIqSas.HasValue) sasScores.Add(p.BestIqSas.Value);
                }
            }

            int pct = sLessons.Count > 0 ? (int)Math.Round(mastered * 100.0 / sLessons.Count) : 0;
            subjectSummaries.Add(new SubjectProgressSummary(
                subj,
                sLessons.Count,
                mastered,
                pct,
                quizScores.Count > 0 ? (int)Math.Round(quizScores.Average()) : null,
                sasScores.Count > 0 ? (int)Math.Round(sasScores.Average()) : latestIq?.SasScore));
        }

        var activePlan = await db.WeeklyPlans
            .Include(w => w.Items.OrderBy(i => i.OrderIndex))
                .ThenInclude(i => i.Lesson)
                    .ThenInclude(l => l.Topic)
                        .ThenInclude(t => t.Subject)
            .Where(w => w.ChildProfileId == childId && w.IsActive)
            .OrderByDescending(w => w.CreatedAtUtc)
            .FirstOrDefaultAsync();

        var planItems = new List<PlanItemStatus>();
        if (activePlan is not null)
        {
            foreach (var item in activePlan.Items)
            {
                progresses.TryGetValue(item.LessonId, out var prog);
                bool completed = prog is not null && prog.QuizPassed && prog.IqPassed;
                planItems.Add(new PlanItemStatus(item, prog, completed));
            }
        }

        var allQuizScores = progresses.Values
            .Where(p => p.BestQuizScorePct.HasValue)
            .Select(p => p.BestQuizScorePct!.Value)
            .ToList();

        int? avgExam = allQuizScores.Count > 0 ? (int)Math.Round(allQuizScores.Average()) : null;

        return new DashboardSnapshot(
            child,
            unpaidPoints,
            weeklyPoints,
            activePlan,
            planItems,
            subjectSummaries,
            avgExam,
            latestIq?.SasScore,
            latestIq);
    }

    public async Task<List<Subject>> GetSubjectsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Subjects.OrderBy(s => s.DisplayOrder).ToListAsync();
    }

    public async Task<(List<Topic> Topics, Dictionary<int, LessonProgress> Progress)> GetCoursesForYearAndSubjectAsync(
        int childId, int year, string subjectCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var topics = await db.Topics
            .Include(t => t.Subject)
            .Include(t => t.Lessons.OrderBy(l => l.DisplayOrder))
            .Where(t => t.YearGroup == year && t.Subject.Code == subjectCode)
            .OrderBy(t => t.DisplayOrder)
            .ToListAsync();

        var lessonIds = topics.SelectMany(t => t.Lessons).Select(l => l.Id).ToList();
        var progress = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId && lessonIds.Contains(p.LessonId))
            .ToDictionaryAsync(p => p.LessonId);

        return (topics, progress);
    }

    public async Task<(Lesson? Lesson, LessonProgress? Progress)> GetLessonAsync(int childId, int lessonId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var lesson = await db.Lessons
            .Include(l => l.Topic)
                .ThenInclude(t => t.Subject)
            .Include(l => l.QuizQuestions.OrderBy(q => q.OrderIndex))
            .FirstOrDefaultAsync(l => l.Id == lessonId);

        if (lesson is null) return (null, null);

        var progress = await db.LessonProgresses
            .FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId);

        if (progress is null)
        {
            progress = new LessonProgress
            {
                ChildProfileId = childId,
                LessonId = lessonId,
                ExplanationRead = true,
                UpdatedAtUtc = DateTime.UtcNow
            };
            db.LessonProgresses.Add(progress);
            await db.SaveChangesAsync();
        }
        else if (!progress.ExplanationRead)
        {
            progress.ExplanationRead = true;
            progress.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        return (lesson, progress);
    }

    public async Task<QuizSubmissionResult> SubmitQuizAsync(
        int childId,
        int lessonId,
        Dictionary<int, int> selectedAnswers,
        string? workingNotes)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var lesson = await db.Lessons
            .Include(l => l.Topic).ThenInclude(t => t.Subject)
            .Include(l => l.QuizQuestions)
            .FirstAsync(l => l.Id == lessonId);

        int total = lesson.QuizQuestions.Count;
        int correct = 0;
        foreach (var q in lesson.QuizQuestions)
        {
            if (selectedAnswers.TryGetValue(q.Id, out int ans) && ans == q.CorrectIndex)
            {
                correct++;
            }
        }

        int scorePct = total > 0 ? (int)Math.Round(correct * 100.0 / total) : 0;
        bool passed = scorePct >= 67; // 2/3 or higher

        var progress = await db.LessonProgresses
            .FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId);

        if (progress is null)
        {
            progress = new LessonProgress { ChildProfileId = childId, LessonId = lessonId, ExplanationRead = true };
            db.LessonProgresses.Add(progress);
        }

        progress.BestQuizScorePct = Math.Max(progress.BestQuizScorePct ?? 0, scorePct);
        progress.QuizPassed = progress.QuizPassed || passed;
        progress.LastWorkingNotes = workingNotes;
        progress.UpdatedAtUtc = DateTime.UtcNow;

        int awarded = 0;
        if (passed && !progress.QuizRewardAwarded)
        {
            awarded = lesson.PointsReward / 2; // Half for Quiz, half for IQ test
            progress.QuizRewardAwarded = true;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"{lesson.Topic.Subject.Name} · {lesson.Title} (Quiz {scorePct}%)",
                Points = awarded
            });
        }

        await db.SaveChangesAsync();

        var (bonusAwarded, bonusPts) = await CheckAndAwardWeeklyPlanBonusAsync(db, childId);
        return new QuizSubmissionResult(scorePct, correct, total, passed, awarded, bonusAwarded, bonusPts);
    }

    public async Task<List<IqQuestion>> GetIqQuestionsForYearAsync(int yearGroup)
    {
        string ks = yearGroup <= 6 ? "KS2" : (yearGroup <= 9 ? "KS3" : "KS4");
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.IqQuestions
            .Where(q => q.KeyStage == ks)
            .OrderBy(q => q.Id)
            .ToListAsync();
    }

    public async Task<IqSubmissionResult> SubmitIqTestAsync(
        int childId,
        int yearGroup,
        int? lessonId,
        Dictionary<int, int> answers)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        string ks = yearGroup <= 6 ? "KS2" : (yearGroup <= 9 ? "KS3" : "KS4");
        var questions = await db.IqQuestions.Where(q => q.KeyStage == ks).ToListAsync();

        int correct = 0;
        int verbal = 100, quant = 100, nvr = 100, spatial = 100;

        foreach (var q in questions)
        {
            bool isRight = answers.TryGetValue(q.Id, out int sel) && sel == q.CorrectIndex;
            if (isRight) correct++;

            int batterySas = isRight ? 124 : 94;
            switch (q.Battery)
            {
                case "Verbal": verbal = batterySas; break;
                case "Quantitative": quant = batterySas; break;
                case "NonVerbal": nvr = batterySas; break;
                case "Spatial": spatial = batterySas; break;
            }
        }

        int total = Math.Max(1, questions.Count);
        int scorePct = (int)Math.Round(correct * 100.0 / total);
        int sas = (int)Math.Round((verbal + quant + nvr + spatial) / 4.0);

        // Correlate IQ SAS + student's recent curriculum quiz mastery into Predicted Exam Score (%)
        var avgQuiz = await db.LessonProgresses
            .Where(p => p.ChildProfileId == childId && p.BestQuizScorePct != null)
            .AverageAsync(p => (double?)p.BestQuizScorePct) ?? scorePct;

        int predictedExam = Math.Clamp((int)Math.Round(((sas - 70) / 65.0 * 50.0) + (avgQuiz * 0.50)), 42, 99);

        var attempt = new IqTestAttempt
        {
            ChildProfileId = childId,
            LessonId = lessonId,
            YearGroup = yearGroup,
            RawCorrect = correct,
            TotalQuestions = total,
            ScorePct = scorePct,
            SasScore = sas,
            VerbalSas = verbal,
            QuantitativeSas = quant,
            NonVerbalSas = nvr,
            SpatialSas = spatial,
            PredictedExamPct = predictedExam,
            CompletedAtUtc = DateTime.UtcNow
        };
        db.IqTestAttempts.Add(attempt);

        int pointsAwarded = 0;
        if (lessonId.HasValue)
        {
            var lesson = await db.Lessons.Include(l => l.Topic).ThenInclude(t => t.Subject).FirstOrDefaultAsync(l => l.Id == lessonId.Value);
            var prog = await db.LessonProgresses.FirstOrDefaultAsync(p => p.ChildProfileId == childId && p.LessonId == lessonId.Value);
            if (prog is null)
            {
                prog = new LessonProgress { ChildProfileId = childId, LessonId = lessonId.Value, ExplanationRead = true };
                db.LessonProgresses.Add(prog);
            }
            prog.BestIqSas = Math.Max(prog.BestIqSas ?? 0, sas);
            prog.IqPassed = true;
            prog.UpdatedAtUtc = DateTime.UtcNow;

            if (!prog.IqRewardAwarded && lesson is not null)
            {
                pointsAwarded = lesson.PointsReward - (lesson.PointsReward / 2);
                prog.IqRewardAwarded = true;
                db.PointLedgerEntries.Add(new PointLedgerEntry
                {
                    ChildProfileId = childId,
                    Description = $"{lesson.Topic.Subject.Name} · {lesson.Title} (IQ SAS {sas})",
                    Points = pointsAwarded
                });
            }
        }
        else if (scorePct >= 50)
        {
            pointsAwarded = 40;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"Year {yearGroup} IQ Test (SAS {sas} · Exam {predictedExam}%)",
                Points = pointsAwarded
            });
        }

        await db.SaveChangesAsync();

        var (bonusAwarded, bonusPts) = await CheckAndAwardWeeklyPlanBonusAsync(db, childId);
        return new IqSubmissionResult(attempt, pointsAwarded, bonusAwarded, bonusPts);
    }

    private static async Task<(bool Awarded, int Points)> CheckAndAwardWeeklyPlanBonusAsync(
        ExaLearnDbContext db, int childId)
    {
        var plan = await db.WeeklyPlans
            .Include(w => w.Items)
            .Where(w => w.ChildProfileId == childId && w.IsActive && !w.BonusAwarded)
            .OrderByDescending(w => w.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (plan is null || plan.Items.Count == 0) return (false, 0);

        var requiredIds = plan.Items.Select(i => i.LessonId).ToList();
        var completedCount = await db.LessonProgresses
            .CountAsync(p => p.ChildProfileId == childId
                             && requiredIds.Contains(p.LessonId)
                             && p.QuizPassed
                             && p.IqPassed);

        if (completedCount >= requiredIds.Count)
        {
            plan.BonusAwarded = true;
            db.PointLedgerEntries.Add(new PointLedgerEntry
            {
                ChildProfileId = childId,
                Description = $"This week's plan completed ({requiredIds.Count}/{requiredIds.Count} lessons bonus)",
                Points = plan.CompletionBonusPoints
            });
            await db.SaveChangesAsync();
            return (true, plan.CompletionBonusPoints);
        }

        return (false, 0);
    }

    public static List<WorkedStep> ParseSteps(string json) =>
        JsonSerializer.Deserialize<List<WorkedStep>>(json) ?? [];

    public static List<string> ParseOptions(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];
}
