using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository
    {
        private readonly ApplicationDbContext _context;

        // Constructor with dependency injection
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // Method to retrieve all orders
        public IEnumerable<Order> GetAllOrders()
        {
            return _context.Orders.AsNoTracking().ToList();
        }

        // Method to retrieve order by ID
        public Order GetOrderById(int id)
        {
            return _context.Orders.AsNoTracking().FirstOrDefault(o => o.Id == id);
        }

        // Method to update an order
        public void UpdateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            _context.Orders.Update(order);
            _context.SaveChanges();
        }
    }

    // Assuming Order and ApplicationDbContext are defined elsewhere in the project
    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }

    public class ApplicationDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
    }
}
