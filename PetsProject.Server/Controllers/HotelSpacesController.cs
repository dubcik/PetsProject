using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class HotelSpacesController : ControllerBase
{
    private readonly CustomerContext _context;

    public HotelSpacesController(CustomerContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HotelSpace>>> GetHotelSpaces()
    {
        return await _context.HotelSpaces.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HotelSpace>> GetHotelSpace(int id)
    {
        var hotelSpace = await _context.HotelSpaces.FindAsync(id);

        if (hotelSpace == null)
        {
            return NotFound();
        }

        return hotelSpace;
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<HotelSpace>> PostHotelSpace(HotelSpace hotelSpace)
    {
        _context.HotelSpaces.Add(hotelSpace);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHotelSpace), new { id = hotelSpace.HotelSpaceId }, hotelSpace);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> PutHotelSpace(int id, HotelSpace hotelSpace)
    {
        if (id != hotelSpace.HotelSpaceId)
        {
            return BadRequest();
        }

        _context.Entry(hotelSpace).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.HotelSpaces.Any(e => e.HotelSpaceId == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteHotelSpace(int id)
    {
        var hotelSpace = await _context.HotelSpaces.FindAsync(id);
        if (hotelSpace == null)
        {
            return NotFound();
        }

        _context.HotelSpaces.Remove(hotelSpace);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
