using System;
using System.Collections.Generic;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a device that has been marked as trusted by a user
    /// </summary>
    public class TrustedDevice
    {
        public Guid Id { get; set; } 

        /// <summary>
        /// The user ID who trusts this device
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Unique device identifier (fingerprint)
        /// </summary>
        public string DeviceFingerprint { get; set; }

        /// <summary>
        /// User-friendly device name
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// Device type (Mobile, Desktop, Tablet, etc.)
        /// </summary>
        public DeviceType DeviceType { get; set; }

        /// <summary>
        /// Browser used on the device
        /// </summary>
        public string Browser { get; set; }

        /// <summary>
        /// Browser version
        /// </summary>
        public string BrowserVersion { get; set; }

        /// <summary>
        /// Operating system
        /// </summary>
        public string OperatingSystem { get; set; }

        /// <summary>
        /// OS version
        /// </summary>
        public string OSVersion { get; set; }

        /// <summary>
        /// Device manufacturer
        /// </summary>
        public string Manufacturer { get; set; }

        /// <summary>
        /// Device model
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// When the device was first trusted
        /// </summary>
        public DateTime TrustedAt { get; set; }

        /// <summary>
        /// When the device trust expires
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Last time this device was used
        /// </summary>
        public DateTime LastUsedAt { get; set; }

        /// <summary>
        /// IP address when the device was trusted
        /// </summary>
        public string TrustedFromIP { get; set; }

        /// <summary>
        /// Current IP address of the device
        /// </summary>
        public string CurrentIP { get; set; }

        /// <summary>
        /// Location when device was trusted (JSON)
        /// </summary>
        public string TrustedLocation { get; set; }

        /// <summary>
        /// Current location (JSON)
        /// </summary>
        public string CurrentLocation { get; set; }

        /// <summary>
        /// Whether this device is currently trusted
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Reason for revoking trust
        /// </summary>
        public TrustRevocationReason? RevocationReason { get; set; }

        /// <summary>
        /// When the trust was revoked
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Who revoked the trust
        /// </summary>
        public string RevokedBy { get; set; }

        /// <summary>
        /// Number of successful logins from this device
        /// </summary>
        public int SuccessfulLogins { get; set; } = 0;

        /// <summary>
        /// Number of failed login attempts
        /// </summary>
        public int FailedLoginAttempts { get; set; } = 0;

        /// <summary>
        /// Last failed login attempt
        /// </summary>
        public DateTime? LastFailedLoginAt { get; set; }

        /// <summary>
        /// Push notification token for this device
        /// </summary>
        public string PushNotificationToken { get; set; }

        /// <summary>
        /// Whether push notifications are enabled
        /// </summary>
        public bool PushNotificationsEnabled { get; set; } = false;

        /// <summary>
        /// Device security score (0-100)
        /// </summary>
        public int SecurityScore { get; set; } = 100;

        /// <summary>
        /// Whether biometric authentication is available
        /// </summary>
        public bool BiometricCapable { get; set; } = false;

        /// <summary>
        /// Whether biometric is enabled for this device
        /// </summary>
        public bool BiometricEnabled { get; set; } = false;

        /// <summary>
        /// Additional device metadata (JSON)
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// Device flags
        /// </summary>
        public DeviceFlags Flags { get; set; } = DeviceFlags.None;

        /// <summary>
        /// Navigation property to the customer
        /// </summary>
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Navigation property to the worker
        /// </summary>
        public virtual Worker Worker { get; set; }

        /// <summary>
        /// Navigation property to sessions from this device
        /// </summary>
        public ICollection<Session> Sessions { get; set; }
    }
}
