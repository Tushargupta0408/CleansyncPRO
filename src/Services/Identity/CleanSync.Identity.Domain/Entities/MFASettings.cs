using System;
using CleanSync.Identity.Domain.Enums; // Importing enums like MFAMethod and UserType

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents the Multi-Factor Authentication (MFA) settings for a user (Customer or Worker).
    /// Stores MFA preferences, selected methods, and verification statuses.
    /// </summary>
    public class MFASettings
    {
        /// <summary>
        /// Unique identifier for the MFA settings (primary key).
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The worker ID these settings belong to (nullable if Customer).
        /// </summary>
        public Guid? WorkerId { get; set; }

        /// <summary>
        /// The customer ID these settings belong to (nullable if Worker).
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// Indicates whether the settings belong to a Customer or Worker.
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// Whether MFA is currently enabled for this user.
        /// </summary>
        public bool IsEnabled { get; set; } = false;

        /// <summary>
        /// The user's selected primary MFA method (e.g., TOTP, SMS).
        /// </summary>
        public MFAMethod PrimaryMethod { get; set; } = MFAMethod.None;

        /// <summary>
        /// Optional secondary/backup MFA method.
        /// </summary>
        public MFAMethod SecondaryMethod { get; set; } = MFAMethod.None;

        /// <summary>
        /// Encrypted TOTP (Time-based One-Time Password) secret for authenticator apps.
        /// </summary>
        public string TOTPSecret { get; set; }

        /// <summary>
        /// Whether the user has verified their TOTP device (e.g., Google Authenticator).
        /// </summary>
        public bool IsTOTPVerified { get; set; } = false;

        /// <summary>
        /// User's phone number for receiving SMS-based MFA codes.
        /// </summary>
        public string SMSPhoneNumber { get; set; }

        /// <summary>
        /// Whether the SMS phone number has been verified.
        /// </summary>
        public bool IsSMSVerified { get; set; } = false;

        /// <summary>
        /// User's email address used for email-based MFA.
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Whether the MFA email address has been verified.
        /// </summary>
        public bool IsEmailVerified { get; set; } = false;

        /// <summary>
        /// Optional recovery email address for account recovery.
        /// </summary>
        public string RecoveryEmail { get; set; }

        /// <summary>
        /// Date when MFA was first enabled for this user.
        /// </summary>
        public DateTime? EnabledAt { get; set; }

        /// <summary>
        /// Last time the user modified their MFA settings.
        /// </summary>
        public DateTime? LastModifiedAt { get; set; }

        /// <summary>
        /// Who last modified the settings (e.g., system or admin).
        /// </summary>
        public string LastModifiedBy { get; set; }

        /// <summary>
        /// Number of backup codes remaining.
        /// </summary>
        public int BackupCodesRemaining { get; set; } = 0;

        /// <summary>
        /// Last date backup codes were generated.
        /// </summary>
        public DateTime? BackupCodesGeneratedAt { get; set; }

        /// <summary>
        /// Whether MFA is required for sensitive operations (e.g., changing password).
        /// </summary>
        public bool RequireForSensitiveOperations { get; set; } = true;

        /// <summary>
        /// Duration in days during which trusted devices won't be prompted for MFA.
        /// </summary>
        public int TrustedDeviceGracePeriodDays { get; set; } = 30;

        /// <summary>
        /// Whether push notifications are enabled for MFA.
        /// </summary>
        public bool PushNotificationEnabled { get; set; } = false;

        /// <summary>
        /// Device token used for sending push notifications.
        /// </summary>
        public string PushDeviceToken { get; set; }

        /// <summary>
        /// Security questions for fallback or recovery (stored as JSON).
        /// </summary>
        public string SecurityQuestions { get; set; }

        /// <summary>
        /// Count of failed MFA attempts.
        /// </summary>
        public int FailedAttempts { get; set; } = 0;

        /// <summary>
        /// Last time an MFA attempt failed.
        /// </summary>
        public DateTime? LastFailedAttempt { get; set; }

        /// <summary>
        /// Lockout end time after too many failed MFA attempts.
        /// </summary>
        public DateTime? LockoutEnd { get; set; }

        /// <summary>
        /// Navigation property to the associated customer (if applicable).
        /// </summary>
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Navigation property to the associated worker (if applicable).
        /// </summary>
        public virtual Worker Worker { get; set; }
    }
}
