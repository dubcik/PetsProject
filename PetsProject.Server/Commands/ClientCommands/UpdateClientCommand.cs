using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.ClientCommands
{
    public class UpdateClientCommand : IRequest<bool>
    {
        public UpdateClientDto UpdateClientDto { get; set; }

        public UpdateClientCommand(UpdateClientDto updateClientDto)
        {
            UpdateClientDto = updateClientDto;
        }
    }
}
