using Microsoft.EntityFrameworkCore;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class AnimalRepository : BaseRepository<Animal>, IAnimalRepository
    {
        public AnimalRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<AnimalDto?> GetAsync(long id)
        {
           var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<AnimalFullDto?> GetFullAsync(long id)
        {
            var entity = await base.GetAsync(id);
            AnimalFullDto? response;
            try
            {
                response = await _dbContext.Set<Animal>()
                .Where(entity => entity.Id == id)
                .Select(x => new AnimalFullDto
                {
                    Name = x.Name,
                    Client = x.Client == null ? null : x.Client.ToDto(),
                    AnimalType = x.AnimalType != null ? x.AnimalType.ToDto() : null,
                    Id = x.Id
                })
                .SingleOrDefaultAsync();
            }
            catch (Exception)
            {
                response = null;
            }
            return response;
            //return entity?.ToDto();
        }

        public async Task<List<AnimalDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddAnimalDto entity)
        {
           return await base.CreateAsync(AnimalExtention.ToEntity(entity));
        }

        public async Task<bool> UpdateAsync(UpdateAnimalDto entity)
        {
            return await base.UpdateAsync(AnimalExtention.ToEntity(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
