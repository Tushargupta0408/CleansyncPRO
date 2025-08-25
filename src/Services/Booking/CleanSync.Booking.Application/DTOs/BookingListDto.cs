using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Application.DTOs
{
    public class BookingListDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid WorkerId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public BookingStatus Status { get; set; }
        public decimal TotalPriceAmount { get; set; }
        public string TotalPriceCurrency { get; set; } = string.Empty;
        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}