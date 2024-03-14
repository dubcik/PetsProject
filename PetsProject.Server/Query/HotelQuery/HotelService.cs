using PetsProject.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace PetsProject.Server.Query.HotelQuery
{
    public class HotelService : IHotel
    {
        private readonly CustomerContext _dbContext;

        public HotelService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<HotelDTO>> GetAllHotelsAsync()
        {
            return (await _dbContext.Hotel
               .Select(hotel => HotelDTO.From(hotel))
               .ToListAsync())
               .OrderBy(d => d.HotelId).ToList();
        }
        public async Task<HotelDTO> GetHotelByIdAsync(long id)
        {
            var response = new HotelDTO();
            try
            {
                response = await _dbContext.Hotel
                .Where(hotel => hotel.HotelId == id)
                .Select(hotel => HotelDTO.From(hotel))
                .SingleAsync();
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostHotelAsync(AddHotelDTO addHotelDTO)
        {
            var existing = await _dbContext.Hotel.AnyAsync(c =>
                                         c.HotelName == addHotelDTO.HotelName
                                         && c.Description == addHotelDTO.Description);
            if (existing)
            {
                return "failed: Hotel exist";
            }

            var newHotel = new Hotel
            {
                HotelName = addHotelDTO.HotelName,
                Description = addHotelDTO.Description
            };

            _dbContext.Hotel.Add(newHotel);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutHotelAsync(AddHotelDTO addHotelDTO)
        {
            var hotelSpace = await _dbContext.Hotel.SingleOrDefaultAsync(c =>
                                         c.HotelName == addHotelDTO.HotelName
                                         && c.Description == addHotelDTO.Description);
            if (hotelSpace == null)
            {
                return "failed: Hotel does not exist";
            }

            hotelSpace.HotelName = addHotelDTO.HotelName;
            hotelSpace.Description = addHotelDTO.Description;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteHotelAsync(long id)
        {
            var hotel = await _dbContext.Hotel.FindAsync(id);
            if (hotel == null)
            {
                return false;
            }

            _dbContext.Hotel.Remove(hotel);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class AddHotelDTO
        {
            public string HotelName { get; set; }
            public string Description { get; set; }

            public static AddHotelDTO From(Hotel hotel) => new AddHotelDTO
            {
                HotelName = hotel.HotelName,
                Description = hotel.Description,
            };
        }
        public class HotelDTO
        {
            public long HotelId { get; set; }
            public string HotelName { get; set; }
            public string Description { get; set; }

            public static HotelDTO From(Hotel hotel) => new HotelDTO
            {
                HotelId = hotel.HotelId,
                HotelName = hotel.HotelName,
                Description = hotel.Description,
            };
        }
    }
}
