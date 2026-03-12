using System;
using System.Linq;
using System.Collections.Generic;

namespace Repositories
{
    public class OrderRepository
    {
        private readonly DatabaseContext _context;

        public OrderRepository(DatabaseContext context)
        {
            _context = context;
        }

        public Order GetOrderById(int id)
        {
            return _context.Orders.SingleOrDefault(order => order.Id == id);
        }
    }

    public class DatabaseContext
    {
        // This is a placeholder for the real database context implementation
        public List<Order> Orders { get; set; }

        public DatabaseContext()
        {
            Orders = new List<Order>();
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
