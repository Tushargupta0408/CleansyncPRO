using System;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents the many-to-many relationship between Roles and Permissions.
    /// This allows assigning specific permissions to a role with metadata such as who assigned it, constraints, etc.
    /// </summary>
    public class RolePermission
    {
        /// <summary>
        /// Foreign key: ID of the Role.
        /// </summary>
        public Guid RoleId { get; set; }

        /// <summary>
        /// Foreign key: ID of the Permission.
        /// </summary>
        public Guid PermissionId { get; set; }

        /// <summary>
        /// When this permission was assigned to the role.
        /// </summary>
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Who assigned this permission (could be admin username, ID, or system).
        /// </summary>
        public string AssignedBy { get; set; }

        /// <summary>
        /// Optional expiration date for this permission assignment.
        /// Useful for temporary access (e.g., audit or support roles).
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Whether the permission assignment is currently active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Optional JSON field for dynamic constraints (e.g., limited to certain resources).
        /// </summary>
        public string? Constraints { get; set; }

        /// <summary>
        /// Optional notes or comments explaining why this permission was granted.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Navigation property: The associated Role.
        /// </summary>
        public virtual Role Role { get; set; }

        /// <summary>
        /// Navigation property: The associated Permission.
        /// </summary>
        public virtual Permission Permission { get; set; }
    }
}
