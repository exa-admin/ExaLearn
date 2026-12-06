using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace ExaLearn.Web.Data;

// Existing installations use EnsureCreated. Build the additive upgrade from the same provider
// model used for fresh installs, including SQLite and SQL Server indexes and column types.
public static class PracticeSchema
{
    public static async Task EnsureWeeklyPlanActivitiesAsync(ExaLearnDbContext db)
    {
        if (db.Database.IsSqlServer())
            await db.Database.ExecuteSqlRawAsync("""
                IF COL_LENGTH('exalearn.WeeklyPlans','ActivitiesJson') IS NULL
                    ALTER TABLE exalearn.WeeklyPlans ADD ActivitiesJson nvarchar(max) NULL;
                """);
        else if (await db.Database.SqlQueryRaw<int>("SELECT count(*) AS Value FROM pragma_table_info('WeeklyPlans') WHERE name='ActivitiesJson'").SingleAsync() == 0)
            await db.Database.ExecuteSqlRawAsync("ALTER TABLE WeeklyPlans ADD COLUMN ActivitiesJson TEXT NULL");
    }

    public static async Task EnsureQuizPointsAsync(ExaLearnDbContext db)
    {
        if (db.Database.IsSqlServer())
            await db.Database.ExecuteSqlRawAsync("""
                IF COL_LENGTH('exalearn.LessonProgresses','QuizPointsEarned') IS NULL
                    ALTER TABLE exalearn.LessonProgresses ADD QuizPointsEarned int NOT NULL DEFAULT 0;
                """);
        else if (await db.Database.SqlQueryRaw<int>("SELECT count(*) AS Value FROM pragma_table_info('LessonProgresses') WHERE name='QuizPointsEarned'").SingleAsync() == 0)
            await db.Database.ExecuteSqlRawAsync("ALTER TABLE LessonProgresses ADD COLUMN QuizPointsEarned INTEGER NOT NULL DEFAULT 0");
    }

    public static Task EnsureActivityCompletionsAsync(ExaLearnDbContext db) => db.Database.ExecuteSqlRawAsync(db.Database.IsSqlServer()
        ? """
          IF OBJECT_ID(N'exalearn.ActivityCompletions', N'U') IS NULL
              CREATE TABLE [exalearn].[ActivityCompletions] (
                  [ChildProfileId] int NOT NULL REFERENCES [exalearn].[ChildProfiles]([Id]) ON DELETE CASCADE,
                  [ActivityKey] nvarchar(140) NOT NULL, [Category] nvarchar(48) NOT NULL, [Title] nvarchar(200) NOT NULL,
                  [BestScorePct] int NOT NULL, [PointsAwarded] int NOT NULL, [CompletedUtc] datetime2 NOT NULL, [UpdatedUtc] datetime2 NOT NULL,
                  PRIMARY KEY ([ChildProfileId], [ActivityKey]));
          """
        : """
          CREATE TABLE IF NOT EXISTS ActivityCompletions (
              ChildProfileId INTEGER NOT NULL REFERENCES ChildProfiles(Id) ON DELETE CASCADE,
              ActivityKey TEXT NOT NULL, Category TEXT NOT NULL, Title TEXT NOT NULL,
              BestScorePct INTEGER NOT NULL, PointsAwarded INTEGER NOT NULL, CompletedUtc TEXT NOT NULL, UpdatedUtc TEXT NOT NULL,
              PRIMARY KEY (ChildProfileId, ActivityKey));
          """);

    public static Task EnsureCodeLabAsync(ExaLearnDbContext db) => db.Database.ExecuteSqlRawAsync(db.Database.IsSqlServer()
        ? """
          IF OBJECT_ID(N'exalearn.CodeLabUploads', N'U') IS NULL
              CREATE TABLE [exalearn].[CodeLabUploads] (
                  [Id] int IDENTITY PRIMARY KEY, [FamilyAccountId] int NOT NULL REFERENCES [exalearn].[FamilyAccounts]([Id]) ON DELETE CASCADE,
                  [LessonKey] nvarchar(64) NOT NULL, [BeforeLesson] nvarchar(80) NULL, [LessonJson] nvarchar(max) NOT NULL,
                  UNIQUE ([FamilyAccountId], [LessonKey]));
          """
        : """
          CREATE TABLE IF NOT EXISTS CodeLabUploads (
              Id INTEGER PRIMARY KEY AUTOINCREMENT, FamilyAccountId INTEGER NOT NULL REFERENCES FamilyAccounts(Id) ON DELETE CASCADE,
              LessonKey TEXT NOT NULL, BeforeLesson TEXT NULL, LessonJson TEXT NOT NULL, UNIQUE(FamilyAccountId, LessonKey));
          """);

    public static async Task EnsureAsync(ExaLearnDbContext db)
    {
        var sql = db.Database.IsSqlServer();
        string check = sql
            ? "SELECT CASE WHEN COL_LENGTH('exalearn.Lessons','OwnerFamilyId') IS NULL THEN 0 ELSE 1 END AS [Value]"
            : """SELECT count(*) AS "Value" FROM pragma_table_info('Lessons') WHERE name='OwnerFamilyId'""";
        if (await db.Database.SqlQueryRaw<int>(check).SingleAsync() != 0) return;
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            if (await db.Database.SqlQueryRaw<int>(check).SingleAsync() == 0)
            {
                await db.Database.ExecuteSqlRawAsync(sql ? "ALTER TABLE exalearn.Lessons ADD OwnerFamilyId int NULL"
                    : "ALTER TABLE Lessons ADD COLUMN OwnerFamilyId INTEGER NULL");
                var model = db.GetService<IDesignTimeModel>().Model;
                var operations = db.GetService<IMigrationsModelDiffer>().GetDifferences(null, model.GetRelationalModel())
                    .Where(op => op is CreateTableOperation { Name: "PracticeRevisions" or "PracticeAttempts" }
                        or CreateIndexOperation { Table: "PracticeRevisions" or "PracticeAttempts" }
                        or CreateIndexOperation { Table: "Lessons", Columns: ["OwnerFamilyId", "TopicId", "Code"] }).ToList();
                foreach (var command in db.GetService<IMigrationsSqlGenerator>().Generate(operations, model))
                    await db.Database.ExecuteSqlRawAsync(command.CommandText);
            }
            await tx.CommitAsync();
        });
    }
}
