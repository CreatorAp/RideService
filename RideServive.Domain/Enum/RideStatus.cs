using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Domain.Enum
{
    public enum RideStatus
    {
        Requested = 1,

        Matching = 2,

        Accepted = 3,

        RideStarted = 4,

        Completed = 5,

        Cancelled = 6
    }
}
