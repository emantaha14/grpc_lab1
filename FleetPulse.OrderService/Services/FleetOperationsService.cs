using FleetPulse.OrderService.Data;
using Grpc.Core;
using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.OrderService.Services
{
    public class FleetOperationsService : ITI.FleetPulse.OrderService.Protos.FleetOperationsService.FleetOperationsServiceBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<FleetOperationsService> _logger;

        public FleetOperationsService(IOrderRepository orderRepository, ILogger<FleetOperationsService> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }

        public override Task<OrderReply> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.CustomerName))
            {
                throw new RpcException(
                    new Status(StatusCode.InvalidArgument, "Customer name cannot be empty"));
            }

            if (request.Items.Count == 0)
            {
                throw new RpcException(
                    new Status(StatusCode.InvalidArgument, "Order must contain at least one item"));
            }

            var order = new Order
            {
                OrderId = Guid.NewGuid().ToString(),

                CustomerName = request.CustomerName,

                VehicleId = request.VehicleId,

                Status = DeliveryStatus.Pending,

                RequestedAt = Google.Protobuf.WellKnownTypes.Timestamp
                                .FromDateTime(DateTime.UtcNow),

                EstimatedDeliveryTime =
                    Google.Protobuf.WellKnownTypes.Duration
                    .FromTimeSpan(TimeSpan.FromHours(2))
            };

            order.Items.AddRange(request.Items);

            order.ExtraInfo.Add(request.ExtraInfo);

            if (request.DeliveryNotes != null)
                order.DeliveryNotes = request.DeliveryNotes;

            switch (request.PackageDetailsCase)
            {
                case CreateOrderRequest.PackageDetailsOneofCase.FragilePackage:
                    order.FragilePackage = request.FragilePackage;
                    break;

                case CreateOrderRequest.PackageDetailsOneofCase.ColdPackage:
                    order.ColdPackage = request.ColdPackage;
                    break;

                case CreateOrderRequest.PackageDetailsOneofCase.StandardPackage:
                    order.StandardPackage = request.StandardPackage;
                    break;
            }

            _orderRepository.Add(order);

            _logger.LogInformation("Order created: {OrderId}", order.OrderId);

            return Task.FromResult(new OrderReply
            {
                Order = order
            });
        }

        public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
        {
            var order = _orderRepository.Get(request.OrderId);

            if (order is null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Order not found"));
            }

            return Task.FromResult(new OrderReply
            {
                Order = order
            });
        }

        public override Task<OrderReply> UpdateOrderStatus(UpdateOrderStatusRequest request, ServerCallContext context)
        {
            var order = _orderRepository.Get(request.OrderId);

            if (order is null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Order not found"));
            }

            order.Status = request.NewStatus;

            _orderRepository.Update(order);

            _logger.LogInformation(
                "Order status updated: {OrderId} -> {Status}",
                order.OrderId,
                order.Status);

            return Task.FromResult(new OrderReply
            {
                Order = order
            });
        }

        public override Task<ListOrdersReply> ListOrders(ListOrdersRequest request, ServerCallContext context)
        {
            var reply = new ListOrdersReply();

            if (request.StatusFilter == DeliveryStatus.Unspecified)
            {
                reply.Orders.AddRange(_orderRepository.GetAll());
            }
            else
            {
                reply.Orders.AddRange(
                    _orderRepository.GetAll()
                        .Where(o => o.Status == request.StatusFilter));
            }

            return Task.FromResult(reply);
        }
    }
}
