using System;

namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Flags used to label or tag a session for risk analysis or policy enforcement.
    /// Multiple flags can be combined using bitwise operations.
    /// </summary>
    [Flags]
    public enum SessionFlags
    {
        None = 0,
        SuspiciousActivity = 1,
        UnknownLocation = 2,
        NewDevice = 4,
        MfaRequired = 8,
        PasswordChangeRequired = 16,
        LimitedAccess = 32,
        HighRisk = 64,
        VpnDetected = 128,
        BotDetected = 256
    }
}
