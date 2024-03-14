using static PetsProject.Server.Query.BookingQuery.BookingService;

namespace PetsProject.Server.Query.BookingQuery
{
    public interface IBooking
    {
        public Task<IEnumerable<BookingDTO>> GetAllBookingsAsync();
        public Task<BookingDTO> GetBookingByIdAsync(long id);
        public Task<string> PostBookingAsync(AddBookingDTO addBookingDTO);
        public Task<string> PutBookingAsync(AddBookingDTO addBookingDTO);
        public Task<bool> DeleteBookingAsync(long id);
    }
}
