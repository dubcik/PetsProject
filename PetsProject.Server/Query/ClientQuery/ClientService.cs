
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.AnimalQuery.AnimalService;

namespace PetsProject.Server.Query.ClientQuery
{
    public class ClientService : IClient
    {
        private readonly CustomerContext _dbContext;

        public ClientService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<ClientDTO>> GetAllClientsAsync()
        {
            return (await _dbContext.Clients
                .Select(client => ClientDTO.From(client))
                .ToListAsync())
                .OrderBy(d => d.ClientId).ToList();
        }
        public async Task<ClientDTO> GetClientByIdAsync(int id)
        {
            var response = new ClientDTO();
            try {
                response = await _dbContext.Clients
                .Where(Client => Client.ClientId == id)
                .Select(Client => ClientDTO.From(Client))
                .SingleAsync();
                }        
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostClientAsync(AddClientDTO client)
        {
            var existing = await _dbContext.Clients.AnyAsync(c =>
                                                c.ClientId == client.ClientId);
            if (existing)
            {
                return "failed: Client exist";
            }

            var newClient = new Models.Client
            {
                ClientId = client.ClientId,
                IDNP = client.IDNP,
                Surname = client.Surname,
                Name = client.Name,
                PhoneNumber = client.PhoneNumber,
                Address = client.Address,
                CreatedDate = DateTime.UtcNow,
                VeterinarName = client.VeterinarName,
                VeterinarContact = client.VeterinarContact
            };

            _dbContext.Clients.Add(newClient);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutClientAsync(ClientDTO clientDTO)
        {

            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientDTO.ClientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client exist";
            }

            client.ClientId = clientDTO.ClientId;
            client.IDNP = clientDTO.IDNP;
            client.Surname = clientDTO.Surname;
            client.Name = clientDTO.Name;
            client.PhoneNumber = clientDTO.PhoneNumber;
            client.Address = clientDTO.Address;
            client.VeterinarName = clientDTO.VeterinarName;
            client.VeterinarContact = clientDTO.VeterinarContact;
            client.Animals = clientDTO.Animals as ICollection<Models.Animal>;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _dbContext.Clients.FindAsync(id);
            if (client == null) return false;

            _dbContext.Clients.Remove(client);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddClientDTO
        {
            public long ClientId { get; set; }
            public string IDNP { get; set; }
            public string Surname { set; get; }
            public string Name { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public DateTime CreatedDate { get; set; }
            public string VeterinarName { get; set; }
            public string VeterinarContact { get; set; }


            public static AddClientDTO From(Client client) => new AddClientDTO
            {
                ClientId = client.ClientId,
                IDNP = client.IDNP,
                Surname = client.Surname,
                Name = client.Name,
                PhoneNumber = client.PhoneNumber,
                Address = client.Address,
                CreatedDate = client.CreatedDate,
                VeterinarName = client.VeterinarName,
                VeterinarContact = client.VeterinarContact
            };
        }
        public class ClientDTO
        {
            public long ClientId { get; private set; }
            public string IDNP { get; set; }
            public string Surname { set; get; }
            public string Name { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public DateTime CreatedDate { get; set; }
            public string VeterinarName { get; set; }
            public string VeterinarContact { get; set; }
            public ICollection<AnimalDTO>? Animals { get; set; }


            public static ClientDTO From(Client client) => new ClientDTO
            {
                ClientId = client.ClientId,
                IDNP = client.IDNP,
                Surname = client.Surname,
                Name = client.Name,
                PhoneNumber = client.PhoneNumber,
                Address = client.Address,
                CreatedDate = client.CreatedDate,
                VeterinarName = client.VeterinarName,
                VeterinarContact = client.VeterinarContact,
                Animals = client?.Animals as ICollection<AnimalDTO>
            };
        }
    }
}
