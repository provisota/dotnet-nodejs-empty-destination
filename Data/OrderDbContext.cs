using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class OrderDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Replace with your actual connection string
                optionsBuilder.UseSqlServer("YourConnectionStringHere");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply configurations for Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id); // Example primary key configuration
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100); // Example property configuration
                // Add other configurations as needed
            });
        }
    }

    // Example Order entity class
    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Additional properties as needed
    }
}
