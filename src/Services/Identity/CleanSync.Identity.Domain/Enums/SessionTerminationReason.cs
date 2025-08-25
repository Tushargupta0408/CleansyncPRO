namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Lists reasons a session might be terminated — either automatically or manually.
    /// </summary>
    public enum SessionTerminationReason
    {
        UserLogout,
        Timeout,
        AdminTerminated,
        SecurityConcern,
        PasswordChanged,
        AccountLocked,
        TokenExpired,
        ConcurrentSessionLimit,
        SystemMaintenance,
        AccountDeleted,
        PermissionsChanged,
        SuspiciousActivity
    }
}
