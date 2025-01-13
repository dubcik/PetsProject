using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.AnimalTypeCommands;
using PetsProject.Server.Query.AnimalTypeQuery;

namespace PetsProject.Server.AnimalTypesController
{
    [Route("api/animaltypes")]
    [ApiController]
    public class AnimalTypesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AnimalTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnimalTypeDto>>> GetAnimalTypes()
        {
            var animalTypes = await _mediator.Send(new GetAnimalTypesQuery());

            return Ok(animalTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AnimalTypeDto>> GetAnimalType(int id)
        {

            var animalTypes = await _mediator.Send(new GetAnimalTypeByIdQuery(id));

            if (animalTypes == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(animalTypes);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult> PostAnimalType(AddAnimalTypeDto animalType)
        {
            var result = await _mediator.Send(new AddAnimalTypeCommand(animalType));
            if (result)
            {
                return BadRequest("Failed: UpdateBookingDto does does not exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutAnimalType(long id, AddAnimalTypeDto animalType)
        {
            UpdateAnimalTypeDto updateAnimalTypeDto = new()
            {
                Id = id,
                Description = animalType.Description
            };

            var result = await _mediator.Send(new UpdateAnimalTypeCommand(updateAnimalTypeDto));
            if (result)
            {
                return BadRequest("Failed: UpdateBookingDto does does not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAnimalType(int id)
        {
            var result = await _mediator.Send(new DeleteAnimalTypeCommand(id));

            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
