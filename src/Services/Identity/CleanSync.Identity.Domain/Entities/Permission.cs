using System;
using System.Collections.Generic;
using CleanSync.Identity.Domain.Enums; // Assuming your enums are in this namespace

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a permission that can be assigned to roles.
    /// Permissions define what actions a user can perform on specific resources.
    /// </summary>
    public class Permission
    {
        public Guid Id { get; set; } 


        /// <summary>
        /// Unique code identifier for the permission (e.g., "booking.create", "user.delete").
        /// This is typically used programmatically to check access.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Human-readable name of the permission (e.g., "Create Booking").
        /// Used for display in admin panels or UI.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Description explaining what this permission allows.
        /// Helps admins understand the impact of assigning it.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The resource or domain this permission is related to (e.g., "booking", "user", "report").
        /// Helps group permissions by feature or entity.
        /// </summary>
        public string Resource { get; set; }

        /// <summary>
        /// The action this permission allows (e.g., Create, Read, Update, Delete).
        /// Uses an enum for safety and consistency across the system.
        /// </summary>
        public PermissionType Action { get; set; }

        /// <summary>
        /// The module or microservice this permission belongs to.
        /// Useful in distributed or modular systems.
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Indicates whether the permission is currently active.
        /// Disabled permissions are not enforced in access checks.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Indicates if this is a system-level permission that cannot be modified.
        /// Useful for protecting core security rules.
        /// </summary>
        public bool IsSystem { get; set; } = false;

        /// <summary>
        /// Optional JSON string for dynamic or conditional rules (e.g., "only if user is owner").
        /// Can be parsed by custom logic at runtime.
        /// </summary>
        public string Conditions { get; set; }

        /// <summary>
        /// Used to control the display order of permissions in UI lists or dropdowns.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Timestamp of when this permission was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// User who created the permission.
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Timestamp of the last update to this permission.
        /// </summary>
        public DateTime? ModifiedAt { get; set; }

        /// <summary>
        /// User who last modified the permission.
        /// </summary>
        public string ModifiedBy { get; set; }

        /// <summary>
        /// Navigation property that links this permission to all roles that have it.
        /// </summary>
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
