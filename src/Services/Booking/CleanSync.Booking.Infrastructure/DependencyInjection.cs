using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CleanSync.Booking.Infrastructure.Data;
using CleanSync.Booking.Infrastructure.Services;
using CleanSync.Booking.Application.Interfaces;
using CleanSync.Booking.Application.Interface;

namespace CleanSync.Booking.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // === Database Context Configuration ===
            // CRITICAL: Use "BookingDb" to match your appsettings.json
            var connectionString = configuration.GetConnectionString("BookingDb");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("BookingDb connection string not found in configuration");
            }

            services.AddDbContext<BookingDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
                options.EnableSensitiveDataLogging(); // For development only
                options.EnableDetailedErrors(); // For development only
            });

            // === Service Registrations ===
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IPricingService, PricingService>();
            services.AddScoped<IPaymentService, PaymentService>();  // Add this

            // === Logging ===
            services.AddLogging();

            return services;
        }
    }
}