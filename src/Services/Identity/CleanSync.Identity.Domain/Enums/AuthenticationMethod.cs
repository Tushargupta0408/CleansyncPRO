namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Supported methods used for user authentication.
    /// Helps track what method was used in each session.
    /// </summary>
    public enum AuthenticationMethod
    {
        Password,
        OAuth,
        SAML,
        Biometric,
        Certificate,
        WindowsAuth,
        ApiKey,
        MagicLink
    }
}
