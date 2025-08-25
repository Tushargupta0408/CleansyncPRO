using System;
using System.Collections.Generic;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a group of dependent bookings that must be executed in sequence.
    /// Useful for route optimization, batching, or multi-service workflows.
    /// </summary>
    public class JobChain
    {
        /// <summary>
        /// Unique identifier for the job chain.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Optional name for the job chain (e.g., "Downtown Route A").
        /// </summary>
        public string? ChainName { get; set; }

        /// <summary>
        /// Status of the job chain (e.g., Active, Completed).
        /// </summary>
        public JobChainStatus Status { get; set; } = JobChainStatus.InProgress;

        /// <summary>
        /// List of booking/job IDs that are part of this chain.
        /// </summary>
        public List<Guid> Jobs { get; set; } = new();

        /// <summary>
        /// When the chain was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the chain was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
