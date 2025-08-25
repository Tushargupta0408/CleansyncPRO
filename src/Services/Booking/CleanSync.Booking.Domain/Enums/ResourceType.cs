namespace CleanSync.Booking.Domain.Enums
{
    /// <summary>
    /// Defines types of resources used for bookings and scheduling.
    /// </summary>
    public enum ResourceType
    {
        /// <summary>
        /// A human worker or technician.
        /// </summary>
        Worker = 0,

        /// <summary>
        /// Physical equipment required to perform the service.
        /// </summary>
        Equipment = 1,

        /// <summary>
        /// Vehicle used for transportation or service delivery.
        /// </summary>
        Vehicle = 2,

        /// <summary>
        /// A room, area, or space needed for the booking.
        /// </summary>
        Location = 3,

        /// <summary>
        /// Specialized tools or kits distinct from general equipment.
        /// </summary>
        Tool = 4,

        /// <summary>
        /// Any other custom-defined resource type.
        /// </summary>
        Other = 99
    }
}
