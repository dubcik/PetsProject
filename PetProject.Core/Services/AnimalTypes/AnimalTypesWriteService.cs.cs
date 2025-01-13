using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class AnimalTypesWriteService : IAnimalTypesWriteService
    {
        private readonly IAnimalTypeRepository _animalTypeRepositiry;

        public AnimalTypesWriteService(IAnimalTypeRepository animalTypeService)
        {
            _animalTypeRepositiry = animalTypeService;
        }
        public Task<bool> PostAnimalTypeAsync(AddAnimalTypeDto addAnimalTypeDTO)
        {
            return _animalTypeRepositiry.PostAsync(addAnimalTypeDTO);
        }
        public Task<bool> PutAnimalTypeAsync(UpdateAnimalTypeDto addAnimalTypeDTO)
        {
            return _animalTypeRepositiry.UpdateAsync(addAnimalTypeDTO);
        }
        public Task<bool> DeleteAnimalTypeAsync(long id) => _animalTypeRepositiry.DeleteAsync(id);
        
    }
}
