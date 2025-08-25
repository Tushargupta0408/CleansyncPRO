namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Represents reasons for revoking trust on a device
    /// </summary>
    public enum TrustRevocationReason
    {
        /// <summary>
        /// User manually revoked the device
        /// </summary>
        UserInitiated,

        /// <summary>
        /// Suspicious behavior or security concern detected
        /// </summary>
        SecurityConcern,

        /// <summary>
        /// Device is believed to be compromised
        /// </summary>
        DeviceCompromised,

        /// <summary>
        /// Trust period expired automatically
        /// </summary>
        Expired,

        /// <summary>
        /// Admin manually revoked trust
        /// </summary>
        AdminAction,

        /// <summary>
        /// Violation of security or device usage policy
        /// </summary>
        PolicyViolation,

        /// <summary>
        /// Device was inactive for a long period
        /// </summary>
        InactivityTimeout,

        /// <summary>
        /// Suspicious login or behavior pattern noticed
        /// </summary>
        SuspiciousActivity,

        /// <summary>
        /// User reported device as lost
        /// </summary>
        DeviceLost,

        /// <summary>
        /// User reported device as stolen
        /// </summary>
        DeviceStolen
    }
}
