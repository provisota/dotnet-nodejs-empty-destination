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
            _orderRepository = orderRepository;
        }

        public async Task<OrderDto> GetOrderByIdAsync(int orderId)
        {
            if (orderId <= 0) throw new ArgumentException("Invalid order ID.");

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null) throw new NotFoundException("Order not found.");

            // Map the entity to DTO (assuming a mapping method exists)
            return MapToDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllOrdersAsync();

            // Map entities to DTOs
            return orders.Select(order => MapToDto(order));
        }

        public async Task CreateOrderAsync(OrderCreateRequest request)
        {
            if (request == null) throw new ArgumentException("Null request.");

            var order = new Order
            {
                Item = request.Item,
                Quantity = request.Quantity
            };

            await _orderRepository.AddOrderAsync(order);
        }

        public async Task UpdateOrderAsync(int orderId, OrderUpdateRequest request)
        {
            if (orderId <= 0 || request == null) throw new ArgumentException("Invalid input.");

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null) throw new NotFoundException("Order not found.");

            // Update fields
            order.Item = request.Item ?? order.Item;
            order.Quantity = request.Quantity ?? order.Quantity;

            await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task DeleteOrderAsync(int orderId)
        {
            if (orderId <= 0) throw new ArgumentException("Invalid order ID.");

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null) throw new NotFoundException("Order not found.");

            await _orderRepository.DeleteOrderAsync(orderId);
        }

        private OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity
            };
        }
    }

    // Example models and exceptions (placeholders, adapt as needed)
    public interface IOrderRepository
    {
        Task<Order> GetOrderByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task AddOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(int orderId);
    }

    public class Order
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderCreateRequest
    {
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderUpdateRequest
    {
        public string Item { get; set; }
        public int? Quantity { get; set; }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
