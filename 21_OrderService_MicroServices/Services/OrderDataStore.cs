using _21_OrderService_MicroServices.Models;

namespace _21_OrderService_MicroServices.Services
{
    public class OrderDataStore
    {
        private readonly List<Order> _orders = new List<Order>();

        public Task<Order> AddOrderAsync(Order order)
        {
            _orders.Add(order);
            return Task.FromResult(order);
        }

        public Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return Task.FromResult<IEnumerable<Order>>(_orders);
        }
    }
}
