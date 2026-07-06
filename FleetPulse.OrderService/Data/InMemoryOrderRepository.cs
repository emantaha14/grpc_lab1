using System.Collections.Concurrent;
using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.OrderService.Data
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly ConcurrentDictionary<string, Order> _orders = new();

        public void Add(Order order)
        {
            _orders[order.OrderId] = order;
        }

        public void Update(Order order)
        {
            _orders[order.OrderId] = order;
        }

        public Order? Get(string orderId)
        {
            _orders.TryGetValue(orderId, out var order);
            return order;
        }

        public IEnumerable<Order> GetAll()
        {
            return _orders.Values;
        }
    }
}
