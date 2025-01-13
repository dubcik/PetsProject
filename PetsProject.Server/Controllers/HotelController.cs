using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.HotelCommands;
using PetsProject.Server.Query.HotelQuery;


namespace PetsProject.Server.HotelController
{
    [Route("api/hotels")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HotelController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotelSpaces()
        {
            var response = await _mediator.Send(new GetHotelsQuery());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDto>> GetHotelSpace(int id)
        {
            var response = await _mediator.Send(new GetHotelByIdQuery(id));

            if (response == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(response);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PostHotelSpace(AddHotelDto hotel)
        {
            var response = await _mediator.Send(new AddHotelCommand(hotel));
            if (response)
            {
                return BadRequest("Failed: Hotel exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutHotelSpace(long id, AddHotelDto hotelSpace)
        {
            UpdateHotelDto updateHotelDto = new()
            {
                Description = hotelSpace.Description,
                HotelName = hotelSpace.HotelName,
                Id = id
            };

            var response = await _mediator.Send(new UpdateHotelCommand(updateHotelDto));

            if (response)
            {
                return BadRequest("Failed: Hotel does not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteHotelSpace(int id)
        {
            var response = await _mediator.Send(new DeleteHotelCommand(id));
            if (!response)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
