using System;
using CleanSync.Payment.Domain.Enums;

namespace CleanSync.Payment.Domain.Entities
{
    public class Invoice
    {
        public Guid? Id { get; set; }
        public Guid? SubscriptionId { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public CurrencyCode CurrencyCode { get; set; }
        public string? PdfUrl { get; set; }
        public string? StripeInvoiceId { get; set; } // in_xxxxx

        public Subscription Subscription { get; set; }
    }
}
