using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contracts.EventBus;
using MassTransit;

namespace RideService.Infra.EventBus
{
    public class MassTransitEventBus : IEventBus
    {
        protected IPublishEndpoint _publishEndpoint;
        public MassTransitEventBus(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public Task Publish<T>(T @event)
        {
            return _publishEndpoint.Publish(@event);
        }
    }
}
