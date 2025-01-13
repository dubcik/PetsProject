using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;

namespace PetsProject.Server.Handlers.Animals
{
    public class UpdateAnimalCommandHandler : IRequestHandler<UpdateAnimalCommand, bool>
    {
        private readonly IAnimalsWriteService _animalsWriteService;

        public UpdateAnimalCommandHandler(IAnimalsWriteService animalsWriteService)
        {
            _animalsWriteService = animalsWriteService;
        }

        public async Task<bool> Handle(UpdateAnimalCommand request, CancellationToken cancellationToken)
        {
            return await _animalsWriteService.PutAnimalAsync(request.Animal);
        }
    }
}
