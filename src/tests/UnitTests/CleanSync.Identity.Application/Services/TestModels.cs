using System;
using System.Collections.Generic;

namespace CleanSync.Identity.Application.Tests.Models
{
    /// <summary>
    /// Test models and DTOs used across test suites
    /// </summary>

    #region Request DTOs

    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string UserType { get; set; } = "Customer";
        public WorkerDetailsDto WorkerDetails { get; set; }
    }

    public class WorkerDetailsDto
    {
        public string[] Skills { get; set; }
        public int ExperienceYears { get; set; }
        public decimal HourlyRate { get; set; }
        public string[] ServiceAreas { get; set; }
        public string[] Certifications { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
        public DeviceInfoDto DeviceInfo { get; set; }
    }

    public class DeviceInfoDto
    {
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string UserAgent { get; set; }
        public string IpAddress { get; set; }
        public string Platform { get; set; }
        public string Browser { get; set; }
    }

    public class RefreshTokenDto
    {
        public string RefreshToken { get; set; }
    }

    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; }
    }

    public class ResetPasswordDto
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class VerifyEmailDto
    {
        public string Token { get; set; }
    }

    public class SetupMFADto
    {
        public string Type { get; set; } // TOTP, SMS, Email
        public string PhoneNumber { get; set; } // For SMS
    }

    public class VerifyMFADto
    {
        public string Code { get; set; }
        public string MfaToken { get; set; }
        public bool IsBackupCode { get; set; }
    }

    public class VerifyTOTPDto
    {
        public string Code { get; set; }
    }

    public class SetupSMSMFADto
    {
        public string PhoneNumber { get; set; }
    }

    public class VerifySMSCodeDto
    {
        public string Code { get; set; }
    }

    public class DisableMFADto
    {
        public string Password { get; set; }
        public string VerificationCode { get; set; }
    }

    public class TrustDeviceDto
    {
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public int TrustDuration { get; set; } // Days
    }

    #endregion

    #region Response DTOs

    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public TokenResponseDto Tokens { get; set; }
        public UserResponseDto User { get; set; }
        public string Error { get; set; }
        public string ErrorCode { get; set; }
        public bool RequiresMfa { get; set; }
        public string MfaChallengeToken { get; set; }
        public string MfaType { get; set; }
        public bool RequiresEmailVerification { get; set; }
        public Guid? UserId { get; set; }
        public int? RemainingAttempts { get; set; }
        public DateTime? LockedUntil { get; set; }
        public bool ShowCaptcha { get; set; }
    }

    public class TokenResponseDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; } = "Bearer";
        public DateTime IssuedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class UserResponseDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public bool IsMfaEnabled { get; set; }
        public string ProfilePicture { get; set; }
        public List<string> Roles { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class RegistrationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Guid UserId { get; set; }
        public string Error { get; set; }
        public string ErrorCode { get; set; }
        public List<string> Errors { get; set; }
        public bool RequiresApproval { get; set; }
    }

    public class MFASetupResponseDto
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public string Secret { get; set; }
        public string QrCodeUri { get; set; }
        public string ManualEntryKey { get; set; }
        public List<string> BackupCodes { get; set; }
        public bool MfaEnabled { get; set; }
    }

    public class SessionValidationResult
    {
        public bool IsValid { get; set; }
        public string Reason { get; set; }
        public Session Session { get; set; }
    }

    public class SuspiciousActivityResult
    {
        public bool IsSuspicious { get; set; }
        public string Reason { get; set; }
        public double RiskScore { get; set; }
        public List<string> Indicators { get; set; }
    }

    public class RateLimitResult
    {
        public bool IsBlocked { get; set; }
        public string Reason { get; set; }
        public DateTime? BlockedUntil { get; set; }
        public int RequestCount { get; set; }
        public int Limit { get; set; }
    }

    #endregion

    #region Domain Models for Testing

    public class User
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsPhoneVerified { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? LockedUntil { get; set; }
        public int FailedLoginAttempts { get; set; }
        public bool IsMfaEnabled { get; set; }
        public string MfaType { get; set; }
        public string MfaSecret { get; set; }
        public string Status { get; set; }
        public string UserType { get; set; }
    }

    public class Session
    {
        public Guid SessionId { get; set; }
        public Guid UserId { get; set; }
        public string DeviceId { get; set; }
        public string DeviceFingerprint { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string Location { get; set; }
        public string DeviceType { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastActivityAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        public string RefreshToken { get; set; }
    }

    public class Role
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int HierarchyLevel { get; set; }
        public Guid? InheritsFromId { get; set; }
        public Role InheritsFrom { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsDynamic { get; set; }
        public string Condition { get; set; }
    }

    public class Permission
    {
        public Guid PermissionId { get; set; }
        public string Resource { get; set; }
        public string Action { get; set; }
        public Guid? RoleId { get; set; }
        public Role Role { get; set; }
        public string PolicyName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TrustedDevice
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string DeviceFingerprint { get; set; }
        public DateTime TrustedAt { get; set; }
        public DateTime? LastUsedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class RefreshToken
    {
        public Guid TokenId { get; set; }
        public string Token { get; set; }
        public Guid UserId { get; set; }
        public string DeviceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
        public string ReplacedByToken { get; set; }
        public bool IsRevoked { get; set; }
        public string RevokedReason { get; set; }
    }

    public class AuditLog
    {
        public Guid LogId { get; set; }
        public Guid? UserId { get; set; }
        public string Action { get; set; }
        public string Resource { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime Timestamp { get; set; }
        public bool Success { get; set; }
        public string Details { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }

    #endregion

    #region Test Helper Models

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<ValidationFailure> Errors { get; set; } = new List<ValidationFailure>();
    }

    public class ValidationFailure
    {
        public string PropertyName { get; set; }
        public string ErrorMessage { get; set; }
        public object AttemptedValue { get; set; }
    }

    public class SessionActivity
    {
        public Guid SessionId { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public DateTime Timestamp { get; set; }
        public string Resource { get; set; }
        public string Action { get; set; }
    }

    public class GeoLocation
    {
        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string TimeZone { get; set; }
    }

    public class UserActivityProfile
    {
        public Guid UserId { get; set; }
        public TimeRange TypicalWorkingHours { get; set; }
        public string[] CommonResources { get; set; }
        public string[] CommonLocations { get; set; }
        public TimeSpan AverageSessionDuration { get; set; }
        public Dictionary<string, int> ResourceAccessFrequency { get; set; }
    }

    public class TimeRange
    {
        public int StartHour { get; set; }
        public int EndHour { get; set; }

        public TimeRange(int startHour, int endHour)
        {
            StartHour = startHour;
            EndHour = endHour;
        }

        public bool IsWithinRange(DateTime time)
        {
            var hour = time.Hour;
            return hour >= StartHour && hour <= EndHour;
        }
    }

    public class PolicyContext
    {
        public Guid UserId { get; set; }
        public string Resource { get; set; }
        public string Action { get; set; }
        public string IpAddress { get; set; }
        public DateTime RequestTime { get; set; }
        public Dictionary<string, object> AdditionalData { get; set; }
    }

    public class Policy
    {
        public string PolicyName { get; set; }
        public string Description { get; set; }
        public List<PolicyRule> Rules { get; set; }
        public bool RequiresAllRules { get; set; }
    }

    public class PolicyRule
    {
        public string Type { get; set; }
        public object Parameters { get; set; }
        public bool IsActive { get; set; }
    }

    public class VerificationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        public bool CanResend { get; set; }
    }

    public class ResendVerificationResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        public DateTime? NextResendAvailable { get; set; }
    }

    public class CreateRoleDto
    {
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int HierarchyLevel { get; set; }
        public Guid? InheritsFromRoleId { get; set; }
    }

    public class AssignRoleDto
    {
        public Guid UserId { get; set; }
        public Guid? RoleId { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }

    public class GrantPermissionDto
    {
        public Guid RoleId { get; set; }
        public string Resource { get; set; }
        public string Action { get; set; }
        public string PolicyName { get; set; }
    }

    public class MFAStatusDto
    {
        public bool IsEnabled { get; set; }
        public string Type { get; set; }
        public int BackupCodesRemaining { get; set; }
        public bool PhoneNumberVerified { get; set; }
        public List<string> AvailableMethods { get; set; }
        public DateTime? LastUsed { get; set; }
    }

    public class SessionAnalyticsDto
    {
        public int TotalSessions { get; set; }
        public int ActiveSessions { get; set; }
        public TimeSpan AverageSessionDuration { get; set; }
        public Dictionary<string, int> LocationDistribution { get; set; }
        public Dictionary<string, int> DeviceDistribution { get; set; }
        public List<SessionTimelineEntry> Timeline { get; set; }
    }

    public class SessionTimelineEntry
    {
        public DateTime Date { get; set; }
        public int SessionCount { get; set; }
        public int UniqueDevices { get; set; }
        public int SecurityEvents { get; set; }
    }

    #endregion

    #region Test Data Builders

    public class UserBuilder
    {
        private User _user = new User
        {
            UserId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            IsEmailVerified = true,
            IsLocked = false,
            FailedLoginAttempts = 0
        };

        public UserBuilder WithEmail(string email)
        {
            _user.Email = email;
            return this;
        }

        public UserBuilder WithName(string firstName, string lastName)
        {
            _user.FirstName = firstName;
            _user.LastName = lastName;
            return this;
        }

        public UserBuilder AsVerified()
        {
            _user.IsEmailVerified = true;
            _user.IsPhoneVerified = true;
            return this;
        }

        public UserBuilder AsUnverified()
        {
            _user.IsEmailVerified = false;
            return this;
        }

        public UserBuilder AsLocked(DateTime? until = null)
        {
            _user.IsLocked = true;
            _user.LockedUntil = until ?? DateTime.UtcNow.AddMinutes(30);
            return this;
        }

        public UserBuilder WithMFA(string type = "TOTP")
        {
            _user.IsMfaEnabled = true;
            _user.MfaType = type;
            _user.MfaSecret = "encrypted_secret";
            return this;
        }

        public UserBuilder WithFailedAttempts(int count)
        {
            _user.FailedLoginAttempts = count;
            return this;
        }

        public User Build() => _user;
    }

    public class SessionBuilder
    {
        private Session _session = new Session
        {
            SessionId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            LastActivityAt = DateTime.UtcNow,
            IsActive = true
        };

        public SessionBuilder ForUser(Guid userId)
        {
            _session.UserId = userId;
            return this;
        }

        public SessionBuilder WithDevice(string deviceId, string deviceType = "Desktop")
        {
            _session.DeviceId = deviceId;
            _session.DeviceType = deviceType;
            return this;
        }

        public SessionBuilder WithLocation(string ipAddress, string location)
        {
            _session.IpAddress = ipAddress;
            _session.Location = location;
            return this;
        }

        public SessionBuilder ExpiringIn(TimeSpan duration)
        {
            _session.ExpiresAt = DateTime.UtcNow.Add(duration);
            return this;
        }

        public SessionBuilder AsInactive()
        {
            _session.IsActive = false;
            return this;
        }

        public Session Build() => _session;
    }

    #endregion

    #region Mock Response Generators

    public static class TestDataGenerator
    {
        public static List<string> GenerateBackupCodes(int count = 10)
        {
            var codes = new List<string>();
            var random = new Random();

            for (int i = 0; i < count; i++)
            {
                var code = $"BACKUP-{random.Next(1000, 9999)}-{random.Next(1000, 9999)}";
                codes.Add(code);
            }

            return codes;
        }

        public static TokenResponseDto GenerateTokenResponse(int expiresInMinutes = 15)
        {
            return new TokenResponseDto
            {
                AccessToken = $"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.{Guid.NewGuid():N}",
                RefreshToken = Guid.NewGuid().ToString(),
                ExpiresIn = expiresInMinutes * 60,
                TokenType = "Bearer",
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes)
            };
        }

        public static DeviceInfoDto GenerateDeviceInfo()
        {
            return new DeviceInfoDto
            {
                DeviceId = Guid.NewGuid().ToString(),
                DeviceName = "Test Device",
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                IpAddress = "192.168.1.100",
                Platform = "Windows",
                Browser = "Chrome"
            };
        }
    }

    #endregion

    #region Enums for Testing

    public enum MFAType
    {
        TOTP,
        SMS,
        Email
    }

    public enum SecurityEventType
    {
        LoginSuccess,
        LoginFailed,
        AccountLocked,
        PasswordChanged,
        MFAEnabled,
        MFADisabled,
        SuspiciousActivity,
        RapidLocationChange,
        UnusualAccessPattern
    }

    public enum BookingStatus
    {
        Pending,
        Confirmed,
        InProgress,
        Completed,
        Cancelled
    }

    #endregion
}