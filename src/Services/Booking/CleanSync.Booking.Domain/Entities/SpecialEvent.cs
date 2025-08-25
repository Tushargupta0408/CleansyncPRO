using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a special event or date range that modifies booking behavior.
    /// </summary>
    public class SpecialEvent
    {
        /// <summary>
        /// Unique identifier for the event.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Title or name of the special event (e.g., "New Year's Eve").
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Optional description or notes about the event.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Start date/time of the event.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// End date/time of the event.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Whether this event affects booking availability (e.g., blackouts).
        /// </summary>
        public bool AffectsBookingAvailability { get; set; }

        /// <summary>
        /// Whether pricing rules are overridden during this event.
        /// </summary>
        public bool AffectsPricing { get; set; }

        /// <summary>
        /// Allows flexible cancellations during the event period.
        /// </summary>
        public bool AllowFlexibleCancellation { get; set; }

        /// <summary>
        /// Indicates if this event repeats every year (e.g., Christmas).
        /// </summary>
        public bool IsRecurring { get; set; }

        /// <summary>
        /// When the event was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Optional update timestamp.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
