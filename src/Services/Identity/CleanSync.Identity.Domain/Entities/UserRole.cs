using System;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents the assignment of a role to a user (Customer or Worker).
    /// This allows dynamic, flexible, and scoped role management.
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// The ID of the user to whom the role is assigned.
        /// </summary>
        public Guid UserId { get; set; }  // ✅ Match User.Id (Guid)
        public virtual User User { get; set; }

        /// <summary>
        /// The ID of the assigned role.
        /// </summary>
        public Guid RoleId { get; set; }  // ✅ Match Role.Id (Guid)
        public virtual Role Role { get; set; }

        /// <summary>
        /// Specifies the type of user (Customer or Worker).
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// ID of the linked customer (optional).
        /// </summary>
        public Guid? CustomerId { get; set; }  // ✅ FK to Customer
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// ID of the linked worker (optional).
        /// </summary>
        public Guid? WorkerId { get; set; }  // ✅ FK to Worker
        public virtual Worker Worker { get; set; }

        /// <summary>
        /// Date and time when the role was assigned.
        /// </summary>
        public DateTime AssignedAt { get; set; }

        /// <summary>
        /// ID or name of the user or system that assigned the role.
        /// </summary>
        public string? AssignedBy { get; set; }

        /// <summary>
        /// Optional expiration date/time for the role assignment.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Whether this role assignment is currently active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Description of why the role was assigned.
        /// </summary>
        public string? AssignmentReason { get; set; }

        /// <summary>
        /// Additional notes or context for this role assignment.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Logical or geographical scope for the role (e.g., department, region).
        /// </summary>
        public string? Scope { get; set; }

        /// <summary>
        /// Used to resolve conflicts when a user has multiple roles.
        /// Higher priority value takes precedence.
        /// </summary>
        public int Priority { get; set; } = 0;

        /// <summary>
        /// Indicates if this is a default role assigned upon user registration.
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Additional JSON-based conditions or rules for this role assignment.
        /// </summary>
        public string? Conditions { get; set; }

        /// <summary>
        /// Timestamp of when the role was revoked.
        /// </summary>
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// ID or name of the person/system that revoked the role.
        /// </summary>
        public string? RevokedBy { get; set; }

        /// <summary>
        /// Explanation for why this role was revoked.
        /// </summary>
        public string? RevocationReason { get; set; }
    }
}
