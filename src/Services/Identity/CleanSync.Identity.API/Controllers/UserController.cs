// CleanSync.Identity.API/Controllers/UsersController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSync.Identity.Infrastructure.Data;

namespace CleanSync.Identity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IdentityDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IdentityDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("{userId}/details")]
        public async Task<IActionResult> GetUserDetails(Guid userId)
        {
            try
            {
                _logger.LogInformation("Fetching user details for userId: {UserId}", userId);

                // Check in Customers table
                var customer = await _context.Customers
                    .Where(c => c.UserId == userId)
                    .Select(c => new
                    {
                        c.Id,
                        c.UserId,
                        c.FirstName,
                        c.LastName,
                        c.Email,
                        c.PhoneNumber,
                        c.ProfilePictureUrl,
                        c.AddressLine1,
                        c.AddressLine2,
                        c.City,
                        c.StateProvince,
                        c.PostalCode,
                        c.Country,
                        c.DateOfBirth,
                        c.Status,
                        c.PreferredLanguage,
                        c.TimeZone,
                        c.Tier,
                        c.LifetimeValue,
                        c.LastLoginAt,
                        UserType = "Customer"
                    })
                    .FirstOrDefaultAsync();

                if (customer != null)
                {
                    _logger.LogInformation("Found customer details for userId: {UserId}", userId);
                    return Ok(customer);
                }

                // Check in Workers table
                var worker = await _context.Workers
                    .Where(w => w.UserId == userId)
                    .Select(w => new
                    {
                        w.Id,
                        w.UserId,
                        w.FirstName,
                        w.LastName,
                        w.Email,
                        w.PhoneNumber,
                        w.ProfilePictureUrl,
                        w.AddressLine1,
                        w.AddressLine2,
                        w.City,
                        w.StateProvince,
                        w.PostalCode,
                        w.Country,
                        w.DateOfBirth,
                        w.Status,
                        w.PreferredLanguage,
                        w.TimeZone,
                        // Add worker-specific fields if needed
                        // Add worker-specific fields if needed
                        w.Skills,
                        w.Rating,
                        w.CompletedJobs,
                        UserType = "Worker"
                    })
                    .FirstOrDefaultAsync();

                if (worker != null)
                {
                    _logger.LogInformation("Found worker details for userId: {UserId}", userId);
                    return Ok(worker);
                }

                _logger.LogWarning("User details not found for userId: {UserId}", userId);
                return NotFound(new { error = "User details not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user details for {UserId}", userId);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        /// <summary>
        /// Alternative endpoint to get user details by email
        /// </summary>
        [HttpGet("by-email/{email}")]
        public async Task<IActionResult> GetUserDetailsByEmail(string email)
        {
            try
            {
                _logger.LogInformation("Fetching user details for email: {Email}", email);

                // Check in Customers table
                var customer = await _context.Customers
                    .Where(c => c.Email == email)
                    .Select(c => new
                    {
                        c.Id,
                        c.UserId,
                        c.FirstName,
                        c.LastName,
                        c.Email,
                        c.PhoneNumber,
                        c.ProfilePictureUrl,
                        c.AddressLine1,
                        c.AddressLine2,
                        c.City,
                        c.StateProvince,
                        c.PostalCode,
                        c.Country,
                        c.DateOfBirth,
                        c.Status,
                        c.PreferredLanguage,
                        c.TimeZone,
                        c.Tier,
                        c.LifetimeValue,
                        c.LastLoginAt,
                        UserType = "Customer"
                    })
                    .FirstOrDefaultAsync();

                if (customer != null)
                {
                    _logger.LogInformation("Found customer details for email: {Email}", email);
                    return Ok(customer);
                }

                // Check in Workers table
                var worker = await _context.Workers
                    .Where(w => w.Email == email)
                    .Select(w => new
                    {
                        w.Id,
                        w.UserId,
                        w.FirstName,
                        w.LastName,
                        w.Email,
                        w.PhoneNumber,
                        w.ProfilePictureUrl,
                        w.AddressLine1,
                        w.AddressLine2,
                        w.City,
                        w.StateProvince,
                        w.PostalCode,
                        w.Country,
                        w.DateOfBirth,
                        w.Status,
                        w.PreferredLanguage,
                        w.TimeZone,
                        UserType = "Worker"
                    })
                    .FirstOrDefaultAsync();

                if (worker != null)
                {
                    _logger.LogInformation("Found worker details for email: {Email}", email);
                    return Ok(worker);
                }

                _logger.LogWarning("User details not found for email: {Email}", email);
                return NotFound(new { error = "User details not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user details for email {Email}", email);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }





    }
}