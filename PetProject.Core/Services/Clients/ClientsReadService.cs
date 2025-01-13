using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class ClientsReadService : IClientsReadService
    {
        private readonly IClientRepository _clientService;

        public ClientsReadService(IClientRepository clientService) : base()
        {
            _clientService = clientService;
        }
        public async Task<IEnumerable<ClientDto>> GetAllClientsAsync()
        {
            return await _clientService.GetListAsync();
        }
        public async Task<ClientDto?> GetClientByIdAsync(long id)
        {
            return await _clientService.GetAsync(id);
        }
    }
}
