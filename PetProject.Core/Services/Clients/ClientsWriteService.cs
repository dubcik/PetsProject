

using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class ClientsWriteService : IClientsWriteService
    {
        private readonly IClientRepository _clientService;

        public ClientsWriteService(IClientRepository clientService) : base()
        {
            _clientService = clientService;
        }

        public async Task<bool> PostClientAsync(AddClientDto addClientDTO)
        {
            return await _clientService.PostAsync(addClientDTO);
        }
        public async Task<bool> PutClientAsync(UpdateClientDto addClientDTO)
        {
            return await _clientService.UpdateAsync(addClientDTO);
        }
        public async Task<bool> DeleteClientAsync(long id)
        {
            return await _clientService.DeleteAsync(id);
        }
    }
}
