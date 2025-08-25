/*
 * File: AuditLog.cs
 * Project: CleanSync.Identity.Domain
 * Layer: Domain Layer (Entity)
 * Author: [Your Name or Team Name]
 * 
 * Description:
 * ------------
 * The AuditLog entity is responsible for recording all significant user and system actions 
 * within the CleanSync platform. This includes tracking activities like logins, data changes,
 * role updates, failed access attempts, and other security-related events.
 * 
 * Purpose:
 * --------
 * - Maintain a complete and tamper-proof history of operations for compliance and security.
 * - Help administrators monitor user behavior and investigate incidents.
 * - Provide an auditable trail to meet regulatory or internal review requirements.
 * - Store metadata and contextual information like IP address, user agent, session, location, etc.
 * - Distinguish between different user types (Admin, Worker, Customer) performing the action.
 * 
 * Typical Use Cases:
 * ------------------
 * - Logging login attempts (successful or failed)
 * - Recording sensitive data changes (like email or password updates)
 * - Tracking user permission or role changes
 * - Storing system-initiated events for background jobs or service automation
 * 
 * Notes:
 * ------
 * - This entity supports JSON-serialized OldValues/NewValues for detailed change logs.
 * - Use CreateSuccess or CreateFailure static methods to simplify instantiation.
 */


using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// AuditLog entity for tracking all security and data changes in the system
    /// Provides comprehensive audit trail for compliance and security monitoring
    /// </summary>
    public class AuditLog
    {
        /// <summary>
        /// Unique identifier for the audit log entry
        /// </summary>
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// User ID who performed the action
        /// Can be Customer, Worker, or Admin ID
        /// Null for system-initiated actions
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Type of user: "Customer", "Worker", "Admin", "System"
        /// Helps identify which user table to reference
        /// </summary>
        [Required]
        [StringLength(50)]
        public string UserType { get; set; }

        /// <summary>
        /// Name of the action performed
        /// E.g., "Login", "PasswordChange", "DataUpdate", "PermissionGrant"
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Action { get; set; }

        /// <summary>
        /// Category of the action for grouping
        /// E.g., "Authentication", "Authorization", "DataModification", "Security"
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        /// <summary>
        /// Entity type that was affected
        /// E.g., "User", "Booking", "Payment", "Role"
        /// </summary>
        [StringLength(100)]
        public string? EntityType { get; set; }

        /// <summary>
        /// ID of the entity that was affected
        /// Stored as string to handle different ID types
        /// </summary>
        [StringLength(128)]
        public string? EntityId { get; set; }

        /// <summary>
        /// Previous values before the change (JSON serialized)
        /// Null for creation or non-update actions
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? OldValues { get; set; }

        /// <summary>
        /// New values after the change (JSON serialized)
        /// Null for deletion or non-update actions
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? NewValues { get; set; }

        /// <summary>
        /// IP address from where the action was performed
        /// IPv4 or IPv6 format
        /// </summary>
        [StringLength(45)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// User agent string of the client
        /// Contains browser and OS information
        /// </summary>
        [StringLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Geolocation information if available
        /// Format: "City, Country" or coordinates
        /// </summary>
        [StringLength(256)]
        public string? Location { get; set; }

        /// <summary>
        /// Session ID associated with this action
        /// Links to active session if applicable
        /// </summary>
        public Guid? SessionId { get; set; }

        /// <summary>
        /// Indicates if the action was successful
        /// False for failed attempts (e.g., failed login)
        /// </summary>
        public bool IsSuccess { get; set; } = true;

        /// <summary>
        /// Error message if the action failed
        /// Contains sanitized error information
        /// </summary>
        [StringLength(1000)]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Risk score associated with this action
        /// 0-100, where higher means more risky
        /// </summary>
        public int RiskScore { get; set; } = 0;

        /// <summary>
        /// Additional metadata in JSON format
        /// For storing action-specific details
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? Metadata { get; set; }

        /// <summary>
        /// Timestamp when the action occurred
        /// Always stored in UTC
        /// </summary>
        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Correlation ID for tracking related actions
        /// Useful for tracking a sequence of operations
        /// </summary>
        public Guid? CorrelationId { get; set; }

        /// <summary>
        /// Duration of the operation in milliseconds
        /// Useful for performance monitoring
        /// </summary>
        public int? DurationMs { get; set; }

        /// <summary>
        /// Application version when the action was performed
        /// Helps in debugging version-specific issues
        /// </summary>
        [StringLength(20)]
        public string? AppVersion { get; set; }

        /// <summary>
        /// Server/Instance that processed the request
        /// Useful in distributed systems
        /// </summary>
        [StringLength(100)]
        public string? ServerName { get; set; }

        #region Methods

        /// <summary>
        /// Creates a success audit log entry
        /// </summary>
        public static AuditLog CreateSuccess(Guid? userId, string userType, string action, string category, object metadata = null)
        {
            return new AuditLog
            {
                UserId = userId,
                UserType = userType,
                Action = action,
                Category = category,
                IsSuccess = true,
                Metadata = metadata != null ? System.Text.Json.JsonSerializer.Serialize(metadata) : null
            };
        }

        /// <summary>
        /// Creates a failure audit log entry
        /// </summary>
        public static AuditLog CreateFailure(Guid? userId, string action, string category, string error, object metadata = null)
        {
            return new AuditLog
            {
                UserId = userId,
                Action = action,
                Category = category,
                IsSuccess = false,
                ErrorMessage = error,
                Metadata = metadata != null ? System.Text.Json.JsonSerializer.Serialize(metadata) : null
            };
        }

        #endregion
    }
}