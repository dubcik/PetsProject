using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.HotelSpaceQuery
{
    public class HotelSpaceService : IHotelSpace
    {
        private readonly CustomerContext _dbContext;

        public HotelSpaceService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<HotelSpaceDTO>> GetAllHotelSpacesAsync()
        {
            return (await _dbContext.HotelSpaces
                .Select(hotelSpace => HotelSpaceDTO.From(hotelSpace))
                .ToListAsync())
                .OrderBy(d => d.HotelSpaceId).ToList();
        }
        public async Task<HotelSpaceDTO> GetHotelSpaceByIdAsync(long id)
        {
            var response = new HotelSpaceDTO();
            try
            {
                response = await _dbContext.HotelSpaces
                .Where(hotelSpace => hotelSpace.HotelSpaceId == id)
                .Select(hotelSpace => HotelSpaceDTO.From(hotelSpace))
                .SingleAsync();
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostHotelSpaceAsync(AddHotelSpaceDTO addHotelSpaceDTO)
        {
            var hotel = await _dbContext.Hotel.Where(h => h.HotelName == addHotelSpaceDTO.HotelName).SingleAsync();
            if (hotel == null)
            {
                return "failed: Hotel does not exist";
            }
            var user = await _dbContext.Users.Where(u => u.UserId == addHotelSpaceDTO.LastModifiedById).SingleAsync();
            var existing = await _dbContext.HotelSpaces.AnyAsync(c =>
                                        c.HotelName == addHotelSpaceDTO.HotelName
                                        && c.SpaceName == addHotelSpaceDTO.SpaceName
                                        && c.AnimalTypeId == addHotelSpaceDTO.AnimalTypeId);
            if (existing)
            {
                return "failed: HotelSpace exist";
            }

            var newHotelSpace = new HotelSpace
            {
                HotelId = hotel.HotelId,
                HotelName = addHotelSpaceDTO.HotelName,
                SpaceName = addHotelSpaceDTO.SpaceName,
                TotalCapacity = addHotelSpaceDTO.TotalCapacity,
                OccupiedSpaces = 0,
                AnimalTypeId = addHotelSpaceDTO.AnimalTypeId,
                CreatedById = addHotelSpaceDTO.CreatedById,
                CreatedDate = addHotelSpaceDTO.CreatedDate,
                LastModifiedById = addHotelSpaceDTO.LastModifiedById,
                LastModifiedDate = addHotelSpaceDTO.LastModifiedDate,
                LastModifiedBy = user,
                CreatedBy = user,
                //Hotel = new Hotel { HotelName = hotel.HotelName, HotelId = hotel.HotelId, Description = hotel.Description }
            };

            _dbContext.HotelSpaces.Add(newHotelSpace);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutHotelSpaceAsync(long id, AddHotelSpaceDTO addHotelSpaceDTO)
        {
            var hotel = await _dbContext.Hotel.Where(h => h.HotelName == addHotelSpaceDTO.HotelName).SingleAsync();
            if (hotel == null)
            {
                return "failed: Hotel does not exist";
            }
            var user = await _dbContext.Users.Where(u => u.UserId == addHotelSpaceDTO.LastModifiedById).SingleAsync();
            var hotelSpace = await _dbContext.HotelSpaces.SingleOrDefaultAsync(c =>
                                        c.HotelSpaceId == id);
            if (hotelSpace == null)
            {
                return "failed: HotelSpace does not exist";
            }

            hotelSpace.HotelId = hotel.HotelId;
            hotelSpace.HotelName = addHotelSpaceDTO.HotelName;
            hotelSpace.SpaceName = addHotelSpaceDTO.SpaceName;
            hotelSpace.TotalCapacity = addHotelSpaceDTO.TotalCapacity;
            hotelSpace.AnimalTypeId = addHotelSpaceDTO.AnimalTypeId;
            hotelSpace.LastModifiedById = addHotelSpaceDTO.LastModifiedById;
            hotelSpace.LastModifiedDate = addHotelSpaceDTO.LastModifiedDate;
            hotelSpace.LastModifiedBy = user;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteHotelSpaceAsync(long id)
        {
            var hotelSpace = await _dbContext.HotelSpaces.FindAsync(id);
            if (hotelSpace == null)
            {
                return false;
            }

            _dbContext.HotelSpaces.Remove(hotelSpace);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class HotelSpaceDTO
        {
            public long HotelSpaceId { get; set; }
            public string HotelName { get; set; }
            public string SpaceName { get; set; }
            public int TotalCapacity { get; set; }
            public int OccupiedSpaces { get; set; }
            public int FreeSpaces => TotalCapacity - OccupiedSpaces;
            public long AnimalTypeId { get; set; }
            public long CreatedById { get; set; }
            public DateTime CreatedDate { get; set; }
            public long LastModifiedById { get; set; }
            public DateTime? LastModifiedDate { get; set; }

            public static HotelSpaceDTO From(HotelSpace hotelSpace) => new HotelSpaceDTO
            {
                HotelSpaceId = hotelSpace.HotelSpaceId,
                HotelName = hotelSpace.HotelName,
                SpaceName = hotelSpace.SpaceName,
                TotalCapacity = hotelSpace.TotalCapacity,
                OccupiedSpaces = hotelSpace.OccupiedSpaces,
                AnimalTypeId = hotelSpace.AnimalTypeId,
                CreatedById = hotelSpace.CreatedById,
                CreatedDate = hotelSpace.CreatedDate,
                LastModifiedById = hotelSpace.LastModifiedById,
                LastModifiedDate = hotelSpace.LastModifiedDate
            };
        }
        public class AddHotelSpaceDTO
        {
            public string HotelName { get; set; }
            public string SpaceName { get; set; }
            public int TotalCapacity { get; set; }
            public long AnimalTypeId { get; set; }
            public long CreatedById { get; set; }
            public DateTime CreatedDate { get; set; }
            public long LastModifiedById { get; set; }
            public DateTime? LastModifiedDate { get; set; }

            public static AddHotelSpaceDTO From(HotelSpace hotelSpace) => new AddHotelSpaceDTO
            {
                HotelName = hotelSpace.HotelName,
                SpaceName = hotelSpace.SpaceName,
                TotalCapacity = hotelSpace.TotalCapacity,
                AnimalTypeId = hotelSpace.AnimalTypeId,
                CreatedById = hotelSpace.CreatedById,
                CreatedDate = hotelSpace.CreatedDate,
                LastModifiedById = hotelSpace.LastModifiedById,
                LastModifiedDate = hotelSpace.LastModifiedDate
            };
        }
    }
}
