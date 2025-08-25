using CleanSync.WebApp.Models.BookingformDto;

namespace CleanSync.WebApp.Services
{
    public class PricingCalculationService
    {
        private readonly BookingApiService _bookingApiService;
        private readonly ILogger<PricingCalculationService> _logger;

        public PricingCalculationService(BookingApiService bookingApiService, ILogger<PricingCalculationService> logger)
        {
            _bookingApiService = bookingApiService;
            _logger = logger;
        }

        public async Task<PricingResultDto?> CalculatePricingAsync(PricingRequestDto request)
        {
            // Delegate to BookingApiService since backend handles all pricing logic
            return await _bookingApiService.CalculatePricingAsync(request);
        }
    }
}