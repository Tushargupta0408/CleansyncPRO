namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Represents the available Multi-Factor Authentication (MFA) methods a user can use.
    /// This is used in MFA settings to configure and verify the user's selected method(s).
    /// </summary>
    public enum MFAMethod
    {
        /// <summary>
        /// No MFA method selected.
        /// </summary>
        None = 0,

        /// <summary>
        /// Time-based One-Time Password (e.g., Google Authenticator).
        /// </summary>
        TOTP = 1,

        /// <summary>
        /// SMS-based authentication.
        /// </summary>
        SMS = 2,

        /// <summary>
        /// Email-based verification.
        /// </summary>
        Email = 3,

        /// <summary>
        /// Push notification (via mobile app).
        /// </summary>
        PushNotification = 4,

        /// <summary>
        /// Security questions-based authentication.
        /// </summary>
        SecurityQuestions = 5,

        /// <summary>
        /// Hardware-based authentication token (e.g., YubiKey).
        /// </summary>
        HardwareToken = 6
    }
}
