using static PetsProject.Server.Query.AnimalTypeQuery.AnimalTypeService;

namespace PetsProject.Server.Query.AnimalTypeQuery
{
    public interface IAnimalType
    {
        public Task<IEnumerable<AnimalTypeDTO>> GetAllAnimalTypesAsync();
        public Task<AnimalTypeDTO> GetAnimalTypeByIdAsync(int id);
        public Task<string> PostAnimalTypeAsync(AnimalTypeDTO animal);
        public Task<string> PutAnimalTypeAsync(AnimalTypeDTO animalDTO);
        public Task<bool> DeleteAnimalTypeAsync(int id);
    }
}
