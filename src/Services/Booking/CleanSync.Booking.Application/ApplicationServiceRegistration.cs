using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CleanSync.Booking.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // === MediatR Configuration ===
            services.AddMediatR(Assembly.GetExecutingAssembly());


            // === AutoMapper Configuration ===
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // === FluentValidation Configuration ===
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // === Application Services (if any) ===
            // Add any application-specific services here
            // services.AddScoped<IApplicationService, ApplicationService>();

            return services;
        }

        // Keep the old method for backward compatibility if needed
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            return AddApplicationServices(services);
        }
    }
}