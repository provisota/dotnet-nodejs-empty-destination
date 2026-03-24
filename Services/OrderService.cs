using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

        // Retrieve Orders Functionality
        public async Task<IEnumerable<Order>> GetOrdersAsync(CancellationToken cancellationToken, Func<Order, bool> filter = null)
        {
            var orders = await _orderRepository.GetAllAsync(cancellationToken);
            return filter != null ? orders.Where(filter) : orders;
        }

        // Update Order Functionality
        public async Task UpdateOrderAsync(Guid orderId, Order updatedOrder, CancellationToken cancellationToken)
        {
            if (updatedOrder == null) throw new ArgumentNullException(nameof(updatedOrder));

            var existingOrder = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (existingOrder == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }

            // Validate and update fields here according to business logic
            existingOrder.Status = updatedOrder.Status;
            existingOrder.Amount = updatedOrder.Amount;

            await _orderRepository.UpdateAsync(existingOrder, cancellationToken);
        }
    }

    // Repository Interface for Dependency Inversion
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken);
        Task<Order> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task UpdateAsync(Order order, CancellationToken cancellationToken);
    }

    public class Order
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }
    }
}
