using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IBookingsReadService
    {
        public Task<IEnumerable<BookingDto>> GetAllBookingAsync();
        public Task<BookingDto?> GetBookingByIdAsync(long id);
    }
}
