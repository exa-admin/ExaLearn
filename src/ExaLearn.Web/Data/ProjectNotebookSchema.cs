using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data;

public static class ProjectNotebookSchema
{
    public static Task EnsureAsync(ExaLearnDbContext db) => db.Database.ExecuteSqlRawAsync(db.Database.IsSqlServer()
        ? """
          IF OBJECT_ID(N'exalearn.ProjectNotebooks', N'U') IS NULL
              CREATE TABLE [exalearn].[ProjectNotebooks] (
                  [ChildProfileId] int NOT NULL REFERENCES [exalearn].[ChildProfiles]([Id]) ON DELETE CASCADE,
                  [ProjectId] nvarchar(96) NOT NULL, [Stage] int NOT NULL,
                  [Notes] nvarchar(max) NOT NULL, [Answer] nvarchar(512) NOT NULL, [Complete] bit NOT NULL,
                  [Revision] int NOT NULL, [UpdatedUtc] datetime2 NOT NULL,
                  PRIMARY KEY ([ChildProfileId], [ProjectId], [Stage]));
          """
        : """
          CREATE TABLE IF NOT EXISTS ProjectNotebooks (
              ChildProfileId INTEGER NOT NULL REFERENCES ChildProfiles(Id) ON DELETE CASCADE,
              ProjectId TEXT NOT NULL, Stage INTEGER NOT NULL, Notes TEXT NOT NULL, Answer TEXT NOT NULL,
              Complete INTEGER NOT NULL, Revision INTEGER NOT NULL, UpdatedUtc TEXT NOT NULL,
              PRIMARY KEY (ChildProfileId, ProjectId, Stage));
          """);
}
