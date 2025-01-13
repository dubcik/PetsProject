using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.ClientCommands;

namespace PetsProject.Server.Handlers.Client
{
    public class AddClientCommandHandler : IRequestHandler<AddClientCommand, bool>
    {
        private readonly IClientsWriteService _clientsWriteService;

        public AddClientCommandHandler(IClientsWriteService clientsWriteService)
        {
            _clientsWriteService = clientsWriteService;
        }

        public async Task<bool> Handle(AddClientCommand request, CancellationToken cancellationToken)
        {
            return await _clientsWriteService.PostClientAsync(request.AddClientDto);
        }
    }
}
