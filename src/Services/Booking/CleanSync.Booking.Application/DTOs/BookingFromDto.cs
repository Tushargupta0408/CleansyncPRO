using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class BookingFormDto
    {
        // Step 1: Service Selection
        [Required(ErrorMessage = "Service category is required")]
        public string ServiceCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Frequency is required")]
        public string Frequency { get; set; } = "onetime";

        // Step 2: Service Complexity
        [Required(ErrorMessage = "Service complexity is required")]
        public string Complexity { get; set; } = "moderate";

        // Step 3: Location
        [Required(ErrorMessage = "Address is required")]
        public string SelectedAddressId { get; set; } = string.Empty;
        public string AddressText { get; set; } = string.Empty;

        // Step 4: Schedule
        [Required(ErrorMessage = "Service date is required")]
        [DataType(DataType.Date)]
        public DateTime ServiceDate { get; set; }

        [Required(ErrorMessage = "Time slot is required")]
        public string TimeSlot { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        // Pricing calculations
        public decimal BasePrice { get; set; }
        public decimal PlatformFee { get; set; } = 50;
        public decimal TimePremium { get; set; }
        public decimal FrequencyDiscount { get; set; }
        public decimal FirstTimeDiscount { get; set; } = 150;
        public decimal GST { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdvanceAmount { get; set; }

        // Backend integration fields
        public Guid CustomerId { get; set; }
        public Guid ServiceId { get; set; }
        public Guid ScheduleId { get; set; }
    }

    public class BookingResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? BookingId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdvanceAmount { get; set; }
    }
}