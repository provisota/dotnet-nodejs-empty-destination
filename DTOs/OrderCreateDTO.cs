using System.ComponentModel.DataAnnotations;

namespace YourNamespace.DTOs
{
    /// <summary>
    /// Data Transfer Object for creating an order.
    /// </summary>
    public class OrderCreateDTO
    {
        /// <summary>
        /// The item being ordered.
        /// </summary>
        [Required]
        public string Item { get; set; }

        /// <summary>
        /// The quantity of the item being ordered.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }
    }
}
