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
    public DbSet<IqTestAttempt> IqTestAttempts => Set<IqTestAttempt>();
    public DbSet<WeeklyPlan> WeeklyPlans => Set<WeeklyPlan>();
    public DbSet<WeeklyPlanItem> WeeklyPlanItems => Set<WeeklyPlanItem>();
    public DbSet<PointLedgerEntry> PointLedgerEntries => Set<PointLedgerEntry>();
    public DbSet<ProgressResetLog> ProgressResetLogs => Set<ProgressResetLog>();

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
