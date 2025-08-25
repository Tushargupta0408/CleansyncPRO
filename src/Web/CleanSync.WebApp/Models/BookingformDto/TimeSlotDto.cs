namespace CleanSync.WebApp.Models.BookingformDto
{
    public class TimeSlotDto
    {
        public string Value { get; set; } = string.Empty;
        public string DisplayTime { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public bool IsPremium { get; set; } = false;
        public decimal PremiumAmount { get; set; } = 0;
        public string Status { get; set; } = "Available";
    }
}