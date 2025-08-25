using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Application.Interface; // For IPricingService
using CleanSync.Booking.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanSync.Booking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IPricingService _pricingService;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            IBookingService bookingService,
            IPricingService pricingService,
            ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _pricingService = pricingService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new booking
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            try
            {

                var authenticatedUserId = GetAuthenticatedUserId();

                if (authenticatedUserId == Guid.Empty)
                {
                    return Unauthorized(new { error = "Customer authentication required" });
                }

                createBookingDto.CustomerId = authenticatedUserId;

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var booking = await _bookingService.CreateBookingAsync(createBookingDto);
                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid request: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while creating the booking." });
            }
        }

        /// <summary>
        /// Calculate real-time pricing for booking form (NEW - CRITICAL FOR FRONTEND)
        /// </summary>
        
        [HttpPost("calculate-price")]
        [ProducesResponseType(typeof(PricingResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PricingResultDto>> CalculatePrice([FromBody] PricingRequestDto request)
        {
            try
            {

                var authenticatedUserId = GetAuthenticatedUserId();
                request.CustomerId = authenticatedUserId != Guid.Empty ? authenticatedUserId : null;
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var pricing = await _pricingService.CalculateDetailedPricingAsync(request);
                return Ok(pricing);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid pricing request: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating pricing");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while calculating pricing." });
            }
        }



        private Guid GetAuthenticatedUserId()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? User.FindFirst("sub")?.Value
                               ?? User.FindFirst("userId")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                return Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting user ID from token");
                return Guid.Empty;
            }
        }

        /// <summary>
        /// Get a booking by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> GetBooking(Guid id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);

                if (booking == null)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving the booking." });
            }
        }

        /// <summary>
        /// Get all bookings with pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BookingListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<BookingListDto>>> GetAllBookings([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10; // Limit max page size

                var bookings = await _bookingService.GetAllBookingsAsync(page, pageSize);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving bookings");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving bookings." });
            }
        }

        /// <summary>
        /// Get bookings by customer ID
        /// </summary>
        [HttpGet("customer/{customerId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<BookingListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<BookingListDto>>> GetBookingsByCustomer(Guid customerId)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByCustomerIdAsync(customerId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving bookings for customer: {CustomerId}", customerId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving customer bookings." });
            }
        }

        /// <summary>
        /// Update a booking
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> UpdateBooking(Guid id, [FromBody] UpdateBookingDto updateBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var booking = await _bookingService.UpdateBookingAsync(id, updateBookingDto);

                if (booking == null)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while updating the booking." });
            }
        }

        /// <summary>
        /// Update booking payment status for retry mechanism (NEW - CRITICAL FOR PAYMENT FLOW)
        /// </summary>
        [HttpPut("{id:guid}/payment-status")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> UpdatePaymentStatus(Guid id, [FromBody] PaymentStatusUpdateDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var booking = await _bookingService.UpdatePaymentStatusAsync(id, request);

                if (booking == null)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                return Ok(booking);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid payment status update: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payment status for booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while updating payment status." });
            }
        }

        /// <summary>
        /// Delete a booking
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteBooking(Guid id)
        {
            try
            {
                var success = await _bookingService.DeleteBookingAsync(id);

                if (!success)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while deleting the booking." });
            }
        }

        /// <summary>
        /// Check if a booking exists
        /// </summary>
        [HttpHead("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BookingExists(Guid id)
        {
            try
            {
                var exists = await _bookingService.BookingExistsAsync(id);
                return exists ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking booking existence: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Get available services for frontend dropdown (NEW - FOR FRONTEND FORM)
        /// </summary>
        [HttpGet("services")]
        [ProducesResponseType(typeof(IEnumerable<ServiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ServiceDto>>> GetAvailableServices()
        {
            try
            {
                var services = await _bookingService.GetAvailableServicesAsync();
                return Ok(services);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available services");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving services." });
            }
        }

        /// <summary>
        /// Get booking payment attempts for retry tracking (NEW - FOR PAYMENT RETRY LOGIC)
        /// </summary>
        [HttpGet("{id:guid}/payment-attempts")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<object>> GetBookingPaymentAttempts(Guid id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);

                if (booking == null)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                // Return payment attempt information
                return Ok(new
                {
                    bookingId = id,
                    status = booking.Status,
                    // paymentAttempts = booking.PaymentAttempts, // Add this field to BookingResponseDto if needed
                    canRetry = booking.Status == Domain.Enums.BookingStatus.Pending,
                    maxAttempts = 4 // Your requirement: 3-4 retries
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment attempts for booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "An error occurred while retrieving payment attempts." });
            }
        }

        /// <summary>
        /// Cancel booking after failed payment attempts (NEW - FOR PAYMENT RETRY LOGIC)
        /// </summary>
        [HttpPut("{id:guid}/cancel")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> CancelBooking(Guid id, [FromBody] CancelBookingDto request)
        {
            try
            {
                var updateDto = new UpdateBookingDto
                {
                    Status = Domain.Enums.BookingStatus.Cancelled
                };

                var booking = await _bookingService.UpdateBookingAsync(id, updateDto);

                if (booking == null)
                    return NotFound(new { error = $"Booking with ID {id} not found." });

                _logger.LogInformation("Booking cancelled due to payment failure: {BookingId}, Reason: {Reason}",
                    id, request.Reason ?? "Payment retry limit exceeded");
                
                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling booking: {BookingId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message, stackTrace = ex.StackTrace });
            }
        }
    }
}