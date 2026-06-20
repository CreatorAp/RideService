
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RideService.Application.Rides.Commands.CreateRide;

namespace RideService.API.Controllers
{
    [ApiController]
    [Route("api/rides")]
    public class RideController : Controller
    {
        private ISender _mediator;
        public RideController( ISender mediator )
        {
            _mediator = mediator;
        }

        [HttpPost("RequestRide")]
        public async Task<IActionResult> RequestRide(RequestRideCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }


    }
}
