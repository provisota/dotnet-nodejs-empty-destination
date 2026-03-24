namespace Repositories
{
    /// <summary>
    /// Interface to define the contract for database operations related to orders.
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Adds a new order to the database.
        /// </summary>
        /// <param name="order">The order to add.</param>
        void AddOrder(Order order);
    }

    /// <summary>
    /// Placeholder Order class for demonstration.
    /// In actual implementation, replace with the real Order model if it exists.
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
    }
}
