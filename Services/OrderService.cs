using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyProject.Models;  // Assuming Models contain Order, OrderCreateRequest, OrderUpdateRequest
using MyProject.Repositories;  // Assuming Repositories contain OrderRepository

namespace MyProject.Services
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
            if (orderId <= 0)
            {
                throw new ArgumentException("Invalid order ID.", nameof(orderId));
            }

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            return new OrderDto
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity,
                Price = order.Price,
                CreatedAt = order.CreatedAt
            };
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllOrdersAsync();

            return orders.Select(order => new OrderDto
            {
                Id = order.Id,
                Item = order.Item,
                Quantity = order.Quantity,
                Price = order.Price,
                CreatedAt = order.CreatedAt
            });
        }

        public async Task CreateOrderAsync(OrderCreateRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (string.IsNullOrWhiteSpace(request.Item) || request.Quantity <= 0 || request.Price <= 0)
            {
                throw new ArgumentException("Invalid input data.");
            }

            var order = new Order
            {
                Item = request.Item,
                Quantity = request.Quantity,
                Price = request.Price,
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepository.AddOrderAsync(order);
        }

        public async Task UpdateOrderAsync(int orderId, OrderUpdateRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (orderId <= 0 || string.IsNullOrWhiteSpace(request.Item) || request.Quantity <= 0 || request.Price <= 0)
            {
                throw new ArgumentException("Invalid input data.");
            }

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            order.Item = request.Item;
            order.Quantity = request.Quantity;
            order.Price = request.Price;

            await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task DeleteOrderAsync(int orderId)
        {
            if (orderId <= 0)
            {
                throw new ArgumentException("Invalid order ID.", nameof(orderId));
            }

            var order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            await _orderRepository.DeleteOrderAsync(orderId);
        }
    }
}
