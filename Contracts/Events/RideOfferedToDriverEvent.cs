using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Events
{
    public class RideOfferedToDriverEvent
    {
       public Guid RideId { get; set; }
       public Guid DriverId { get; set; }
        public Guid RiderId { get; set; }
        public double PickupLatitude { get; set; }
        public double Pickuplongitude { get; set; }
        public string PickupAddress { get; set; }
        public double DropLatitude { get; set; }
        public double DropLongitude { get; set; }
        public string DropAddress { get; set; }
    }
}
