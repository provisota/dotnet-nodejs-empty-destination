using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        [MaxLength(100)]
        public string Item { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; }
    }
}
