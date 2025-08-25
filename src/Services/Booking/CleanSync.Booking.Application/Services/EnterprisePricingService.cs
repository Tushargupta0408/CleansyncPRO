using CleanSync.Booking.Application.DTOs;

namespace CleanSync.Booking.Application.Services;

public class EnterprisePricingService
{
    public PricingResultDto? GetEnterprisePrice(Guid customerId, Guid serviceId)
    {
        // Return null to simulate no override for now
        return null;
    }
}
