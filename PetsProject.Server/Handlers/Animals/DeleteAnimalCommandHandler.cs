using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;

namespace PetsProject.Server.Handlers.Animals
{
    public class DeleteAnimalCommandHandler : IRequestHandler<DeleteAnimalCommand, bool>
    {
        private readonly IAnimalsWriteService _animalsWriteService;

        public DeleteAnimalCommandHandler(IAnimalsWriteService animalsWriteService)
        {
            _animalsWriteService = animalsWriteService;
        }

        public async Task<bool> Handle(DeleteAnimalCommand request, CancellationToken cancellationToken)
        {
            return await _animalsWriteService.DeleteAnimalAsync(request.Id);
        }
    }
}
