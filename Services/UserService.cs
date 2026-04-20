using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOrderRepository _orderRepository;

        public UserService(IUserRepository userRepository, IOrderRepository orderRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        public async Task<UserDTO> CreateUserAsync(UserDTO userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            // Validate email uniqueness
            if (await _userRepository.EmailExistsAsync(userDto.Email))
            {
                throw new ConflictException("Email address already exists.");
            }

            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                DateCreated = DateTime.UtcNow
            };

            await _userRepository.AddUserAsync(user);
            return MapToDTO(user);
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userDtos = new List<UserDTO>();

            foreach (var user in users)
            {
                userDtos.Add(MapToDTO(user));
            }

            return userDtos;
        }

        public async Task<UserDTO> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            return MapToDTO(user);
        }

        public async Task<UserDTO> UpdateUserAsync(int userId, UserDTO userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            user.Name = userDto.Name;
            user.Email = userDto.Email;
            await _userRepository.UpdateUserAsync(user);

            return MapToDTO(user);
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);

            foreach (var order in orders)
            {
                await _orderRepository.DeleteOrderAsync(order.Id);
            }

            await _userRepository.DeleteUserAsync(userId);
        }

        private UserDTO MapToDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                DateCreated = user.DateCreated
            };
        }
    }

    // Supporting DTOs and exceptions classes
    public class UserDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task AddUserAsync(User user);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int userId);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int userId);
    }

    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task DeleteOrderAsync(int orderId);
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) {}
    }

    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) {}
    }
}
