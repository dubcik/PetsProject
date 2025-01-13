
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class HotelRepository : BaseRepository<Hotel>, IHotelRepository
    {
        public HotelRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<HotelDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<HotelDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddHotelDto entity)
        {
            return await base.CreateAsync(HotelExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateHotelDto entity)
        {
            return await base.UpdateAsync(HotelExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
