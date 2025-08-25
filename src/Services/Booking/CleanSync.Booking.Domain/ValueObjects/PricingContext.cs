using System;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.ValueObjects
{
    /// <summary>
    /// Represents the context passed to dynamic pricing rules for evaluating the final booking price.
    /// </summary>
    public sealed class PricingContext
    {
        public Guid ServiceId { get; init; }
        public Guid CustomerId { get; init; }
        public DateTime BookingTime { get; init; }
        public Address Location { get; init; }
        public Money BasePrice { get; init; }
        public ForecastResult? DemandForecast { get; init; }
        public SurgeLevel SurgeLevel { get; init; }
        public bool IsLoyalCustomer { get; init; }
        public bool IsEnterpriseClient { get; init; }
        public Guid? SpecialEventId { get; init; }
        public TimeSlot TimeSlot { get; init; }

        public PricingContext(
            Guid serviceId,
            Guid customerId,
            DateTime bookingTime,
            Address location,
            Money basePrice,
            TimeSlot timeSlot,
            ForecastResult? demandForecast = null,
            SurgeLevel surgeLevel = SurgeLevel.None,
            bool isLoyalCustomer = false,
            bool isEnterpriseClient = false,
            Guid? specialEventId = null)
        {
            ServiceId = serviceId;
            CustomerId = customerId;
            BookingTime = bookingTime;
            Location = location;
            BasePrice = basePrice;
            TimeSlot = timeSlot;
            DemandForecast = demandForecast;
            SurgeLevel = surgeLevel;
            IsLoyalCustomer = isLoyalCustomer;
            IsEnterpriseClient = isEnterpriseClient;
            SpecialEventId = specialEventId;
        }
    }
}
