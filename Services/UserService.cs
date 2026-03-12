using System;
using System.Collections.Generic;
using System.Linq;

namespace Services
{
    public interface IUserService
    {
        void CreateUser(UserCreateDto userCreateDto);
        List<UserDto> GetAllUsers();
        UserDto GetUserById(int id);
        void UpdateUser(int id, UserUpdateDto userUpdateDto);
        void DeleteUser(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void CreateUser(UserCreateDto userCreateDto)
        {
            if (string.IsNullOrWhiteSpace(userCreateDto.Email))
                throw new ArgumentException("Email cannot be null or empty.");

            if (_userRepository.EmailExists(userCreateDto.Email))
                throw new InvalidOperationException("Email already exists.");

            var user = new User
            {
                FirstName = userCreateDto.FirstName,
                LastName = userCreateDto.LastName,
                Email = userCreateDto.Email
            };

            _userRepository.Add(user);
        }

        public List<UserDto> GetAllUsers()
        {
            var users = _userRepository.GetAllUsers();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            }).ToList();
        }

        public UserDto GetUserById(int id)
        {
            var user = _userRepository.GetUserById(id) ?? throw new KeyNotFoundException("User not found.");

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }

        public void UpdateUser(int id, UserUpdateDto userUpdateDto)
        {
            var user = _userRepository.GetUserById(id) ?? throw new KeyNotFoundException("User not found.");

            if (!string.IsNullOrWhiteSpace(userUpdateDto.Email) && _userRepository.EmailExists(userUpdateDto.Email))
                throw new InvalidOperationException("Email already exists.");

            user.FirstName = userUpdateDto.FirstName;
            user.LastName = userUpdateDto.LastName;
            user.Email = userUpdateDto.Email;

            _userRepository.Update(user);
        }

        public void DeleteUser(int id)
        {
            var user = _userRepository.GetUserById(id) ?? throw new KeyNotFoundException("User not found.");

            _userRepository.Delete(user);
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

    public class UserCreateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

    public class UserUpdateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

    public interface IUserRepository
    {
        void Add(User user);
        List<User> GetAllUsers();
        User GetUserById(int id);
        void Update(User user);
        void Delete(User user);
        bool EmailExists(string email);
    }
}
