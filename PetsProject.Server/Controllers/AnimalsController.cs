using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dto;

[Route("api/animals")]
[ApiController]
public class AnimalsController : ControllerBase
{
    //private readonly IAnimal _animalServices;

    public AnimalsController()//IAnimal animalServices)
    {
       // _animalServices = animalServices;
    }

    [HttpGet]
    //[Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<AnimalDto>>> GetAnimals()
    {
        //var animal = await _animalServices.GetAllAnimalsAsync();
        return Ok(new List<AnimalDto>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<AnimalDto>> GetAnimal(int id)
    {
        /*var animal = await _animalServices.GetAnimalByIdAsync(id);

        if (animal == null)
        {
            return NotFound();
        }*/

        return Ok(new AnimalDto() { 
            Id = 1,
            Name = "test",
            AnimalTypeId = 1,
            ClientId = 1
        });
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostAnimal(AddAnimalDto animal)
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
    public async Task<IActionResult> PutAnimal(long id, AddAnimalDto animal)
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
