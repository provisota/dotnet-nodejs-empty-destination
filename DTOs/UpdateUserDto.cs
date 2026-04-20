using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    /// <summary>
    /// Represents the structure for updating user details.
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// The name of the user. Optional field.
        /// </summary>
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string? Name { get; set; }

        /// <summary>
        /// The email of the user. Optional field.
        /// Validation ensures compatibility with email format.
        /// </summary>
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(255, ErrorMessage = "Email cannot exceed 255 characters.")]
        public string? Email { get; set; }
    }
}
