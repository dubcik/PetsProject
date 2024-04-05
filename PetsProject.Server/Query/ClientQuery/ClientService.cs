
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
        public async Task<ClientDTO> GetClientByIdAsync(long id)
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
        public async Task<string> PostClientAsync(AddClientDTO addClientDTO)
        {
            var existing = await _dbContext.Clients.AnyAsync(c =>
                                                c.IDNP == addClientDTO.IDNP);
            if (existing)
            {
                return "failed: Client exist";
            }

            var newClient = new Client
            {
                IDNP = addClientDTO.IDNP,
                Surname = addClientDTO.Surname,
                Name = addClientDTO.Name,
                PhoneNumber = addClientDTO.PhoneNumber,
                Address = addClientDTO.Address,
                CreatedDate = DateTime.UtcNow,
                VeterinarName = addClientDTO.VeterinarName,
                VeterinarContact = addClientDTO.VeterinarContact
            };

            _dbContext.Clients.Add(newClient);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutClientAsync(long id, AddClientDTO addClientDTO)
        {
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == id).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client not exist";
            }

            client.IDNP = addClientDTO.IDNP;
            client.Surname = addClientDTO.Surname;
            client.Name = addClientDTO.Name;
            client.PhoneNumber = addClientDTO.PhoneNumber;
            client.Address = addClientDTO.Address;
            client.VeterinarName = addClientDTO.VeterinarName;
            client.VeterinarContact = addClientDTO.VeterinarContact;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteClientAsync(long id)
        {
            var client = await _dbContext.Clients.FindAsync(id);
            if (client == null) return false;

            _dbContext.Clients.Remove(client);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<string> UpdateClientAnimalsAsync(long clientId, AddAnimalDTO addAnimalDTO)
        {

            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client not exist";
            }

            client.Animals = (ICollection<Animal>?)addAnimalDTO;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public class AddClientDTO
        {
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
