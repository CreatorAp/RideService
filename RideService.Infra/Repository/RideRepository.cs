using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using RideService.Infra.Data;
using RideService.Domain.Entity;
using RideService.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Infra.Repository
{
    public class RideRepository : IRideRepository
    {
        protected RideDbContext _rideDbContext;

        public RideRepository(RideDbContext rideDbContext)
        {
            _rideDbContext = rideDbContext;
        }

        public async Task<Ride> Create(Ride ride)
        {
            _rideDbContext.Rides.Add(ride);
            await _rideDbContext.SaveChangesAsync();
            return ride;
        }

        public Task<Ride> GetById(Guid Id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> Update(Guid Id, Ride ride)
        {
            return await _rideDbContext.Rides.Where(model => model.Id == Id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.PickupLatitude, ride.PickupLatitude)
                .SetProperty(m => m.PickupLongitude, ride.PickupLongitude)
                .SetProperty(m => m.RiderId, ride.RiderId)
                .SetProperty(m => m.DriverId, ride.DriverId)
                .SetProperty(m => m.DropLatitude, ride.DropLatitude)
                .SetProperty(m => m.DropLongitude, ride.DropLongitude)
                .SetProperty(m => m.Status, ride.Status)
                .SetProperty(m => m.StartedAt, ride.StartedAt)
                                .SetProperty(m => m.CompletedAt, ride.CompletedAt)

                );
        }
        


    }
}
