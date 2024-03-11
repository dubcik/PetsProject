using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using PetsProject.Server.Query.Animal;
using PetsProject.Server.Query.Client;
using PetsProject.Server.Query.Users;
using static PetsProject.Server.Query.Client.GetClientsQuery;
using static PetsProject.Server.Query.Users.GetUserQuery;

[Route("api/clients")]
[ApiController]
public class ClientsController : ControllerBase
{
    private readonly CustomerContext _context;

    public ClientsController(CustomerContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
    {
        var query = new GetClientsQuery(_context);
        var clients = await query.GetAllClientsAsync();
        return Ok(clients);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDTO>> GetClient(int id)
    {
        var query = new GetClientsQuery(_context);
        var client = await query.GetClientByIdAsync(id);

        if (client == null)
        {
            return NotFound();
        }

        return client;
    }

    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<ClientDTO>> PostClient(bool hasAnimal,ClientDTO client)
    {
        var response = await new PostClientQuery(_context).PostClientAsync(client, hasAnimal);
        if (response == "failed: Client exist")
        {
            return BadRequest(response);
        }
        var newClient = await _context.Clients.FirstOrDefaultAsync(u => u.ClientId == client.ClientId);
        var newClientDTO = ClientDTO.From(newClient);
        return CreatedAtAction(nameof(GetClient), new { id = client.ClientId }, newClientDTO);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutClient(int id, ClientDTO clientDTO)
    {
        var result = await new PutClientQuery(_context).PutClientAsync(id, clientDTO);

        if (result == null)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        bool deleted = await new DeleteClientQuery(_context).DeleteClientAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return Ok();
    }
}
