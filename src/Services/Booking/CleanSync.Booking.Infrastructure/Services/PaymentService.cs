using CleanSync.Booking.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanSync.Booking.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ILogger<PaymentService> _logger;
        private readonly Random _random = new();

        public PaymentService(ILogger<PaymentService> logger)
        {
            _logger = logger;
        }

        public async Task<PaymentResult> ProcessPaymentAsync(Guid bookingId, decimal amount, string currency)
        {
            _logger.LogInformation("Processing payment for booking {BookingId}, Amount: {Amount} {Currency}",
                bookingId, amount, currency);

            // Simulate payment processing delay
            await Task.Delay(2000);

            // Mock 80% success rate
            var isSuccess = _random.Next(1, 101) <= 80;

            var result = new PaymentResult
            {
                IsSuccess = isSuccess,
                PaymentId = isSuccess ? $"PAY_{Guid.NewGuid():N}" : string.Empty,
                TransactionId = isSuccess ? $"TXN_{Guid.NewGuid():N}" : string.Empty,
                FailureReason = isSuccess ? string.Empty : "Insufficient funds",
                AmountPaid = isSuccess ? amount : 0,
                ProcessedAt = DateTime.UtcNow
            };

            _logger.LogInformation("Payment {Status} for booking {BookingId}: {PaymentId}",
                isSuccess ? "succeeded" : "failed", bookingId, result.PaymentId);

            return result;
        }

        public async Task<PaymentResult> ProcessAdvancePaymentAsync(Guid bookingId, decimal totalAmount, string currency)
        {
            var advanceAmount = totalAmount * 0.5m; // 50% advance
            return await ProcessPaymentAsync(bookingId, advanceAmount, currency);
        }

        public async Task<bool> RefundPaymentAsync(string paymentId, decimal amount, string reason)
        {
            _logger.LogInformation("Processing refund for payment {PaymentId}, Amount: {Amount}, Reason: {Reason}",
                paymentId, amount, reason);

            await Task.Delay(1000);

            // Mock 95% refund success rate
            var success = _random.Next(1, 101) <= 95;

            _logger.LogInformation("Refund {Status} for payment {PaymentId}",
                success ? "succeeded" : "failed", paymentId);

            return success;
        }
    }
}