
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class HotelSpaceRepository : BaseRepository<HotelSpace>, IHotelSpaceRepository
    {
        public HotelSpaceRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<HotelSpaceDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<HotelSpaceDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddHotelSpaceDto entity)
        {
            return await base.CreateAsync(HotelSpaceExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateHotelSpaceDto entity)
        {
            return await base.UpdateAsync(HotelSpaceExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
