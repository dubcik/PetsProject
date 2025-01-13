using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;

namespace PetsProject.Server.Handlers.Animals
{
    public class AddAnimalCommandHandler : IRequestHandler<AddAnimalCommand, bool>
    {
        private readonly IAnimalsWriteService _animalsWriteService;

        public AddAnimalCommandHandler(IAnimalsWriteService animalsWriteService)
        {
            _animalsWriteService = animalsWriteService;
        }

        public async Task<bool> Handle(AddAnimalCommand request, CancellationToken cancellationToken)
        {
            return await _animalsWriteService.PostAnimalAsync(request.Animal);
        }
    }
}
