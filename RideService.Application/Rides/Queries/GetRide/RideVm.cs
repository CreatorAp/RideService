using RideService.Domain.Entity;
using RideService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RideService.Application.Rides.Queries.GetRide
{
    public class RideVm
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

        public static RideVm FromEntity(Ride ride)
        {
            return new RideVm
            {
                Id = ride.Id,
                RiderId = ride.RiderId,
                DriverId = ride.DriverId,
                Status = ride.Status,
                 PickupLatitude = ride.PickupLatitude,
                 PickupLongitude = ride.PickupLongitude,
                 DropLatitude = ride.DropLatitude,
                 DropLongitude = ride.DropLongitude,
                StartedAt = ride.StartedAt,
                CompletedAt = ride.CompletedAt
            };
        }

    }
}
