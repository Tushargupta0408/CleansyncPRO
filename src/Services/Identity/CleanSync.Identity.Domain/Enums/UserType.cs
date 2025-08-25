/// <summary>
/// Categorizes users into different groups based on their role or purpose,
/// such as Admin, Worker, or Customer.
/// 
/// Used to apply logic or UI changes specific to a type of user,
/// and supports polymorphic behavior in domain modeling.
/// </summary>



namespace CleanSync.Identity.Domain.Enums
{
    public enum UserType
    {
        Customer = 1,
        Worker = 2,
        Admin=3
    }
}
