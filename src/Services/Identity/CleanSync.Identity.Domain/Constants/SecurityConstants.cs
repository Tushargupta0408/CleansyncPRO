/// <summary>
/// Contains security-related constant values used throughout the identity domain,
/// such as password complexity rules, account lockout settings, 2FA settings, etc.
/// 
/// Constants centralize configuration values so changes can be made in one place
/// without affecting multiple files or risking inconsistent settings.
/// </summary>


namespace CleanSync.Identity.Domain.Constants
{
    public static class SecurityConstants
    {
        public const int MaxFailedLoginAttempts = 5;
        public const int PasswordSaltRounds = 12;
        public const string DefaultAdminRole = "SuperAdmin";
    }
}
