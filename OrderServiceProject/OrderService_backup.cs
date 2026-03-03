using System;
using System.Collections.Generic;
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

        public async Task<OrderResponse> GetOrderById(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Order ID must be greater than 0.");

            var order = await _orderRepository.GetOrderById(orderId);

            if (order == null)
                throw new NotFoundException("Order not found.");

            return new OrderResponse
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity
            };
        }

        public async Task<IEnumerable<OrderResponse>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();

            var orderResponses = new List<OrderResponse>();

            foreach (var order in orders)
            {
                orderResponses.Add(new OrderResponse
                {
                    Id = order.Id,
                    Item = order.Item,
                    Quantity = order.Quantity
                });
            }

            return orderResponses;
        }

        public async Task<OrderResponse> CreateOrder(OrderCreateRequest request)
        {
            if (request == null)
                throw new ArgumentException("Request cannot be null.");

            var order = new Order
            {
                Item = request.Item,
                Quantity = request.Quantity
            };

            var createdOrder = await _orderRepository.AddOrder(order);

            return new OrderResponse
            {
                Id = createdOrder.Id,
                Item = createdOrder.Item,
                Quantity = createdOrder.Quantity
            };
        }

        public async Task UpdateOrder(int orderId, OrderUpdateRequest request)
        {
            if (orderId <= 0 || request == null)
                throw new ArgumentException("Invalid arguments.");

            var existingOrder = await _orderRepository.GetOrderById(orderId);

            if (existingOrder == null)
                throw new NotFoundException("Order not found.");

            existingOrder.Item = request.Item ?? existingOrder.Item;
            existingOrder.Quantity = request.Quantity != null ? request.Quantity.Value : existingOrder.Quantity;

            await _orderRepository.UpdateOrder(existingOrder);
        }

        public async Task DeleteOrder(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Order ID must be greater than 0.");

            var existingOrder = await _orderRepository.GetOrderById(orderId);

            if (existingOrder == null)
                throw new NotFoundException("Order not found.");

            await _orderRepository.DeleteOrder(orderId);
        }
    }

    public interface IOrderRepository
    {
        Task<Order> GetOrderById(int orderId);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order> AddOrder(Order order);
        Task UpdateOrder(Order order);
        Task DeleteOrder(int orderId);
    }

    public class Order
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderResponse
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
        public string? Item { get; set; }
        public int? Quantity { get; set; }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
