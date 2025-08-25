using System;

namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Flags representing risky or abnormal device characteristics
    /// </summary>
    [Flags]
    public enum DeviceFlags
    {
        /// <summary>
        /// No risky flags set
        /// </summary>
        None = 0,

        /// <summary>
        /// Device is jailbroken (common in iOS)
        /// </summary>
        Jailbroken = 1,

        /// <summary>
        /// Device is rooted (common in Android)
        /// </summary>
        Rooted = 2,

        /// <summary>
        /// Device is running in an emulator or virtual environment
        /// </summary>
        Emulator = 4,

        /// <summary>
        /// VPN detected on the device
        /// </summary>
        VpnDetected = 8,

        /// <summary>
        /// Proxy usage detected on the device
        /// </summary>
        ProxyDetected = 16,

        /// <summary>
        /// Device is flagged as high-risk by the system
        /// </summary>
        HighRisk = 32,

        /// <summary>
        /// A known compromised app is installed on the device
        /// </summary>
        CompromisedApp = 64,

        /// <summary>
        /// Operating system is outdated and may have security issues
        /// </summary>
        OutdatedOS = 128
    }
}
