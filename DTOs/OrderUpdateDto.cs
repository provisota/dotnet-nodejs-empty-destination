using System;
using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class OrderUpdateDto
    {
        [Required(ErrorMessage = "OrderId is required.")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "CustomerName is required.")]
        [MaxLength(100, ErrorMessage = "CustomerName cannot exceed 100 characters.")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "TotalAmount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "TotalAmount must be greater than zero.")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression("^(Pending|Confirmed|Shipped|Delivered|Cancelled)$", ErrorMessage = "Invalid status value.")]
        public string Status { get; set; }

        [MaxLength(500, ErrorMessage = "Comments cannot exceed 500 characters.")]
        public string Comments { get; set; }
    }
}
