using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IAnimalRepository
    {
        Task<AnimalDto?> GetAsync(long id);

        Task<List<AnimalDto>> GetListAsync();

        Task<bool> PostAsync(AddAnimalDto entity);

        Task<bool> UpdateAsync(UpdateAnimalDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
