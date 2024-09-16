
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class BookingRepository : BaseRepository<Booking>, IBookingService
    {
        public BookingRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<BookingDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<Booking>(id);
            return entity?.ToDto();
        }

        public async Task<List<BookingDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<Booking>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddBookingDto entity)
        {
            return await base.CreateAsync<Booking>(BookingExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateBookingDto entity)
        {
            return await base.UpdateAsync<Booking>(BookingExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<Booking>(id);
        }
    }
}
