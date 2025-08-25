using CleanSync.Worker.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace CleanSync.Worker.Infrastructure.BackgroundServices
{
    public class BookingCheckService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BookingCheckService> _logger;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _checkInterval;

        public BookingCheckService(
            IServiceProvider serviceProvider,
            ILogger<BookingCheckService> logger,
            IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;

            // Get check interval from configuration (default: 30 seconds)
            var intervalSeconds = _configuration.GetValue<int>("WorkerAssignment:CheckIntervalSeconds", 30);
            _checkInterval = TimeSpan.FromSeconds(intervalSeconds);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Booking check service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var workerAssignmentService = scope.ServiceProvider.GetRequiredService<IWorkerAssignmentService>();

                    // ✅ No JWT token needed anymore
                    var results = await workerAssignmentService.AssignWorkersToBookingsAsync();

                    if (results.Any())
                    {
                        var successfulAssignments = results.Count(r => r.Success);
                        _logger.LogInformation($"Processed {results.Count} bookings, {successfulAssignments} successful assignments");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in booking check service");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }
        }
    }
}
