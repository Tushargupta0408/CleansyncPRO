using System;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class Refund
    {
        public Guid? Id { get; set; }
        public Guid? TransactionId { get; set; }
        public decimal? Amount { get; set; }
        public CurrencyCode CurrencyCode { get; set; }
        public DateTime? RefundDate { get; set; }
        public RefundReason Reason { get; set; }
        public string? StripeRefundId { get; set; } // re_xxxxx

        public Transaction Transaction { get; set; }
    }
}
