using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.EventBus
{
    public interface IEventBus
    {
        Task Publish<T>(T @event);
    }
}
