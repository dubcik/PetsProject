using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.AnimalTypeCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.AnimalTypeQuery;

namespace PetsProject.Server.AnimalTypesController
{
    [Route("api/animaltypes")]
    [ApiController]
    public class AnimalTypesController : BaseController
    {
        public AnimalTypesController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<AnimalTypeDto>?>>> GetAnimalTypes()
        {
            var animalTypes = await _mediator.Send(new GetAnimalTypesQuery());

            return ResponseQuery(animalTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AnimalTypeDto?>>> GetAnimalType(int id)
        {
            var animalTypes = await _mediator.Send(new GetAnimalTypeByIdQuery(id));
            return ResponseQuery(animalTypes);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostAnimalType(AddAnimalTypeDto animalType)
        {
            var result = await _mediator.Send(new AddAnimalTypeCommand(animalType));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutAnimalType(long id, AddAnimalTypeDto animalType)
        {
            UpdateAnimalTypeDto updateAnimalTypeDto = new()
            {
                Id = id,
                Description = animalType.Description
            };

            var result = await _mediator.Send(new UpdateAnimalTypeCommand(updateAnimalTypeDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteAnimalType(int id)
        {
            var result = await _mediator.Send(new DeleteAnimalTypeCommand(id));

            return ResponseCommand(result);
        }
    }
}
