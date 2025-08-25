using System;
using System.Collections.Generic;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a job responsible for calculating optimal service routes for bookings.
    /// </summary>
    public class RouteOptimizationJob
    {
        /// <summary>
        /// Unique identifier for the optimization job.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// When the job was scheduled to run.
        /// </summary>
        public DateTime ScheduledAt { get; set; }

        /// <summary>
        /// When the job actually executed.
        /// </summary>
        public DateTime? ExecutedAt { get; set; }

        /// <summary>
        /// Current status of the optimization process.
        /// </summary>
        public JobChainStatus Status { get; set; }

        /// <summary>
        /// Region or area the route optimization applies to (optional).
        /// </summary>
        public string? Region { get; set; }

        /// <summary>
        /// List of worker IDs included in the route optimization.
        /// </summary>
        public List<Guid> WorkerIds { get; set; } = new();

        /// <summary>
        /// Serialized route data result (e.g., optimized travel order, time blocks).
        /// </summary>
        public string? OptimizedRouteData { get; set; }

        /// <summary>
        /// Any error encountered during optimization.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Timestamp of creation.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
