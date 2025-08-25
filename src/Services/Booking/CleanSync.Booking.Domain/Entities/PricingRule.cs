using System;
using CleanSync.Booking.Domain.Enums;

namespace CleanSync.Booking.Domain.Entities
{
    /// <summary>
    /// Represents a rule used by the dynamic pricing engine.
    /// Rules can include surge pricing, loyalty discounts, or enterprise contract adjustments.
    /// </summary>
    public class PricingRule
    {
        /// <summary>
        /// Unique ID of the pricing rule.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Descriptive name of the pricing rule.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The category of pricing rule (e.g., Surge, Loyalty, Enterprise).
        /// </summary>
        public RuleType RuleType { get; set; }

        /// <summary>
        /// Defines how the amount should be applied (percentage, fixed, etc.).
        /// </summary>
        public Enums.ValueType ValueType { get; set; }

        /// <summary>
        /// Numeric value used in calculation (e.g., 15.00%, $5.00 off).
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Conditions in JSON format that determine when the rule applies.
        /// </summary>
        public string ConditionsJson { get; set; } = string.Empty;

        /// <summary>
        /// Priority of the rule. Higher values override lower-priority rules.
        /// </summary>
        public int Priority { get; set; }

        /// <summary>
        /// Indicates whether this rule is currently active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Start date of rule validity.
        /// </summary>
        public DateTime ValidFrom { get; set; }

        /// <summary>
        /// Optional end date of rule validity.
        /// </summary>
        public DateTime? ValidTo { get; set; }

        /// <summary>
        /// When the rule was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the rule was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
