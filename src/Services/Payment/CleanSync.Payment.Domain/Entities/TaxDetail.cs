using System;

namespace CleanSync.Payment.Domain.Entities
{
    public class TaxDetail
    {
        public Guid? Id { get; set; }
        public Guid? InvoiceId { get; set; }
        public string? TaxName { get; set; }
        public decimal? TaxRate { get; set; }
        public decimal? TaxAmount { get; set; }

        public Invoice Invoice { get; set; }
    }
}
