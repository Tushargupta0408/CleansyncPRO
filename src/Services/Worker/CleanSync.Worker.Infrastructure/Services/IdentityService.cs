using CleanSync.Worker.Domain.Entities;
using CleanSync.Worker.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CleanSync.Worker.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IdentityService> _logger;
        private readonly string _identityApiBaseUrl;

        public IdentityService(HttpClient httpClient, IConfiguration configuration, ILogger<IdentityService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _identityApiBaseUrl = _configuration["IdentityApi:BaseUrl"] ?? "https://localhost:5001";
        }

        // ✅ Fetch all workers directly without email/JWT
        public async Task<List<Workers>> GetAllWorkersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_identityApiBaseUrl}/api/Role/all-workers");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var workers = JsonSerializer.Deserialize<List<Workers>>(jsonContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    Console.WriteLine(JsonSerializer.Serialize(workers));

                    return workers ?? new List<Workers>();
                }

                _logger.LogWarning("No workers found from Identity API");
                return new List<Workers>();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all workers");
                return new List<Workers>();
            }
        }

    }
}
