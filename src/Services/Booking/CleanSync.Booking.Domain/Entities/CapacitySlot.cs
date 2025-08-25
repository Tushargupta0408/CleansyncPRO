using System;
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a time slot with available capacity for a specific service.
    /// Helps prevent overbooking and enables surge/overflow logic.
    /// </summary>
    public class CapacitySlot
    {
        /// <summary>
        /// Unique identifier for the capacity slot.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The time window for this capacity.
        /// </summary>
        public TimeSlot TimeSlot { get; set; } = default!;

        /// <summary>
        /// ID of the service this slot applies to.
        /// </summary>
        public Guid ServiceId { get; set; }

        /// <summary>
        /// Maximum number of bookings allowed in this slot.
        /// </summary>
        public int MaxCapacity { get; set; }

        /// <summary>
        /// Number of current confirmed bookings.
        /// </summary>
        public int CurrentBookings { get; set; }

        /// <summary>
        /// Whether overflow is allowed beyond max capacity.
        /// </summary>
        public bool OverflowAllowed { get; set; } = false;

        /// <summary>
        /// When this slot record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The start of the time slot.
        /// </summary>
        public DateTime TimeSlotStart { get; set; }

        /// <summary>
        /// The end of the time slot.
        /// </summary>
        public DateTime TimeSlotEnd { get; set; }
    }
}
