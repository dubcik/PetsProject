using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.ViewModels;
using PetsProject.Server.Query.AnimalQuery;
using PetsProject.Server.Commands.AnimalCommands;
using MediatR;

namespace PetsProject.Server.AnimalsController
{
    [Route("api/animals")]
    [ApiController]
    /* SQRS(differnt project for Comamand and Query) ReadProject + WriteProject
     * 
     * View/API
     * BL(mediator/handler(command + query) + service)
     * Persistance/Entity()
     */

    public class AnimalsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AnimalsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        //[Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<IEnumerable<AnimalViewModels>>> GetAnimals()
        {
            var animals = await _mediator.Send(new GetAnimalsQuery());
            return Ok(animals);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<AnimalViewModels?>> GetAnimal(int id)
        {
            var animal = await _mediator.Send(new GetAnimalByIdQuery(id));
            if (animal != null)
            {
                return NotFound();
            }
            else
            {
                return Ok(animal);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult> PostAnimal(AddAnimalDto animal)
        {
            var result = await _mediator.Send(new AddAnimalCommand(animal));
            if (!result)
            {
                return BadRequest("failed to add Animal");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutAnimal(UpdateAnimalDto animal)
        {
            var result = await _mediator.Send(new UpdateAnimalCommand(animal));
            if (!result)
            {
                return BadRequest("failed to update Animal");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            var result = await _mediator.Send(new DeleteAnimalCommand(id));
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
