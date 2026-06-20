using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Entity;
using RideService.Domain.Enum;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Queries.GetRideById
{
    public class GetRideByIdQueryHandler : IRequestHandler<GetRideByIdQuery, RideVm>
    {
        protected IRideRepository _rideRepository;
        public GetRideByIdQueryHandler(IRideRepository rideRepository)
        {
            _rideRepository = rideRepository;
        }

        public async Task<RideVm> Handle(GetRideByIdQuery request, CancellationToken cancellationToken)
        {
            var ride = await _rideRepository.GetById(request.RideId);

            return new RideVm()
            {
                Id = ride.Id,
                DriverId = ride.DriverId,
                RiderId = ride.RiderId,
                PickupLatitude = ride.PickupLatitude,
                PickupLongitude = ride.PickupLongitude,
                DropLatitude = ride.DropLatitude,
                DropLongitude = ride.DropLongitude,
                Status = ride.Status
            };
        }
    }
}
