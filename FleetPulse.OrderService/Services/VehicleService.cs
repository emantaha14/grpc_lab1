using FleetPulse.OrderService.Data;
using Grpc.Core;
using ITI.FleetPulse.VehicleService.Protos;

namespace FleetPulse.OrderService.Services
{
    public class VehicleService : ITI.FleetPulse.VehicleService.Protos.VehicleService.VehicleServiceBase
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly ILogger<VehicleService> _logger;

        public VehicleService(IVehicleRepository vehicleRepository, ILogger<VehicleService> logger)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
        }

        public override Task<VehicleReply> RegisterVehicle(RegisterVehicleRequest request, ServerCallContext context)
        {
            var vehicle = new Vehicle
            {
                VehicleId = Guid.NewGuid().ToString(),
                PlateNumber = request.PlateNumber,
                VehicleType = request.VehicleType,
                CapacityKg = request.CapacityKg,
                IsActive = true
            };

            _vehicleRepository.Add(vehicle);

            _logger.LogInformation("Vehicle registered: {VehicleId}", vehicle.VehicleId);

            return Task.FromResult(new VehicleReply
            {
                Vehicle = vehicle
            });
        }

        public override Task<VehicleReply> GetVehicle(GetVehicleRequest request, ServerCallContext context)
        {
            var vehicle = _vehicleRepository.Get(request.VehicleId);

            if (vehicle is null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Vehicle not found"));
            }

            return Task.FromResult(new VehicleReply
            {
                Vehicle = vehicle
            });
        }
    }
}
