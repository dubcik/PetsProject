using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.ClientQuery;
using static PetsProject.Server.Query.ClientQuery.ClientService;

[Route("api/clients")]
[ApiController]
public class ClientsController : ControllerBase
{
    private readonly IClient _clientServices;
    public ClientsController(IClient clientServices)
    {
        _clientServices = clientServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
    {
        //var clients = await _clientServices.GetAllClientsAsync();
        return Ok(new List<ClientDTO>());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDTO>> GetClient(int id)
    {
       /* var client = await _clientServices.GetClientByIdAsync(id);

        if (client == null)
        {
            return NotFound();
        }*/

        return Ok(new ClientDTO());
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDTO>> PostClient(AddClientDTO client)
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
    public async Task<IActionResult> PutClient(long id, AddClientDTO clientDTO)
    {
       /* var result = await _clientServices.PutClientAsync(id, clientDTO);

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
