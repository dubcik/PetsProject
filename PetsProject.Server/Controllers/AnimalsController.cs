using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    //[Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<AnimalDTO>>> GetAnimals()
    {
        //var animal = await _animalServices.GetAllAnimalsAsync();
        return Ok(new List<AnimalDTO>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalDTO>> GetAnimal(int id)
    {
        /*var animal = await _animalServices.GetAnimalByIdAsync(id);

        if (animal == null)
        {
            return NotFound();
        }*/

        return Ok(new AnimalDTO());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostAnimal(AddAnimalDTO animal)
    {
       /* var response = await _animalServices.PostAnimalAsync(animal);
        if (response == "failed: Animal exist" || response == "failed: Client does does not exist" || response == "failed: AnimalType does does not exist" )
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimal(long id, AddAnimalDTO animal)
    {
       /* var response = await _animalServices.PutAnimalAsync(id, animal);
        if (response == "failed: Animal not exist" || response == "failed: Client does does not exist" || response == "failed: AnimalType does does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAnimal(int id)
    {
       /* bool deleted = await _animalServices.DeleteAnimalAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
