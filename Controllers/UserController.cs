using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using MyProjectNamespace.Services;
using MyProjectNamespace.Models;

namespace MyProjectNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        [HttpGet("{id}")]
        public IActionResult GetUser([FromRoute][Required] int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID provided.");
            }

            var user = _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound(new { Message = "User not found." });
            }

            return Ok(user);
        }
    }
}
