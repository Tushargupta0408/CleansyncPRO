using CleanSync.Booking.Application.DTOs;

namespace CleanSync.Booking.Application.Interface
{
    public interface IBookingService
    {
        // === EXISTING METHODS (Keep these as they are) ===
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createBookingDto);
        Task<bool> ConfirmBookingAsync(Guid bookingId);
        Task<BookingResponseDto?> GetBookingByIdAsync(Guid id);
        Task<IEnumerable<BookingListDto>> GetAllBookingsAsync(int page = 1, int pageSize = 10);
        Task<IEnumerable<BookingListDto>> GetBookingsByCustomerIdAsync(Guid customerId);
        Task<BookingResponseDto?> UpdateBookingAsync(Guid id, UpdateBookingDto updateBookingDto);
        Task<bool> DeleteBookingAsync(Guid id);
        Task<bool> BookingExistsAsync(Guid id);

        // === NEW METHODS (Add these for frontend form functionality) ===

        /// <summary>
        /// Update booking payment status for payment retry mechanism
        /// </summary>
        /// <param name="bookingId">Booking ID</param>
        /// <param name="request">Payment status update details</param>
        /// <returns>Updated booking response</returns>
        Task<BookingResponseDto?> UpdatePaymentStatusAsync(Guid bookingId, PaymentStatusUpdateDto request);

        /// <summary>
        /// Get available services for frontend dropdown
        /// </summary>
        /// <returns>List of available services</returns>
        Task<IEnumerable<ServiceDto>> GetAvailableServicesAsync();

        /// <summary>
        /// Create booking with form data (simplified version)
        /// Maps frontend form data to backend entities
        /// </summary>
        /// <param name="createBookingDto">Form data from frontend</param>
        /// <returns>Created booking response</returns>
        Task<BookingResponseDto> CreateBookingWithFormDataAsync(CreateBookingDto createBookingDto);

        /// <summary>
        /// Get booking payment attempt information
        /// </summary>
        /// <param name="bookingId">Booking ID</param>
        /// <returns>Payment attempt details</returns>
        Task<object> GetBookingPaymentAttemptsAsync(Guid bookingId);

        /// <summary>
        /// Check if customer is first-time customer for discount calculation
        /// </summary>
        /// <param name="customerId">Customer ID</param>
        /// <returns>True if first-time customer</returns>
        Task<bool> IsFirstTimeCustomerAsync(Guid customerId);


        Task<BookingResponseDto?> NewUpdateBookingAsync(Guid id, NewUpdateBookingDto newUpdateBookingDto);



    }
}