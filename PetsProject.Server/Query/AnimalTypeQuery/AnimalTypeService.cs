
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.AnimalTypeQuery
{
    public class AnimalTypeService : IAnimalType
    {
        private readonly CustomerContext _dbContext;

        public AnimalTypeService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<AnimalTypeDTO>> GetAllAnimalTypesAsync()
        {
            return (await _dbContext.AnimalTypes
                .Select(animalType => AnimalTypeDTO.From(animalType))
                .ToListAsync())
                .OrderBy(d => d.AnimalTypeId).ToList();
        }
        public async Task<AnimalTypeDTO> GetAnimalTypeByIdAsync(int id)
        {
            var response = new AnimalTypeDTO();
            try {
                response = await _dbContext.AnimalTypes
                .Where(animalType => animalType.AnimalTypeId == id)
                .Select(animalType => AnimalTypeDTO.From(animalType))
                .SingleAsync();
                }        
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostAnimalTypeAsync(AnimalTypeDTO animalType)
        {
            var existing = await _dbContext.AnimalTypes.AnyAsync(c =>
                                                c.AnimalTypeId == animalType.AnimalTypeId);
            if (existing) 
            {
                return "failed: AnimalType exist"; 
            }

            var newAnimalType = new AnimalType
            {
                AnimalTypeId = animalType.AnimalTypeId,
                Description = animalType.Description
            };

            _dbContext.AnimalTypes.Add(newAnimalType);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutAnimalTypeAsync(AnimalTypeDTO animalTypeDTO)
        {
            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == animalTypeDTO.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return "failed: AnimalType does not exist";
            }

            animalType.AnimalTypeId = animalTypeDTO.AnimalTypeId;
            animalType.Description = animalTypeDTO.Description;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteAnimalTypeAsync(int id)
        {
            var animalType = await _dbContext.AnimalTypes.FindAsync(id);
            if (animalType == null)
            {
                return false;
            }

            _dbContext.AnimalTypes.Remove(animalType);

            await _dbContext.SaveChangesAsync();

            return true;
        }
        public class AnimalTypeDTO
        {
            public long AnimalTypeId { get; set; }
            public string Description { get; set; }

            public static AnimalTypeDTO From(AnimalType animal) => new AnimalTypeDTO
            {
                AnimalTypeId = animal.AnimalTypeId,
                Description = animal.Description
            };
        }
    }
}
