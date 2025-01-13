using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class BookingsReadService : IBookingsReadService
    {
        private readonly IBookingRepository _bookingService;

        public BookingsReadService(IBookingRepository bookingService) : base()
        {
            _bookingService = bookingService;
        }
        public async Task<IEnumerable<BookingDto>> GetAllBookingAsync()
        {
            return await _bookingService.GetListAsync();
        }
        public async Task<BookingDto?> GetBookingByIdAsync(long id)
        {
            return await _bookingService.GetAsync(id);
        }
    }
}
