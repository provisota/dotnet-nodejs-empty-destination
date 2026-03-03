using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using YourProjectName.Services;
using YourProjectName.Models;

namespace YourProjectName.Controllers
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            try
            {
                var orderDetails = await _orderService.GetOrderDetailsAsync(id);
                if (orderDetails == null)
                {
                    return NotFound(new { Message = $"Order with ID {id} not found." });
                }
                return Ok(orderDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while processing the request.", Error = ex.Message });
            }
        }
    }
}
