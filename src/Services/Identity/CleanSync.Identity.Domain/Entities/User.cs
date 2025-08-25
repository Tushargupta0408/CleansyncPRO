using Microsoft.AspNetCore.Identity;
using CleanSync.Identity.Domain.Enums;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a base user in the system, extended by Customers and Workers.
    /// </summary>
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; } 
        public UserType UserType { get; set; }

        // Navigation to profiles
        public virtual Customer? CustomerProfile { get; set; }
        public virtual Worker? WorkerProfile { get; set; }


    }



}
