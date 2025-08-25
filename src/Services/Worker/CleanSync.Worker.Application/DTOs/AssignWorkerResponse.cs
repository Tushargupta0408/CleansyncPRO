

namespace CleanSync.Worker.Application.DTOs
{
    public class AssignWorkerResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string BookingId { get; set; }
        public string? WorkerId { get; set; }
    }
}
