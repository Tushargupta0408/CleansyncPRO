using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents an administrative user in the CleanSync platform.
    /// Admins can manage users, monitor the system, and access secure platform settings.
    /// Super admins have elevated privileges such as creating other admins and managing roles.
    /// </summary>
    public class Admin
    {
        #region Core Identity

        /// <summary>
        /// Unique identifier for the admin (Primary Key).
        /// </summary>
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Admin’s full name (used for display and communication).
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Unique email address used for login and notifications.
        /// </summary>
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Unique username (can be used as an alternative to email for login).
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Secure hash of the admin’s password.
        /// Always store hashed passwords, never plain text.
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        #endregion

        #region Status & Tracking

        /// <summary>
        /// Indicates if this admin has super-admin privileges.
        /// Super admins can create other admins and change platform-wide settings.
        /// </summary>
        public bool IsSuperAdmin { get; set; } = false;

        /// <summary>
        /// Whether the admin account is currently active (used for login control).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Timestamp of account creation (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp of the last update to this account (optional).
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        #endregion

        #region Authentication Security

        /// <summary>
        /// Tracks failed login attempts for lockout policies.
        /// </summary>
        public int FailedLoginAttempts { get; set; } = 0;

        /// <summary>
        /// Whether the admin account is temporarily locked (due to security policies).
        /// </summary>
        public bool IsLocked { get; set; } = false;

        /// <summary>
        /// Last successful login time (used for audit/security).
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Optional employee ID (used for internal mapping to HR or org systems).
        /// </summary>
        [StringLength(50)]
        public string? EmployeeId { get; set; }

        #endregion

        #region Multi-Factor Authentication

        /// <summary>
        /// Indicates whether the admin has enabled two-factor authentication.
        /// </summary>
        public bool IsTwoFactorEnabled { get; set; } = false;

        /// <summary>
        /// Type of MFA used: "TOTP", "SMS", "Email", etc.
        /// </summary>
        [StringLength(50)]
        public string? TwoFactorMethod { get; set; }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// Logs of all actions taken by this admin (used for auditing).
        /// </summary>
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new HashSet<AuditLog>();

        /// <summary>
        /// All active sessions for this admin account (used for session tracking).
        /// </summary>
        public virtual ICollection<Session> Sessions { get; set; } = new HashSet<Session>();

        /// <summary>
        /// Roles assigned to this admin via many-to-many UserRole relationship.
        /// </summary>
        public virtual ICollection<UserRole> UserRoles { get; set; } = new HashSet<UserRole>();

        #endregion
    }
}
