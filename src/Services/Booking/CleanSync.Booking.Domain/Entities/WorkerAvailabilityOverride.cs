using System;
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Overrides a worker's default availability for a specific time period.
    /// Used for cases like time-off, overtime, or emergency shifts.
    /// </summary>
    public class WorkerAvailabilityOverride
    {
        /// <summary>
        /// Primary key for the override entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The ID of the worker whose availability is overridden.
        /// </summary>
        public Guid WorkerId { get; set; }

        /// <summary>
        /// Time range this override applies to.
        /// </summary>
        //public TimeSlot TimeSlot { get; set; }

        /// <summary>
        /// Whether the worker is available during this override period.
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Optional explanation or label for the override.
        /// </summary>
        public string? Reason { get; set; }

        /// <summary>
        /// Timestamp of creation.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp of last update.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
