namespace CleanSync.WebApp.Models.BookingformDto
{
    // This matches your backend PricingResultDto exactly
    public class PricingResultDto
    {

      
        public decimal BasePrice { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string ComplexityLevel { get; set; } = string.Empty;

        public decimal TimePremium { get; set; }
        public decimal PlatformFee { get; set; } = 50m;

        public decimal FrequencyDiscount { get; set; }
        public decimal FrequencyDiscountPercent { get; set; }
        public decimal FirstTimeDiscount { get; set; } = 150m;
        public decimal LoyaltyDiscount { get; set; }

        public decimal Subtotal { get; set; }
        public decimal GstPercent { get; set; } = 18m;
        public decimal GstAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdvanceAmount { get; set; }

        public string AppliedRuleSummary { get; set; } = string.Empty;
        public bool HasTimePremium => TimePremium > 0;
        public bool HasFrequencyDiscount => FrequencyDiscount > 0;
    }
}