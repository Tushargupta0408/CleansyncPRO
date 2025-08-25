namespace CleanSync.WebApp.Models.BookingformDto
{
    public class ServiceOptionDto
    {
        public string Value { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
