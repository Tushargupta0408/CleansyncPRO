using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents an accessibility requirement attached to a specific booking.
    /// Ensures customers with special needs are served appropriately.
    /// </summary>
    public class AccessibilityRequirement
    {
        /// <summary>
        /// Unique identifier for the accessibility record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Associated booking that has this requirement.
        /// </summary>
        public Guid BookingId { get; set; }

        /// <summary>
        /// Type or label of the accessibility need (e.g., "Wheelchair", "Interpreter").
        /// </summary>
        public string RequirementType { get; set; } = string.Empty;

        /// <summary>
        /// Optional additional notes or details about the requirement.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// If true, the requirement is considered critical and must be fulfilled.
        /// </summary>
        public bool IsCritical { get; set; } = false;

        /// <summary>
        /// When the requirement was submitted.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
