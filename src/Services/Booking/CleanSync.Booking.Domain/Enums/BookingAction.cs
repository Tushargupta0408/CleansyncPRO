namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Represents an action that can be taken on a booking by either the system or a user.
    /// </summary>
    public enum BookingAction
    {
        /// <summary>
        /// Booking was created by customer or admin.
        /// </summary>
        Created = 0,

        /// <summary>
        /// Booking was confirmed by system or agent.
        /// </summary>
        Confirmed = 1,

        /// <summary>
        /// Booking was cancelled.
        /// </summary>
        Cancelled = 2,

        /// <summary>
        /// Worker started the booking.
        /// </summary>
        Started = 3,

        /// <summary>
        /// Worker completed the booking.
        /// </summary>
        Completed = 4,

        /// <summary>
        /// Booking was rescheduled to a different time or worker.
        /// </summary>
        Rescheduled = 5,

        /// <summary>
        /// Booking was auto-cancelled due to a rule violation (e.g. timeout).
        /// </summary>
        AutoCancelled = 6,

        /// <summary>
        /// Customer requested cancellation (pending approval or auto-confirmed).
        /// </summary>
        CancellationRequested = 7,

        /// <summary>
        /// Booking was modified (e.g., address, service type, duration).
        /// </summary>
        Updated = 8,

        /// <summary>
        /// Booking was restored from waitlist or retry queue.
        /// </summary>
        Reinstated = 9
    }
}
