using static PetsProject.Server.Query.AnimalQuery.AnimalService;

namespace PetsProject.Server.Query.AnimalQuery
{
    public interface IAnimal
    {
        public Task<IEnumerable<AnimalDTO>> GetAllAnimalsAsync();
        public Task<AnimalDTO> GetAnimalByIdAsync(int id);
        public Task<string> PostAnimalAsync(int clientId, AnimalDTO animal);
        public Task<string> PutAnimalAsync(int clientId, AnimalDTO animalDTO);
        public Task<bool> DeleteAnimalAsync(int id);
    }
}
