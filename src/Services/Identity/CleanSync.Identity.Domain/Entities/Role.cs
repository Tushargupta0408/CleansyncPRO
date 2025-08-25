using Microsoft.AspNetCore.Identity;

namespace CleanSync.Identity.Domain.Entities
{
    /// <summary>
    /// Represents a role assigned to users.
    /// </summary>
    public class Role : IdentityRole<Guid>
    {
        public string Description { get; set; } = default!;
    }
}
