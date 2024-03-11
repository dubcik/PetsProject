
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Client.GetClientsQuery;

namespace PetsProject.Server.Query.Users
{
    public class PutClientQuery
    {

        private readonly CustomerContext _dbContext;

        public PutClientQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ClientDTO?> PutClientAsync(int id, ClientDTO clientDTO)
        {
           
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientDTO.ClientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return null;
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

            var updatedClientDTO = ClientDTO.From(await _dbContext.Clients.Where(c => c.ClientId == clientDTO.ClientId).SingleOrDefaultAsync());
            return updatedClientDTO;
        }
    }
}
