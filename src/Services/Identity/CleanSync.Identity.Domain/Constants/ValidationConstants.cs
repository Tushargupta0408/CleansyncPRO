/// <summary>
/// Defines reusable validation constants used for data annotations such as 
/// maximum string lengths, minimum password lengths, and required field limits.
/// 
/// These constants ensure consistency across models and help enforce 
/// business validation rules throughout the application.
/// </summary>


namespace CleanSync.Identity.Domain.Constants
{
    public static class ValidationConstants
    {
        // Email
        public const int MaxEmailLength = 256;

        // Name & Username
        public const int MaxNameLength = 100;
        public const int MaxUsernameLength = 50;

        // Password
        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 64;
        public const string StrongPasswordRegex =
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$";

        // Phone
        public const string PhoneNumberRegex =
            @"^\+?[1-9]\d{1,14}$"; // E.164 format (international)

        // Lockout & Security
        public const int MaxFailedLoginAttempts = 5;
        public const int PasswordSaltRounds = 12;
    }
}
