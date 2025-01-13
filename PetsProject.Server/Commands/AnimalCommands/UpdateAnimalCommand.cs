using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.AnimalCommands
{
    public class UpdateAnimalCommand : IRequest<bool>
    {
        public UpdateAnimalDto Animal { get; set; }

        public UpdateAnimalCommand(UpdateAnimalDto animal)
        {
            Animal = animal;
        }
    }
}
