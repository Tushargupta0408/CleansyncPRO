using CleanSync.Worker.Application.Services;
using CleanSync.Worker.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CleanSync.Worker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkerAssignmentController : ControllerBase
    {
        private readonly IWorkerAssignmentService _workerAssignmentService;
        private readonly ILogger<WorkerAssignmentController> _logger;

        public WorkerAssignmentController(
            IWorkerAssignmentService workerAssignmentService,
            ILogger<WorkerAssignmentController> logger)
        {
            _workerAssignmentService = workerAssignmentService;
            _logger = logger;
        }

        [HttpPost("assign-workers")]
        public async Task<ActionResult<List<AssignWorkerResponse>>> AssignWorkers()
        {
            try
            {
                // ✅ No Authorization header needed
                var results = await _workerAssignmentService.AssignWorkersToBookingsAsync();
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AssignWorkers endpoint");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("assign-worker/{bookingId}")]
        public async Task<ActionResult<AssignWorkerResponse>> AssignWorkerToBooking(string bookingId)
        {
            try
            {
                // ✅ No Authorization header needed
                var result = await _workerAssignmentService.AssignWorkerToBookingAsync(bookingId);

                if (result.Success)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error assigning worker to booking {bookingId}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("health")]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult Health()
        {
            return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
        }
    }
}
