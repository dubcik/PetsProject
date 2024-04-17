using static PetsProject.Server.Query.BookingQuery.BookingService;

namespace PetsProject.Server.Query.BookingQuery
{
    public interface IBooking
    {
        public Task<IEnumerable<BookingDTO>> GetAllBookingsAsync();
        public Task<BookingDTO> GetBookingByIdAsync(long id);
        public Task<IEnumerable<BookingDTO>?> GetBookingByAnimalIdAsync(long id);
        public Task<string> PostBookingAsync(AddBookingDTO addBookingDTO);
        public Task<string> PutBookingAsync(long id, AddBookingDTO addBookingDTO);
        public Task<bool> DeleteBookingAsync(long id);
    }
}
