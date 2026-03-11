using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using MyProject.Services;
using MyProject.Models;

namespace MyProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("users")]
        public IActionResult CreateUser(UserCreationDto userCreationDto)
        {
            try
            {
                var createdUser = _userService.CreateUser(userCreationDto);
                return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("users")]
        public IActionResult GetUsers()
        {
            try
            {
                var users = _userService.GetAllUsers();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("users/{id}")]
        public IActionResult GetUserById(Guid id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound(new { message = "User not found." });
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut]
        [Route("users/{id}")]
        public IActionResult UpdateUser(Guid id, UserUpdateDto userUpdateDto)
        {
            try
            {
                var updatedUser = _userService.UpdateUser(id, userUpdateDto);
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete]
        [Route("users/{id}")]
        public IActionResult DeleteUser(Guid id)
        {
            try
            {
                var isDeleted = _userService.DeleteUserById(id);
                if (!isDeleted)
                {
                    return NotFound(new { message = "User not found." });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
