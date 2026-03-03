using Xunit;
using Moq;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using YourNamespace.Controllers;
using YourNamespace.Services;
using YourNamespace.Models;

namespace YourNamespace.Tests
{
    public class OrderControllerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly OrderController _orderController;

        public OrderControllerTests()
        {
            _mockOrderService = new Mock<IOrderService>();
            _orderController = new OrderController(_mockOrderService.Object);
        }

        [Fact]
        public void GetOrders_ReturnsOkResult_WithListOfOrders()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order { Id = 1, ProductName = "Product A", Quantity = 5 },
                new Order { Id = 2, ProductName = "Product B", Quantity = 10 }
            };
            _mockOrderService.Setup(service => service.GetOrders()).Returns(orders);

            // Act
            var result = _orderController.GetOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<Order>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public void GetOrders_ReturnsOkResult_WithEmptyList()
        {
            // Arrange
            _mockOrderService.Setup(service => service.GetOrders()).Returns(new List<Order>());

            // Act
            var result = _orderController.GetOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<Order>>(okResult.Value);
            Assert.Empty(returnValue);
        }

        [Fact]
        public void GetOrders_ReturnsInternalServerError_OnServiceException()
        {
            // Arrange
            _mockOrderService.Setup(service => service.GetOrders()).Throws(new Exception("Service error"));

            // Act
            var result = _orderController.GetOrders();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, objectResult.StatusCode);
        }

        [Fact]
        public void IntegrationTest_GetOrders_ShouldInteractWithMockDatabaseCorrectly()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order { Id = 1, ProductName = "Product C", Quantity = 3 },
                new Order { Id = 2, ProductName = "Product D", Quantity = 7 }
            };

            _mockOrderService.Setup(service => service.GetOrders()).Returns(orders);

            // Act
            var result = _orderController.GetOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<Order>>(okResult.Value);
            Assert.Collection(returnValue,
                order => Assert.Equal("Product C", order.ProductName),
                order => Assert.Equal("Product D", order.ProductName));
        }
    }
}
