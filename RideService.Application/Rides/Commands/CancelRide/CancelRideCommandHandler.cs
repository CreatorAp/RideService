using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideService.Domain.Enum;

namespace RideService.Application.Rides.Commands.CancelRide
{
    public class CancelRideCommandHandler : IRequestHandler<CancelRideCommand, RideVm>
    {
        private IRideRepository _rideRepository;

        public CancelRideCommandHandler(IRideRepository rideRepository)
        {
            _rideRepository = rideRepository;
        }

        public async Task<RideVm> Handle(CancelRideCommand request, CancellationToken cancellationToken)
        {
            var ride = await _rideRepository.GetById(request.RideId);

            ride.Status = RideStatus.Cancelled;

            await _rideRepository.Update(ride.Id, ride);

            return RideVm.FromEntity(ride);
        }
    }
}
