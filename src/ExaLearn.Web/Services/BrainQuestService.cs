using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.BrainQuest;
using ExaLearn.Web.Data.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed class BrainQuestService(IDbContextFactory<ExaLearnDbContext> factory)
{
    public async Task<QuestProgress?> ReadAsync(ChildProfile child)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.BrainQuests.FindAsync(child.Id, child.RegisteredYear);
    }

    public async Task<QuestProgress> StartAsync(ChildProfile child, Guid? previousRound)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.BrainQuests.FindAsync(child.Id, child.RegisteredYear);
        if (row != null && (!row.Finished || row.RoundId != previousRound)) return row;
        if (row == null)
        {
            row = new() { ChildProfileId = child.Id, SchoolYear = child.RegisteredYear };
            db.BrainQuests.Add(row);
        }
        var previous = row.Completed == 0 ? [] : row.ReadPuzzles();
        var round = QuestPuzzles.Draw(child.RegisteredYear, Random.Shared, previous, row.Answers);
        row.RoundId = Guid.NewGuid();
        row.PuzzlesJson = JsonSerializer.Serialize(round);
        row.Answers = "";
        row.Revision++;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException
            || ex.InnerException is SqlException { Number: 2601 or 2627 }
            || ex.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 or 2067 })
        {
            return await ReadAsync(child) ?? throw new InvalidOperationException("This quest was reset. Reopen Brain Quest.");
        }
        return row;
    }

    public async Task<QuestProgress?> AnswerAsync(ChildProfile child, Guid round, int index, int choice)
    {
        await using var db = await factory.CreateDbContextAsync();
        var row = await db.BrainQuests.FindAsync(child.Id, child.RegisteredYear);
        if (row == null || row.RoundId != round || row.Finished || row.Answers.Length != index) return row;
        var puzzles = row.ReadPuzzles();
        if ((uint)choice >= puzzles[index].Options.Length) throw new ArgumentOutOfRangeException(nameof(choice));
        row.Answers += (char)('0' + choice);
        if (row.Finished)
        {
            row.LastScore = puzzles.Where((p, i) => p.CorrectIndex == row.Answers[i] - '0').Count();
            row.BestScore = Math.Max(row.LastScore, row.BestScore);
            row.Completed++;
        }
        row.Revision++;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return await ReadAsync(child); }
        if (row.Finished) await WeeklyPlanProgress.RecordAsync(factory, child.Id, "brain");
        return row;
    }
}
