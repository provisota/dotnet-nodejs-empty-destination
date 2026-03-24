using System;

namespace DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }

        public OrderDTO() {}

        public OrderDTO(int id, string item, int quantity)
        {
            Id = id;
            Item = item;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"OrderDTO [Id={Id}, Item={Item}, Quantity={Quantity}]";
        }
    }
}
