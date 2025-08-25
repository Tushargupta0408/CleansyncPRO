namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Defines the type of device being used
    /// </summary>
    public enum DeviceType
    {
        /// <summary>
        /// Unknown device type
        /// </summary>
        Unknown,

        /// <summary>
        /// Desktop computer (e.g., Windows PC, iMac)
        /// </summary>
        Desktop,

        /// <summary>
        /// Laptop or notebook computer
        /// </summary>
        Laptop,

        /// <summary>
        /// Mobile phone (e.g., Android, iPhone)
        /// </summary>
        Mobile,

        /// <summary>
        /// Tablet device (e.g., iPad, Android tablet)
        /// </summary>
        Tablet,

        /// <summary>
        /// Smart TV or connected television device
        /// </summary>
        SmartTV,

        /// <summary>
        /// Wearable device (e.g., smartwatch)
        /// </summary>
        Wearable,

        /// <summary>
        /// Gaming console (e.g., PlayStation, Xbox)
        /// </summary>
        Console,

        /// <summary>
        /// Internet of Things device (e.g., smart fridge)
        /// </summary>
        IoT,

        /// <summary>
        /// Any other unspecified or custom device type
        /// </summary>
        Other
    }
}
