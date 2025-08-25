namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Represents the status of a job chain — a sequence of related bookings.
    /// </summary>
    public enum JobChainStatus
    {
        /// <summary>
        /// The job chain has been created but not started.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// At least one job in the chain has started.
        /// </summary>
        InProgress = 1,

        /// <summary>
        /// All jobs in the chain were completed successfully.
        /// </summary>
        Completed = 2,

        /// <summary>
        /// One or more jobs in the chain failed, and the chain was halted.
        /// </summary>
        Failed = 3,

        /// <summary>
        /// The job chain was cancelled manually or due to a business rule.
        /// </summary>
        Cancelled = 4,

        /// <summary>
        /// Some jobs completed successfully, others failed or were cancelled.
        /// </summary>
        PartiallyCompleted = 5
    }
}
