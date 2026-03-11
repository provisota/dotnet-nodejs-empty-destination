using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExampleProject.DTOs
{
    public class UserDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(3)]
        public string Name { get; set; }

        [JsonIgnore]
        public string InternalCode { get; set; } // Excluded from JSON serialization
    }
}
