using static PetsProject.Server.Query.AnimalQuery.AnimalService;

namespace PetsProject.Server.Query.AnimalQuery
{
    public interface IAnimal
    {
        public Task<IEnumerable<AnimalDTO>> GetAllAnimalsAsync();
        public Task<AnimalDTO> GetAnimalByIdAsync(long id);
        public Task<string> PostAnimalAsync(AddAnimalDTO addAnimalDTO);
        public Task<string> PutAnimalAsync(long animalId, AddAnimalDTO addAnimalDTO);
        public Task<bool> DeleteAnimalAsync(long id);
    }
}
