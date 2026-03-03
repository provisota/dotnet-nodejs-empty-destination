using Microsoft.EntityFrameworkCore;
using System;

namespace Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure the database provider (e.g., SQL Server in this example).
            optionsBuilder.UseSqlServer("Your_Connection_String_Here")
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking) // Ensure efficient and secure interactions.
                .EnableSensitiveDataLogging(false);

            // Configure connection pool settings.
            optionsBuilder.EnableRetryOnFailure()
                .AddInterceptors(/* any necessary interceptors */);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the Order entity.
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Price).IsRequired();

                // Additional configurations can go here.
            });
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
