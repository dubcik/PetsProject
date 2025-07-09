using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class AnimalRepository : BaseRepository<Animal>, IAnimalRepository
    {
        public readonly Repository<Animal> _repository;  //IRepository
        private readonly AnimalConvertor _convertor = new(); //IAnimalConvertor 
        public AnimalRepository(Repository<Animal> repository): base(repository)
        {
            _repository = repository;
        }

        public Task<AnimalDto?> GetAsync(long id)
        {
            return base.GetAsync(id, _convertor.ToDto);// GetAnimalDto);
        }

        public Task<AnimalFullDto?> GetFullAsync(long id)
        //test
        // 1) Client != null AnimalType != null 2) Client != null AnimalType == null
        // 3) Client == null AnimalType != null 4) Client == null AnimalType == null
        // 5) SingleOrDefaultAsync error        6) only Single response
        {
            return base.GetAsync(id, _convertor.ToFullDto);
        }

        public async Task<List<AnimalDto>> GetListAsync()
        {
            var entity = await _repository.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddAnimalDto entity)
        {
           return await _repository.CreateAsync(AnimalExtention.ToEntity(entity));
        }

        public async Task<bool> UpdateAsync(UpdateAnimalDto entity)
        {
            return await _repository.UpdateAsync(AnimalExtention.ToEntity(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }
        private AnimalDto GetAnimalDto(Animal animal)
        {
            return animal.ToDto();
        }
        private AnimalFullDto GetAnimalFullDto(Animal entity)
        {
            return new AnimalFullDto
            {
                Name = entity.Name,
                Client = entity.Client == null ? null : entity.Client.ToDto(),
                AnimalType = entity.AnimalType != null ? entity.AnimalType.ToDto() : null,
                Id = entity.Id
            };
        }
    }
}
