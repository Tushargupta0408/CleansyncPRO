// CleanSync.WebApp/Services/UserService.cs
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;


  
// CleanSync.WebApp/Services/UserService.cs - Update the UserDetailsDto

namespace CleanSync.WebApp.Services
    {
        public class UserDetailsDto
        {
            public Guid Id { get; set; }
            public Guid UserId { get; set; }
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string? ProfilePictureUrl { get; set; }
            public string? AddressLine1 { get; set; }
            public string? AddressLine2 { get; set; }
            public string? City { get; set; }
            public string? StateProvince { get; set; }
            public string? PostalCode { get; set; }
            public string? Country { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public int Status { get; set; }
            public string? PreferredLanguage { get; set; }
            public string? TimeZone { get; set; }
            public int? Tier { get; set; }
            public decimal? LifetimeValue { get; set; }
            public DateTime? LastLoginAt { get; set; }
            public string UserType { get; set; } = "Customer";
        }

    public class UserService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UserService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContextAccessor; 

        public UserService(
     IHttpClientFactory httpClientFactory,
     ILogger<UserService> logger,
     IMemoryCache cache,
     IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient("IdentityApi");
            _logger = logger;
            _cache = cache;
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<UserDetailsDto?> GetUserDetailsAsync(Guid userId)
        {
            try
            {
                // Define cache key
                var cacheKey = $"user_details_{userId}";

                // Step 1: Check cache first
                if (_cache.TryGetValue<UserDetailsDto>(cacheKey, out var cachedDetails))
                {
                    _logger.LogDebug("User details found in cache for {UserId}", userId);
                    return cachedDetails;
                }

                // Step 2: Add JWT token from cookie
                var token = _httpContextAccessor.HttpContext?.Request.Cookies["accessToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                // Step 3: Call Identity API
                _logger.LogInformation("Fetching user details from API for {UserId}", userId);
                var response = await _httpClient.GetAsync($"/api/users/{userId}/details");

                if (!response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to get user details: {StatusCode} - {Content}",
                        response.StatusCode, content);
                    return null;
                }

                // Step 4: Deserialize the response
                var json = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("API Response: {Json}", json);

                var userDetails = JsonSerializer.Deserialize<UserDetailsDto>(json, _jsonOptions);

                // Step 5: Cache the result if successful
                if (userDetails != null)
                {
                    _cache.Set(cacheKey, userDetails, TimeSpan.FromMinutes(30));
                    _logger.LogDebug("User details cached for {UserId}", userId);
                }

                return userDetails;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user details for {UserId}", userId);
                return null;
            }
        }
    }
}