namespace CleanSync.Payment.Domain.Entities
{
    public class Currency
    {
        public string? Code { get; set; } // e.g., USD, EUR
        public string? Name { get; set; }
        public string? Symbol { get; set; }
    }
}
