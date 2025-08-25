// CleanSync.Payment.Application/DTO/CreateSessionDto.cs
using CleanSync.Payment.API.Models;

namespace CleanSync.Payment.Application.DTO
{
    public class CreateSessionDto
    {
        // Payment details
        public decimal Amount { get; set; }
        public string? CouponCode { get; set; }

        // User details
        public string? Phone { get; set; }
        public string? BillingAddress { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // Booking details
        public string? BookingId { get; set; }
        public string? ServiceName { get; set; }
        public string? ServiceCategory { get; set; }
        public string? Complexity { get; set; }
        public string? Frequency { get; set; }
        public string? TimeSlot { get; set; }
        public DateTime? BookingDateTime { get; set; }
        public decimal? TotalAmount { get; set; }

        // Legacy fields (optional)
        public string? Email { get; set; }
        public string? PlanId { get; set; }
        public PlanType PlanType { get; set; }
    }
}