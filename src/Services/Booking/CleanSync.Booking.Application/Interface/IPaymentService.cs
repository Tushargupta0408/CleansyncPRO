using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanSync.Booking.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPaymentAsync(Guid bookingId, decimal amount, string currency);
        Task<PaymentResult> ProcessAdvancePaymentAsync(Guid bookingId, decimal totalAmount, string currency);
        Task<bool> RefundPaymentAsync(string paymentId, decimal amount, string reason);
    }

    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string PaymentId { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public string FailureReason { get; set; } = string.Empty;
        public decimal AmountPaid { get; set; }
        public DateTime ProcessedAt { get; set; }
    }
}
