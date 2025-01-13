using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;

namespace PetsProject.Server.Handlers.AnimalType
{
    public class DeleteAnimalTypeCommandHandler : IRequestHandler<DeleteAnimalCommand, bool>
    {
        private readonly IAnimalTypesWriteService _animalTypesWriteService;

        public DeleteAnimalTypeCommandHandler(IAnimalTypesWriteService animalTypesWriteService)
        {
            _animalTypesWriteService = animalTypesWriteService;
        }

        public async Task<bool> Handle(DeleteAnimalCommand request, CancellationToken cancellationToken)
        {
            return await _animalTypesWriteService.DeleteAnimalTypeAsync(request.Id);
        }
    }
}
