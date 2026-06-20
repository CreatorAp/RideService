using RideService.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Domain.Repository
{
    public interface IRideRepository
    {
        Task<Ride> Create(Ride ride);

        Task<int> Update(Guid Id, Ride ride);

        Task<Ride> GetById(Guid Id);
    }
}
