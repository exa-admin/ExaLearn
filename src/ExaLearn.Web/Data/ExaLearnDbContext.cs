using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data;

public class ExaLearnDbContext(DbContextOptions<ExaLearnDbContext> options) : DbContext(options)
{
    public DbSet<FamilyAccount> FamilyAccounts => Set<FamilyAccount>();
    public DbSet<ChildProfile> ChildProfiles => Set<ChildProfile>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<IqQuestion> IqQuestions => Set<IqQuestion>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<GrammarSource> GrammarSources => Set<GrammarSource>();
    public DbSet<FamilyGrammarPaper> FamilyGrammarPapers => Set<FamilyGrammarPaper>();
    public DbSet<BrainQuest.QuestProgress> BrainQuests => Set<BrainQuest.QuestProgress>();
    public DbSet<GrammarAttempt> GrammarAttempts => Set<GrammarAttempt>();
    public DbSet<ProjectNotebook> ProjectNotebooks => Set<ProjectNotebook>();
    public DbSet<IqTestAttempt> IqTestAttempts => Set<IqTestAttempt>();
    public DbSet<WeeklyPlan> WeeklyPlans => Set<WeeklyPlan>();
    public DbSet<WeeklyPlanItem> WeeklyPlanItems => Set<WeeklyPlanItem>();
    public DbSet<PointLedgerEntry> PointLedgerEntries => Set<PointLedgerEntry>();
    public DbSet<ProgressResetLog> ProgressResetLogs => Set<ProgressResetLog>();

    public DbSet<CodeLabUpload> CodeLabUploads => Set<CodeLabUpload>();
    public DbSet<PracticeRevision> PracticeRevisions => Set<PracticeRevision>();
    public DbSet<PracticeAttempt> PracticeAttempts => Set<PracticeAttempt>();
    public DbSet<ActivityCompletion> ActivityCompletions => Set<ActivityCompletion>();

    // A newly shipped curriculum lesson may later take a number already chosen by a family.
    // Keep that family's lesson and its stable progress ID at the selected number.
    public IQueryable<Lesson> LessonsForFamily(int familyId) =>
        Lessons.Where(l => l.OwnerFamilyId == familyId || (l.OwnerFamilyId == null &&
            !Lessons.Any(personal => personal.OwnerFamilyId == familyId && personal.TopicId == l.TopicId && personal.Code == l.Code)));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Isolated schema on SQL Server so existing tables on sqldb-exalearn-prod never collide
        if (Database.IsSqlServer())
        {
            modelBuilder.HasDefaultSchema("exalearn");
        }

        modelBuilder.Entity<FamilyAccount>()
            .HasIndex(f => f.Email)
            .IsUnique();

        modelBuilder.Entity<GrammarAttempt>().HasIndex(a => new { a.ChildProfileId, a.PaperId })
            .IsUnique().HasFilter("[FinishedUtc] IS NULL");

        modelBuilder.Entity<Subject>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<LessonProgress>()
            .HasIndex(lp => new { lp.ChildProfileId, lp.LessonId })
            .IsUnique();

        modelBuilder.Entity<WeeklyPlanItem>()
            .HasIndex(wi => new { wi.WeeklyPlanId, wi.LessonId })
            .IsUnique();

        modelBuilder.Entity<IqTestAttempt>()
            .HasOne(a => a.Lesson)
            .WithMany()
            .HasForeignKey(a => a.LessonId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WeeklyPlanItem>()
            .HasOne(wi => wi.Lesson)
            .WithMany()
            .HasForeignKey(wi => wi.LessonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
