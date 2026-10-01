using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LearningPath> LearningPaths => Set<LearningPath>();
    public DbSet<LearningPathCourse> LearningPathCourses => Set<LearningPathCourse>();
    public DbSet<CompetencyDomain> CompetencyDomains => Set<CompetencyDomain>();
    public DbSet<CourseCompetency> CourseCompetencies => Set<CourseCompetency>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizOption> QuizOptions => Set<QuizOption>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<VideoProgress> VideoProgresses => Set<VideoProgress>();
    public DbSet<CourseSource> CourseSources => Set<CourseSource>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();
        b.Entity<User>().Ignore(x => x.IsActive);
        b.Entity<Course>().HasIndex(x => x.Code).IsUnique();
        b.Entity<Course>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<Course>().Ignore(x => x.IsPublished);
        b.Entity<Course>().HasOne(x => x.Lecturer).WithMany().HasForeignKey(x => x.LecturerId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Lesson>().HasOne(x => x.Course).WithMany(x => x.Lessons).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<LearningPath>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<LearningPathCourse>().HasKey(x => new { x.PathId, x.CourseId });
        b.Entity<LearningPathCourse>().HasOne(x => x.Path).WithMany(x => x.Courses).HasForeignKey(x => x.PathId);
        b.Entity<LearningPathCourse>().HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId);

        b.Entity<CompetencyDomain>().HasIndex(x => x.DomainCode).IsUnique();
        b.Entity<CourseCompetency>().HasKey(x => new { x.CourseId, x.DomainId });

        b.Entity<QuizQuestion>().HasOne(x => x.Lesson).WithMany(x => x.Quizzes).HasForeignKey(x => x.LessonId);
        b.Entity<QuizOption>().HasOne(x => x.Quiz).WithMany(x => x.Options).HasForeignKey(x => x.QuizId);

        b.Entity<LessonProgress>().HasIndex(x => new { x.UserId, x.LessonId }).IsUnique();
        b.Entity<VideoProgress>().HasKey(x => new { x.UserId, x.LessonId });
        b.Entity<AppSetting>().HasKey(x => x.Key);
    }
}
