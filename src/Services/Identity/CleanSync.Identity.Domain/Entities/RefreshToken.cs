using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a refresh token used to maintain a user's authenticated session without forcing frequent logins.
    /// Stores metadata for security, audit trails, and token rotation.
    /// </summary>
    public class RefreshToken
    {
        /// <summary>
        /// Primary key for the refresh token (auto-generated).
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// ID of the customer this token is associated with.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Navigation to associated customer.
        /// </summary>
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// User ID (can point to either Customer or Admin).
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Type of user (Customer or Admin). Helps identify which table the user belongs to.
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// Hashed refresh token (never store raw token).
        /// </summary>
        [Required, MaxLength(512)]
        public string TokenHash { get; set; }

        /// <summary>
        /// Expiration date/time of this token.
        /// </summary>
        [Required]
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// When the token was created.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// IP address from which the token was created.
        /// </summary>
        [MaxLength(45)]
        public string? CreatedByIp { get; set; }

        /// <summary>
        /// IP address that revoked the token.
        /// </summary>
        [MaxLength(45)]
        public string? RevokedByIp { get; set; }

        /// <summary>
        /// If revoked, the timestamp of revocation.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// If this token was replaced via rotation, this stores the hash of the new one.
        /// </summary>
        [MaxLength(512)]
        public string? ReplacedByTokenHash { get; set; }

        /// <summary>
        /// Whether the token is revoked (can't be used again).
        /// </summary>
        [Required]
        public bool IsRevoked { get; set; } = false;

        /// <summary>
        /// Device ID used to issue this token.
        /// </summary>
        [MaxLength(256)]
        public string? DeviceId { get; set; }

        /// <summary>
        /// Additional fingerprint hash to uniquely identify the device.
        /// </summary>
        [MaxLength(512)]
        public string? DeviceFingerprint { get; set; }

        /// <summary>
        /// User agent string (browser or mobile app info).
        /// </summary>
        [MaxLength(1024)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Why the token was revoked (e.g., Logout, Security, etc.).
        /// </summary>
        [MaxLength(256)]
        public string? RevokedReason { get; set; }

        /// <summary>
        /// Last time the token was used to refresh.
        /// </summary>
        public DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// Number of times the token was used to refresh.
        /// </summary>
        public int UseCount { get; set; } = 0;

        /// <summary>
        /// Used to track a chain of tokens that belong to the same session ("token family").
        /// </summary>
        public Guid? TokenFamilyId { get; set; }

        /// <summary>
        /// If token was rotated, this is the ID of the parent token.
        /// </summary>
        public Guid? ParentTokenId { get; set; }

        /// <summary>
        /// Geo-location info or region for analytics.
        /// </summary>
        [MaxLength(256)]
        public string? CreatedLocation { get; set; }

        /// <summary>
        /// Session ID if using session-based tracking.
        /// </summary>
       
        [MaxLength(100)]
        public Guid? SessionId { get; set; }

        /// <summary>
        /// Whether this token has extended lifetime (e.g., remember me).
        /// </summary>
        public bool IsExtendedLifetime { get; set; } = false;

        /// <summary>
        /// Scope/claims attached to this token.
        /// </summary>
        [MaxLength(1024)]
        public string? Scope { get; set; }

        /// <summary>
        /// Last access token’s JTI (unique identifier).
        /// </summary>
        [MaxLength(256)]
        public string? LastAccessTokenId { get; set; }

        /// <summary>
        /// App client ID if using OAuth2-style login.
        /// </summary>
        [MaxLength(128)]
        public string? ClientId { get; set; }

        // ============ Navigation Properties ============

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SessionId")]
        public virtual Session? Session { get; set; }

        public virtual ICollection<RefreshToken> ChildTokens { get; set; } = new List<RefreshToken>();

        [ForeignKey("ParentTokenId")]
        public virtual RefreshToken? ParentToken { get; set; }

        // ============ Computed Properties ============

        [NotMapped]
        public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiresAt;

        [NotMapped]
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        [NotMapped]
        public TimeSpan? RemainingLifetime => IsActive ? ExpiresAt - DateTime.UtcNow : null;

        // ============ Methods ============

        /// <summary>
        /// Revoke the token manually (e.g., logout).
        /// </summary>
        public void Revoke(string reason, string? revokedByIp = null)
        {
            if (IsRevoked) return;

            IsRevoked = true;
            RevokedAt = DateTime.UtcNow;
            RevokedReason = reason;
            RevokedByIp = revokedByIp;
        }

        /// <summary>
        /// Rotate the token (replace it with a new one and revoke current).
        /// </summary>
        public RefreshToken Rotate(string newTokenHash, string? deviceInfo = null)
        {
            var newToken = new RefreshToken
            {
                TokenHash = newTokenHash,
                UserId = UserId,
                UserType = UserType,
                DeviceId = DeviceId,
                DeviceFingerprint = DeviceFingerprint,
                UserAgent = UserAgent,
                CreatedByIp = deviceInfo,
                TokenFamilyId = TokenFamilyId ?? Id,
                ParentTokenId = Id,
                SessionId = SessionId,
                IsExtendedLifetime = IsExtendedLifetime,
                ExpiresAt = DateTime.UtcNow.AddDays(IsExtendedLifetime ? 30 : 7)
            };

            ReplacedByTokenHash = newTokenHash;
            Revoke(RevocationReasons.TokenRotation, deviceInfo);

            return newToken;
        }

        /// <summary>
        /// Called when the token is used to refresh to track usage.
        /// </summary>
        public void RecordUsage()
        {
            LastUsedAt = DateTime.UtcNow;
            UseCount++;
        }
    }

    // ============ Static Constants ============

    /// <summary>
    /// Predefined reasons for why a refresh token might be revoked.
    /// Used for audit logging and logic clarity.
    /// </summary>
    public static class RevocationReasons
    {
        public const string Logout = "Logout";
        public const string TokenRotation = "Token rotation";
        public const string SecurityThreat = "Security threat detected";
        public const string UserDeactivated = "User deactivated";
        public const string PasswordChanged = "Password changed";
        public const string AdminRevoked = "Admin revoked";
        public const string SessionTerminated = "Session terminated";
        public const string Expired = "Token expired";
        public const string ReplaceOnReuse = "Attempted reuse of rotated token";
    }
}
