using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.AnimalTypeQuery;
using static PetsProject.Server.Query.AnimalTypeQuery.AnimalTypeService;

[Route("api/animaltypes")]
[ApiController]
public class AnimalTypesController : ControllerBase
{
    private readonly IAnimalType _animalTypeService;

    public AnimalTypesController(IAnimalType animalTypeService)
    {
        _animalTypeService = animalTypeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnimalTypeDTO>>> GetAnimalTypes()
    {
       // var animalType = await _animalTypeService.GetAllAnimalTypesAsync();
        return Ok(new List<AnimalTypeDTO>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AnimalTypeDTO>> GetAnimalType(int id)
    {
       /* var animalType = await _animalTypeService.GetAnimalTypeByIdAsync(id);

        if (animalType == null)
        {
            return NotFound();
        }*/

        return Ok(new AnimalTypeDTO());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostAnimalType(AddAnimalTypeDTO animalType)
    {
        /*var response = await _animalTypeService.PostAnimalTypeAsync(animalType);
        if (response == "failed: AnimalType does does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimalType(long id, AddAnimalTypeDTO animalType)
    {
        /*var response = await _animalTypeService.PutAnimalTypeAsync(id, animalType);
        if (response == "failed: AnimalType does does not exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAnimalType(int id)
    {
        /*bool deleted = await _animalTypeService.DeleteAnimalTypeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
