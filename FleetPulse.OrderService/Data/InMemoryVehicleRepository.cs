using System.Collections.Concurrent;
using ITI.FleetPulse.VehicleService.Protos;

namespace FleetPulse.OrderService.Data
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<string, Vehicle> _vehicles = new();

        public void Add(Vehicle vehicle)
        {
            _vehicles[vehicle.VehicleId] = vehicle;
        }

        public Vehicle? Get(string vehicleId)
        {
            _vehicles.TryGetValue(vehicleId, out var vehicle);
            return vehicle;
        }
    }
}
