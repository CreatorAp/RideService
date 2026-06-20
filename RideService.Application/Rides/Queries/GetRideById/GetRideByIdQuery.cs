using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Queries.GetRideById
{
    public class GetRideByIdQuery : IRequest<RideVm>
    {
        public Guid RideId { get; set; }
    }
}
