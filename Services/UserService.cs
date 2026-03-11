using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public interface IUserService
    {
        List<UserDto> GetAllUsers();
        UserDto GetUserById(Guid userId);
        void CreateUser(UserDto userDto);
        void UpdateUser(Guid userId, UserDto userDto);
        void DeleteUserById(Guid userId);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<UserDto> GetAllUsers()
        {
            var users = _userRepository.GetAll();
            if (users == null || !users.Any())
                throw new Exception("No users found.");

            return users.Select(user => MapToDto(user)).ToList();
        }

        public UserDto GetUserById(Guid userId)
        {
            var user = _userRepository.GetById(userId);
            if (user == null)
                throw new Exception("User not found.");

            return MapToDto(user);
        }

        public void CreateUser(UserDto userDto)
        {
            ValidateUserDto(userDto);

            var emailExists = _userRepository.GetByEmail(userDto.Email) != null;
            if (emailExists)
                throw new Exception("A user with this email already exists.");

            var user = MapToEntity(userDto);
            _userRepository.Add(user);
        }

        public void UpdateUser(Guid userId, UserDto userDto)
        {
            ValidateUserDto(userDto);

            var user = _userRepository.GetById(userId);
            if (user == null)
                throw new Exception("User not found.");

            var emailExists = _userRepository.GetByEmail(userDto.Email)?.Id != userId;
            if (emailExists)
                throw new Exception("A user with this email already exists.");

            user.Name = userDto.Name;
            user.Email = userDto.Email;
            user.Age = userDto.Age;

            _userRepository.Update(user);
        }

        public void DeleteUserById(Guid userId)
        {
            var user = _userRepository.GetById(userId);
            if (user == null)
                throw new Exception("User not found.");

            _userRepository.Delete(userId);
        }

        private void ValidateUserDto(UserDto userDto)
        {
            if (string.IsNullOrWhiteSpace(userDto.Name))
                throw new Exception("User name is required.");

            if (string.IsNullOrWhiteSpace(userDto.Email))
                throw new Exception("User email is required.");

            if (userDto.Age < 0)
                throw new Exception("User age must be positive.");
        }

        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Age = user.Age
            };
        }

        private User MapToEntity(UserDto userDto)
        {
            return new User
            {
                Id = Guid.NewGuid(),
                Name = userDto.Name,
                Email = userDto.Email,
                Age = userDto.Age
            };
        }
    }

    // Example DTO and Entity classes
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
    }

    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
    }

    // Example repository interface
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(Guid userId);
        User GetByEmail(string email);
        void Add(User user);
        void Update(User user);
        void Delete(Guid userId);
    }
}
