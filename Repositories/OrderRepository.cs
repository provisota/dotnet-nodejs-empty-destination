using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository
    {
        private readonly DbContext _context;

        public OrderRepository(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GetOrderById
        public Order GetOrderById(int orderId)
        {
            try
            {
                return _context.Set<Order>().Find(orderId);
            }
            catch (Exception ex)
            {
                // Log exception (assume a logger is available)
                throw new ApplicationException($"Error fetching order with ID {orderId}", ex);
            }
        }

        // GetAllOrders
        public List<Order> GetAllOrders()
        {
            try
            {
                return _context.Set<Order>().ToList();
            }
            catch (Exception ex)
            {
                // Log exception
                throw new ApplicationException("Error fetching all orders", ex);
            }
        }

        // AddOrder
        public void AddOrder(Order order)
        {
            try
            {
                if (order == null)
                    throw new ArgumentNullException(nameof(order));

                _context.Set<Order>().Add(order);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log exception
                throw new ApplicationException("Error adding order", ex);
            }
        }

        // UpdateOrder
        public void UpdateOrder(Order order)
        {
            try
            {
                if (order == null)
                    throw new ArgumentNullException(nameof(order));

                _context.Set<Order>().Update(order);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log exception
                throw new ApplicationException("Error updating order", ex);
            }
        }

        // DeleteOrder
        public void DeleteOrder(int orderId)
        {
            try
            {
                var order = GetOrderById(orderId);

                if (order == null)
                    throw new KeyNotFoundException($"Order with ID {orderId} not found.");

                _context.Set<Order>().Remove(order);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log exception
                throw new ApplicationException($"Error deleting order with ID {orderId}", ex);
            }
        }
    }

    // Assuming the Order entity is defined like this
    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
