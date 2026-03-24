using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class OrderUpdateDto
    {
        [Required(ErrorMessage = "Item is required.")]
        public string Item { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
    }
}
