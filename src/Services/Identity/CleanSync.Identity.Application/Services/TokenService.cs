using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Application.Services
{
    /// <summary>
    /// Responsible for generating JWT tokens for Customers and Workers.
    /// </summary>
    public class TokenService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<TokenService> _logger;

        public TokenService(IConfiguration config, ILogger<TokenService> logger)
        {
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Generates a JWT token specifically for a Customer.
        /// </summary>
        /// <param name="customer">The Customer entity</param>
        /// <returns>A signed JWT token string</returns>
        public string GenerateTokenForCustomer(Customer customer)
        {
            return GenerateTokenInternal(
                id: customer.UserId,
                email: customer.Email ?? string.Empty,
                fullName: $"{customer.FirstName} {customer.LastName}".Trim(),
                userType: UserType.Customer
            );
        }

        /// <summary>
        /// Generates a JWT token specifically for a Worker.
        /// </summary>
        /// <param name="worker">The Worker entity</param>
        /// <returns>A signed JWT token string</returns>
        public string GenerateTokenForWorker(Worker worker)
        {
            return GenerateTokenInternal(
                id: worker.UserId,
                email: worker.Email ?? string.Empty,
                fullName: $"{worker.FirstName} {worker.LastName}".Trim(),
                userType: UserType.Worker
            );
        }

        public string GenerateTokenForAdmin(User admin)
        {
            return GenerateTokenInternal(
                id: admin.Id,
                email: admin.Email ?? string.Empty,
                fullName: $"{admin.FirstName} {admin.LastName}".Trim(),
                userType: UserType.Admin
            );
        }
        /// <summary>
        /// Internal method that handles common JWT generation logic.
        /// This method is private and should not be called directly outside this service.
        /// </summary>
        private string GenerateTokenInternal(Guid id, string email, string fullName, UserType userType)
        {
            try
            {
                // Claims to include in the token
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Name, fullName),
                    new Claim(ClaimTypes.Role, userType.ToString())
                };

                // Retrieve key and issuer from configuration
                var jwtKey = _config["Jwt:Key"];
                var jwtIssuer = _config["Jwt:Issuer"];

                if (string.IsNullOrWhiteSpace(jwtKey) || string.IsNullOrWhiteSpace(jwtIssuer))
                    throw new InvalidOperationException("Missing JWT configuration: Jwt:Key or Jwt:Issuer");

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtIssuer,
                    audience: jwtIssuer,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1), // Token valid for 1 hour
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate JWT token.");
                return string.Empty;
            }
        }
      
       

    }
}
