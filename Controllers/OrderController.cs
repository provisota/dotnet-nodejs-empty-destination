using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyProject.Services;
using MyProject.Models;

namespace MyProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(new { Success = true, Data = orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred while retrieving orders.", Error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] OrderUpdateModel updateModel)
        {
            if (id == Guid.Empty || updateModel == null)
            {
                return BadRequest(new { Success = false, Message = "Invalid order ID or payload." });
            }

            try
            {
                var updatedOrder = await _orderService.UpdateOrderAsync(id, updateModel);
                if (updatedOrder == null)
                {
                    return NotFound(new { Success = false, Message = "Order not found." });
                }

                return Ok(new { Success = true, Data = updatedOrder });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = "An error occurred while updating the order.", Error = ex.Message });
            }
        }
    }
}
