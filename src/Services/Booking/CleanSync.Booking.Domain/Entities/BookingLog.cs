using System;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents an audit log entry for actions performed on a booking.
    /// Helps with tracking changes, user/system interactions, and SLA enforcement.
    /// </summary>
    public class BookingLog
    {
        /// <summary>
        /// Unique ID of the log entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The ID of the booking this log is associated with.
        /// </summary>
        public Guid BookingId { get; set; }

        /// <summary>
        /// The action that was taken (e.g., Created, Rescheduled, Canceled).
        /// </summary>
        public BookingAction Action { get; set; }

        /// <summary>
        /// The user or system identifier that performed the action.
        /// </summary>
        public string PerformedBy { get; set; } = string.Empty;

        /// <summary>
        /// Optional detailed message or context for the action.
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// The timestamp when this action occurred.
        /// </summary>
        public DateTime Timestamp { get; set; }
    }
}
