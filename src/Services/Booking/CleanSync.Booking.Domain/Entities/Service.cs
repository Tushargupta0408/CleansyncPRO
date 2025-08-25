using System;
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a type of service offered for booking, including pricing and duration.
    /// </summary>
    public class Service
    {
        /// <summary>
        /// Primary key for the Service entity.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Name of the service (e.g., "Standard Cleaning").
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Description or details of the service.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// The base price before any dynamic or surge pricing.
        /// </summary>
        public Money BasePrice { get; set; }

        /// <summary>
        /// Estimated time required to complete the service.
        /// </summary>
        public TimeSpan EstimatedDuration { get; set; }

        /// <summary>
        /// Reference to the category this service belongs to.
        /// </summary>
        public Guid CategoryId { get; set; }
   

        /// <summary>
        /// Optional reference to accessibility needs (if any).
        /// </summary>
        public Guid? AccessibilityRequirementId { get; set; }

        /// <summary>
        /// Timestamp when the service was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the service was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
