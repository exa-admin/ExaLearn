using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data.Grammar;

public static class GrammarSchema
{
    public static Task EnsureAsync(ExaLearnDbContext db) => db.Database.ExecuteSqlRawAsync(db.Database.IsSqlServer()
        ? """
          IF OBJECT_ID(N'exalearn.GrammarSources', N'U') IS NULL
              CREATE TABLE [exalearn].[GrammarSources] (
                  Id uniqueidentifier PRIMARY KEY, FamilyAccountId int NOT NULL REFERENCES [exalearn].[FamilyAccounts](Id) ON DELETE CASCADE,
                  Title nvarchar(100) NOT NULL, School nvarchar(16) NOT NULL, Year int NOT NULL,
                  Document varbinary(max) NOT NULL, MapJson nvarchar(max) NOT NULL, Edition int NOT NULL);
          IF OBJECT_ID(N'exalearn.FamilyGrammarPapers', N'U') IS NULL
              CREATE TABLE [exalearn].[FamilyGrammarPapers] (
                  Id nvarchar(96) PRIMARY KEY, FamilyAccountId int NOT NULL REFERENCES [exalearn].[FamilyAccounts](Id) ON DELETE CASCADE,
                  SourceId uniqueidentifier NULL, School nvarchar(16) NOT NULL, Year int NOT NULL,
                  Title nvarchar(160) NOT NULL, PaperJson nvarchar(max) NOT NULL, CreatedUtc datetime2 NOT NULL);
          IF OBJECT_ID(N'exalearn.GrammarAttempts', N'U') IS NULL
              CREATE TABLE [exalearn].[GrammarAttempts] (
                  [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                  [ChildProfileId] int NOT NULL REFERENCES [exalearn].[ChildProfiles]([Id]) ON DELETE CASCADE,
                  [PaperId] nvarchar(96) NOT NULL, [StartedUtc] datetime2 NOT NULL, [DeadlineUtc] datetime2 NULL,
                  [FinishedUtc] datetime2 NULL, [AnswersJson] nvarchar(max) NOT NULL, [Correct] int NOT NULL, [Revision] int NOT NULL);
          IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'exalearn.GrammarAttempts') AND name=N'IX_GrammarAttempts_ChildProfileId_PaperId')
              CREATE UNIQUE INDEX IX_GrammarAttempts_ChildProfileId_PaperId ON [exalearn].[GrammarAttempts] ([ChildProfileId], [PaperId]) WHERE [FinishedUtc] IS NULL;
          """
        : """
          CREATE TABLE IF NOT EXISTS GrammarSources (
              Id TEXT PRIMARY KEY, FamilyAccountId INTEGER NOT NULL REFERENCES FamilyAccounts(Id) ON DELETE CASCADE,
              Title TEXT NOT NULL, School TEXT NOT NULL, Year INTEGER NOT NULL, Document BLOB NOT NULL, MapJson TEXT NOT NULL, Edition INTEGER NOT NULL);
          CREATE TABLE IF NOT EXISTS FamilyGrammarPapers (
              Id TEXT PRIMARY KEY, FamilyAccountId INTEGER NOT NULL REFERENCES FamilyAccounts(Id) ON DELETE CASCADE,
              SourceId TEXT, School TEXT NOT NULL, Year INTEGER NOT NULL, Title TEXT NOT NULL, PaperJson TEXT NOT NULL, CreatedUtc TEXT NOT NULL);
          CREATE TABLE IF NOT EXISTS GrammarAttempts (
              Id TEXT NOT NULL PRIMARY KEY, ChildProfileId INTEGER NOT NULL REFERENCES ChildProfiles(Id) ON DELETE CASCADE,
              PaperId TEXT NOT NULL, StartedUtc TEXT NOT NULL, DeadlineUtc TEXT NULL, FinishedUtc TEXT NULL,
              AnswersJson TEXT NOT NULL, Correct INTEGER NOT NULL, Revision INTEGER NOT NULL);
          CREATE UNIQUE INDEX IF NOT EXISTS IX_GrammarAttempts_ChildProfileId_PaperId ON GrammarAttempts(ChildProfileId, PaperId) WHERE FinishedUtc IS NULL;
          """);
}
