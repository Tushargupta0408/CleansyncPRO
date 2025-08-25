using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public string ServiceCategory { get; set; } = string.Empty; // "house", "office", etc.

        [Required]
        public string Complexity { get; set; } = string.Empty; // "basic", "moderate", "advanced"

        [Required]
        public string Frequency { get; set; } = string.Empty; // "onetime", "weekly", "monthly"

        [Required]
        public DateTime BookingDateTime { get; set; }

        [Required]
        public string TimeSlot { get; set; } = string.Empty; // "9am", "5pm", etc.

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }
        public string? AddressId { get; set; }

        // Payment tracking
        public int PaymentAttempts { get; set; } = 0;
        public bool IsFirstTimeCustomer { get; set; } = true;

        public string? SelectedDate { get; set; }
        public string? SelectedTimeSlot { get; set; }
    }
}