using Microsoft.EntityFrameworkCore;

namespace ADHD_PRO.Api.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Child> Children => Set<Child>();
        public DbSet<Task> Tasks => Set<Task>();
        public DbSet<TaskStep> TaskSteps => Set<TaskStep>();
        public DbSet<Interaction> Interactions => Set<Interaction>();
        public DbSet<Report> Reports => Set<Report>();
        public DbSet<Recommendation> Recommendations => Set<Recommendation>();
        public DbSet<EducationalContent> EducationalContents => Set<EducationalContent>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Task>().ToTable("Tasks");
            modelBuilder.Entity<Child>().HasOne(c => c.User).WithMany(u => u.Children).HasForeignKey(c => c.UserId);
        }
    }
}