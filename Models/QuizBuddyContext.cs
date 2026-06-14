using Microsoft.EntityFrameworkCore;

namespace QuizBuddyAPI.Models
{
    public class QuizBuddyContext : DbContext
    {
        public QuizBuddyContext(
        DbContextOptions<QuizBuddyContext> options)
        : base(options) { }

        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Result> Results { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Subject>()
                .ToTable("subjects");
            modelBuilder.Entity<Question>()
                .ToTable("questions");
            modelBuilder.Entity<User>()
                .ToTable("users");
            modelBuilder.Entity<Result>()
                .ToTable("results");
        }
    }
}
