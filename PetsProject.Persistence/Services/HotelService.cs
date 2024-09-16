
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class HotelService : BaseRepository<Hotel>, IHotelRepository
    {
        public HotelService(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<HotelDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<Hotel>(id);
            return entity?.ToDto();
        }

        public async Task<List<HotelDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<Hotel>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddHotelDto entity)
        {
            return await base.CreateAsync<Hotel>(HotelExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateHotelDto entity)
        {
            return await base.UpdateAsync<Hotel>(HotelExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<Hotel>(id);
        }
    }
}
