using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetUserById(int id);
        bool IsEmailUnique(string email);
        void DeleteUser(int id);
        void SaveChanges();
    }

    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<User> GetAll()
        {
            return _dbContext.Users.ToList();
        }

        public User GetUserById(int id)
        {
            return _dbContext.Users.FirstOrDefault(user => user.Id == id);
        }

        public bool IsEmailUnique(string email)
        {
            return !_dbContext.Users.Any(user => user.Email == email);
        }

        public void DeleteUser(int id)
        {
            var user = GetUserById(id);
            if (user != null)
            {
                _dbContext.Users.Remove(user);
            }
        }

        public void SaveChanges()
        {
            _dbContext.SaveChanges();
        }
    }

    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
    }
}
