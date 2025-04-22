using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.Commands.UserCommands;
using PetsProject.Server.Controllers;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.UserQuery;

namespace PetsProject.Server.UsersController
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : BaseController
    {
        public UsersController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>?>>> GetUsers() 
        {
            var users = await _mediator.Send(new GetUsersQuery());

            return ResponseQuery(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto?>>> GetUser(int id)
        {
            var user = await _mediator.Send(new GetUserByIdQuery(id));

            return ResponseQuery(user);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<bool>>> PostUser(AddUserDto user)
        {
            var result = await _mediator.Send(new AddUserCommand(user));

            return ResponseCommand(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> PutUser(long id, AddUserDto user)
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

            var result = await _mediator.Send(new UpdateUserCommand(updateUserDto));

            return ResponseCommand(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUser(int id)
            // пересмотреть удаление юзера вместо полного удаления необходиом удалить лишь персональные данные!!!
        {
            var result = await _mediator.Send(new DeleteUserCommand(id));

            return ResponseCommand(result);
        }
    }
}
