using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Animal.GetAnimalsQuery;

namespace PetsProject.Server.Query.Animal
{
    public class PostAnimalQuery
    {
        private readonly CustomerContext _dbContext;

        public PostAnimalQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<string> PostAnimalAsync(int clientId, AnimalDTO animal)
        {
            var existing = await _dbContext.Animals.AnyAsync(c =>
                                                c.AnimalId == animal.AnimalId);
            if (existing) { return "failed: Animal exist"; }
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client does not exist";
            }

            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == animal.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return "failed: AnimalType does not exist";
            }

            var newAnimal = new Models.Animal
            {
                AnimalId = animal.AnimalId,
                Name = animal.Name,
                AnimalTypeId = animal.AnimalTypeId,
                AnimalType = animalType,
                ClientId = animal.ClientId,
                Client = client,
            };

            _dbContext.Animals.Add(newAnimal);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
    }
    public class AddAnimalDTO
    {
        public long AnimalId { get; private set; }
        public string Name { get; set; }
        public long AnimalTypeId { set; get; }
        public AnimalType AnimalType { set; get; }
        public long ClientId { get; set; }
        public Models.Client Client { get; set; }

        public static AddAnimalDTO From(Models.Animal animal) => new AddAnimalDTO
        {
            AnimalId = animal.AnimalId,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            AnimalType = animal.AnimalType,
            ClientId = animal.ClientId,
            Client = animal.Client
        };
    }
}
