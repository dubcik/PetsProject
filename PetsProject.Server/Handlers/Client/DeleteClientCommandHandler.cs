using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.ClientCommands;

namespace PetsProject.Server.Handlers.Client
{
    public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand, bool>
    {
        private readonly IClientsWriteService _clientsWriteService;

        public DeleteClientCommandHandler(IClientsWriteService clientsWriteService)
        {
            _clientsWriteService = clientsWriteService;
        }

        public async Task<bool> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
        {
            return await _clientsWriteService.DeleteClientAsync(request.Id);
        }
    }
}
