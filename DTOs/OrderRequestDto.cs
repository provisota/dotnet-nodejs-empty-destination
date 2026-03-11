using System;
using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class OrderRequestDto
    {
        [Required(ErrorMessage = "Item is required.")]
        public string Item { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }
    }
}
