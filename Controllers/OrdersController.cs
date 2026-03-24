using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Controllers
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

        [HttpGet]
        public IActionResult GetOrders()
        {
            try
            {
                var orders = _orderService.GetAllOrders();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                // Log the exception (logging to be handled by a logging service or middleware)
                return StatusCode(500, new { Error = "An error occurred while processing your request." });
            }
        }
    }

    // Hypothetical IOrderService interface definition, should be implemented elsewhere
    public interface IOrderService
    {
        IEnumerable<object> GetAllOrders();
    }
}
