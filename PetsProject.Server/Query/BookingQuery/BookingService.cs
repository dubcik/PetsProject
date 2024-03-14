using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.UsersQuery.UserService;

namespace PetsProject.Server.Query.BookingQuery
{
    public class BookingService : IBooking
    {
        private readonly CustomerContext _dbContext;

        public BookingService(CustomerContext dbContext) 
        {
            _dbContext = dbContext; 
        }

        public async Task<IEnumerable<BookingDTO>> GetAllBookingsAsync() 
        {
            return (await _dbContext.Booking
                .Select(booking => BookingDTO.From(booking))
                .ToListAsync())
                .OrderBy(d => d.BookingId).ToList();
        }
        public async Task<BookingDTO> GetBookingByIdAsync(long id)
        {
            var response = new BookingDTO();
            try
            {
                response = await _dbContext.Booking
                .Where(booking => booking.BookingId == id)
                .Select(booking => BookingDTO.From(booking))
                .SingleAsync();
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostBookingAsync(AddBookingDTO addBookingDTO)
        {
            var existing = await _dbContext.Booking.AnyAsync(c =>
                                        c.BookingDate == addBookingDTO.BookingDate
                                        && c.UserId == addBookingDTO.UserId
                                        && c.HotelSpaceId == addBookingDTO.HotelSpaceId
                                        && c.AnimalId == addBookingDTO.AnimalId);
            if (existing)
            {
                return "failed: booking exist";
            }

            var newBooking = new Booking
            {
                BookingDate = addBookingDTO.BookingDate,
                UserId = addBookingDTO.UserId,
                HotelSpaceId = addBookingDTO.HotelSpaceId,
                AnimalId = addBookingDTO.AnimalId,
            };

            _dbContext.Booking.Add(newBooking);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutBookingAsync(AddBookingDTO addBookingDTO)
        {
            var existing = await _dbContext.Booking.AnyAsync(c =>
                                        c.BookingDate == addBookingDTO.BookingDate
                                        && c.UserId == addBookingDTO.UserId
                                        && c.HotelSpaceId == addBookingDTO.HotelSpaceId
                                        && c.AnimalId == addBookingDTO.AnimalId);
            if (!existing)
            {
                return "failed: booking does not exist";
            }
            var booking = await _dbContext.Booking.FirstOrDefaultAsync(c =>
                                        c.BookingDate == addBookingDTO.BookingDate
                                        && c.UserId == addBookingDTO.UserId
                                        && c.HotelSpaceId == addBookingDTO.HotelSpaceId
                                        && c.AnimalId == addBookingDTO.AnimalId);
            if (booking == null)
            {
                return "failed: booking not found";
            }
            booking.BookingDate = addBookingDTO.BookingDate;
            booking.UserId = addBookingDTO.UserId;
            booking.HotelSpaceId = addBookingDTO.HotelSpaceId;
            booking.AnimalId = addBookingDTO.AnimalId;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteBookingAsync(long id)
        {
            var booking = await _dbContext.Booking.FindAsync(id);
            if (booking == null) return false;

            _dbContext.Booking.Remove(booking);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddBookingDTO
        {
            public DateTime BookingDate { get; set; }
            public long UserId { get; set; }
            public long HotelSpaceId { get; set; }
            public long AnimalId { get; set; }

            public static AddBookingDTO From(Booking booking) => new AddBookingDTO
            {
                BookingDate = booking.BookingDate,
                UserId = booking.UserId,
                HotelSpaceId = booking.HotelSpaceId,
                AnimalId = booking.BookingId
            };
        }
        public class BookingDTO
        {
            public long BookingId { get; set; }
            public DateTime BookingDate { get; set; }
            public long UserId { get; set; }
            public long HotelSpaceId { get; set; }
            public long AnimalId { get; set; }

            public static BookingDTO From(Booking booking) => new BookingDTO
            {
                BookingId = booking.BookingId,
                BookingDate = booking.BookingDate,
                UserId = booking.UserId,
                HotelSpaceId = booking.HotelSpaceId,
                AnimalId = booking.AnimalId,
            };
        }
    }
}
