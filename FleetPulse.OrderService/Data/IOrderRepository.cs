using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.OrderService.Data
{
    public interface IOrderRepository
    {
        void Add(Order order);

        void Update(Order order);

        Order? Get(string orderId);

        IEnumerable<Order> GetAll();
    }
}
