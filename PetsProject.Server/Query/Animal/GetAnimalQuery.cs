
using Microsoft.EntityFrameworkCore;

namespace PetsProject.Server.Query.Animal
{
    public class GetAnimalsQuery 
    {
        private readonly CustomerContext _dbContext;

        public GetAnimalsQuery(CustomerContext dbContext)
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

        public class AnimalDTO
        {
            public long AnimalId { get; private set; }
            public string Name { get; set; }
            public long AnimalTypeId { set; get; }
            public long ClientId { get; set; }

            public static AnimalDTO From(Models.Animal animal) => new AnimalDTO
            {
                AnimalId = animal.AnimalId,
                Name = animal.Name,
                AnimalTypeId = animal.AnimalTypeId,
                ClientId = animal.ClientId,
            };
        }
    }
}
