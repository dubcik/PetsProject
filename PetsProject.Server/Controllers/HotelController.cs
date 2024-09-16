using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dto;

[Route("api/hotels")]
[ApiController]
public class HotelController : ControllerBase
{
    //private readonly IHotel _hotel;

    public HotelController()//IHotel hotel)
    {
       // _hotel = hotel;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotelSpaces()
    {
        //var response = await _hotel.GetAllHotelsAsync();
        return Ok(new List<HotelDto>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HotelDto>> GetHotelSpace(int id)
    {
      /*  var response = await _hotel.GetHotelByIdAsync(id);

        if (response == null)
        {
            return NotFound();
        }*/

        return Ok(new HotelDto()
        {
            Id = 1,
            HotelName = "Test",
            Description = "test"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PostHotelSpace(AddHotelDto hotel)
    {
        /*var response = await _hotel.PostHotelAsync(hotel);
        if (response == "failed: Hotel exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutHotelSpace(long id, AddHotelDto hotelSpace)
    {
        /*var response = await _hotel.PutHotelAsync(id, hotelSpace);

        if (response == "failed: Hotel does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteHotelSpace(int id)
    {
        /*bool deleted = await _hotel.DeleteHotelAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
