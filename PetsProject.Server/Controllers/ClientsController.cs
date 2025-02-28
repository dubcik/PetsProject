using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.ClientCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.ClientQuery;


namespace PetsProject.Server.ClientsController
{
    [Route("api/clients")]
    [ApiController]
    public class ClientsController : BaseController
    {
        public ClientsController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<ClientDto>?>>> GetClients() 
        {
            var clients = await _mediator.Send(new GetClientsQuery());

            return ResponseQuery(clients);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<ClientDto?>>> GetClient(int id) 
        {
            var client = await _mediator.Send(new GetClientByIdQuery(id));

            return ResponseQuery(client);
        }

        [HttpPost]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PostClient(AddClientDto client)
        {
            var result = await _mediator.Send(new AddClientCommand(client));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutClient(long id, AddClientDto ClientDto)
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

            var result = await _mediator.Send(new UpdateClientCommand(updateDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteClient(int id)
        {
            var result = await _mediator.Send(new DeleteClientCommand(id));

            return ResponseCommand(result);
        }
    }
}