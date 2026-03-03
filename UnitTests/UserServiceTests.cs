using System;
using System.Collections.Generic;
using Xunit;
using Moq;

namespace UnitTests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _userService = new UserService(_userRepositoryMock.Object);
        }

        [Fact]
        public void UpdateUser_ValidUser_ReturnsTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Email = "test@example.com" };
            _userRepositoryMock.Setup(repo => repo.GetUserById(It.IsAny<Guid>())).Returns(user);
            _userRepositoryMock.Setup(repo => repo.UpdateUser(It.IsAny<User>())).Returns(true);

            // Act
            var result = _userService.UpdateUser(user);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void UpdateUser_NonExistentUser_ThrowsException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Email = "test@example.com" };
            _userRepositoryMock.Setup(repo => repo.GetUserById(It.IsAny<Guid>())).Returns((User)null);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _userService.UpdateUser(user));
        }

        [Fact]
        public void UpdateUser_EmailConflict_ThrowsException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Email = "conflict@example.com" };
            var conflictingUser = new User { Id = Guid.NewGuid(), Email = "conflict@example.com" };
            _userRepositoryMock.Setup(repo => repo.GetUserById(It.IsAny<Guid>())).Returns(user);
            _userRepositoryMock.Setup(repo => repo.GetUserByEmail(It.IsAny<string>())).Returns(conflictingUser);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _userService.UpdateUser(user));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void UpdateUser_InvalidEmailFormat_ThrowsException(string email)
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid(), Email = email };

            // Act & Assert
            Assert.Throws<FormatException>(() => _userService.UpdateUser(user));
        }
    }

    // Mock interfaces and classes for illustration only
    public interface IUserRepository
    {
        User GetUserById(Guid userId);
        User GetUserByEmail(string email);
        bool UpdateUser(User user);
    }

    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool UpdateUser(User user)
        {
            if (string.IsNullOrEmpty(user.Email) || !user.Email.Contains("@"))
                throw new FormatException("Invalid email format");

            var existingUser = _userRepository.GetUserById(user.Id);
            if (existingUser == null)
                throw new InvalidOperationException("User does not exist");

            var emailConflictUser = _userRepository.GetUserByEmail(user.Email);
            if (emailConflictUser != null && emailConflictUser.Id != user.Id)
                throw new InvalidOperationException("Email already in use by another user");

            return _userRepository.UpdateUser(user);
        }
    }

    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
    }
}
