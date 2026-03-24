using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Placeholder: Set up the database connection string.
                optionsBuilder.UseSqlServer("YourConnectionStringHere");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Users table schema
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id); // Specify primary key
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100); // Example property configuration
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255); // Example property configuration

                // Additional configurations can be added here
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
