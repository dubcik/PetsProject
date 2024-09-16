using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dto;


[Route("api/booking")]
[ApiController]
public class BookingController : ControllerBase
{
    //private readonly IBooking _bookingServices;
    public BookingController()//IBooking bookingServices)
    {
        //_bookingServices = bookingServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings()
    {
        //var booking = await _bookingServices.GetAllBookingsAsync();
        return Ok(new List<BookingDto>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<BookingDto>> GetBookingById(long id)
    {
       /* var  booking = await _bookingServices.GetBookingByIdAsync(id);

        if (booking == null)
        {
            return NotFound();
        }
       */
        return Ok(new BookingDto() { 
            Id = 1, 
            UserId = 1, 
            AnimalId = 1, 
            HotelSpaceId = 1, 
            BookingDateFrom = DateTimeOffset.Now, 
            BookingDateTo = DateTimeOffset.Now.AddDays(20),
        });
    }

    [HttpGet("animal/{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingByAnimalIdAsync(long id)
    {
        //var  booking = await _bookingServices.GetBookingByAnimalIdAsync(id);

        return Ok( new List<BookingDto>());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PostBooking(AddBookingDto booking)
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
    public async Task<IActionResult> PutBooking(long id, AddBookingDto booking)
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
