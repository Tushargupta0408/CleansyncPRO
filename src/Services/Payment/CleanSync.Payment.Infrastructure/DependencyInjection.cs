using CleanSync.Payment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanSync.Payment.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Register PaymentDbContext with SQL Server
            services.AddDbContext<PaymentDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("PaymentDb"),
                    b => b.MigrationsAssembly(typeof(PaymentDbContext).Assembly.FullName)
                ));

            // TODO: Register repositories, services, etc.
            // Example:
            // services.AddScoped<IPaymentRepository, PaymentRepository>();

            return services;
        }
    }
}
