using Microsoft.EntityFrameworkCore;
using System;

namespace YourApplicationNamespace.Database
{
    public class OrderDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; } // Represents the 'orders' table

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Configure DbContext with connection string from application settings
                optionsBuilder.UseSqlServer("YourConnectionStringHere");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the Order entity schema mapping
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");
                entity.HasKey(e => e.Id); // Define primary key

                entity.Property(e => e.Id)
                      .IsRequired()
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.OrderDate)
                      .IsRequired();

                entity.Property(e => e.CustomerName)
                      .HasMaxLength(100);

                entity.Property(e => e.TotalAmount)
                      .HasColumnType("decimal(18,2)");
            });
        }
    }

    public class Order
    {
        public int Id { get; set; } // Primary key
        public DateTime OrderDate { get; set; } // Order date
        public string CustomerName { get; set; } // Customer name
        public decimal TotalAmount { get; set; } // Total order amount
    }
}
