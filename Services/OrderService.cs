using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        // Retrieve All Orders
        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _orderRepository.GetAllOrdersAsync();
        }

        // Retrieve an Order by ID
        public async Task<Order> GetOrderById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Order ID must be greater than zero.", nameof(id));

            return await _orderRepository.GetOrderByIdAsync(id);
        }

        // Update an Order
        public async Task<Order> UpdateOrder(Order updatedOrder)
        {
            if (updatedOrder == null)
                throw new ArgumentNullException(nameof(updatedOrder));

            var existingOrder = await _orderRepository.GetOrderByIdAsync(updatedOrder.Id);
            if (existingOrder == null)
                throw new InvalidOperationException("Order not found.");

            // Update properties (can include business logic here)
            existingOrder.Status = updatedOrder.Status;
            existingOrder.Description = updatedOrder.Description;

            return await _orderRepository.UpdateOrderAsync(existingOrder);
        }
    }

    // Dummy interfaces and classes for context
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order> GetOrderByIdAsync(int id);
        Task<Order> UpdateOrderAsync(Order order);
    }

    public class Order
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
    }
}
