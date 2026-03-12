using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public Order GetOrderById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid order ID.", nameof(id));
            }

            var order = _orderRepository.GetOrderById(id);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {id} was not found.");
            }

            return order;
        }
    }

    public interface IOrderRepository
    {
        Order GetOrderById(int id);
    }

    public class Order
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}
