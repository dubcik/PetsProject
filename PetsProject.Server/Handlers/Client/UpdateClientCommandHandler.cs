using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.ClientCommands;

namespace PetsProject.Server.Handlers.Client
{
    public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand, bool>
    {
        private readonly IClientsWriteService _clientsWriteService;

        public UpdateClientCommandHandler(IClientsWriteService clientsWriteService)
        {
            _clientsWriteService = clientsWriteService;
        }

        public async Task<bool> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
        {
            return await _clientsWriteService.PutClientAsync(request.UpdateClientDto);
        }
    }
}
