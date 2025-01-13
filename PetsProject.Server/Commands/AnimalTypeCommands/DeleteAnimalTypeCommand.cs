using MediatR;

namespace PetsProject.Server.Commands.AnimalTypeCommands
{
    public class DeleteAnimalTypeCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteAnimalTypeCommand(long id)
        {
            Id = id;
        }
    }
}
