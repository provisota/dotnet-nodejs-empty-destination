using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("item")]
        [Required]
        [MaxLength(255)]
        public string Item { get; set; }

        [Column("quantity")]
        [Required]
        public int Quantity { get; set; }
    }
}
