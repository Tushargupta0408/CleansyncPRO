using System;
using System.Collections.Generic;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a service provider (cleaner) in the system
    /// </summary>
    public class Worker
    {
        /// <summary>
        /// Primary key
        /// </summary>
        public Guid Id { get; set; }

        public Guid UserId { get; set; }  // or int, string, etc.

        public User User { get; set; } = default!;

        // Basic Info
        public string Email { get; set; } = default!;

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;

        // Remove PasswordHash as it's handled by User entity
        // public string PasswordHash { get; set; }

        // Contact Info
        public string PhoneNumber { get; set; } = default!;
        public bool IsPhoneNumberVerified { get; set; } = false;
        public bool IsEmailVerified { get; set; } = false;

        // Identity & Verification
        public WorkerStatus Status { get; set; } = WorkerStatus.PendingApproval;
        public string? ProfilePictureUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? GovernmentId { get; set; }

        // Address
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? StateProvince { get; set; }
        public string? PostalCode { get; set; }
        public string    Country { get; set; }

        // Emergency Contact
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string?    EmergencyContactRelationship { get; set; }

        // Service Info
        public decimal HourlyRate { get; set; }
        public decimal CommissionRate { get; set; } = 20.0m;
        public int ServiceRadiusKm { get; set; } = 10;
        public int YearsOfExperience { get; set; }
        public string? Bio { get; set; }
        public string?    Specializations { get; set; }
        public string? Languages { get; set; }
        public string PreferredLanguage { get; set; } = "en";
        public string TimeZone { get; set; } = "UTC";

        // Compliance
        public bool IsBackgroundCheckCompleted { get; set; } = false;
        public DateTime? BackgroundCheckDate { get; set; }
        public DateTime? BackgroundCheckExpiryDate { get; set; }
        public string? BackgroundCheckProvider { get; set; }
        public string? BackgroundCheckReference { get; set; }

        // Insurance
        public bool IsInsured { get; set; } = false;
        public string? InsurancePolicyNumber { get; set; }
        public string? InsuranceProvider { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
        public decimal? InsuranceCoverageAmount { get; set; }

        // Licensing & Certifications
        public string? BusinessLicenseNumber { get; set; }
        public DateTime? BusinessLicenseExpiry { get; set; }
        public string? Certifications { get; set; }
        public string Skills { get; set; }

        // Performance
        public decimal Rating { get; set; } = 0;
        public int TotalRatings { get; set; } = 0;
        public int CompletedJobs { get; set; } = 0;
        public int CancelledJobs { get; set; } = 0;
        public int NoShowCount { get; set; } = 0;
        public decimal OnTimePercentage { get; set; } = 100;
        public decimal CustomerSatisfactionScore { get; set; } = 0;

        // Availability
        public bool IsAvailable { get; set; } = true;
        public string? AvailabilitySchedule { get; set; }

        // Financial
        public string? BankAccountNumber { get; set; }
        public string? IFSCCode{ get; set; }
        public string?    BankName { get; set; }
        public string?    TaxIdNumber { get; set; }
        public bool IsVATRegistered { get; set; } = false;
        public string? VATNumber { get; set; }

        // Security
        public DateTime? LockoutEnd { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;
        public bool IsLocked { get; set; } = false;
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationTokenExpiry { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
        public DateTime? LastPasswordChangeDate { get; set; }
        public bool RequirePasswordChange { get; set; } = false;

        // Engagement
        public bool HasAcceptedTerms { get; set; } = false;
        public DateTime? TermsAcceptedAt { get; set; }
        public DateTime? ServiceAgreementAcceptedAt { get; set; }
        public string? Preferences { get; set; }
        public string?    NotificationPreferences { get; set; }

        // Lifecycle
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }

        // Login Info
        public DateTime? LastLoginAt { get; set; }
        public string? LastLoginIP { get; set; }

        // Referral
        public string? ReferralCode { get; set; }
        public string? ReferredBy { get; set; }

        // Tier & Earnings
        public WorkerTier Tier { get; set; } = WorkerTier.Junior;
        public decimal TotalEarnings { get; set; } = 0;

        // Equipment & Transport
        public string? OwnedEquipment { get; set; }
        public bool HasOwnTransportation { get; set; } = false;
        public string? VehicleInfo { get; set; }
        public string? DriversLicenseNumber { get; set; }
        public DateTime? DriversLicenseExpiry { get; set; }

        // Navigation Properties
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual MFASettings? MFASettings { get; set; }
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
        public virtual ICollection<TrustedDevice> TrustedDevices { get; set; } = new List<TrustedDevice>();
        public virtual ICollection<BackupCode> BackupCodes { get; set; } = new List<BackupCode>();
        public virtual ICollection<PasswordHistory> PasswordHistories { get; set; } = new List<PasswordHistory>();
    }
}
