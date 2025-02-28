using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.HotelSpaceCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.HotelSpaceQuery;


namespace PetsProject.Server.HotelSpacesController
{
    [Route("api/hotelspaces")]
    [ApiController]
    public class HotelSpacesController : BaseController
    {
        public HotelSpacesController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<HotelSpaceDto>?>>> GetHotelSpaces()
        {
            var hotelSpaces = await _mediator.Send(new GetHotelSpacesQuery());

            return ResponseQuery(hotelSpaces);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<HotelSpaceDto?>>> GetHotelSpace(int id) 
        {
            var hotelSpace = await _mediator.Send(new GetHotelSpaceByIdQuery(id));

            return ResponseQuery(hotelSpace);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostHotelSpace(AddHotelSpaceDto hotelSpace)
        {
            var result = await _mediator.Send(new AddHotelSpaceCommand(hotelSpace));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutHotelSpace(long id, AddHotelSpaceDto hotelSpace)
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

            var result = await _mediator.Send(new UpdateHotelSpaceCommand(updateHotelSpaceDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteHotelSpace(long id)
        {
            var result = await _mediator.Send(new DeleteHotelSpaceCommand(id));

            return ResponseCommand(result);
        }
    }
}
