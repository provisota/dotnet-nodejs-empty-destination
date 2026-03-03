using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)] // Optional: Limit the maximum length for Name
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [Index("EmailIndex", IsUnique = true)] // Ensures uniqueness of the Email field
        public string Email { get; set; }
    }
}
