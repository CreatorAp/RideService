using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Events
{
    public class RideAcceptedEvent
    {
        public Guid RideId { get; set; }
        public Guid DriverId { get; set; }
        public Guid RiderId { get; set; }
    }
}
