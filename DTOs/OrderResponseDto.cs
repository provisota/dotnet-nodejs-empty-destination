namespace DTOs
{
    /// <summary>
    /// Data Transfer Object for the response body of the 'Update Order' endpoint.
    /// </summary>
    public class OrderResponseDto
    {
        /// <summary>
        /// Gets or sets the order identifier.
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
