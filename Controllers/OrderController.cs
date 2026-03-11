using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                // Log Exception
                return StatusCode(500, new { message = "An error occurred while retrieving orders.", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid order ID." });
                }

                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound(new { message = "Order not found." });
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                // Log Exception
                return StatusCode(500, new { message = "An error occurred while retrieving the order.", error = ex.Message });
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderUpdateModel orderUpdateModel)
        {
            try
            {
                if (id <= 0 || orderUpdateModel == null)
                {
                    return BadRequest(new { message = "Invalid input." });
                }

                var updatedOrder = await _orderService.UpdateOrderAsync(id, orderUpdateModel);
                if (updatedOrder == null)
                {
                    return NotFound(new { message = "Order not found." });
                }

                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                // Log Exception
                return StatusCode(500, new { message = "An error occurred while updating the order.", error = ex.Message });
            }
        }
    }
}
