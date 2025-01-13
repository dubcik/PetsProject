using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.UserCommands
{
    public class AddUserCommand : IRequest<bool>
    {
        public AddUserDto UserDto { get; set; }

        public AddUserCommand(AddUserDto userDto)
        {
            UserDto = userDto;
        }
    }
}
