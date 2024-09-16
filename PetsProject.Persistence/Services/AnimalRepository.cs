using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class AnimalRepository : BaseRepository<Animal>, IAnimalRepository
    {
        public AnimalRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<AnimalDto?> GetAsync(long id)
        {
           var entity = await base.GetAsync<Animal>(id);
            return entity?.ToDto();
        }

        public async Task<List<AnimalDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<Animal>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddAnimalDto entity)
        {
           return await base.CreateAsync<Animal>(AnimalExtention.ToEntity(entity));
        }

        public async Task<bool> UpdateAsync(UpdateAnimalDto entity)
        {
            return await base.UpdateAsync<Animal>(AnimalExtention.ToEntity(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<Animal>(id);
        }
    }
}
