using System;
using System.Collections.Generic;
using CleanSync.Identity.Domain.Enums; // Required to use AccountStatus and CustomerTier enums

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a registered customer in the CleanSync system.
    /// This entity contains authentication, verification, profile, and relationship info specific to customers.
    /// </summary>
    public class Customer
    {
        // ============================
        // Identity & Credentials
        // ============================

        public Guid Id { get; set; }  // or int, string, etc.
        public Guid UserId { get; set; }  // or int, string, etc.

        public User User { get; set; } = default!;


        /// <summary>
        /// Unique email address for login and communication.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Normalized email for case-insensitive searches.
        /// </summary>
        public string? NormalizedEmail { get; set; }

      

        // ============================
        // Personal Profile Info
        // ============================

        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        /// <summary>
        /// Contact number (can be verified).
        /// </summary>
        public string? PhoneNumber { get; set; }

        public bool IsPhoneNumberVerified { get; set; } = false;
        public bool IsEmailVerified { get; set; } = false;

        /// <summary>
        /// Status of the account: Active, Suspended, etc.
        /// </summary>
        public AccountStatus Status { get; set; } = AccountStatus.Active;

        public string? ProfilePictureUrl { get; set; }
        public string? PreferredLanguage { get; set; } = "en";
        public string? TimeZone { get; set; } = "UTC";
        public DateTime? DateOfBirth { get; set; }

        // ============================
        // Address Info
        // ============================

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? StateProvince { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        // ============================
        // Security & Access Control
        // ============================

        public DateTime? LockoutEnd { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;
        public bool IsLocked { get; set; } = false;

        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationTokenExpiry { get; set; }

        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }

        public DateTime? LastPasswordChangeDate { get; set; }
        public bool RequirePasswordChange { get; set; } = false;

        public string? Preferences { get; set; }

        // ============================
        // Agreements & Audit Info
        // ============================

        public DateTime? TermsAcceptedAt { get; set; }
        public DateTime? PrivacyPolicyAcceptedAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string? LastLoginIP { get; set; }

        // ============================
        // Marketing & Loyalty
        // ============================

        public string? ReferralCode { get; set; }
        public string? ReferredBy { get; set; }

        /// <summary>
        /// Customer loyalty level (e.g., Silver, Gold, VIP).
        /// </summary>
        public CustomerTier Tier { get; set; } = CustomerTier.Basic;

        public decimal LifetimeValue { get; set; } = 0;

        // ============================
        // Navigation Properties (Relationships)
        // ============================

        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual MFASettings? MFASettings { get; set; }
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
        public virtual ICollection<TrustedDevice> TrustedDevices { get; set; } = new List<TrustedDevice>();
        public virtual ICollection<BackupCode> BackupCodes { get; set; } = new List<BackupCode>();
        public virtual ICollection<PasswordHistory> PasswordHistories { get; set; } = new List<PasswordHistory>();
    }

  


}
