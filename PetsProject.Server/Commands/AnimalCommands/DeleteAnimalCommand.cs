using MediatR;
using PetsProject.Core.Services;

namespace PetsProject.Server.Commands.AnimalCommands
{
    public class DeleteAnimalCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteAnimalCommand(long id)
        {
            Id = id;
        }
    }
}
