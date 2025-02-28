using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.ViewModels;
using PetsProject.Server.Query.AnimalQuery;
using PetsProject.Server.Commands.AnimalCommands;
using MediatR;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;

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

    public class AnimalsController : BaseController
    {
        public AnimalsController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        //[Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<IEnumerable<AnimalViewModels>?>>> GetAnimals()
        {
            var animals = await _mediator.Send(new GetAnimalsQuery());
            return ResponseQuery(animals);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<AnimalViewModels?>>> GetAnimal(int id)
        {
            var animal = await _mediator.Send(new GetAnimalByIdQuery(id));

            return ResponseQuery(animal);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostAnimal(AddAnimalDto animal)
        {
            var result = await _mediator.Send(new AddAnimalCommand(animal));
            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutAnimal(UpdateAnimalDto animal)
        {
            var result = await _mediator.Send(new UpdateAnimalCommand(animal));
            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteAnimal(int id)
        {
            var result = await _mediator.Send(new DeleteAnimalCommand(id));
            return ResponseCommand(result);
        }
    }
}
