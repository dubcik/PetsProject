using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IBookingsWriteService
    {
        public Task<bool> PostBookingAsync(AddBookingDto addBookingDto);
        public Task<bool> PutBookingAsync(UpdateBookingDto updateBookingDto);
        public Task<bool> DeleteBookingAsync(long id);
    }
}
