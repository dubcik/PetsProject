using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.ClientQuery;

namespace PetsProject.Server.Handlers.Client
{
    public class GetClientByIdQueryHandler : IRequestHandler<GetClientByIdQuery, ClientDto?>
    {
        private readonly IClientsReadService _clientsReadService;

        public GetClientByIdQueryHandler(IClientsReadService clientsReadService)
        {
            _clientsReadService = clientsReadService;
        }

        public async Task<ClientDto?> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
        {
            var client = await _clientsReadService.GetClientByIdAsync(request.Id);
            return client == null ? null : client;
        }
    }
}