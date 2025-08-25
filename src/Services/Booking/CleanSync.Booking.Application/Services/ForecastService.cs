using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Application.Services;

public class ForecastService
{
    public ForecastResult GetForecast(DateTime bookingTime)
    {
        return new ForecastResult { DemandLevel = "Medium" }; // dummy for now
    }
}
