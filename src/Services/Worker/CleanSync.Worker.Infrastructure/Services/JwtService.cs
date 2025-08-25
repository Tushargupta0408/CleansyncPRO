using CleanSync.Worker.Domain.Entities;
using CleanSync.Worker.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CleanSync.Worker.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly ILogger<JwtService> _logger;

        public JwtService(ILogger<JwtService> logger)
        {
            _logger = logger;
        }

        public async Task<JwtClaim?> GetClaimsFromTokenAsync(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var cleanToken = token.Replace("Bearer ", "");

                var jwtToken = handler.ReadJwtToken(cleanToken);

                var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "email" || c.Type == ClaimTypes.Email)?.Value;
                var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value;
                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(emailClaim) || string.IsNullOrEmpty(roleClaim))
                {
                    return null;
                }

                return new JwtClaim
                {
                    Email = emailClaim,
                    Role = roleClaim,
                    UserId = userIdClaim ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing JWT token");
                return null;
            }
        }

        public async Task<List<string>> GetWorkerEmailsFromTokenAsync(string token)
        {
            try
            {
                var claims = await GetClaimsFromTokenAsync(token);

                if (claims != null && claims.Role.Equals("worker", StringComparison.OrdinalIgnoreCase))
                {
                    return new List<string> { claims.Email };
                }

                // If token contains multiple users (admin scenario), extract all worker emails
                var handler = new JwtSecurityTokenHandler();
                var cleanToken = token.Replace("Bearer ", "");
                var jwtToken = handler.ReadJwtToken(cleanToken);

                var workerEmails = jwtToken.Claims
                    .Where(c => c.Type == "worker_emails")
                    .Select(c => c.Value)
                    .ToList();

                return workerEmails;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting worker emails from JWT token");
                return new List<string>();
            }
        }
    }
}