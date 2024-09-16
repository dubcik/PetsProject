using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.UsersQuery;
using static PetsProject.Server.Query.UsersQuery.UserService;

[Route("api/users")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUser _userServices;

    public UsersController(IUser userServices)
    {
        _userServices = userServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers()
    {
        // var response = await _userServices.GetAllUsersAsync();
         return Ok(new List<UserDTO>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDTO>> GetUser(int id)
    {
       /* var response = await _userServices.GetUsersByIdAsync(id);

        if (response == null)
        {
            return NotFound();
        }*/

        return Ok(new UserDTO());
    }

    [HttpPost]
    public async Task<ActionResult> PostUser(AddUserDTO user)
    {
       /* var response = await _userServices.PostUsersAsync(user);
        if (response == "failed: User exist")
        {
            return BadRequest(response);
        }*/
       
        return Ok();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> PutUser(long id, AddUserDTO user)
    {
        /*var response = await _userServices.PutUsersAsync(id, user);

        if (response == "failed: User exist")
        {
            return BadRequest(response);
        }*/

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        /*bool deleted = await _userServices.DeleteUserAsync(id);

        if (!deleted)
        {
            return NotFound();
        }
        */
        return Ok();
    }
}
