using System;
using System.Collections.Generic;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class Subscription
    {
        public Guid? Id { get; set; }
        public Guid? PaymentCustomerId { get; set; }
        public SubscriptionStatus Status { get; set; }
        public BillingInterval BillingInterval { get; set; }
        public decimal? Amount { get; set; }
        public CurrencyCode CurrencyCode { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? StripeSubscriptionId { get; set; } // sub_xxxxx
        public string? StripeCustomerId { get; set; } // Added StripeCustomerId

        public string? PlanId { get; set; }
        public string? ServiceName { get; set; }
        public string? UserId { get; set; }

        public PaymentCustomer PaymentCustomer { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<BillingCycle> BillingCycles { get; set; }

        // Constructor to initialize collections to avoid null references
        public Subscription()
        {
            Transactions = new List<Transaction>();
            BillingCycles = new List<BillingCycle>();
        }
    }
}
