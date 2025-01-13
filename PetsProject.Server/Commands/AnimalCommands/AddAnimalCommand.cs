using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.AnimalCommands
{
    public class AddAnimalCommand : IRequest<bool>
    {
        public AddAnimalDto Animal { get; set; }

        public AddAnimalCommand(AddAnimalDto animal)
        {
            Animal = animal;
        }
    }
}
