using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(OrderRequestDto request)
        {
            // Validate input
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Request cannot be null.");
            }

            if (string.IsNullOrEmpty(request.CustomerName) || request.Items == null || request.Items.Count == 0)
            {
                throw new ArgumentException("Invalid order request: Customer name and items are required.", nameof(request));
            }

            // Map DTO to entity
            var entity = new Order
            {
                CustomerName = request.CustomerName,
                OrderDate = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            foreach (var itemDto in request.Items)
            {
                entity.Items.Add(new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice
                });
            }

            // Interact with the repository layer
            var createdOrder = await _orderRepository.CreateOrderAsync(entity);

            if (createdOrder == null)
            {
                throw new InvalidOperationException("Failed to create the order due to a repository error.");
            }

            // Map entity to response DTO
            var response = new OrderResponseDto
            {
                OrderId = createdOrder.OrderId,
                CustomerName = createdOrder.CustomerName,
                OrderDate = createdOrder.OrderDate,
                Items = new List<OrderItemResponseDto>()
            };

            foreach (var orderItem in createdOrder.Items)
            {
                response.Items.Add(new OrderItemResponseDto
                {
                    ProductId = orderItem.ProductId,
                    Quantity = orderItem.Quantity,
                    UnitPrice = orderItem.UnitPrice,
                    TotalPrice = orderItem.Quantity * orderItem.UnitPrice
                });
            }

            return response;
        }
    }

    // Example DTOs for completeness
    public class OrderRequestDto
    {
        public string CustomerName { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItemResponseDto> Items { get; set; }
    }

    public class OrderItemResponseDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }

    // Example entity for completeness
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> Items { get; set; }
    }

    public class OrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // Example repository interface for completeness
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
    }

    // Example service interface for completeness
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(OrderRequestDto request);
    }
}
