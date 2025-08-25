using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSync.Identity.Infrastructure.Data;


namespace CleanSync.Identity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RoleController : ControllerBase
    {

        private readonly IdentityDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public RoleController(IdentityDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }


        [HttpGet("all-workers")]
        public async Task<IActionResult> GetAllWorkers()
        {
            try
            {
                _logger.LogInformation("Fetching all workers");

                var workers = await _context.Workers
                    .Select(w => new
                    {

                        w.UserId,
                        w.FirstName,
                        w.LastName,
                        w.Email,
                        w.PhoneNumber,


                    })
                    .ToListAsync();

                if (!workers.Any())
                {
                    _logger.LogWarning("No workers found in Workers table");
                    return NotFound(new { error = "No workers found" });
                }

                _logger.LogInformation("Successfully fetched {Count} workers", workers.Count);
                return Ok(workers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all workers");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }


    }
}
