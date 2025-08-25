using System;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Defines a Service Level Agreement (SLA) that governs quality, response times, and penalties.
    /// </summary>
    public class SLA
    {
        /// <summary>
        /// Unique identifier for the SLA.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Name or label of the SLA.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional detailed description of the SLA.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Type of SLA rule (e.g., ResponseTime, ResolutionTime).
        /// </summary>
        public SLAType SLAType { get; set; }

        /// <summary>
        /// Maximum allowed response time in minutes from booking time.
        /// </summary>
        public int MaxResponseTimeMinutes { get; set; }

        /// <summary>
        /// Maximum allowed time for job completion in minutes.
        /// </summary>
        public int MaxCompletionTimeMinutes { get; set; }

        /// <summary>
        /// Penalty amount charged (or credited) in case of SLA breach.
        /// </summary>
        public decimal PenaltyAmount { get; set; }

        /// <summary>
        /// True if this SLA applies only to enterprise contracts.
        /// </summary>
        public bool AppliesToEnterpriseOnly { get; set; }

        /// <summary>
        /// Whether this SLA is currently in use.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// When this SLA was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
