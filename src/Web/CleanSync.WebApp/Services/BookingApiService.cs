using CleanSync.WebApp.Models.BookingformDto;
using System.Text.Json;

namespace CleanSync.WebApp.Services
{
    public class BookingApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BookingApiService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public BookingApiService(HttpClient httpClient, ILogger<BookingApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        // Create booking - matches your backend CreateBooking endpoint
        public async Task<BookingResponseDto?> CreateBookingAsync(BookingFormDto formData)
        {
            try
            {
                // Map form data to CreateBookingDto that matches your backend
                var createBookingDto = new
                {
                    customerId = formData.CustomerId,
                    serviceCategory = formData.ServiceCategory,
                    complexity = formData.Complexity,
                    frequency = formData.Frequency,
                    bookingDateTime = formData.BookingDateTime,
                    timeSlot = formData.TimeSlot,
                    totalAmount = formData.TotalAmount,
                    notes = formData.Notes,
                    addressId = formData.AddressId,
                    paymentAttempts = formData.PaymentAttempts,
                    isFirstTimeCustomer = formData.IsFirstTimeCustomer
                };

                var json = JsonSerializer.Serialize(createBookingDto, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/booking", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Booking creation failed: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    return null;
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<BookingResponseDto>(responseJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking via API");
                throw;
            }
        }

        // Calculate pricing - matches your backend calculate-price endpoint
        public async Task<PricingResultDto?> CalculatePricingAsync(PricingRequestDto request)
        {
            try
            {
                _logger.LogInformation("Calculating pricing for service: {Service}", request.ServiceCategory);

                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/booking/calculate-price", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Pricing calculation failed: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    return null;
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<PricingResultDto>(responseJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating pricing");
                throw;
            }
        }

        // Get available services - matches your backend services endpoint
        public async Task<List<ServiceDto>> GetAvailableServicesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/booking/services");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get services: {StatusCode}", response.StatusCode);
                    return new List<ServiceDto>();
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var services = JsonSerializer.Deserialize<List<ServiceDto>>(responseJson, _jsonOptions);

                return services ?? new List<ServiceDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available services");
                return new List<ServiceDto>();
            }
        }

        // Get booking by ID - matches your backend GetBooking endpoint
        public async Task<BookingResponseDto?> GetBookingByIdAsync(Guid bookingId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/booking/{bookingId}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<BookingResponseDto>(responseJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting booking {BookingId}", bookingId);
                throw;
            }
        }

        // Add this method to BookingApiService.cs
        public async Task<List<BookingResponseDto>> GetCustomerBookingsAsync(Guid customerId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/booking/customer/{customerId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get customer bookings: {StatusCode}", response.StatusCode);
                    return new List<BookingResponseDto>();
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var bookings = JsonSerializer.Deserialize<List<BookingResponseDto>>(responseJson, _jsonOptions);

                return bookings ?? new List<BookingResponseDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer bookings");
                return new List<BookingResponseDto>();
            }
        }

        public async Task<bool> UpdateBookingPaymentStatusAsync(Guid bookingId, string status, string transactionId)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync(
                    $"api/bookings/{bookingId}/payment-status",
                    new { Status = status, TransactionId = transactionId }
                );

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking payment status");
                return false;
            }
        }
    }
}