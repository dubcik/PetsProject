
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IAnimalTypeRepository
    {
        Task<AnimalTypeDto?> GetAsync(long id);

        Task<List<AnimalTypeDto>> GetListAsync();

        Task<bool> PostAsync(AddAnimalTypeDto entity);

        Task<bool> UpdateAsync(UpdateAnimalTypeDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
