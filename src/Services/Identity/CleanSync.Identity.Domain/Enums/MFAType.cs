/// <summary>
/// Represents the different types of Multi-Factor Authentication (MFA) methods
/// supported in the system, such as TOTP, SMS, or Email-based codes.
/// 
/// Enums make it easy to switch between MFA strategies and store clear,
/// predictable values in the database or configuration settings.
/// </summary>



namespace CleanSync.Identity.Domain.Enums
{
    public enum MFAType
    {
        None = 0,
        Email = 1,
        SMS = 2,
        TOTP = 3
    }
}
