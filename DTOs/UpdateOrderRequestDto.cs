using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    /// <summary>
    /// Data Transfer Object defining the request body for updating orders.
    /// </summary>
    public class UpdateOrderRequestDto
    {
        /// <summary>
        /// Gets or sets the item name for the order update.
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Item { get; set; }

        /// <summary>
        /// Gets or sets the quantity for the order update.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }
    }
}
