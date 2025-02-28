using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.BookingCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.BookingQuery;

namespace PetsProject.Server.BookingController
{
    [Route("api/booking")]
    [ApiController]
    public class BookingController : BaseController
    {
        public BookingController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<BookingDto>?>>> GetAllBookings() 
        {
            var bookings = await _mediator.Send(new GetBookingsQuery());
            return ResponseQuery(bookings);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<BookingDto?>>> GetBookingById(long id) 
        {
            var booking = await _mediator.Send(new GetBookingByIdQuery(id));
            return ResponseQuery(booking);
        }

        [HttpGet("animal/{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<BookingDto?>>> GetBookingByAnimalIdAsync(long id) 
        {
            var booking = await _mediator.Send(new GetBookingByAnimalIdQuery(id));

            return ResponseQuery(booking);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostBooking(AddBookingDto booking)
        {
            var result = await _mediator.Send(new AddBookingCommand(booking));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutBooking(long id, AddBookingDto booking)
        {
            UpdateBookingDto updateBookingDto = new()
            {
                Id = id,
                BookingDateFrom = booking.BookingDateFrom,
                BookingDateTo = booking.BookingDateTo,
                UserId = booking.UserId,
                HotelSpaceId = booking.HotelSpaceId,
                AnimalId = booking.AnimalId
            };

            var result = await _mediator.Send(new UpdateBookingCommand(updateBookingDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBooking(long id)
        {
            var result = await _mediator.Send(new DeleteBookingCommand(id));

            return ResponseCommand(result);
        }
    }
}
