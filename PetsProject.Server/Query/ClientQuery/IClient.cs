using static PetsProject.Server.Query.ClientQuery.ClientService;

namespace PetsProject.Server.Query.ClientQuery
{
    public interface IClient
    {
        public Task<IEnumerable<ClientDTO>> GetAllClientsAsync();
        public Task<ClientDTO> GetClientByIdAsync(int id);
        public Task<string> PostClientAsync(AddClientDTO client);
        public Task<string> PutClientAsync(ClientDTO clientDTO);
        public Task<bool> DeleteClientAsync(int id);
    }
}
