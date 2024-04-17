using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.BookingQuery.BookingService;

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

        public async Task<IEnumerable<BookingDTO>?> GetBookingByAnimalIdAsync(long id)
        {
             try
            {
                return (await _dbContext.Booking
                .Where(booking => booking.AnimalId == id)
                .Select(booking => BookingDTO.From(booking))
                .ToListAsync());
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<string> PostBookingAsync(AddBookingDTO addBookingDTO)
        {
            var existing = await _dbContext.Booking.AnyAsync(c =>
                                        c.BookingDateFrom == addBookingDTO.BookingDateFrom
                                        && c.UserId == addBookingDTO.UserId
                                        && c.HotelSpaceId == addBookingDTO.HotelSpaceId
                                        && c.AnimalId == addBookingDTO.AnimalId);
            if (existing)
            {
                return "failed: booking exist";
            }
            var hotelSpace = await _dbContext.HotelSpaces.Where(hc => hc.HotelSpaceId == addBookingDTO.HotelSpaceId).SingleOrDefaultAsync();
            if (hotelSpace!.FreeSpaces == 0)
            {
                return "failed: hotelSpace is full booked";
            }
            else
            {
                hotelSpace.OccupiedSpaces += 1;
            }

            var newBooking = new Booking
            {
                BookingDateFrom = addBookingDTO.BookingDateFrom,
                BookingDateTo = addBookingDTO.BookingDateTo,
                UserId = addBookingDTO.UserId,
                HotelSpaceId = addBookingDTO.HotelSpaceId,
                AnimalId = addBookingDTO.AnimalId,
            };

            _dbContext.Booking.Add(newBooking);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutBookingAsync(long id, AddBookingDTO addBookingDTO)
        {
            var existing = await _dbContext.Booking.AnyAsync(c =>
                                        c.BookingId == id);
            if (!existing)
            {
                return "failed: booking does not exist";
            }
            var booking = await _dbContext.Booking.FirstOrDefaultAsync(c =>
                                        c.BookingId == id);
            if (booking == null)
            {
                return "failed: booking not found";
            }
            var hotelSpaceLast = await _dbContext.HotelSpaces.Where(hc => hc.HotelSpaceId == booking.HotelSpaceId).SingleOrDefaultAsync();
            var hotelSpaceNew = await _dbContext.HotelSpaces.Where(hc => hc.HotelSpaceId == addBookingDTO.HotelSpaceId).SingleOrDefaultAsync();

            if (hotelSpaceNew == hotelSpaceLast) 
            { //check time
                if (booking.BookingDateTo <= DateTime.Now)
                {
                    hotelSpaceLast!.OccupiedSpaces -= 1;
                }
            }
            else
            {
                hotelSpaceLast!.OccupiedSpaces -= 1;
                hotelSpaceNew!.OccupiedSpaces += 1;
            }
            booking.BookingDateFrom = addBookingDTO.BookingDateFrom;
            booking.BookingDateTo = addBookingDTO.BookingDateTo;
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
            var hotelSpace = await _dbContext.HotelSpaces.Where(hc => hc.HotelSpaceId == booking.HotelSpaceId).SingleOrDefaultAsync();
            
                hotelSpace!.OccupiedSpaces -= 1;

            _dbContext.Booking.Remove(booking);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddBookingDTO
        {
            public DateTime BookingDateFrom { get; set; }
            public DateTime BookingDateTo { get; set; }
            public long UserId { get; set; }
            public long HotelSpaceId { get; set; }
            public long AnimalId { get; set; }

            public static AddBookingDTO From(Booking booking) => new AddBookingDTO
            {
                BookingDateFrom = booking.BookingDateFrom,
                BookingDateTo = booking.BookingDateTo,
                UserId = booking.UserId,
                HotelSpaceId = booking.HotelSpaceId,
                AnimalId = booking.BookingId
            };
        }
        public class BookingDTO
        {
            public long BookingId { get; set; }
            public DateTime BookingDateFrom { get; set; }
            public DateTime BookingDateTo { get; set; }
            public long UserId { get; set; }
            public long HotelSpaceId { get; set; }
            public long AnimalId { get; set; }

            public static BookingDTO From(Booking booking) => new BookingDTO
            {
                BookingId = booking.BookingId,
                BookingDateFrom = booking.BookingDateFrom,
                BookingDateTo = booking.BookingDateTo,
                UserId = booking.UserId,
                HotelSpaceId = booking.HotelSpaceId,
                AnimalId = booking.AnimalId,
            };
        }
    }
}
