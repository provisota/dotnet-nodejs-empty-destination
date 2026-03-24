using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Repositories
{
    public class OrderRepository
    {
        private readonly DbContext _context;

        public OrderRepository(DbContext context)
        {
            _context = context;
        }

        // Retrieve all orders
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            try
            {
                return await _context.Set<Order>().ToListAsync();
            }
            catch (Exception ex)
            {
                // Log exception (replace with your logging mechanism)
                Console.WriteLine($"Error retrieving orders: {ex.Message}");
                throw;
            }
        }

        // Update an order
        public async Task UpdateOrderAsync(Order order)
        {
            try
            {
                _context.Set<Order>().Update(order);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log exception (replace with your logging mechanism)
                Console.WriteLine($"Error updating order: {ex.Message}");
                throw;
            }
        }

        // Ensure proper disposal
        public void Dispose()
        {
            _context?.Dispose();
        }
    }

    // Mock Order class for demonstration purposes (replace with actual implementation)
    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
