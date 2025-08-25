/// <summary>
/// Lists the types of permissions that can be assigned to a user or role,
/// such as Read, Write, Update, or Delete.
/// 
/// Used in authorization logic to control access to features or resources
/// across the identity module and other parts of the system.
/// </summary>



namespace CleanSync.Identity.Domain.Enums
{
    public enum PermissionType
    {
        Read,
        Write,
        Update,
        Delete,
        Approve,
        Export,
        FullAccess
    }
}
