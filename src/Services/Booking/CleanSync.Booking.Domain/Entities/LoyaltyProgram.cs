using System;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a customer loyalty program, offering points and benefits based on bookings.
    /// </summary>
    public class LoyaltyProgram
    {
        /// <summary>
        /// Unique identifier for the loyalty program.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Name of the loyalty program (e.g., "CleanSync Gold").
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description of how the program works.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// How many points a customer earns per dollar spent.
        /// </summary>
        public decimal PointsPerDollarSpent { get; set; }

        /// <summary>
        /// Minimum points required before a customer can redeem them.
        /// </summary>
        public int MinimumPointsToRedeem { get; set; }

        /// <summary>
        /// Discount percentage offered to loyalty members (if applicable).
        /// </summary>
        public decimal DiscountPercentage { get; set; }

        /// <summary>
        /// Whether the loyalty program is active.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// When the program was initially created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
