using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Enum;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.CompleteRide
{
    public class CompleteRideCommandHandler : IRequestHandler<CompleteRideCommand, RideVm>
    {
        protected IRideRepository _rideRepository;
        public CompleteRideCommandHandler(IRideRepository rideRequest)
        {
            _rideRepository = rideRequest;
        }

        public async Task<RideVm> Handle(CompleteRideCommand request, CancellationToken cancellationToken)
        {
            var ride = await _rideRepository.GetById(request.RideId);

            ride.Status = RideStatus.Completed;

            ride.CompletedAt = DateTime.Now;

            await _rideRepository.Update(ride.Id, ride);

            return RideVm.FromEntity(ride);
        }
    }
}
