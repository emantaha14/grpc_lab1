using ITI.FleetPulse.VehicleService.Protos;

namespace FleetPulse.OrderService.Data
{
    public interface IVehicleRepository
    {
        void Add(Vehicle vehicle);

        Vehicle? Get(string vehicleId);
    }
}
