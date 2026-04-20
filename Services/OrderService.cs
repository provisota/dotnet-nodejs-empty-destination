// OrderService.cs

using System;
using System.Collections.Generic;
using System.Linq;
using DTOs;
using Models;
using Repositories;

namespace Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        // Create Order
        public OrderDTO CreateOrder(OrderDTO orderDto)
        {
            if (orderDto == null)
            {
                throw new ArgumentNullException(nameof(orderDto));
            }

            // Validate the order details (business rules can be expanded here)
            if (string.IsNullOrEmpty(orderDto.CustomerName))
            {
                throw new ArgumentException("Customer name is required.");
            }

            var order = new Order
            {
                CustomerName = orderDto.CustomerName,
                OrderDate = orderDto.OrderDate,
                TotalAmount = orderDto.TotalAmount,
                Items = orderDto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            var createdOrder = _orderRepository.Add(order);

            return new OrderDTO
            {
                Id = createdOrder.Id,
                CustomerName = createdOrder.CustomerName,
                OrderDate = createdOrder.OrderDate,
                TotalAmount = createdOrder.TotalAmount,
                Items = createdOrder.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }

        // Retrieve All Orders
        public IEnumerable<OrderDTO> GetAllOrders()
        {
            var orders = _orderRepository.GetAllOrders();
            return orders.Select(o => new OrderDTO
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Items = o.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            });
        }

        // Retrieve Order Details
        public OrderDTO GetOrderDetails(int orderId)
        {
            var order = _orderRepository.GetOrderById(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            return new OrderDTO
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }

        // Update Order
        public OrderDTO UpdateOrder(int orderId, OrderDTO orderDto)
        {
            var existingOrder = _orderRepository.GetOrderById(orderId);
            if (existingOrder == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }

            // Validate input data
            if (string.IsNullOrEmpty(orderDto.CustomerName))
            {
                throw new ArgumentException("Customer name is required.");
            }

            existingOrder.CustomerName = orderDto.CustomerName;
            existingOrder.OrderDate = orderDto.OrderDate;
            existingOrder.TotalAmount = orderDto.TotalAmount;

            existingOrder.Items = orderDto.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList();

            var updatedOrder = _orderRepository.Update(existingOrder);

            return new OrderDTO
            {
                Id = updatedOrder.Id,
                CustomerName = updatedOrder.CustomerName,
                OrderDate = updatedOrder.OrderDate,
                TotalAmount = updatedOrder.TotalAmount,
                Items = updatedOrder.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }

        // Delete Order
        public void DeleteOrder(int orderId)
        {
            var existingOrder = _orderRepository.GetOrderById(orderId);
            if (existingOrder == null)
            {
                throw new KeyNotFoundException("Order not found.");
            }
            _orderRepository.Delete(orderId);
        }
    }
}
