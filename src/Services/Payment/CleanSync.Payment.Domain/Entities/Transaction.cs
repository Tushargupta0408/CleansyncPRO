using System;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class Transaction
    {
        public Guid? Id { get; set; }
        public Guid? SubscriptionId { get; set; }
        public decimal? Amount { get; set; }
        public CurrencyCode CurrencyCode { get; set; }
        public DateTime? TransactionDate { get; set; }
        public TransactionStatus Status { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? GatewayReference { get; set; } // Stripe PaymentIntent/Charge ID
        public string? Notes { get; set; }

        public Subscription Subscription { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
