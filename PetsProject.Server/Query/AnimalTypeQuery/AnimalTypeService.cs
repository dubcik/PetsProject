
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using System.Runtime.CompilerServices;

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
        public async Task<AnimalTypeDTO> GetAnimalTypeByIdAsync(long id)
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
        public async Task<string> PostAnimalTypeAsync(AddAnimalTypeDTO addAnimalTypeDTO)
        {
            var existing = await _dbContext.AnimalTypes.AnyAsync(c =>
                                                c.Description == addAnimalTypeDTO.Description);
            if (existing) 
            {
                return "failed: AnimalType exist"; 
            }

            var newAnimalType = new AnimalType
            {
                Description = addAnimalTypeDTO.Description
            };

            _dbContext.AnimalTypes.Add(newAnimalType);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutAnimalTypeAsync(AddAnimalTypeDTO addAnimalTypeDTO)
        {
            var animalType = await _dbContext.AnimalTypes
                .SingleOrDefaultAsync(c => c.Description == addAnimalTypeDTO.Description);

            if (animalType == null)
            {
                return "failed: AnimalType does does not exist";
            }

            animalType.Description = addAnimalTypeDTO.Description;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteAnimalTypeAsync(long id)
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
        public class AddAnimalTypeDTO
        {
            public string Description { get; set; }

            public static AddAnimalTypeDTO From(AnimalType animal) => new AddAnimalTypeDTO
            {
                Description = animal.Description
            };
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
