using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using PetsProject.Server.Query.Animal;
using PetsProject.Server.Query.Users;
using static PetsProject.Server.Query.Animal.GetAnimalsQuery;
using static PetsProject.Server.Query.Users.GetUserQuery;

[Route("api/animals")]
[ApiController]
public class AnimalsController : ControllerBase
{
    private readonly CustomerContext _context;

    public AnimalsController(CustomerContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals()
    {
        var query = new GetAnimalsQuery(_context);
        var animal = await query.GetAllAnimalsAsync();
        return Ok(animal);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalDTO>> GetAnimal(int id)
    {
        var query = new GetAnimalsQuery(_context);
        var animal = await query.GetAnimalByIdAsync(id);

        if (animal == null)
        {
            return NotFound();
        }

        return animal;
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalDTO>> PostAnimal(int cliendId, AnimalDTO animal)
    {
        var response = await new PostAnimalQuery(_context).PostAnimalAsync(cliendId, animal);
        if (response == "failed: Animal exist" || response == "failed: Client does not exist" || response == "failed: AnimalType does not exist" )
        {
            return BadRequest(response);
        }
        var newAnimal = await _context.Animals.FirstOrDefaultAsync(u => u.AnimalId == animal.AnimalId);
        var newUserDTO = AnimalDTO.From(newAnimal);
        return CreatedAtAction(nameof(GetAnimal), new { id = animal.AnimalId }, newUserDTO);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimal(int id, int cliendId, AnimalDTO animal)
    {
        var result = await new PutAnimalQuery(_context).PutAnimalAsync(id, cliendId, animal);

        if (result == null)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAnimal(int id)
    {
        bool deleted = await new DeleteAnimalQuery(_context).DeleteAnimalAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return Ok();
    }
}
