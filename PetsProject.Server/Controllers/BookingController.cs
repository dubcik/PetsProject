using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.BookingCommands;
using PetsProject.Server.Query.BookingQuery;

namespace PetsProject.Server.BookingController
{
    [Route("api/booking")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BookingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings()
        {
            var bookings = await _mediator.Send(new GetBookingsQuery());
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<BookingDto>> GetBookingById(long id)
        {
            var booking = await _mediator.Send(new GetBookingByIdQuery(id));
            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        [HttpGet("animal/{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingByAnimalIdAsync(long id)
        {
            var booking = await _mediator.Send(new GetBookingByAnimalIdQuery(id));
            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PostBooking(AddBookingDto booking)
        {
            var result = await _mediator.Send(new AddBookingCommand(booking));
            if (result)
            {
                return BadRequest("Failed: Booking exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutBooking(long id, AddBookingDto booking)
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
            if (!result)
            {
                return BadRequest("Failed: Booking does not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBooking(long id)
        {
            var result = await _mediator.Send(new DeleteBookingCommand(id));
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
