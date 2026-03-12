using System;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class OrderUpdateRequest
    {
        [Required(ErrorMessage = "Order ID is required")]
        public string OrderId { get; set; }

        [Required(ErrorMessage = "Customer ID is required")]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = "Order status is required")]
        [RegularExpression("^(Pending|Completed|Cancelled)$", ErrorMessage = "Order status must be one of: Pending, Completed, Cancelled")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Updated by user ID is required")]
        public string UpdatedBy { get; set; }

        [Required(ErrorMessage = "Updated timestamp is required")]
        public DateTime UpdatedAt { get; set; }
    }
}
