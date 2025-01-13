using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.AnimalTypeCommands
{
    public class UpdateAnimalTypeCommand : IRequest<bool>
    {
        public UpdateAnimalTypeDto AnimalType { get; set; }

        public UpdateAnimalTypeCommand(UpdateAnimalTypeDto animalType)
        {
            AnimalType = animalType;
        }
    }
}
