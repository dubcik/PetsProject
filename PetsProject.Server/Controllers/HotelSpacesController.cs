using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.HotelSpaceQuery;
using static PetsProject.Server.Query.HotelSpaceQuery.HotelSpaceService;

[Route("api/hotelspaces")]
[ApiController]
public class HotelSpacesController : ControllerBase
{
    private readonly IHotelSpace _hotelSpace;

    public HotelSpacesController(IHotelSpace hotelSpace)
    {
        _hotelSpace = hotelSpace;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HotelSpaceDTO>>> GetHotelSpaces()
    {
       // var response = await _hotelSpace.GetAllHotelSpacesAsync();
        return Ok(new List<HotelSpaceDTO>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HotelSpaceDTO>> GetHotelSpace(int id)
    {
       /* var response = await _hotelSpace.GetHotelSpaceByIdAsync(id);

        if (response == null)
        {
            return NotFound();
        }*/

        return Ok(new HotelSpaceDTO());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostHotelSpace(AddHotelSpaceDTO hotelSpace)
    {
       /* var response = await _hotelSpace.PostHotelSpaceAsync(hotelSpace);
        if (response == "failed: HotelSpace exist" || response == "failed: Hotel does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutHotelSpace(long id, AddHotelSpaceDTO hotelSpace)
    {
        /*var response = await _hotelSpace.PutHotelSpaceAsync(id, hotelSpace);

        if (response == "failed: HotelSpace does not exist" || response == "failed: Hotel does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteHotelSpace(long id)
    {
       /* bool deleted = await _hotelSpace.DeleteHotelSpaceAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
