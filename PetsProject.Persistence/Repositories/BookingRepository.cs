
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public BookingRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<BookingDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<BookingDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddBookingDto entity)
        {
            return await base.CreateAsync(BookingExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateBookingDto entity)
        {
            return await base.UpdateAsync(BookingExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
