
using System;
using CleanSync.Identity.Domain.Enums;
using CleanSync.Identity.Domain.Entities; // Assuming Customer and Worker are defined in this namespace
namespace CleanSync.Identity.Domain.Entities

{
    /// <summary>
    /// Represents a historical record of user passwords to enforce password history policies
    /// </summary>
    public class PasswordHistory 
        //: BaseEntity
    {

        public Guid Id { get; set; }  // or int, string, etc.

        /// <summary>
        /// The user ID this password history belongs to
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// The hashed password (stored for comparison, not for authentication)
        /// </summary>
        public string PasswordHash { get; set; }

        /// <summary>
        /// When this password was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When this password expired (was changed)
        /// </summary>
        public DateTime? ExpiredAt { get; set; }

        /// <summary>
        /// Reason for password change
        /// </summary>
        public PasswordChangeReason ChangeReason { get; set; }

        /// <summary>
        /// IP address from which the password was changed
        /// </summary>
        public string ChangedFromIP { get; set; }

        /// <summary>
        /// User agent of the device that changed the password
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// Navigation property to the user
        /// </summary>
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Navigation property to the worker
        /// </summary>
        public virtual Worker Worker { get; set; }
    }


}