using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Enum;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.StartRide
{
    public class StartRideCommandHandler : IRequestHandler<StartRideCommand, RideVm>
    {
        protected IRideRepository _rideRepository;
        public StartRideCommandHandler(IRideRepository rideRepository)
        {
            _rideRepository = rideRepository;
        }

        public async Task<RideVm> Handle(StartRideCommand request, CancellationToken cancellationToken)
        {
            var ride = await _rideRepository.GetById(request.RideId);

            ride.Status = RideStatus.RideStarted;

            ride.CompletedAt = DateTime.Now;

            await _rideRepository.Update(ride.Id ,ride);

            return RideVm.FromEntity(ride);

        }
    }
}
