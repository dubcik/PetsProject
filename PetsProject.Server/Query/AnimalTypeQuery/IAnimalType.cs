using static PetsProject.Server.Query.AnimalTypeQuery.AnimalTypeService;

namespace PetsProject.Server.Query.AnimalTypeQuery
{
    public interface IAnimalType
    {
        public Task<IEnumerable<AnimalTypeDTO>> GetAllAnimalTypesAsync();
        public Task<AnimalTypeDTO> GetAnimalTypeByIdAsync(long id);
        public Task<string> PostAnimalTypeAsync(AddAnimalTypeDTO addAnimalTypeDTO);
        public Task<string> PutAnimalTypeAsync(long id, AddAnimalTypeDTO addAnimalTypeDTO);
        public Task<bool> DeleteAnimalTypeAsync(long id);
    }
}
