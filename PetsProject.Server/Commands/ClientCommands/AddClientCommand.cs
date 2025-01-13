using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.ClientCommands
{
    public class AddClientCommand : IRequest<bool>
    {
        public AddClientDto AddClientDto { get; set; }

        public AddClientCommand(AddClientDto clientDto)
        {
            AddClientDto = clientDto;
        }
    }
}
