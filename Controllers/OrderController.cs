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

        [HttpPost]
        [Route("/api/orders")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDTO order)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid data.");
            }

            try
            {
                var createdOrder = await _orderService.CreateOrderAsync(order);
                return CreatedAtAction(nameof(GetOrder), new { orderId = createdOrder.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while creating the order.");
            }
        }

        [HttpGet]
        [Route("/api/orders")]
        public async Task<IActionResult> ListOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving orders.");
            }
        }

        [HttpGet]
        [Route("/api/orders/{orderId}")]
        public async Task<IActionResult> GetOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return BadRequest("Invalid order ID.");
            }

            try
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);
                if (order == null)
                {
                    return NotFound("Order not found.");
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving the order.");
            }
        }

        [HttpPut]
        [Route("/api/orders/{orderId}")]
        public async Task<IActionResult> UpdateOrder(string orderId, [FromBody] OrderDTO updatedOrder)
        {
            if (string.IsNullOrEmpty(orderId) || !ModelState.IsValid)
            {
                return BadRequest("Invalid data.");
            }

            try
            {
                var existingOrder = await _orderService.GetOrderByIdAsync(orderId);
                if (existingOrder == null)
                {
                    return NotFound("Order not found.");
                }

                await _orderService.UpdateOrderAsync(orderId, updatedOrder);
                return Ok("Order updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the order.");
            }
        }

        [HttpDelete]
        [Route("/api/orders/{orderId}")]
        public async Task<IActionResult> DeleteOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return BadRequest("Invalid order ID.");
            }

            try
            {
                var existingOrder = await _orderService.GetOrderByIdAsync(orderId);
                if (existingOrder == null)
                {
                    return NotFound("Order not found.");
                }

                await _orderService.DeleteOrderAsync(orderId);
                return Ok("Order deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while deleting the order.");
            }
        }
    }
}
