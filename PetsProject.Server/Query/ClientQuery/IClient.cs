using static PetsProject.Server.Query.ClientQuery.ClientService;

namespace PetsProject.Server.Query.ClientQuery
{
    public interface IClient
    {
        public Task<IEnumerable<ClientDTO>> GetAllClientsAsync();
        public Task<ClientDTO> GetClientByIdAsync(long id);
        public Task<string> PostClientAsync(AddClientDTO addClientDTO);
        public Task<string> PutClientAsync(long id, AddClientDTO addClientDTO);
        public Task<bool> DeleteClientAsync(long id);
    }
}
