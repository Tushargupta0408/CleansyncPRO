using System;

namespace CleanSync.Payment.Domain.Entities
{
    public class AuditPaymentLog
    {
        public Guid? Id { get; set; }
        public string? Action { get; set; }
        public Guid? EntityId { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime? Timestamp { get; set; }
        public string? Details { get; set; }
    }
}
