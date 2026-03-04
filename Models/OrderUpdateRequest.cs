using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class OrderUpdateRequest
    {
        [Required(ErrorMessage = "Item is required.")]
        [MinLength(1, ErrorMessage = "Item cannot be empty.")]
        public string Item { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer.")]
        public int Quantity { get; set; }
    }
}
