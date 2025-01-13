using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.ClientQuery;

namespace PetsProject.Server.Handlers.Client
{
    public class GetClientsQueryHandler : IRequestHandler<GetClientsQuery, IEnumerable<ClientDto>>
    {
        private readonly IClientsReadService _clientsReadService;

        public GetClientsQueryHandler(IClientsReadService clientsReadService)
        {
            _clientsReadService = clientsReadService;
        }

        public async Task<IEnumerable<ClientDto>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
        {
                return await _clientsReadService.GetAllClientsAsync();
        }
    }
}