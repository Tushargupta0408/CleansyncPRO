using System.ComponentModel.DataAnnotations;

namespace CleanSync.WebApp.Models.BookingformDto
{
    public class BookingFormDto
    {
        [Required(ErrorMessage = "Customer ID is required")]
        public Guid CustomerId { get; set; }

        [Required(ErrorMessage = "Service category is required")]
        public string ServiceCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Service complexity is required")]
        public string Complexity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Service frequency is required")]
        public string Frequency { get; set; } = string.Empty;

        [Required(ErrorMessage = "Booking date and time is required")]
        public DateTime BookingDateTime { get; set; }

        [Required(ErrorMessage = "Time slot is required")]
        public string TimeSlot { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Total amount must be greater than 0")]
        public decimal TotalAmount { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string Notes { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string AddressId { get; set; } = string.Empty;

        public int PaymentAttempts { get; set; } = 0;

        public bool IsFirstTimeCustomer { get; set; } = true;

        // Additional properties for frontend
        public string SelectedAddress { get; set; } = string.Empty;
        public DateTime ServiceDate { get; set; }
        public PricingResultDto? PricingBreakdown { get; set; }
        public List<TimeSlotDto> AvailableTimeSlots { get; set; } = new();
        public List<ServiceOptionDto> ServiceOptions { get; set; } = new();
    }



   
}