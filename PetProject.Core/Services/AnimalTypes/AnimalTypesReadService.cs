using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class AnimalTypesReadService : IAnimalTypesReadService
    {
        private readonly IAnimalTypeRepository _animalTypeRepository;

        public AnimalTypesReadService(IAnimalTypeRepository animalTypeService)
        {
            _animalTypeRepository = animalTypeService;
        }
        public async Task<IEnumerable<AnimalTypeDto>> GetAllAnimalTypesAsync()
        {
            return await _animalTypeRepository.GetListAsync();
        }
        public async Task<AnimalTypeDto?> GetAnimalTypeByIdAsync(long id)
        {
            return await _animalTypeRepository.GetAsync(id);
        }
    }
}
