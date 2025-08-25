/// <summary>
/// Indicates the current status of a user in the system,
/// such as Active, Inactive, Suspended, or Deleted.
/// 
/// Helps control login access, display behavior, and lifecycle events
/// for both customers and internal users.
/// </summary>



namespace CleanSync.Identity.Domain.Enums
{
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Locked = 3,
        Suspended = 4,
        Deleted = 5
    }
}
