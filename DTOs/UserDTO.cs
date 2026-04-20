using System;
using System.Text.Json.Serialization;

namespace DTOs
{
    /// <summary>
    /// Data Transfer Object for User records.
    /// Defines properties for Id, Name, and Email.
    /// Serializable for client responses.
    /// </summary>
    public class UserDTO
    {
        /// <summary>
        /// User unique identifier.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>
        /// User's name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// User's email address.
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; }

        /// <summary>
        /// Initializes a new instance of the UserDTO.
        /// </summary>
        public UserDTO(Guid id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
    }
}
