namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Defines types of rules used in pricing, scheduling, or cancellation logic.
    /// </summary>
    public enum RuleType
    {
        /// <summary>
        /// A time-based rule (e.g. must cancel 24 hours in advance).
        /// </summary>
        TimeBased = 0,

        /// <summary>
        /// A rule based on the location (e.g. extra charges in remote areas).
        /// </summary>
        LocationBased = 1,

        /// <summary>
        /// A rule based on the type of service (e.g. premium services).
        /// </summary>
        ServiceTypeBased = 2,

        /// <summary>
        /// A rule based on customer loyalty or membership status.
        /// </summary>
        LoyaltyBased = 3,

        /// <summary>
        /// A rule applied under specific weather conditions.
        /// </summary>
        WeatherBased = 4,

        /// <summary>
        /// A rule for seasonal or event-specific scenarios.
        /// </summary>
        EventBased = 5,

        /// <summary>
        /// A manual override or custom business rule.
        /// </summary>
        ManualOverride = 6,

        /// <summary>
        /// Rule driven by enterprise contract terms.
        /// </summary>
        ContractBased = 7
    }
}
