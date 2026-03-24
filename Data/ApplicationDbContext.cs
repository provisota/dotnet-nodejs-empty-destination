using Microsoft.EntityFrameworkCore;
using System;
using YourProjectNamespace.Models; // Update namespace accordingly

namespace YourProjectNamespace.Data // Update namespace accordingly
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } // Represents the Users table
        public DbSet<Order> Orders { get; set; } // Represents the Orders table

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Add entity configurations here

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id); // Primary key
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id); // Primary key
                entity.Property(e => e.OrderDate).IsRequired();
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(e => e.UserId); // Foreign key relationship
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Configure the database connection (example: SQL Server)
                optionsBuilder.UseSqlServer("Your_Connection_String_Here");
            }
        }
    }
}
