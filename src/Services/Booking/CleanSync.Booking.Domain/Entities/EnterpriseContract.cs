using System;
using System.Collections.Generic;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a service contract between the platform and an enterprise client.
    /// Includes discounts, special SLAs, and custom pricing logic.
    /// </summary>
    public class EnterpriseContract
    {
        /// <summary>
        /// Unique identifier for the contract.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// ID of the enterprise client (can reference customer/org table).
        /// </summary>
        public Guid EnterpriseId { get; set; }

        /// <summary>
        /// Human-readable name for the contract.
        /// </summary>
        public string ContractName { get; set; } = string.Empty;

        /// <summary>
        /// Date when the contract becomes effective.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Optional end date for the contract.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Optional fixed discount percentage (e.g., 10% off).
        /// </summary>
        public decimal? FixedDiscountPercentage { get; set; }

        /// <summary>
        /// Custom pricing rules specific to this contract.
        /// </summary>
        public List<PricingRule> CustomPricingRules { get; set; } = new();

        /// <summary>
        /// Optional reference to a Service Level Agreement (SLA).
        /// </summary>
        public Guid? SLAId { get; set; }

        /// <summary>
        /// When this contract was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When this contract was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
