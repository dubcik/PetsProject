

using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class BookingsWriteService : IBookingsWriteService
    {
        private readonly IBookingRepository _bookingService;

        public BookingsWriteService(IBookingRepository bookingService) : base()
        {
            _bookingService = bookingService;
        }

        public async Task<bool> PostBookingAsync(AddBookingDto addBookingsDTO)
        {
            return await _bookingService.PostAsync(addBookingsDTO);
        }
        public async Task<bool> PutBookingAsync(UpdateBookingDto updateBookingDto)
        {
            return await _bookingService.UpdateAsync(updateBookingDto);
        }
        public async Task<bool> DeleteBookingAsync(long id)
        {
            return await _bookingService.DeleteAsync(id);
        }
    }
}
