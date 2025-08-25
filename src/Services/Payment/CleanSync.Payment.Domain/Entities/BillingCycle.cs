using System;

namespace CleanSync.Payment.Domain.Entities
{
    public class BillingCycle
    {
        public Guid? Id { get; set; }
        public Guid? SubscriptionId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsPaid { get; set; }

        public Subscription Subscription { get; set; }
    }
}
