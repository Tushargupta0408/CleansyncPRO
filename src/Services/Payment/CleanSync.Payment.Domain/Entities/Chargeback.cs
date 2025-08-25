using System;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class Chargeback
    {
        public Guid? Id { get; set; }
        public Guid? TransactionId { get; set; }
        public ChargebackReason Reason { get; set; }
        public DateTime? InitiatedDate { get; set; }
        public string? StripeDisputeId { get; set; } // dp_xxxxx

        public Transaction Transaction { get; set; }
    }
}
