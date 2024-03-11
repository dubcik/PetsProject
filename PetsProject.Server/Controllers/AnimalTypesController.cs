using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

[Route("api/animaltypes")]
[ApiController]
public class AnimalTypesController : ControllerBase
{
    private readonly CustomerContext _context;

    public AnimalTypesController(CustomerContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnimalType>>> GetAnimalTypes()
    {
        return await _context.AnimalTypes.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AnimalType>> GetAnimalType(int id)
    {
        var animalType = await _context.AnimalTypes.FindAsync(id);

        if (animalType == null)
        {
            return NotFound();
        }

        return animalType;
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalType>> PostAnimalType(AnimalType animalType)
    {
        _context.AnimalTypes.Add(animalType);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAnimalType", new { id = animalType.AnimalTypeId }, animalType);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimalType(int id, AnimalType animalType)
    {
        if (id != animalType.AnimalTypeId)
        {
            return BadRequest();
        }

        _context.Entry(animalType).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.AnimalTypes.Any(e => e.AnimalTypeId == id))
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
    public async Task<IActionResult> DeleteAnimalType(int id)
    {
        var animalType = await _context.AnimalTypes.FindAsync(id);
        if (animalType == null)
        {
            return NotFound();
        }

        _context.AnimalTypes.Remove(animalType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
