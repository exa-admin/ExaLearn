using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Grammar;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed record ExamSummary(Guid Id, string PaperId, DateTime StartedUtc, DateTime? FinishedUtc, int Correct);
public sealed record ExamEdit(int Index, string Original, string Value);
public sealed record ExamChange(GrammarAttempt? Attempt, bool Conflict = false);

public sealed class GrammarExamService(IDbContextFactory<ExaLearnDbContext> factory, GrammarLibraryService library)
{
    public async Task<List<ExamSummary>> HistoryAsync(int childId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var attempts = db.GrammarAttempts.AsNoTracking().Where(a => a.ChildProfileId == childId);
        var now = DateTime.UtcNow;
        var expired = await attempts.Where(a => a.FinishedUtc == null && a.DeadlineUtc <= now).Select(a => a.Id).ToListAsync();
        foreach (var id in expired) await ChangeAsync(childId, id);
        return await attempts.OrderByDescending(a => a.StartedUtc)
            .Select(a => new ExamSummary(a.Id, a.PaperId, a.StartedUtc, a.FinishedUtc, a.Correct)).ToListAsync();
    }

    public async Task<Guid> StartAsync(int childId, GrammarPaper paper, bool timed)
    {
        await using var db = await factory.CreateDbContextAsync();
        var open = db.GrammarAttempts.AsNoTracking().Where(a => a.ChildProfileId == childId && a.PaperId == paper.Id && a.FinishedUtc == null);
        if (await open.FirstOrDefaultAsync() is { } existing)
        {
            if ((await ChangeAsync(childId, existing.Id)).Attempt?.FinishedUtc is null) return existing.Id;
        }
        var now = DateTime.UtcNow;
        var attempt = new GrammarAttempt { Id = Guid.NewGuid(), ChildProfileId = childId, PaperId = paper.Id,
            StartedUtc = now, DeadlineUtc = timed ? now.AddMinutes(paper.Minutes) : null };
        db.GrammarAttempts.Add(attempt);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            if (await open.Select(a => (Guid?)a.Id).FirstOrDefaultAsync() is { } concurrent) return concurrent;
            throw;
        }
        return attempt.Id;
    }

    public async Task<ExamChange> ChangeAsync(int childId, Guid id, ExamEdit? edit = null, bool finish = false)
    {
        for (int retry = 0; ; retry++)
        {
            await using var db = await factory.CreateDbContextAsync();
            var attempt = await db.GrammarAttempts.SingleOrDefaultAsync(a => a.ChildProfileId == childId && a.Id == id);
            if (attempt is null) return new(null);
            if (attempt.FinishedUtc.HasValue)
            {
                if (finish) await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.PaperKey(attempt.PaperId));
                return new(attempt);
            }

            var now = DateTime.UtcNow;
            bool expired = attempt.DeadlineUtc <= now;
            if (edit is null && !finish && !expired) return new(attempt);
            var paper = GrammarCatalogue.Paper(attempt.PaperId);
            if (paper is null)
            {
                var family = await db.ChildProfiles.Where(c => c.Id == childId).Select(c => c.FamilyAccountId).SingleAsync();
                paper = await library.ResolveAsync(family, attempt.PaperId) ?? throw new InvalidDataException("Practice paper unavailable.");
            }
            var answers = attempt.Answers;
            if (!expired && edit is not null)
            {
                var item = paper.Items[edit.Index];
                var current = answers.GetValueOrDefault(edit.Index, "");
                var value = edit.Value.Trim();
                if (current != edit.Original && current != value) return new(attempt, true);
                if (value.Length > (item.IsWriting ? 12000 : 512) || (item.Options.Length > 0 && value != "" && !item.Options.Contains(value)))
                    throw new ArgumentException("Answer does not match this question.");
                if (value == "") answers.Remove(edit.Index); else answers[edit.Index] = value;
                attempt.AnswersJson = JsonSerializer.Serialize(answers);
            }
            if (finish || expired)
            {
                attempt.FinishedUtc = expired ? attempt.DeadlineUtc : now;
                attempt.Correct = paper.Items.Where((item, i) => item.IsCorrect(answers.GetValueOrDefault(i, ""))).Count();
            }
            attempt.Revision++;
            try
            {
                await db.SaveChangesAsync();
                if (attempt.FinishedUtc.HasValue)
                {
                    await WeeklyPlanProgress.RecordAsync(factory, childId, PlanResource.PaperKey(attempt.PaperId));
                    await library.FollowUpAsync(childId,attempt.PaperId);
                }
                return new(attempt);
            }
            catch (DbUpdateConcurrencyException) when (retry < 4) { }
        }
    }
}
