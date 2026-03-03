using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IOrderRepository orderRepository, ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<OrderDto> GetOrderDetailsAsync(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
            {
                _logger.LogError("Invalid orderId provided.");
                throw new ArgumentException("Order ID cannot be null or empty.", nameof(orderId));
            }

            try
            {
                var orderEntity = await _orderRepository.GetOrderByIdAsync(orderId);

                if (orderEntity == null)
                {
                    _logger.LogWarning("Order with ID {OrderId} not found.", orderId);
                    throw new KeyNotFoundException("Order not found.");
                }

                return MapToOrderDto(orderEntity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving order details for ID {OrderId}.", orderId);
                throw;
            }
        }

        private OrderDto MapToOrderDto(OrderEntity orderEntity)
        {
            if (orderEntity == null) throw new ArgumentNullException(nameof(orderEntity));

            return new OrderDto
            {
                Id = orderEntity.Id,
                CustomerName = orderEntity.CustomerName,
                TotalAmount = orderEntity.TotalAmount,
                OrderDate = orderEntity.OrderDate,
                Items = orderEntity.Items
            };
        }
    }

    // Dependency Injection registration for this service.
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOrderService(this IServiceCollection services)
        {
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<OrderService>();
            return services;
        }
    }

    // DTO class for order representation.
    public class OrderDto
    {
        public string Id { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
