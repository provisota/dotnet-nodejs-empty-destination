using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Repositories;

namespace Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(UserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<UserDTO> GetUserByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            try
            {
                var user = await _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    throw new KeyNotFoundException("User not found.");
                }
                return MapToUserDTO(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving user by ID {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetAllUsersAsync();
                return users.Select(MapToUserDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all users.");
                throw;
            }
        }

        public async Task CreateUserAsync(UserDTO userDto)
        {
            if (userDto == null)
            {
                throw new ArgumentNullException(nameof(userDto));
            }

            try
            {
                if (!(await _userRepository.CheckEmailUniquenessAsync(userDto.Email)))
                {
                    throw new InvalidOperationException("The provided email address is already in use.");
                }

                var user = MapToUserEntity(userDto);
                await _userRepository.CreateUserAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new user.");
                throw;
            }
        }

        public async Task UpdateUserAsync(int id, UserDTO userDto)
        {
            if (id <= 0 || userDto == null)
            {
                throw new ArgumentException("Invalid input.");
            }

            try
            {
                var user = await _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    throw new KeyNotFoundException("User not found.");
                }

                if (!(await _userRepository.CheckEmailUniquenessAsync(userDto.Email)) && user.Email != userDto.Email)
                {
                    throw new InvalidOperationException("The provided email address is already in use.");
                }

                user.Email = userDto.Email;
                user.Name = userDto.Name;

                await _userRepository.UpdateUserAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating user with ID {Id}", id);
                throw;
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            try
            {
                await _userRepository.DeleteUserAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting user with ID {Id}", id);
                throw;
            }
        }

        private UserDTO MapToUserDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        private User MapToUserEntity(UserDTO userDto)
        {
            return new User
            {
                Name = userDto.Name,
                Email = userDto.Email
            };
        }
    }

    public class UserDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
