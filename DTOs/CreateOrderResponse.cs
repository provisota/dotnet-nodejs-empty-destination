namespace DTOs
{
    /// <summary>
    /// Represents the response payload for creating an order.
    /// </summary>
    public class CreateOrderResponse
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
        /// Gets or sets the quantity of the item ordered.
        /// </summary>
        public int Quantity { get; set; }
    }
}
