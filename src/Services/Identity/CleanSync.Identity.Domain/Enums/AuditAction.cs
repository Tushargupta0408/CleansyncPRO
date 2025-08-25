/// <summary>
/// Defines the possible types of actions that can be logged in the audit trail,
/// such as creating, updating, deleting, or logging in.
/// 
/// Enums like this ensure consistent, readable values across the system for
/// tracking user or admin activities and help with security monitoring and reporting.
/// </summary>

namespace CleanSync.Identity.Domain.Enums
{
    public enum AuditAction
    {
        Login = 1,
        Logout = 2,
        CreateUser = 3,
        UpdateUser = 4,
        DeleteUser = 5,
        ChangePassword = 6,
        AssignRole = 7,
        RevokeRole = 8,
        Enable2FA = 9,
        Disable2FA = 10,
        LockAccount = 11,
        UnlockAccount = 12
    }
}
