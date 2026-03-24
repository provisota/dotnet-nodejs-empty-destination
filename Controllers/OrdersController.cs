using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using YourProjectName.DTOs;
using YourProjectName.Services;

namespace YourProjectName.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdOrder = await _orderService.CreateOrderAsync(orderDto);

                return CreatedAtAction(nameof(CreateOrder), new { id = createdOrder.Id }, createdOrder);
            }
            catch (OrderCreationException ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}
