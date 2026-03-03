using System;

namespace Repositories
{
    /// <summary>
    /// Interface for user-related database operations.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Retrieves a user by their ID.
        /// </summary>
        /// <param name="id">The ID of the user.</param>
        /// <returns>The user object if found; otherwise, null.</returns>
        User GetUserById(int id);

        /// <summary>
        /// Checks if an email address is unique.
        /// </summary>
        /// <param name="email">The email address to check.</param>
        /// <returns>True if the email is unique; otherwise, false.</returns>
        bool IsEmailUnique(string email);

        /// <summary>
        /// Updates the details of a user.
        /// </summary>
        /// <param name="user">The user object containing updated details.</param>
        void UpdateUser(User user);
    }

    /// <summary>
    /// Placeholder User class. Replace with actual implementation.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
