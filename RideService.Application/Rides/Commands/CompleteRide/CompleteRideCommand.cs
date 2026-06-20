using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.CompleteRide
{
    public class CompleteRideCommand : IRequest<RideVm>
    {
        public Guid RideId { get; set; }
    }
}
