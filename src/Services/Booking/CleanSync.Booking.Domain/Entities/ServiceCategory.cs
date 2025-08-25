using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a high-level grouping of services offered by the business.
    /// Examples: Cleaning, Plumbing, Electrical, etc.
    /// </summary>
    public class ServiceCategory
    {
        /// <summary>
        /// Unique ID of the service category.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Display name of the category.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description or notes about the category.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Whether this category is currently active and selectable.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// When the category was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
