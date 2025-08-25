using CleanSync.Analytics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Analytics.Infrastructure.Data
{
    public class AnalyticsDbContext : DbContext
    {
        public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options)
            : base(options)
        {
        }

        // Design-time fallback (for migrations when DI is not available)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Use the same connection string from appsettings.json
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CleanSyncAnalyticsDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}
