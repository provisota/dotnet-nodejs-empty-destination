using System;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class UpdateOrderRequest
    {
        [Required]
        public int OrderId { get; set; }

        [MaxLength(100)]
        public string CustomerName { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? TotalAmount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        [MaxLength(255)]
        public string Notes { get; set; }
    }
}
