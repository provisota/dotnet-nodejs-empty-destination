using Microsoft.EntityFrameworkCore;

namespace YourNamespace.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                // Specify primary key
                entity.HasKey(u => u.Id);

                // Specify required fields
                entity.Property(u => u.Name).IsRequired();
                entity.Property(u => u.Email).IsRequired();

                // Specify indexed columns
                entity.HasIndex(u => u.Email).IsUnique();
            });
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
