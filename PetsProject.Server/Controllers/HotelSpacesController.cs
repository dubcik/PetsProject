using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.HotelSpaceCommands;
using PetsProject.Server.Query.HotelSpaceQuery;


namespace PetsProject.Server.HotelSpacesController
{
    [Route("api/hotelspaces")]
    [ApiController]
    public class HotelSpacesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HotelSpacesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelSpaceDto>>> GetHotelSpaces()
        {
            var response = await _mediator.Send(new GetHotelSpacesQuery());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HotelSpaceDto>> GetHotelSpace(int id)
        {
            var response = await _mediator.Send(new GetHotelSpaceByIdQuery(id));
            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult> PostHotelSpace(AddHotelSpaceDto hotelSpace)
        {
            var response = await _mediator.Send(new AddHotelSpaceCommand(hotelSpace));
            if (response)
            {
                return BadRequest("Failed: Hotel exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutHotelSpace(long id, AddHotelSpaceDto hotelSpace)
        {
            UpdateHotelSpaceDto updateHotelSpaceDto = new()
            {
                Id = id,
                HotelName = hotelSpace.HotelName,
                SpaceName = hotelSpace.SpaceName,
                TotalCapacity = hotelSpace.TotalCapacity,
                AnimalTypeId = hotelSpace.AnimalTypeId,
                CreatedById = hotelSpace.CreatedById,
                CreatedDate = hotelSpace.CreatedDate,
                LastModifiedById = hotelSpace.LastModifiedById,
                LastModifiedDate = hotelSpace.LastModifiedDate
            };

            var response = await _mediator.Send(new UpdateHotelSpaceCommand(updateHotelSpaceDto));
            if (response)
            {
                return BadRequest("Failed: Hotel does not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteHotelSpace(long id)
        {
            var response = await _mediator.Send(new DeleteHotelSpaceCommand(id));
            if (!response)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
