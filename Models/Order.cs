using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Item { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
