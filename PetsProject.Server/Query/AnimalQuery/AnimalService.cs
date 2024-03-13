
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.AnimalQuery
{
    public class AnimalService : IAnimal
    {
        private readonly CustomerContext _dbContext;

        public AnimalService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<AnimalDTO>> GetAllAnimalsAsync()
        {
            return (await _dbContext.Animals
                .Select(animal => AnimalDTO.From(animal))
                .ToListAsync())
                .OrderBy(d => d.AnimalId).ToList();
        }
        public async Task<AnimalDTO> GetAnimalByIdAsync(int id)
        {
            var response = new AnimalDTO();
            try {
                response = await _dbContext.Animals
                .Where(animal => animal.AnimalId == id)
                .Select(animal => AnimalDTO.From(animal))
                .SingleAsync();
                }        
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostAnimalAsync(int clientId, AnimalDTO animal)
        {
            var existing = await _dbContext.Animals.AnyAsync(c =>
                                                c.AnimalId == animal.AnimalId);
            if (existing) 
            {
                return "failed: Animal exist"; 
            }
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

            var newAnimal = new Animal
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
        public async Task<string> PutAnimalAsync(int clientId, AnimalDTO animalDTO)
        {
            var Animal = await _dbContext.Animals.FindAsync(animalDTO.AnimalId);
            if (Animal == null)
            {
                return "failed: Animal exist";
            }
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client does not exist";
            }

            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == animalDTO.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return "failed: AnimalType does not exist";
            }

            Animal.AnimalId = animalDTO.AnimalId;
            Animal.Name = animalDTO.Name;
            Animal.AnimalTypeId = animalDTO.AnimalTypeId;
            Animal.AnimalType = animalType;
            Animal.ClientId = animalDTO.ClientId;
            Animal.Client = client;
            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteAnimalAsync(int id)
        {
            var animal = await _dbContext.Animals.FindAsync(id);
            if (animal == null) return false;

            _dbContext.Animals.Remove(animal);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddAnimalDTO
        {
            public long AnimalId { get; private set; }
            public string Name { get; set; }
            public long AnimalTypeId { set; get; }
            public AnimalType AnimalType { set; get; }
            public long ClientId { get; set; }
            public Models.Client Client { get; set; }

            public static AddAnimalDTO From(Animal animal) => new AddAnimalDTO
            {
                AnimalId = animal.AnimalId,
                Name = animal.Name,
                AnimalTypeId = animal.AnimalTypeId,
                AnimalType = animal.AnimalType,
                ClientId = animal.ClientId,
                Client = animal.Client
            };
        }

        public class AnimalDTO
            {
                public long AnimalId { get; private set; }
                public string Name { get; set; }
                public long AnimalTypeId { set; get; }
                public long ClientId { get; set; }

                public static AnimalDTO From(Animal animal) => new AnimalDTO
                {
                    AnimalId = animal.AnimalId,
                    Name = animal.Name,
                    AnimalTypeId = animal.AnimalTypeId,
                    ClientId = animal.ClientId,
                };
            }
        }
}
