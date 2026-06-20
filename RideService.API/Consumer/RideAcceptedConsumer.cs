using Contracts.Events;
using MassTransit;

namespace RideService.API.Consumer
{
    public class RideAcceptedConsumer : IConsumer<RideAcceptedEvent>
    {

        public RideAcceptedConsumer()
        {
            
        }

        public Task Consume(ConsumeContext<RideAcceptedEvent> context)
        {
            Console.WriteLine("Ride Accepted", context.Message.RideId);

            return Task.CompletedTask;
        }
    }
}
