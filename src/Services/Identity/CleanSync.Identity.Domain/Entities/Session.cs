using CleanSync.Identity.Domain.Entities;

public class Session
{
    public Guid Id { get; set; } // 🔑 Primary key

    public Guid? CustomerId { get; set; }
    public Guid? WorkerId { get; set; }
    public Guid? AdminId { get; set; }
    public Guid? TrustedDeviceId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime LastActivityAt { get; set; }
    public string IpAddress { get; set; }
    public string UserAgent { get; set; }

    public virtual Customer Customer { get; set; }
    public virtual Worker Worker { get; set; }
    public virtual Admin Admin { get; set; }
    public virtual TrustedDevice TrustedDevice { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; }
    public Guid? RefreshTokenId { get; set; }
    public RefreshToken RefreshToken { get; set; }

}
