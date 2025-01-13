using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalTypeCommands;

namespace PetsProject.Server.Handlers.AnimalType
{
    public class AddAnimalTypeCommandHandler : IRequestHandler<AddAnimalTypeCommand, bool>
    {
        private readonly IAnimalTypesWriteService _animalTypesWriteService;

        public AddAnimalTypeCommandHandler(IAnimalTypesWriteService animalTypesWriteService)
        {
            _animalTypesWriteService = animalTypesWriteService;
        }

        public async Task<bool> Handle(AddAnimalTypeCommand request, CancellationToken cancellationToken)
        {
            return await _animalTypesWriteService.PostAnimalTypeAsync(request.AnimalType);
        }
    }
}
