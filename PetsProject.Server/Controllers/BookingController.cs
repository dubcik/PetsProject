using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.BookingQuery;
using static PetsProject.Server.Query.BookingQuery.BookingService;


[Route("api/booking")]
[ApiController]
public class BookingController : ControllerBase
{
    private readonly IBooking _bookingServices;
    public BookingController(IBooking bookingServices)
    {
        _bookingServices = bookingServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDTO>>> GetAllBookings()
    {
        //var booking = await _bookingServices.GetAllBookingsAsync();
        return Ok(new List<BookingDTO>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<BookingDTO>> GetBookingById(long id)
    {
       /* var  booking = await _bookingServices.GetBookingByIdAsync(id);

        if (booking == null)
        {
            return NotFound();
        }
       */
        return Ok(new BookingDTO());
    }

    [HttpGet("animal/{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<BookingDTO>>> GetBookingByAnimalIdAsync(long id)
    {
        //var  booking = await _bookingServices.GetBookingByAnimalIdAsync(id);

        return Ok( new List<BookingDTO>());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PostBooking(AddBookingDTO booking)
    {
        /*var response = await _bookingServices.PostBookingAsync(booking);
        if (response == "failed: booking exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutBooking(long id, AddBookingDTO booking)
    {
        /*var result = await _bookingServices.PutBookingAsync(id, booking);

        if (result == null)
        {
            return NotFound();
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteBooking(long id)
    {
       /* bool deleted = await _bookingServices.DeleteBookingAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
