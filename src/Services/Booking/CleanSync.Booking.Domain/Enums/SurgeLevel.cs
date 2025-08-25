namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Represents levels of surge pricing based on real-time demand forecasting.
    /// </summary>
    public enum SurgeLevel
    {
        /// <summary>
        /// No surge; normal pricing.
        /// </summary>
        None = 0,

        /// <summary>
        /// Slight increase in pricing due to moderate demand.
        /// </summary>
        Low = 1,

        /// <summary>
        /// Noticeable increase due to high demand or limited resources.
        /// </summary>
        Medium = 2,

        /// <summary>
        /// High surge — typically triggered by peak hours, events, or weather.
        /// </summary>
        High = 3,

        /// <summary>
        /// Extreme surge — possibly limited availability or emergency conditions.
        /// </summary>
        Critical = 4
    }
}
