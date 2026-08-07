using kyokuquiz_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace kyokuquiz_backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionAnswer> QuestionAnswers => Set<QuestionAnswer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<QuizResult> QuizResults => Set<QuizResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.Id).HasMaxLength(100);
            e.Property(q => q.Type).HasMaxLength(50);
            e.Property(q => q.CorrectId).HasMaxLength(100);
        });

        modelBuilder.Entity<QuestionAnswer>(e =>
        {
            e.HasKey(qa => new { qa.QuestionId, qa.AnswerId });
            e.Property(qa => qa.QuestionId).HasMaxLength(100);
            e.Property(qa => qa.AnswerId).HasMaxLength(100);
            e.HasOne(qa => qa.Question)
             .WithMany(q => q.Answers)
             .HasForeignKey(qa => qa.QuestionId);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(255);
        });

        modelBuilder.Entity<QuizResult>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasOne(r => r.User)
             .WithMany(u => u.Results)
             .HasForeignKey(r => r.UserId);
            e.Property(r => r.QuestionId).HasMaxLength(100);
        });
    }
}
