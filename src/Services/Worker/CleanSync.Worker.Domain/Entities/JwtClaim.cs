namespace CleanSync.Worker.Domain.Entities
{
    public class JwtClaim
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }
}