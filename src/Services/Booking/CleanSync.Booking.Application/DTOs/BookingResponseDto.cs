using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Application.DTOs
{
    public class BookingResponseDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Guid? WorkerId { get; set; }
        public Guid ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public Guid ScheduleId { get; set; }
        public BookingStatus Status { get; set; }
        public decimal TotalPriceAmount { get; set; }
        public string TotalPriceCurrency { get; set; } = string.Empty;
        public DateTime BookingTime { get; set; }
        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }
        public TimeSpan? BufferBefore { get; set; }
        public TimeSpan? BufferAfter { get; set; }
        public bool IsLoyaltyApplied { get; set; }
        public Guid? EnterpriseContractId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}