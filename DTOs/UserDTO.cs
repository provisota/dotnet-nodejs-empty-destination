namespace DTOs
{
    /// <summary>
    /// Data Transfer Object for User entity.
    /// Contains only non-sensitive information to send to the frontend.
    /// </summary>
    public class UserDTO
    {
        /// <summary>
        /// Gets or sets the identifier of the user.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email of the user.
        /// </summary>
        public string Email { get; set; }
    }
}
