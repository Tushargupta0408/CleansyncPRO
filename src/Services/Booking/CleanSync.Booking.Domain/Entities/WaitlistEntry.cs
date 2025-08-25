using System;
using CleanSync.Booking.Domain.ValueObjects;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a customer's entry on the waitlist when no booking slot is currently available.
    /// </summary>
    public class WaitlistEntry
    {
        /// <summary>
        /// Unique ID of the waitlist entry.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// ID of the customer waiting for availability.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// The service the customer wants to book.
        /// </summary>
        public Guid DesiredServiceId { get; set; }

        /// <summary>
        /// The time slot the customer prefers.
        /// </summary>
        //public TimeSlot PreferredTimeSlot { get; set; }

        /// <summary>
        /// System-calculated score for prioritizing this waitlist entry.
        /// </summary>
        public int PriorityScore { get; set; }

        /// <summary>
        /// Whether the customer is still on the waitlist.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Timestamp when the waitlist entry was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// If upgraded to a booking, stores the associated booking ID.
        /// </summary>
        public Guid? UpgradedToBookingId { get; set; }

        /// <summary>
        /// Optional notes (admin or system generated).
        /// </summary>
        public string? Notes { get; set; }
        public string? PreferredTimeSlotStart { get; set; }

    }
}
