

using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IClientsWriteService
    {
        public Task<bool> PostClientAsync(AddClientDto addClientDTO);
        public Task<bool> PutClientAsync(UpdateClientDto addClientDTO);
        public Task<bool> DeleteClientAsync(long id);
    }
}
