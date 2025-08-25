using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a conflict between two bookings—such as overlapping schedules or overbooked resources.
    /// </summary>
    public class BookingConflict
    {
        /// <summary>
        /// Unique ID of the conflict record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// ID of the first conflicting booking.
        /// </summary>
        public Guid BookingIdA { get; set; }

        /// <summary>
        /// ID of the second conflicting booking.
        /// </summary>
        public Guid BookingIdB { get; set; }

        /// <summary>
        /// Description of the reason for the conflict (e.g., "Same worker", "Overlapping timeslot").
        /// </summary>
        public string ConflictReason { get; set; } = string.Empty;

        /// <summary>
        /// When the conflict was detected by the system.
        /// </summary>
        public DateTime DetectedAt { get; set; }

        /// <summary>
        /// Whether this conflict has been resolved.
        /// </summary>
        public bool IsResolved { get; set; }

        /// <summary>
        /// Identifier of the admin or system that resolved the conflict.
        /// </summary>
        public string? ResolvedBy { get; set; }

        /// <summary>
        /// Optional notes about how the conflict was resolved.
        /// </summary>
        public string? ResolutionNotes { get; set; }
    }
}
