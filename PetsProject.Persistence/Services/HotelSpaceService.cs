
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class HotelSpaceService : BaseRepository<HotelSpace>, IHotelSpaceRepository
    {
        public HotelSpaceService(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<HotelSpaceDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<HotelSpace>(id);
            return entity?.ToDto();
        }

        public async Task<List<HotelSpaceDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<HotelSpace>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddHotelSpaceDto entity)
        {
            return await base.CreateAsync<HotelSpace>(HotelSpaceExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateHotelSpaceDto entity)
        {
            return await base.UpdateAsync<HotelSpace>(HotelSpaceExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<HotelSpace>(id);
        }
    }
}
