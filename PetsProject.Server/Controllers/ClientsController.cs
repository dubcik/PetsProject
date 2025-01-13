using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.ClientCommands;
using PetsProject.Server.Query.ClientQuery;


namespace PetsProject.Server.ClientsController
{
    [Route("api/clients")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            var clients = await _mediator.Send(new GetClientsQuery());
            return Ok(clients);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ClientDto>> GetClient(int id)
        {
            var client = await _mediator.Send(new GetClientByIdQuery(id));

            if (client == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(client);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ClientDto>> PostClient(AddClientDto client)
        {
            var response = await _mediator.Send(new AddClientCommand(client));
            if (response)
            {
                return BadRequest("Failed: Client exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutClient(long id, AddClientDto ClientDto)
        {

            UpdateClientDto updateDto = new()
            {
                Id = id,
                IDNP = ClientDto.IDNP,
                Name = ClientDto.Name,
                Surname = ClientDto.Surname,
                PhoneNumber = ClientDto.PhoneNumber,
                VeterinarContact = ClientDto.VeterinarContact,
                VeterinarName = ClientDto.VeterinarName,
                Address = ClientDto.Address
            };

            var response = await _mediator.Send(new UpdateClientCommand(updateDto));

            if (response)
            {
                return BadRequest("Failed: Client not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var response = await _mediator.Send(new DeleteClientCommand(id));

            if (!response)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}