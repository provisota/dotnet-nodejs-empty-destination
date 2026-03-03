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
            _userRepository = userRepository;
        }

        public UserDto GetUserById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            var user = _userRepository.GetById(id);

            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public IEnumerable<UserDto> GetAllUsers()
        {
            var users = _userRepository.GetAll();

            return users.Select(user => new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            });
        }

        public UserDto CreateUser(CreateUserDto newUser)
        {
            if (_userRepository.GetByEmail(newUser.Email) != null)
            {
                throw new EmailAlreadyExistsException("Email already exists.");
            }

            var user = new User
            {
                Name = newUser.Name,
                Email = newUser.Email
            };

            _userRepository.Create(user);

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public UserDto UpdateUserInformation(int id, UpdateUserDto updatedData)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            var existingUser = _userRepository.GetById(id);

            if (existingUser == null)
            {
                throw new NotFoundException("User not found.");
            }

            if (!string.Equals(existingUser.Email, updatedData.Email, StringComparison.OrdinalIgnoreCase) &&
                _userRepository.GetByEmail(updatedData.Email) != null)
            {
                throw new ConflictException("Email is already in use by another user.");
            }

            existingUser.Name = updatedData.Name;
            existingUser.Email = updatedData.Email;

            _userRepository.Update(existingUser);

            return new UserDto
            {
                Id = existingUser.Id,
                Name = existingUser.Name,
                Email = existingUser.Email
            };
        }

        public void DeleteUser(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user ID.");
            }

            var existingUser = _userRepository.GetById(userId);

            if (existingUser == null)
            {
                throw new UserNotFoundException("User not found.");
            }

            _userRepository.Delete(existingUser);
        }
    }

    // DTO Classes
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class CreateUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class UpdateUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    // Exception Classes
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    public class EmailAlreadyExistsException : Exception
    {
        public EmailAlreadyExistsException(string message) : base(message) { }
    }

    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message) : base(message) { }
    }

    // Interface for UserRepository
    public interface IUserRepository
    {
        User GetById(int id);
        IEnumerable<User> GetAll();
        User GetByEmail(string email);
        void Create(User user);
        void Update(User user);
        void Delete(User user);
    }

    // Entity Class
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
