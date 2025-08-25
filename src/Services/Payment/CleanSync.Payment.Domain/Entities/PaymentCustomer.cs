using System;

namespace CleanSync.Payment.Domain.Entities
{
    public class PaymentCustomer
    {
        public Guid? Id { get; set; } // Internal system ID
        public Guid? UserId { get; set; } // FK to your main User/Customer entity
        public string? StripeCustomerId { get; set; } // e.g., cus_xxxxx
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? BillingName { get; set; }
        public string? BillingAddressLine1 { get; set; }
        public string? BillingAddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
