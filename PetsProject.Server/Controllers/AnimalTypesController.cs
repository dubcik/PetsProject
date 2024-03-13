using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using PetsProject.Server.Query.AnimalQuery;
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
    public async Task<ActionResult<IEnumerable<AnimalType>>> GetAnimalTypes()
    {
        var animalType = await _animalTypeService.GetAllAnimalTypesAsync();
        return Ok(animalType);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AnimalType>> GetAnimalType(int id)
    {
        var animalType = await _animalTypeService.GetAnimalTypeByIdAsync(id);

        if (animalType == null)
        {
            return NotFound();
        }

        return Ok(animalType);
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult> PostAnimalType(AnimalTypeDTO animalType)
    {
        var response = await _animalTypeService.PostAnimalTypeAsync(animalType);
        if (response == "failed: AnimalType does not exist")
        {
            return BadRequest(response);
        }

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutAnimalType(AnimalTypeDTO animalType)
    {
        var response = await _animalTypeService.PutAnimalTypeAsync(animalType);
        if (response == "failed: AnimalType does not exist")
        {
            return BadRequest(response);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAnimalType(int id)
    {
        bool deleted = await _animalTypeService.DeleteAnimalTypeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return Ok();
    }
}
