namespace CleanSync.WebApp.Models.BookingformDto
{
    public class BookingwithPaymentResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? BookingId { get; set; }
        public BookingResponseDto? BookingDetails { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
