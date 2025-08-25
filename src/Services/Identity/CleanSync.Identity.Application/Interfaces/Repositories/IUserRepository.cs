using CleanSync.Identity.Domain.Entities;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace CleanSync.Identity.Application.Interfaces.Repositories
{
    /// <summary>
    /// Interface for user repository operations
    /// Provides methods for managing user entities in the identity system
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Gets a user by their unique identifier
        /// </summary>
        Task<User> GetUserByIdAsync(Guid userId);
        /// <summary>
        /// Gets a user by their email address
        /// </summary>
        Task<User> GetUserByEmailAsync(string email);
        /// <summary>
        /// Adds a new user to the repository
        /// </summary>
        Task AddUserAsync(User user);
        /// <summary>
        /// Updates an existing user in the repository
        /// </summary>
        Task UpdateUserAsync(User user);
        /// <summary>
        /// Deletes a user from the repository
        /// </summary>
        Task DeleteUserAsync(Guid userId);
        /// <summary>
        /// Gets all users in the repository
        /// </summary>
        Task<IEnumerable<User>> GetAllUsersAsync();
    }
}