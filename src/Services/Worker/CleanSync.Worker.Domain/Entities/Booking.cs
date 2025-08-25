namespace CleanSync.Worker.Domain.Entities
{
    public class Booking
    {
        public string Id { get; set; }
        public string? WorkerId { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CustomerName { get; set; }
        public string? ServiceType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string? Location { get; set; }
    }
}