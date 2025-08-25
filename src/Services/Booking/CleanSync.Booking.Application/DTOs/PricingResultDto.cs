namespace CleanSync.Booking.Application.DTOs
{
    /// <summary>
    /// Detailed pricing breakdown matching your frontend form
    /// </summary>
    public class PricingResultDto
    {
        // Base pricing
    

        public decimal BasePrice { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string ComplexityLevel { get; set; } = string.Empty;

        // Additional charges
        public decimal TimePremium { get; set; }
        public decimal PlatformFee { get; set; } = 50m;

        // Discounts
        public decimal FrequencyDiscount { get; set; }
        public decimal FrequencyDiscountPercent { get; set; }
        public decimal FirstTimeDiscount { get; set; } = 150m;
        public decimal LoyaltyDiscount { get; set; }

        // Calculations
        public decimal Subtotal { get; set; }
        public decimal GstPercent { get; set; } = 18m;
        public decimal GstAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdvanceAmount { get; set; } // 50% of total

        // Metadata
        public string AppliedRuleSummary { get; set; } = string.Empty;
        public bool HasTimePremium => TimePremium > 0;
        public bool HasFrequencyDiscount => FrequencyDiscount > 0;
    }
}