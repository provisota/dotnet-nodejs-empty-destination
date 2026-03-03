namespace DTOs
{
    /// <summary>
    /// Data Transfer Object for Create Order Response.
    /// </summary>
    public class CreateOrderResponseDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the order.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the item description of the order.
        /// </summary>
        public string Item { get; set; }

        /// <summary>
        /// Gets or sets the quantity of the item in the order.
        /// </summary>
        public int Quantity { get; set; }
    }
}
