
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
        public async Task<AnimalDTO> GetAnimalByIdAsync(long id)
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
        public async Task<string> PostAnimalAsync(AddAnimalDTO addAnimalDTO)
        {
            var existing = await _dbContext.Animals.AnyAsync(c =>
                                                c.Name == addAnimalDTO.Name
                                                && c.AnimalTypeId == addAnimalDTO.AnimalTypeId
                                                && c.ClientId == addAnimalDTO.ClientId);
            if (existing) 
            {
                return "failed: Animal exist"; 
            }
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == addAnimalDTO.ClientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client does does not exist";
            }

            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == addAnimalDTO.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return "failed: AnimalType does does not exist";
            }

            var newAnimal = new Animal
            {
                Name = addAnimalDTO.Name,
                AnimalTypeId = addAnimalDTO.AnimalTypeId,
                AnimalType = animalType,
                ClientId = addAnimalDTO.ClientId,
                Client = client,
            };

            _dbContext.Animals.Add(newAnimal);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutAnimalAsync(AddAnimalDTO addAnimalDTO)
        {
            var Animal = await _dbContext.Animals.SingleOrDefaultAsync(c =>
                                                c.Name == addAnimalDTO.Name
                                                && c.AnimalTypeId == addAnimalDTO.AnimalTypeId
                                                && c.ClientId == addAnimalDTO.ClientId);
            if (Animal == null)
            {
                return "failed: Animal exist";
            }
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == addAnimalDTO.ClientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return "failed: Client does does not exist";
            }

            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == addAnimalDTO.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return "failed: AnimalType does does not exist";
            }

            Animal.Name = addAnimalDTO.Name;
            Animal.AnimalTypeId = addAnimalDTO.AnimalTypeId;
            Animal.AnimalType = animalType;
            Animal.ClientId = addAnimalDTO.ClientId;
            Animal.Client = client;
            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteAnimalAsync(long id)
        {
            var animal = await _dbContext.Animals.FindAsync(id);
            if (animal == null) return false;

            _dbContext.Animals.Remove(animal);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddAnimalDTO
        {
            public string Name { get; set; }
            public long AnimalTypeId { set; get; }
            public long ClientId { get; set; }

            public static AddAnimalDTO From(Animal animal) => new AddAnimalDTO
            {
                Name = animal.Name,
                AnimalTypeId = animal.AnimalTypeId,
                ClientId = animal.ClientId,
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
