using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost]
        [Route("users")]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return UnprocessableEntity(ModelState);
                }

                var result = await _userService.CreateUserAsync(userCreateDto);
                return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, result);
            }
            catch (UserConflictException ex)
            {
                _logger.LogWarning(ex, "User conflict detected.");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        [HttpGet]
        [Route("users")]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await _userService.GetUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        [HttpGet]
        [Route("users/{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "User ID must be a positive integer." });
                }

                var user = await _userService.GetUserByIdAsync(id);

                if (user == null)
                {
                    return NotFound(new { message = "User not found." });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by ID.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        [HttpPut]
        [Route("users/{id}")]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] UserUpdateDto userUpdateDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "User ID must be a positive integer." });
                }

                if (!ModelState.IsValid)
                {
                    return UnprocessableEntity(ModelState);
                }

                var updatedUser = await _userService.UpdateUserAsync(id, userUpdateDto);
                return Ok(updatedUser);
            }
            catch (UserNotFoundException ex)
            {
                _logger.LogWarning(ex, "User not found during update.");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }

        [HttpDelete]
        [Route("users/{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "User ID must be a positive integer." });
                }

                await _userService.DeleteUserAsync(id);
                return Ok(new { ok = true });
            }
            catch (UserNotFoundException ex)
            {
                _logger.LogWarning(ex, "User not found during deletion.");
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user.");
                return StatusCode(500, new { message = "An error occurred while processing your request." });
            }
        }
    }

    // Placeholder interfaces and DTOs until real implementations are made.
    public interface IUserService
    {
        Task<UserDto> CreateUserAsync(UserCreateDto userCreateDto);
        Task<IEnumerable<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserByIdAsync(int id);
        Task<UserDto> UpdateUserAsync(int id, UserUpdateDto userUpdateDto);
        Task DeleteUserAsync(int id);
    }

    public class UserCreateDto
    {
        // Properties like Name, Email, etc.
    }

    public class UserUpdateDto
    {
        // Properties like Name, Email, etc.
    }

    public class UserDto
    {
        public int Id { get; set; }
        // Other user properties.
    }

    public class UserConflictException : Exception
    {
        public UserConflictException(string message) : base(message) { }
    }

    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message) : base(message) { }
    }
}
