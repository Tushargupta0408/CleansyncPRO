using System;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Defines rules and penalties applied when a booking is cancelled.
    /// </summary>
    public class CancellationPolicy
    {
        /// <summary>
        /// Unique identifier for the cancellation policy.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Name or label of the cancellation policy.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description providing more detail.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Defines the cancellation type (e.g., full refund, partial, none).
        /// </summary>
        public CancellationType CancellationType { get; set; }

        /// <summary>
        /// Hours before booking start where cancellation is free.
        /// </summary>
        public int? FreeCancellationWindowHours { get; set; }

        /// <summary>
        /// Flat penalty charged if cancellation is outside free window.
        /// </summary>
        public decimal? PenaltyAmount { get; set; }

        /// <summary>
        /// Percentage of the booking amount charged as penalty.
        /// </summary>
        public decimal? PenaltyPercentage { get; set; }

        /// <summary>
        /// Whether any refund is offered under this policy.
        /// </summary>
        public bool RefundEligible { get; set; }

        /// <summary>
        /// Whether this is the default policy when no override is defined.
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Timestamp when the policy was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
