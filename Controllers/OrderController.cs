using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder(Guid orderId)
        {
            if (orderId == Guid.Empty)
            {
                return BadRequest("Invalid order ID.");
            }

            var order = await _orderService.GetOrder(orderId);
            if (order == null)
            {
                return NotFound("Order not found.");
            }

            return Ok(order);
        }

        [HttpPut("{orderId}")]
        public async Task<IActionResult> UpdateOrder(Guid orderId, [FromBody] UpdateOrderRequest request)
        {
            if (orderId == Guid.Empty || request == null)
            {
                return BadRequest("Invalid input.");
            }

            try
            {
                var updatedOrder = await _orderService.UpdateOrder(orderId, request);
                if (updatedOrder == null)
                {
                    return NotFound("Order not found.");
                }

                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid input.");
            }

            try
            {
                var createdOrder = await _orderService.CreateOrder(request);
                return CreatedAtAction(nameof(GetOrder), new { orderId = createdOrder.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrders();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred: " + ex.Message);
            }
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(Guid orderId)
        {
            if (orderId == Guid.Empty)
            {
                return BadRequest("Invalid order ID.");
            }

            try
            {
                var isDeleted = await _orderService.DeleteOrder(orderId);
                if (!isDeleted)
                {
                    return NotFound("Order not found.");
                }

                return Ok("Order deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred: " + ex.Message);
            }
        }
    }

    // Example request classes
    public class UpdateOrderRequest
    {
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateOrderRequest
    {
        public string Item { get; set; }
        public int Quantity { get; set; }
    }

    // Example service interface
    public interface IOrderService
    {
        Task<Order> GetOrder(Guid orderId);
        Task<Order> UpdateOrder(Guid orderId, UpdateOrderRequest request);
        Task<Order> CreateOrder(CreateOrderRequest request);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<bool> DeleteOrder(Guid orderId);
    }

    // Example order class
    public class Order
    {
        public Guid Id { get; set; }
        public string Item { get; set; }
        public int Quantity { get; set; }
    }
}
