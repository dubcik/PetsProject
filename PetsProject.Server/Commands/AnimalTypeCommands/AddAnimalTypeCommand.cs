using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.AnimalTypeCommands
{
    public class AddAnimalTypeCommand : IRequest<bool>
    {
        public AddAnimalTypeDto AnimalType { get; set; }

        public AddAnimalTypeCommand(AddAnimalTypeDto animalType)
        {
            AnimalType = animalType;
        }
    }
}
