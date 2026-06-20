using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.CancelRide
{
    public class CancelRideCommand : IRequest<RideVm>
    {
        public Guid RideId { get; set; }
    }
}
