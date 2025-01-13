using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IAnimalTypesReadService
    {
        Task<IEnumerable<AnimalTypeDto>> GetAllAnimalTypesAsync();
        Task<AnimalTypeDto?> GetAnimalTypeByIdAsync(long id);
    }

    /* base interface -> broke the way to find where you can find realization
    public interface IAnimalTypesReadService_ : IReadService<AnimalTypeDto>
    {
    }
    public interface IReadService<Dto>
    {
        Task<IEnumerable<Dto>> GetAllAnimalTypesAsync();
        Task<Dto?> GetAnimalTypeByIdAsync(long id);
    }*/
}
