using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Application.Interface
{
    /// <summary>
    /// Interface for calculating service pricing based on various inputs such as customer status,
    /// forecasted demand, loyalty discounts, and enterprise overrides.
    /// </summary>
    public interface IPricingService
    {
        // === EXISTING METHOD (Keep this) ===
        /// <summary>
        /// Calculates the final service price using dynamic inputs like surge pricing, loyalty, and enterprise rules.
        /// </summary>
        /// <param name="context">The pricing context including service ID, customer ID, time, and customer type.</param>
        /// <returns>A detailed pricing result with base price, surge, discounts, and final price.</returns>
        PricingResultDto CalculatePrice(PricingContext context);

        // === NEW METHODS (Add these for frontend form functionality) ===

        /// <summary>
        /// Calculate detailed pricing for frontend form with real-time updates
        /// Maps form selections to actual pricing rules
        /// </summary>
        /// <param name="request">Pricing request from frontend form</param>
        /// <returns>Detailed pricing breakdown for display</returns>
        Task<PricingResultDto> CalculateDetailedPricingAsync(PricingRequestDto request);

        /// <summary>
        /// Get base price for service category and complexity
        /// </summary>
        /// <param name="serviceCategory">Service category (house, office, etc.)</param>
        /// <param name="complexity">Service complexity (basic, moderate, advanced)</param>
        /// <returns>Base price before discounts and premiums</returns>
        Task<decimal> GetBasePriceAsync(string serviceCategory, string complexity);

        /// <summary>
        /// Calculate frequency discount based on service frequency
        /// </summary>
        /// <param name="frequency">Service frequency (onetime, weekly, monthly)</param>
        /// <param name="basePrice">Base price to calculate discount on</param>
        /// <returns>Discount amount and percentage</returns>
        (decimal discountAmount, decimal discountPercent) CalculateFrequencyDiscount(string frequency, decimal basePrice);

        /// <summary>
        /// Calculate time premium for specific time slots
        /// </summary>
        /// <param name="timeSlot">Time slot (9am, 5pm, etc.)</param>
        /// <returns>Premium amount for the time slot</returns>
        decimal CalculateTimePremium(string timeSlot);

        /// <summary>
        /// Calculate loyalty discount for returning customers
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <param name="basePrice">Base price to calculate discount on</param>
        /// <returns>Loyalty discount amount</returns>
        Task<decimal> CalculateLoyaltyDiscountAsync(Guid? customerId, decimal basePrice);

        /// <summary>
        /// Get first-time customer discount
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>First-time customer discount amount</returns>
        Task<decimal> GetFirstTimeCustomerDiscountAsync(Guid? customerId);

        /// <summary>
        /// Calculate GST amount based on subtotal
        /// </summary>
        /// <param name="subtotal">Subtotal amount</param>
        /// <param name="gstPercent">GST percentage (default 18%)</param>
        /// <returns>GST amount</returns>
        decimal CalculateGst(decimal subtotal, decimal gstPercent = 18m);

        /// <summary>
        /// Get platform fee (fixed amount)
        /// </summary>
        /// <returns>Platform fee amount</returns>
        decimal GetPlatformFee();

        /// <summary>
        /// Validate pricing request data
        /// </summary>
        /// <param name="request">Pricing request to validate</param>
        /// <returns>True if valid, throws exception if invalid</returns>
        bool ValidatePricingRequest(PricingRequestDto request);
    }
}