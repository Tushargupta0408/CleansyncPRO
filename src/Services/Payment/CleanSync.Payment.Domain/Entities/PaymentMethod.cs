using System;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class PaymentMethod
    {
        public Guid? Id { get; set; }
        public Guid? PaymentCustomerId { get; set; }
        public PaymentMethodType MethodType { get; set; }
        public string? Token { get; set; } // Stripe PaymentMethod ID: pm_xxxxx
        public bool? IsDefault { get; set; }

        public PaymentCustomer PaymentCustomer { get; set; }
    }
}
