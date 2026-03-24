using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<User> CreateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email is required.");

            if (await _userRepository.EmailExists(user.Email))
                throw new InvalidOperationException("Email already exists.");

            return await _userRepository.CreateUser(user);
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _userRepository.ListUsers();
        }

        public async Task<User> GetUserById(int userId)
        {
            var user = await _userRepository.GetUserById(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            return user;
        }

        public async Task<User> UpdateUser(int userId, UserUpdateDto userUpdateDto)
        {
            if (userUpdateDto == null)
                throw new ArgumentNullException(nameof(userUpdateDto));

            var existingUser = await _userRepository.GetUserById(userId);
            if (existingUser == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            if (!string.IsNullOrWhiteSpace(userUpdateDto.Email) && userUpdateDto.Email != existingUser.Email)
            {
                if (await _userRepository.EmailExists(userUpdateDto.Email))
                    throw new InvalidOperationException("Email already exists.");
            }

            existingUser.Name = userUpdateDto.Name ?? existingUser.Name;
            existingUser.Email = userUpdateDto.Email ?? existingUser.Email;

            return await _userRepository.UpdateUser(existingUser);
        }

        public async Task DeleteUser(int userId)
        {
            var user = await _userRepository.GetUserById(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            await _userRepository.DeleteUser(userId);
        }
    }

    // Supporting interfaces and DTOs (assumed to exist as part of the project)

    public interface IUserRepository
    {
        Task<bool> EmailExists(string email);
        Task<User> CreateUser(User user);
        Task<IEnumerable<User>> ListUsers();
        Task<User> GetUserById(int userId);
        Task<User> UpdateUser(User user);
        Task DeleteUser(int userId);
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class UserUpdateDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
