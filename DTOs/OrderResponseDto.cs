namespace DTOs
{
    /// <summary>
    /// Represents the data transfer object for outgoing responses after an order is created.
    /// </summary>
    public class OrderResponseDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the order.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the item associated with the order.
        /// </summary>
        public string Item { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the item.
        /// </summary>
        public int Quantity { get; set; }
    }
}
