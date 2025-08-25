namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Represents the current state of a booking in the system.
    /// </summary>
    public enum BookingStatus
    {
        /// <summary>
        /// The booking has been created but not yet confirmed.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// The booking has been confirmed and scheduled.
        /// </summary>
        Confirmed = 1,

        /// <summary>
        /// The assigned worker has started the job.
        /// </summary>
        InProgress = 2,

        /// <summary>
        /// The booking has been successfully completed.
        /// </summary>
        Completed = 3,

        /// <summary>
        /// The booking was cancelled before completion.
        /// </summary>
        Cancelled = 4,

        /// <summary>
        /// The booking failed due to a system or user error.
        /// </summary>
        Failed = 5
    }
}
