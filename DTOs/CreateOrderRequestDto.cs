using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class CreateOrderRequestDto
    {
        [Required(ErrorMessage = "Item is required.")]
        [StringLength(100, ErrorMessage = "Item name cannot exceed 100 characters.")]
        public string Item { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
