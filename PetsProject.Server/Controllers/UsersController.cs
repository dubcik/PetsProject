using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dto;
using PetsProject.Server.Query.LoginQuery;

[Route("api/users")]
[ApiController]
public class UsersController : ControllerBase
{
    //private readonly IUser _userServices;

    public UsersController()//IUser userServices)
    {
        //_userServices = userServices;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        // var response = await _userServices.GetAllUsersAsync();
         return Ok(new List<UserDto>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
       /* var response = await _userServices.GetUsersByIdAsync(id);

        if (response == null)
        {
            return NotFound();
        }*/

        return Ok(new UserDto()
        {
            Email = "test",
            Login = "test",
            FirstName = "test",
            LastName = "test",
            DateOfBirth = new DateTime(1990,12,12),
            IsActive = true,
            PhoneNumber = "test",
            RoleId = 1
        });
    }

    [HttpPost]
    public async Task<ActionResult> PostUser(AddUserDto user)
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
    public async Task<IActionResult> PutUser(long id, AddUserDto user)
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
