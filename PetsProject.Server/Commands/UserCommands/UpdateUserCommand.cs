using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.UserCommands
{
    public class UpdateUserCommand : IRequest<bool>
    {
        public UpdateUserDto UpdateUserDto { get; set; }

        public UpdateUserCommand(UpdateUserDto updateUserDto)
        {
            UpdateUserDto = updateUserDto;
        }
    }
}
