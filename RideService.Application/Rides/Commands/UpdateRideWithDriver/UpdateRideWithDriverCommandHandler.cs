using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Enum;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.UpdateRideWithDriver
{
    public class UpdateRideWithDriverCommandHandler : IRequestHandler<UpdateRideWithDriverCommand>
    {
        protected IRideRepository _rideRepository;

        public UpdateRideWithDriverCommandHandler(IRideRepository rideRepository)
        {
            _rideRepository = rideRepository;    
        }

        public async Task Handle(UpdateRideWithDriverCommand request, CancellationToken cancellationToken)
        {
            var ride = await _rideRepository.GetById(request.RideId);

            ride.Status = RideStatus.Accepted;

            ride.DriverId = request.DriverId;

            await _rideRepository.Update(ride.Id, ride);

            
        }
    }
}
