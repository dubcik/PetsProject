using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IAnimalTypesWriteService
    {
        Task<bool> PostAnimalTypeAsync(AddAnimalTypeDto addAnimalTypeDTO);
        Task<bool> PutAnimalTypeAsync(UpdateAnimalTypeDto addAnimalTypeDTO);
        Task<bool> DeleteAnimalTypeAsync(long id);
    }
}
