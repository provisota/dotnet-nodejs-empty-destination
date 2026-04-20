using System;

namespace Models.Responses
{
    /// <summary>
    /// Response schema for the "Get User" API endpoint.
    /// </summary>
    public class UserResponse
    {
        /// <summary>
        /// Gets or sets the user ID.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        public string Email { get; set; }
    }
}
