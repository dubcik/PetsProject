using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

[Route("api/hotelspaces")]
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
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<HotelSpace>> PostHotelSpace(int UserId, HotelSpace hotelSpace)
    {
        var userId = await _context.Users.FindAsync(UserId);

        hotelSpace.CreatedById = userId.UserId;
        hotelSpace.CreatedDate = DateTime.UtcNow;

        _context.HotelSpaces.Add(hotelSpace);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHotelSpace), new { id = hotelSpace.HotelSpaceId }, hotelSpace);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutHotelSpace(int id, int UserId, HotelSpace hotelSpace)
    {
        if (id != hotelSpace.HotelSpaceId)
        {
            return BadRequest();
        }

        var existingHotelSpace = await _context.HotelSpaces.AsNoTracking().FirstOrDefaultAsync(h => h.HotelSpaceId == id);
        if (existingHotelSpace == null)
        {
            return NotFound();
        }

        hotelSpace.CreatedBy = existingHotelSpace.CreatedBy;
        hotelSpace.CreatedDate = existingHotelSpace.CreatedDate;

        var userId = await _context.Users.FindAsync(UserId);

        hotelSpace.LastModifiedById = userId.UserId;
        hotelSpace.LastModifiedDate = DateTime.UtcNow;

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
