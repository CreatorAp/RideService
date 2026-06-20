using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using RideService.Application.Rides.Queries.GetRide;
using RideService.Domain.Enum;

namespace RideService.Application.Rides.Commands.CreateRide
{
    public class RequestRideCommand : IRequest<RideVm>
    {
        public Guid Id { get; set; }

        public Guid RiderId { get; set; }
        public Guid DriverId { get; set; }
        public double PickupLatitude { get; set; }
        public double PickupLongitude { get; set; }
        public double DropLatitude { get; set; }
        public double DropLongitude { get; set; }
        public RideStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }


    }   
}
