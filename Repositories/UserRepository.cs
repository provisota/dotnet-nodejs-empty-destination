using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class UserRepository
    {
        private readonly DbContext _context;

        public UserRepository(DbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a user by their ID from the database.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>The user with the specified ID, or null if no such user exists.</returns>
        public async Task<User> GetUserByIdAsync(Guid id)
        {
            return await _context.Set<User>()
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(user => user.Id == id);
        }
    }

    // Dummy User class to simulate ORM features. Replace with actual User class.
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        // Add other relevant fields as needed.
    }
}
