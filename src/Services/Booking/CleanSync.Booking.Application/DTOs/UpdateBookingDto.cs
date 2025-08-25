using CleanSync.Booking.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class UpdateBookingDto
    {
        public Guid? WorkerId { get; set; }
        public BookingStatus? Status { get; set; }
        public DateTime? ScheduledStartTime { get; set; }
        public DateTime? ScheduledEndTime { get; set; }
        public TimeSpan? BufferBefore { get; set; }
        public TimeSpan? BufferAfter { get; set; }
        public bool? IsLoyaltyApplied { get; set; }
        public Guid? EnterpriseContractId { get; set; }
    }
}