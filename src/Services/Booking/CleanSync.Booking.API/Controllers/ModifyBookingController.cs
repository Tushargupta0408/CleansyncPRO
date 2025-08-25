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
    public class ModifyBookingController : ControllerBase
    {

        private readonly IBookingService _bookingService;
        private readonly IPricingService _pricingService;
        private readonly ILogger<BookingController> _logger;

        public ModifyBookingController(
            IBookingService bookingService,
            IPricingService pricingService,
            ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _pricingService = pricingService;
            _logger = logger;
        }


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


        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookingResponseDto>> NewUpdateBooking(Guid id, [FromBody] NewUpdateBookingDto newUpdateBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var booking = await _bookingService.NewUpdateBookingAsync(id, newUpdateBookingDto);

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

    }
}
