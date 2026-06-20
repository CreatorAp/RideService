using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Application.Rides.Commands.UpdateRideWithDriver
{
    public class UpdateRideWithDriverCommand : IRequest
    {
        public Guid RideId { get; set; }

        public Guid DriverId { get; set; }
    }
}
