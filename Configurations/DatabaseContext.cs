using Microsoft.EntityFrameworkCore;

namespace Configurations
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Define database connection configuration
            optionsBuilder.UseSqlServer("YourDatabaseConnectionString");

            // Adhere to performance considerations
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the Orders schema, table name, and any relationships here
            modelBuilder.Entity<Order>().HasKey(o => o.Id);
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
