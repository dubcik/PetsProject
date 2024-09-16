
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class AnimalTypeRepository : BaseRepository<AnimalType>, IAnimalTypeRepository
    {
        public AnimalTypeRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<AnimalTypeDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<AnimalType>(id);
            return entity?.ToDto();
        }

        public async Task<List<AnimalTypeDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<AnimalType>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddAnimalTypeDto entity)
        {
            return await base.CreateAsync<AnimalType>(AnimalTypeExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateAnimalTypeDto entity)
        {
            return await base.UpdateAsync<AnimalType>(AnimalTypeExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<AnimalType>(id);
        }
    }
}
