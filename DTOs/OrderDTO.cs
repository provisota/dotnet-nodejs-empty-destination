using System;

namespace DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }

        // Method to map Order entity to OrderDTO
        public static OrderDTO FromEntity(Order order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            return new OrderDTO
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity
            };
        }
    }

    // Assuming the existence of an Order entity class for illustration purposes
    public class Order
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }
}
