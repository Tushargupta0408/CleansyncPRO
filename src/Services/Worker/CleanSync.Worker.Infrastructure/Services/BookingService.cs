using CleanSync.Worker.Domain.Entities;
using CleanSync.Worker.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text;

namespace CleanSync.Worker.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingService> _logger;
        private readonly string _bookingApiBaseUrl;

        public BookingService(HttpClient httpClient, IConfiguration configuration, ILogger<BookingService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _bookingApiBaseUrl = _configuration["BookingApi:BaseUrl"] ?? "https://localhost:6001";
        }

        public async Task<List<Booking>> GetUnassignedBookingsAsync()
        {
            try
            {
                // ⏳ Wait 20 seconds before calling API
                //await Task.Delay(3000);

                var response = await _httpClient.GetAsync($"{_bookingApiBaseUrl}/api/ModifyBooking");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var bookings = JsonSerializer.Deserialize<List<Booking>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return bookings ?? new List<Booking>();
                }

                _logger.LogWarning($"Failed to fetch unassigned bookings. Status: {response.StatusCode}");
                return new List<Booking>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching unassigned bookings");
                return new List<Booking>();
            }
        }

        public async Task<bool> UpdateBookingAsync(string bookingId, string workerId, int status)
        {
            try
            {
                // ⏳ Wait 20 seconds before updating API
                await Task.Delay(6000);

                var updateRequest = new
                {
                    WorkerId = workerId,
                    Status = status,
                };

                var jsonContent = JsonSerializer.Serialize(updateRequest);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_bookingApiBaseUrl}/api/ModifyBooking/{bookingId}", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"Successfully updated booking {bookingId} with worker {workerId}");
                    return true;
                }

                _logger.LogWarning($"Failed to update booking {bookingId}. Status: {response.StatusCode}");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while updating booking {bookingId}");
                return false;
            }
        }
    }
}
