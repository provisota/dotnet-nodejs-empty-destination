namespace Services
{
    /// <summary>
    /// Interface defining the contract for order-related business logic.
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Creates a new order.
        /// </summary>
        /// <param name="order">Details of the order to create.</param>
        /// <returns>A boolean indicating the success of the operation.</returns>
        bool CreateOrder(object order);
    }
}
