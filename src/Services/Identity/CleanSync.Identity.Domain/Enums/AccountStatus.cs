namespace CleanSync.Identity.Domain.Enums
{
    /// <summary>
    /// Represents the status of a user account, such as Active, Inactive, or Suspended.
    /// 
    /// This enum is used to manage user access and permissions based on their account status,
    /// and can be extended to include additional states as needed.
    /// </summary>
    public enum AccountStatus
    {
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        Locked = 4,
        PendingVerification = 5
    }
}