using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CleanSync.Analytics.Infrastructure.Data
{
    public class AnalyticsDbContextFactory : IDesignTimeDbContextFactory<AnalyticsDbContext>
    {
        public AnalyticsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AnalyticsDbContext>();

            // Use the same connection string as in appsettings.json
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=CleanSyncAnalyticsDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new AnalyticsDbContext(optionsBuilder.Options);
        }
    }
}
