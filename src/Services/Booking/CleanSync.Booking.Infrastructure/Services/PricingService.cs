using CleanSync.Booking.Application.DTOs;
using CleanSync.Booking.Application.Interface;
using CleanSync.Booking.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace CleanSync.Booking.Infrastructure.Services
{
    public class PricingService : IPricingService
    {
        private readonly ILogger<PricingService> _logger;

        public PricingService(ILogger<PricingService> logger)
        {
            _logger = logger;
        }

        // ===== EXISTING METHOD =====

        public PricingResultDto CalculatePrice(PricingContext context)
        {
            try
            {
                decimal basePrice = 1000m; // Default base price
                decimal loyaltyDiscount = 0m;
                decimal timePremium = 0m;

                // Loyalty discount
                if (context.LoyaltyPoints > 100)
                    loyaltyDiscount = 50m;

                // Enterprise discount (additional loyalty)
                if (context.IsEnterpriseCustomer)
                    loyaltyDiscount += 100m;

                // Time-based surge pricing (convert to premium)
                if (context.BookingTime.Hour >= 18 || context.BookingTime.DayOfWeek == DayOfWeek.Saturday)
                    timePremium = basePrice * 0.5m; // 50% evening premium

                // Calculate totals
                var platformFee = GetPlatformFee();
                var subtotal = basePrice + timePremium + platformFee - loyaltyDiscount;
                var gstAmount = CalculateGst(subtotal);
                var totalAmount = subtotal + gstAmount;

                return new PricingResultDto
                {
                    BasePrice = basePrice,
                    ServiceName = "Legacy Service",
                    ComplexityLevel = "Standard",
                    TimePremium = timePremium,
                    PlatformFee = platformFee,
                    LoyaltyDiscount = loyaltyDiscount,
                    Subtotal = subtotal,
                    GstAmount = gstAmount,
                    TotalAmount = totalAmount,
                    AdvanceAmount = totalAmount * 0.5m,
                    AppliedRuleSummary = $"Base: ₹{basePrice}, Premium: +₹{timePremium}, Loyalty: -₹{loyaltyDiscount}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in legacy CalculatePrice method");
                throw;
            }
        }
        // ===== NEW METHODS =====

        public async Task<PricingResultDto> CalculateDetailedPricingAsync(PricingRequestDto request)
        {
            try
            {
                // Validate request
                ValidatePricingRequest(request);

                _logger.LogInformation("Calculating pricing for: {ServiceCategory} - {Complexity} - {Frequency} - {TimeSlot}",
                    request.ServiceCategory, request.Complexity, request.Frequency, request.TimeSlot);

                // Get base price based on your pricing table
                var basePrice = await GetBasePriceAsync(request.ServiceCategory, request.Complexity);
                var serviceName = GetServiceName(request.ServiceCategory, request.Complexity);

                // Calculate additional charges
                var timePremium = CalculateTimePremium(request.TimeSlot);
                var platformFee = GetPlatformFee();

                // Calculate discounts
                var (frequencyDiscount, frequencyPercent) = CalculateFrequencyDiscount(request.Frequency, basePrice);
                var firstTimeDiscount = await GetFirstTimeCustomerDiscountAsync(request.CustomerId);
                var loyaltyDiscount = await CalculateLoyaltyDiscountAsync(request.CustomerId, basePrice);

                // Calculate subtotal (before GST)
                var subtotal = basePrice + timePremium + platformFee - frequencyDiscount - firstTimeDiscount - loyaltyDiscount;

                // Ensure subtotal is not negative
                if (subtotal < 0)
                    subtotal = basePrice + platformFee; // Minimum charge

                // Calculate GST
                var gstAmount = CalculateGst(subtotal);
                var totalAmount = subtotal + gstAmount;
                var advanceAmount = Math.Round(totalAmount * 0.5m, 2); // 50% advance

                var result = new PricingResultDto
                {
                    BasePrice = basePrice,
                    ServiceName = serviceName,
                    ComplexityLevel = request.Complexity,
                    TimePremium = timePremium,
                    PlatformFee = platformFee,
                    FrequencyDiscount = frequencyDiscount,
                    FrequencyDiscountPercent = frequencyPercent,
                    FirstTimeDiscount = firstTimeDiscount,
                    LoyaltyDiscount = loyaltyDiscount,
                    Subtotal = subtotal,
                    GstPercent = 18m,
                    GstAmount = gstAmount,
                    TotalAmount = totalAmount,
                    AdvanceAmount = advanceAmount,
                    AppliedRuleSummary = BuildRuleSummary(basePrice, timePremium, frequencyDiscount, firstTimeDiscount, loyaltyDiscount)
                };

                _logger.LogInformation("Pricing calculated - Base: ₹{BasePrice}, Total: ₹{TotalAmount}, Advance: ₹{AdvanceAmount}",
                    basePrice, totalAmount, advanceAmount);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating detailed pricing");
                throw;
            }
        }

        public async Task<decimal> GetBasePriceAsync(string serviceCategory, string complexity)
        {
            try
            {
                // Based on your pricing table
                var basePrice = serviceCategory.ToLower() switch
                {
                    "house" => 1199m,
                    "office" => 1999m,
                    "commercial" => 3499m,
                    "residential" => 1499m,
                    "window" => 800m, // Minimum charge
                    "carpet" => 599m,
                    "floor" => 799m,
                    "car" => 999m,
                    _ => 1199m
                };

                // Complexity multiplier
                var multiplier = complexity.ToLower() switch
                {
                    "basic" => 0.8m,
                    "moderate" => 1.0m,
                    "advanced" => 1.5m,
                    _ => 1.0m
                };

                return Math.Round(basePrice * multiplier, 2);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting base price for {ServiceCategory} - {Complexity}", serviceCategory, complexity);
                throw;
            }
        }

        public (decimal discountAmount, decimal discountPercent) CalculateFrequencyDiscount(string frequency, decimal basePrice)
        {
            try
            {
                var (discountPercent, description) = frequency.ToLower() switch
                {
                    "weekly" => (15m, "Weekly Service Discount"),
                    "monthly" => (10m, "Monthly Service Discount"),
                    "onetime" => (0m, "No Frequency Discount"),
                    _ => (0m, "No Frequency Discount")
                };

                var discountAmount = Math.Round(basePrice * (discountPercent / 100m), 2);

                _logger.LogDebug("Frequency discount calculated: {Frequency} - {Percent}% = ₹{Amount}",
                    frequency, discountPercent, discountAmount);

                return (discountAmount, discountPercent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating frequency discount");
                return (0m, 0m);
            }
        }

        public decimal CalculateTimePremium(string timeSlot)
        {
            try
            {
                // Premium for evening slots based on your form
                var premium = timeSlot.ToLower() switch
                {
                    "5pm" => 100m,
                    "7pm" => 100m,
                    _ => 0m
                };

                if (premium > 0)
                {
                    _logger.LogDebug("Time premium applied: {TimeSlot} - ₹{Premium}", timeSlot, premium);
                }

                return premium;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating time premium for {TimeSlot}", timeSlot);
                return 0m;
            }
        }

        public async Task<decimal> CalculateLoyaltyDiscountAsync(Guid? customerId, decimal basePrice)
        {
            try
            {
                // TODO: Implement actual loyalty logic when loyalty system is ready
                // For now, return 0 as loyalty discounts will be implemented in future chunks

                if (!customerId.HasValue)
                    return 0m;

                // Future implementation:
                // - Check customer's booking history
                // - Calculate loyalty points
                // - Apply discount based on loyalty tier

                return 0m;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating loyalty discount for customer: {CustomerId}", customerId);
                return 0m;
            }
        }

        public async Task<decimal> GetFirstTimeCustomerDiscountAsync(Guid? customerId)
        {
            try
            {
                // Fixed first-time discount from your form
                var discount = 150m;

                // TODO: In future, check if customer is actually first-time
                // For now, apply discount if no customerId provided (guest booking)

                if (!customerId.HasValue)
                {
                    _logger.LogDebug("First-time customer discount applied: ₹{Discount}", discount);
                    return discount;
                }

                // If customerId provided, you might want to check booking history
                return discount; // For now, always apply
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting first-time customer discount");
                return 0m;
            }
        }

        public decimal CalculateGst(decimal subtotal, decimal gstPercent = 18m)
        {
            try
            {
                var gstAmount = Math.Round(subtotal * (gstPercent / 100m), 2);

                _logger.LogDebug("GST calculated: {Percent}% on ₹{Subtotal} = ₹{GstAmount}",
                    gstPercent, subtotal, gstAmount);

                return gstAmount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating GST");
                return 0m;
            }
        }

        public decimal GetPlatformFee()
        {
            // Fixed platform fee from your form
            return 50m;
        }

        public bool ValidatePricingRequest(PricingRequestDto request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.ServiceCategory))
                errors.Add("Service category is required");

            if (string.IsNullOrWhiteSpace(request.Complexity))
                errors.Add("Service complexity is required");

            if (string.IsNullOrWhiteSpace(request.Frequency))
                errors.Add("Service frequency is required");

            if (string.IsNullOrWhiteSpace(request.TimeSlot))
                errors.Add("Time slot is required");

            // Validate allowed values
            var validCategories = new[] { "house", "office", "commercial", "residential", "window", "carpet", "floor", "car" };
            if (!validCategories.Contains(request.ServiceCategory.ToLower()))
                errors.Add($"Invalid service category. Allowed: {string.Join(", ", validCategories)}");

            var validComplexities = new[] { "basic", "moderate", "advanced" };
            if (!validComplexities.Contains(request.Complexity.ToLower()))
                errors.Add($"Invalid complexity. Allowed: {string.Join(", ", validComplexities)}");

            var validFrequencies = new[] { "onetime", "weekly", "monthly" };
            if (!validFrequencies.Contains(request.Frequency.ToLower()))
                errors.Add($"Invalid frequency. Allowed: {string.Join(", ", validFrequencies)}");

            if (errors.Any())
            {
                var errorMessage = string.Join("; ", errors);
                _logger.LogWarning("Pricing request validation failed: {Errors}", errorMessage);
                throw new ArgumentException(errorMessage);
            }

            return true;
        }

        // ===== PRIVATE HELPER METHODS =====

        private string GetServiceName(string category, string complexity)
        {
            var baseName = category.ToLower() switch
            {
                "house" => "House Cleaning",
                "office" => "Office Cleaning",
                "commercial" => "Commercial Cleaning",
                "residential" => "Residential Cleaning",
                "window" => "Window Cleaning",
                "carpet" => "Carpet Cleaning",
                "floor" => "Floor Cleaning",
                "car" => "Car Interior Cleaning",
                _ => "House Cleaning"
            };

            var complexityPrefix = complexity.ToLower() switch
            {
                "basic" => "Basic",
                "moderate" => "Standard",
                "advanced" => "Premium",
                _ => "Standard"
            };

            return $"{complexityPrefix} {baseName}";
        }

        private string BuildRuleSummary(decimal basePrice, decimal timePremium, decimal frequencyDiscount,
            decimal firstTimeDiscount, decimal loyaltyDiscount)
        {
            var parts = new List<string>();

            parts.Add($"Base: ₹{basePrice}");

            if (timePremium > 0)
                parts.Add($"Evening Premium: +₹{timePremium}");

            if (frequencyDiscount > 0)
                parts.Add($"Frequency Discount: -₹{frequencyDiscount}");

            if (firstTimeDiscount > 0)
                parts.Add($"First-time Discount: -₹{firstTimeDiscount}");

            if (loyaltyDiscount > 0)
                parts.Add($"Loyalty Discount: -₹{loyaltyDiscount}");

            return string.Join(", ", parts);
        }
    }
}