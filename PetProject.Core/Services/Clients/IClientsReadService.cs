using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IClientsReadService
    {
        public Task<IEnumerable<ClientDto>> GetAllClientsAsync();
        public Task<ClientDto?> GetClientByIdAsync(long id);
    }
}
