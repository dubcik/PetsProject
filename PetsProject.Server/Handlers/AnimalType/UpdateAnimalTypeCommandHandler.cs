using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;
using PetsProject.Server.Commands.AnimalTypeCommands;

namespace PetsProject.Server.Handlers.AnimalType
{
    public class UpdateAnimalTypeCommandHandler : IRequestHandler<UpdateAnimalTypeCommand, bool>
    {
        private readonly IAnimalTypesWriteService _animalTypesWriteService;

        public UpdateAnimalTypeCommandHandler(IAnimalTypesWriteService animalTypesWriteService)
        {
            _animalTypesWriteService = animalTypesWriteService;
        }

        public async Task<bool> Handle(UpdateAnimalTypeCommand request, CancellationToken cancellationToken)
        {
            return await _animalTypesWriteService.PutAnimalTypeAsync(request.AnimalType);
        }
    }
}
