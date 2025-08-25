

namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Specifies how a value should be interpreted in rules or pricing logic.
    /// </summary>
    public enum ValueType
    {
        /// <summary>
        /// Represents a fixed value, e.g. $10 discount.
        /// </summary>
        FixedAmount = 0,

        /// <summary>
        /// Represents a percentage value, e.g. 15% discount.
        /// </summary>
        Percentage = 1,

        /// <summary>
        /// Represents a dynamically calculated value (e.g., based on ML or formulas).
        /// </summary>
        Dynamic = 2
    }
}
