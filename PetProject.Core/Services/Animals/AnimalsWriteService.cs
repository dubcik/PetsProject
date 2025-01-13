
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class AnimalsWriteService : IAnimalsWriteService
    {
        private readonly IAnimalRepository _animalservice;

        public AnimalsWriteService(IAnimalRepository animalservice) : base()
        {
            _animalservice = animalservice;
        }
        public async Task<bool> PostAnimalAsync(AddAnimalDto addAnimalDTO)
        {
            return await _animalservice.PostAsync(addAnimalDTO);
        }
        public async Task<bool> PutAnimalAsync(UpdateAnimalDto addAnimalDTO)
        {
            return await _animalservice.UpdateAsync(addAnimalDTO);
        }
        public async Task<bool> DeleteAnimalAsync(long id)
        {
            return await _animalservice.DeleteAsync(id);
        }
    }
}
