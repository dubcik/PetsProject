using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dto;

[Route("api/clients")]
[ApiController]
public class ClientsController : ControllerBase
{
    //private readonly IClient _clientServices;
    public ClientsController()//IClient clientServices)
    {
       // _clientServices = clientServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
    {
        //var clients = await _clientServices.GetAllClientsAsync();
        return Ok(new List<ClientDto>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDto>> GetClient(int id)
    {
       /* var client = await _clientServices.GetClientByIdAsync(id);

        if (client == null)
        {
            return NotFound();
        }*/

        return Ok(new ClientDto()
        {
            Id = 1,
            IDNP = "12345678901478",
            Surname = "Test",
            Name = "Test",
            PhoneNumber = "Test",
            Address = "Test",
            CreatedDate = DateTime.Now,
            VeterinarName = "Test",
            VeterinarContact = "Test"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDto>> PostClient(AddClientDto client)
    {
        /*var response = await _clientServices.PostClientAsync(client);
        if (response == "failed: Client exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutClient(long id, AddClientDto ClientDto)
    {
       /* var result = await _clientServices.PutClientAsync(id, ClientDto);

        if (result == "failed: Client not exist")
        {
            return NotFound(result);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        /*bool deleted = await _clientServices.DeleteClientAsync(id);

        if (!deleted)
        {
            return NotFound();
        }*/

        return Ok();
    }
}
