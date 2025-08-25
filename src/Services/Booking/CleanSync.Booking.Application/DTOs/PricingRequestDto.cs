using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class PricingRequestDto
    {

      
        [Required]
        public string ServiceCategory { get; set; } = string.Empty; // "house", "office", etc.

        [Required]
        public string Complexity { get; set; } = string.Empty; // "basic", "moderate", "advanced"

        [Required]
        public string Frequency { get; set; } = string.Empty; // "onetime", "weekly", "monthly"

        [Required]
        public string TimeSlot { get; set; } = string.Empty; // "9am", "11am", "5pm", etc.

        public Guid? CustomerId { get; set; } // For loyalty discounts
        public bool IsFirstTimeCustomer { get; set; } = true;
    }
}