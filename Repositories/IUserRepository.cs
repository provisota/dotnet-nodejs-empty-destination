using System;
using System.Threading.Tasks;

namespace Repositories
{
    /// <summary>
    /// Interface for user repository operations.
    /// Provides methods for retrieving a user by ID, checking email uniqueness, and saving changes.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Retrieves a user by the specified ID.
        /// </summary>
        /// <param name="userId">The ID of the user to retrieve.</param>
        /// <returns>A task representing the asynchronous operation, with the user entity if found.</returns>
        Task<User> GetUserByIdAsync(Guid userId);

        /// <summary>
        /// Checks if the provided email is unique.
        /// </summary>
        /// <param name="email">The email to check for uniqueness.</param>
        /// <returns>A task representing the asynchronous operation, with a boolean result indicating uniqueness.</returns>
        Task<bool> IsEmailUniqueAsync(string email);

        /// <summary>
        /// Persists changes to the repository.
        /// </summary>
        /// <returns>A task representing the asynchronous save operation.</returns>
        Task SaveChangesAsync();
    }

    /// <summary>
    /// Represents a user entity.
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
    }
}
