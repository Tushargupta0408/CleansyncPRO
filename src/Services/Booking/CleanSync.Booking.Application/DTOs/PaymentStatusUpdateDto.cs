using System.ComponentModel.DataAnnotations;

namespace CleanSync.Booking.Application.DTOs
{
    public class PaymentStatusUpdateDto
    {
        [Required]
        public string PaymentStatus { get; set; } = string.Empty; // "Success", "Failed", "Pending"

        public string? PaymentId { get; set; }
        public string? TransactionId { get; set; }
        public string? FailureReason { get; set; }
        public int AttemptNumber { get; set; } = 1;
        public decimal PaidAmount { get; set; }
    }
}