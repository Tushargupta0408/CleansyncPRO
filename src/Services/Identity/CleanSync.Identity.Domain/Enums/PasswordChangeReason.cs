namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Represents the reason why a user's password was changed.
    /// Helps in auditing and enforcing password policies.
    /// </summary>
    public enum PasswordChangeReason
    {
        /// <summary>
        /// The user manually changed their own password.
        /// </summary>
        UserInitiated = 0,

        /// <summary>
        /// An administrator reset the user's password.
        /// </summary>
        AdminReset = 1,

        /// <summary>
        /// Change was required due to a password policy (e.g., every 90 days).
        /// </summary>
        PolicyRequired = 2,

        /// <summary>
        /// Password expired based on system-defined rules.
        /// </summary>
        Expired = 3,

        /// <summary>
        /// Password was considered compromised or reused.
        /// </summary>
        Compromised = 4,

        /// <summary>
        /// First-time setup required the user to set a new password.
        /// </summary>
        FirstTimeSetup = 5,

        /// <summary>
        /// User reset password using 'Forgot Password' flow.
        /// </summary>
        ForgotPassword = 6
    }
}
