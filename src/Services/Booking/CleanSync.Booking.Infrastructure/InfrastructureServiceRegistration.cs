using CleanSync.Booking.Application.Interface;
using CleanSync.Booking.Infrastructure.Data;
using CleanSync.Booking.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanSync.Booking.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Register DbContext with connection string
            services.AddDbContext<BookingDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("BookingConnection")));

            // Register your pricing engine/service
            services.AddScoped<IPricingService, PricingService>();

            return services;
        }
    }
}
