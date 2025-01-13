using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IAnimalsWriteService
    {
        Task<bool> PostAnimalAsync(AddAnimalDto addAnimalDTO);
        Task<bool> PutAnimalAsync(UpdateAnimalDto addAnimalDTO);
        Task<bool> DeleteAnimalAsync(long id);
    }
}
