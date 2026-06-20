
using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideService.Domain.Repository;

using Contracts.EventBus;
using RideService.Domain.Entity;
using Contracts.Events;

namespace RideService.Application.Rides.Commands.CreateRide
{
    public class RequestRideCommandHandler : IRequestHandler<RequestRideCommand, RideVm>
    {
        private IRideRepository _rideRepository;
        private IEventBus _eventBus;

        public RequestRideCommandHandler(IRideRepository rideRepository, IEventBus eventBus)
        {
            _rideRepository = rideRepository;
            _eventBus = eventBus;
        }

        public async Task<RideVm> Handle(RequestRideCommand request, CancellationToken cancellationToken)
        {
            var ride = new Ride()
            {
                Id = new Guid(),
                PickupLatitude = request.PickupLatitude,
                PickupLongitude = request.PickupLongitude,
                RiderId = request.RiderId,
                DriverId = request.DriverId,
                StartedAt = request.StartedAt,
                DropLatitude = request.DropLatitude,
                DropLongitude = request.DropLongitude,
                Status = request.Status

            };

            await _rideRepository.Create(ride);

            var rideRequestedEvent = new RideRequestedEvent(){
                Id = ride.Id,
                PickupLatitude = ride.PickupLatitude,
                PickupLongitude = ride.PickupLongitude,
                RiderId = ride.RiderId,
                DriverId = ride.DriverId,
                StartedAt = ride.StartedAt,
                DropLatitude = ride.DropLatitude,
                DropLongitude = ride.DropLongitude,
                Status = ride.Status
            };

            await _eventBus.Publish(rideRequestedEvent);

            return new RideVm()
            {
                 Id = ride.Id,
            };

        }
    }
}
