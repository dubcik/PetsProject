
using Microsoft.EntityFrameworkCore;
using static PetsProject.Server.Query.Animal.GetAnimalsQuery;
using static PetsProject.Server.Query.Client.GetClientsQuery;

namespace PetsProject.Server.Query.Client
{
    public class GetClientsQuery
    {
        private readonly CustomerContext _dbContext;

        public GetClientsQuery(CustomerContext dbContext)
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


            public static ClientDTO From(Models.Client client) => new ClientDTO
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
