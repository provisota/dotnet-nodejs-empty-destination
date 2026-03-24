using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using ExampleNamespace.Services;
using ExampleNamespace.Models;

namespace ExampleNamespace.Controllers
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

        [HttpPost("orders")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest orderRequest)
        {
            if (orderRequest == null || !ModelState.IsValid)
            {
                return BadRequest("Invalid order request.");
            }

            try
            {
                var result = await _orderService.ProcessOrderAsync(orderRequest);
                if (result.IsSuccess)
                {
                    return Ok(result.Response);
                }
                return StatusCode((int)result.StatusCode, result.ErrorMessage);
            }
            catch (Exception ex)
            {
                // Log exception (logging mechanism assumed to be in place)
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
