using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Create a new user.
        /// </summary>
        /// <param name="userCreateDto">The details of the user to create.</param>
        /// <returns>A confirmation response.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _userService.CreateUser(userCreateDto);
                return CreatedAtAction(nameof(GetUserById), new { userId = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieve all users.
        /// </summary>
        /// <returns>The list of all users.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsers();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieve details of a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user to retrieve.</param>
        /// <returns>The user details.</returns>
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(Guid userId)
        {
            try
            {
                var user = await _userService.GetUserById(userId);
                if (user == null)
                    return NotFound();

                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing user.
        /// </summary>
        /// <param name="userId">The ID of the user to update.</param>
        /// <param name="updateUserDto">The updated details of the user.</param>
        /// <returns>A confirmation response.</returns>
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(Guid userId, [FromBody] UserUpdateDto updateUserDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _userService.UpdateUser(userId, updateUserDto);
                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a user.
        /// </summary>
        /// <param name="userId">The ID of the user to delete.</param>
        /// <returns>A confirmation response.</returns>
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(Guid userId)
        {
            try
            {
                var isDeleted = await _userService.DeleteUser(userId);
                if (!isDeleted)
                    return NotFound();

                return Ok(new { ok = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

// Supporting DTOs and Service Interface (assumed implementation)
public interface IUserService
{
    Task<UserDto> CreateUser(UserCreateDto userCreateDto);
    Task<IEnumerable<UserDto>> GetAllUsers();
    Task<UserDto> GetUserById(Guid userId);
    Task<UserDto> UpdateUser(Guid userId, UserUpdateDto updateUserDto);
    Task<bool> DeleteUser(Guid userId);
}

public class UserCreateDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    // Other validation attributes...
}

public class UserUpdateDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    // Other validation attributes...
}

public class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
