using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Models;
using PetsProject.Server.Query.AnimalQuery;
using static PetsProject.Server.Query.AnimalQuery.AnimalService;

[Route("api/animals")]
[ApiController]
public class AnimalsController : ControllerBase
{
    private readonly IAnimal _animalServices;

    public AnimalsController(IAnimal animalServices)
    {
        _animalServices = animalServices;
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals()
    {
        var animal = await _animalServices.GetAllAnimalsAsync();
        return Ok(animal);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalDTO>> GetAnimal(int id)
    {
        var animal = await _animalServices.GetAnimalByIdAsync(id);

        if (animal == null)
        {
            return NotFound();
        }

        return Ok(animal);
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostAnimal(int cliendId, AnimalDTO animal)
    {
        var response = await _animalServices.PostAnimalAsync(cliendId, animal);
        if (response == "failed: Animal exist" || response == "failed: Client does not exist" || response == "failed: AnimalType does not exist" )
        {
            return BadRequest(response);
        }

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimal(int cliendId, AnimalDTO animal)
    {
        var response = await _animalServices.PutAnimalAsync(cliendId, animal);
        if (response == "failed: Animal exist" || response == "failed: Client does not exist" || response == "failed: AnimalType does not exist")
        {
            return BadRequest(response);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAnimal(int id)
    {
        bool deleted = await _animalServices.DeleteAnimalAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return Ok();
    }
}
