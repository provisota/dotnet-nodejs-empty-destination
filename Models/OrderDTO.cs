using System;

namespace Models
{
    /// <summary>
    /// Data Transfer Object for representing orders during migration.
    /// </summary>
    public class OrderDTO
    {
        /// <summary>
        /// Gets or sets the unique identifier of the order.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the item in the order.
        /// </summary>
        public string Item { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the item in the order.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Convert an order entity to an OrderDTO.
        /// </summary>
        /// <param name="order">The order entity to convert.</param>
        /// <returns>The mapped OrderDTO.</returns>
        public static OrderDTO MapFromEntity(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            return new OrderDTO
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity
            };
        }
    }

    // Example entity class for migration.
    public class Order
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }
}
