using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Domain.Entities;

namespace LanguageWhisper.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Domain.Entities.Class> Classes => Set<Domain.Entities.Class>();
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();
    public DbSet<StudentTask> StudentTasks => Set<StudentTask>();
    public DbSet<TaskAttempt> TaskAttempts => Set<TaskAttempt>();
    public DbSet<WordError> WordErrors => Set<WordError>();
    public DbSet<ClassTask> ClassTasks => Set<ClassTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasMaxLength(50);
        });

        modelBuilder.Entity<Teacher>(e =>
        {
            e.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId);
            e.Property(t => t.FullName).HasMaxLength(255);
            e.Property(t => t.AccessCode).HasMaxLength(20);
            e.HasIndex(t => t.AccessCode).IsUnique();
            e.Property(t => t.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Student>(e =>
        {
            e.HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId);
            e.HasOne(s => s.Class).WithMany(c => c.Students).HasForeignKey(s => s.ClassId);
            e.Property(s => s.FullName).HasMaxLength(255);
            e.Property(s => s.AccessCode).HasMaxLength(20);
            e.HasIndex(s => s.AccessCode).IsUnique();
            e.HasIndex(s => s.ClassId);
        });

        modelBuilder.Entity<Domain.Entities.Class>(e =>
        {
            e.HasOne(c => c.Teacher).WithMany(t => t.Classes).HasForeignKey(c => c.TeacherId);
            e.Property(c => c.ClassName).HasMaxLength(100);
            e.Property(c => c.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<TaskEntity>(e =>
        {
            e.HasOne(t => t.CreatedByTeacher).WithMany(t => t.Tasks).HasForeignKey(t => t.CreatedBy);
            e.Property(t => t.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<StudentTask>(e =>
        {
            e.HasOne(st => st.Student).WithMany(s => s.StudentTasks).HasForeignKey(st => st.StudentId);
            e.HasOne(st => st.Task).WithMany(t => t.StudentTasks).HasForeignKey(st => st.TaskId);
            e.HasIndex(st => st.StudentId);
            e.HasIndex(st => st.TaskId);
            e.HasIndex(st => new { st.StudentId, st.TaskId }).IsUnique();
            e.Property(st => st.Status).HasMaxLength(50);
            e.Property(st => st.OverallScore).HasColumnType("decimal(5,2)");
        });

        modelBuilder.Entity<TaskAttempt>(e =>
        {
            e.HasOne(ta => ta.StudentTask).WithMany(st => st.TaskAttempts).HasForeignKey(ta => ta.StudentTaskId);
            e.HasIndex(ta => ta.StudentTaskId);
        });

        modelBuilder.Entity<WordError>(e =>
        {
            e.HasOne(we => we.TaskAttempt).WithMany(ta => ta.WordErrors).HasForeignKey(we => we.TaskAttemptId);
            e.HasIndex(we => we.TaskAttemptId);
            e.Property(we => we.Confidence).HasColumnType("decimal(5,4)");
        });

        modelBuilder.Entity<ClassTask>(e =>
        {
            e.HasOne(ct => ct.Class).WithMany(c => c.ClassTasks).HasForeignKey(ct => ct.ClassId);
            e.HasOne(ct => ct.Task).WithMany(t => t.ClassTasks).HasForeignKey(ct => ct.TaskId);
        });
    }
}
