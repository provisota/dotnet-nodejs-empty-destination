using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class OrderUpdateRequest
    {
        [Required]
        public string Item { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
