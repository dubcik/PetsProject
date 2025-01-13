using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.UserCommands;
using PetsProject.Server.Query.UserQuery;

namespace PetsProject.Server.UsersController
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var response = await _mediator.Send(new GetUsersQuery());
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var response = await _mediator.Send(new GetUserByIdQuery(id));

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> PostUser(AddUserDto user)
        {
            var response = await _mediator.Send(new AddUserCommand(user));
            if (response)
            {
                return BadRequest("Failed: User exist");
            }

            return Ok();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> PutUser(long id, AddUserDto user)
        {
            UpdateUserDto updateUserDto = new()
            {
                Id = id,
                Email = user.Email,
                Login = user.Login,
                Password = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                PhoneNumber = user.PhoneNumber,
                RoleId = user.RoleId,
            };

            var response = await _mediator.Send(new UpdateUserCommand(updateUserDto));
            if (response)
            {
                return BadRequest("Failed: User does not exist");
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var response = await _mediator.Send(new DeleteUserCommand(id));
            if (!response)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
