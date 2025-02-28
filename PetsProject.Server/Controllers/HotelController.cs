using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.HotelCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.HotelQuery;


namespace PetsProject.Server.HotelController
{
    [Route("api/hotels")]
    [ApiController]
    public class HotelController : BaseController
    {
        public HotelController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<HotelDto>?>>> GetHotelSpaces()
        {
            var hotels = await _mediator.Send(new GetHotelsQuery());
            return ResponseQuery(hotels);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<HotelDto?>>> GetHotelSpace(int id)  
        {
            var hotel = await _mediator.Send(new GetHotelByIdQuery(id));

            return ResponseQuery(hotel);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostHotelSpace(AddHotelDto hotel)
        {
            var result = await _mediator.Send(new AddHotelCommand(hotel));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutHotelSpace(long id, AddHotelDto hotelSpace)
        {
            UpdateHotelDto updateHotelDto = new()
            {
                Description = hotelSpace.Description,
                HotelName = hotelSpace.HotelName,
                Id = id
            };

            var result = await _mediator.Send(new UpdateHotelCommand(updateHotelDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteHotelSpace(int id)
        {
            var result = await _mediator.Send(new DeleteHotelCommand(id));

            return ResponseCommand(result);
        }
    }
}
