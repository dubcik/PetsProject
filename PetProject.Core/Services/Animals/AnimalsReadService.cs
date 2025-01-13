
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class AnimalsReadService : IAnimalsReadService
    {
        private readonly IAnimalRepository _animalservice;

        public AnimalsReadService(IAnimalRepository animalservice) : base()
        {
            _animalservice = animalservice;
        }
        public async Task<IEnumerable<AnimalDto>> GetAllAnimalsAsync()
        {
           // _clientService.GetAsync(id);
           // await _clientService.GetListAsync<AnimalRepository>();
            return await _animalservice.GetListAsync();
        }
        public async Task<AnimalDto?> GetAnimalByIdAsync(long id)
        {
            return await _animalservice.GetAsync(id);
        }
    }
}
