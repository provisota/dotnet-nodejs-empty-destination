using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class CreateOrderRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Item { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
