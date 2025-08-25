namespace CleanSync.Booking.Application.DTOs
{
    public class CancelBookingDto
    {
        public string? Reason { get; set; }
        public string? CancelledBy { get; set; } = "System";
    }
}