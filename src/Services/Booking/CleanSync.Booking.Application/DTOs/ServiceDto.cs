namespace CleanSync.Booking.Application.DTOs
{
    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string Category { get; set; } = string.Empty; // "house", "office", etc.
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public string Currency { get; set; } = "INR";
        public TimeSpan EstimatedDuration { get; set; }
        public bool IsActive { get; set; }
    }
}