using CleanSync.Worker.Domain.Entities;

namespace CleanSync.Worker.Domain.Interfaces
{
    public interface IBookingService
    {
        Task<List<Booking>> GetUnassignedBookingsAsync();
        Task<bool> UpdateBookingAsync(string bookingId, string workerId, int status);
    }
}