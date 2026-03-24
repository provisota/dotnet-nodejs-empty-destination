namespace Repositories
{
    /// <summary>
    /// Interface for repository operations related to Order entity.
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Retrieves an order by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the order.</param>
        /// <returns>The order matching the identifier, or null if not found.</returns>
        Order GetOrderById(int id);

        /// <summary>
        /// Deletes an order by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the order to delete.</param>
        void DeleteOrder(int id);
    }

    /// <summary>
    /// Placeholder for the Order entity.
    /// Replace or customize this class as per project needs.
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
