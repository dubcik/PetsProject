using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using PetsProject.Server.Query.Users;
using static PetsProject.Server.Query.Users.GetUserQuery;
using static PetsProject.Server.Query.Users.PostUserQuery;

[Route("api/users")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly CustomerContext _context;

    public UsersController(CustomerContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers()
    {
        var query = new GetUserQuery(_context);
        var users = await query.GetAllUsersAsync(); 
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDTO>> GetUser(int id)
    {
        var query = new GetUserQuery(_context);
        var user = await query.GetUsersByIdAsync(id);
        
        if (user == null)
        {
            return NotFound();
        }

        return user;
    }

    [HttpPost]
    public async Task<ActionResult<UserDTO>> PostUser(AddUserDTO user)
    {
        var response = await new PostUserQuery(_context).PostUsersAsync(user);
        if (response == "failed: User exist")
        {
            return BadRequest(response);
        }
        var newUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
        var newUserDTO = UserDTO.From(newUser);
        return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, newUserDTO);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> PutUser(int id, AddUserDTO user)
    {
        var result = await new PutUserQuery(_context).PutUsersAsync(id, user);

        if (result == null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        bool deleted = await new DeleteUserQuery(_context).DeleteUserAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
