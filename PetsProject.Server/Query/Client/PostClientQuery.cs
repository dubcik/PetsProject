using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Animal.GetAnimalsQuery;
using static PetsProject.Server.Query.Client.GetClientsQuery;

namespace PetsProject.Server.Query.Animal
{
    public class PostClientQuery
    {
        private readonly CustomerContext _dbContext;

        public PostClientQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<string> PostClientAsync(AddClientDTO client, bool hasAnimal)
        {
            var existing = await _dbContext.Clients.AnyAsync(c =>
                                                c.ClientId == client.ClientId);
            if (existing) { return "failed: Client exist"; }

             var animals = hasAnimal ? new Models.Animal
             {
                 Name = client.AnimalsName,
                 AnimalTypeId = client.AnimalTypeId,
                 ClientId = client.ClientId,
             } : null;
            //var animals = hasAnimal ? client.Animals as ICollection<Models.Animal> : null;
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
                VeterinarContact = client.VeterinarContact,
               // Animals = animals
            };

            _dbContext.Clients.Add(newClient);

            await _dbContext.SaveChangesAsync();

            return "success";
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
            public string AnimalsName { get; set; }
            public long AnimalTypeId { set; get; }


            public static AddClientDTO From(Models.Client client) => new AddClientDTO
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
    }
}
