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
        public async Task<HotelSpaceDTO> GetHotelSpaceByIdAsync(int id)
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
        public async Task<string> PostHotelSpaceAsync(AddHotelSpaceDTO hotelSpaceDTO)
        {
            var existing = await _dbContext.HotelSpaces.AnyAsync(c =>
                                        c.HotelSpaceId == hotelSpaceDTO.HotelSpaceId);
            if (existing)
            {
                return "failed: HotelSpace exist";
            }

            var newHotelSpace = new HotelSpace
            {
                HotelSpaceId = hotelSpaceDTO.HotelSpaceId,
                HotelName = hotelSpaceDTO.HotelName,
                SpaceName = hotelSpaceDTO.SpaceName,
                TotalCapacity = hotelSpaceDTO.TotalCapacity,
                OccupiedSpaces = 0,
                AnimalTypeId = hotelSpaceDTO.AnimalTypeId,
                CreatedById = hotelSpaceDTO.CreatedById,
                CreatedDate = hotelSpaceDTO.CreatedDate,
                LastModifiedById = hotelSpaceDTO.LastModifiedById,
                LastModifiedDate = hotelSpaceDTO.LastModifiedDate
            };

            _dbContext.HotelSpaces.Add(newHotelSpace);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutHotelSpaceAsync(HotelSpaceDTO hotelSpaceDTO)
        {
            var hotelSpace = await _dbContext.HotelSpaces.FindAsync(hotelSpaceDTO.HotelSpaceId);
            if (hotelSpace == null)
            {
                return "failed: HotelSpace not exist";
            }

            hotelSpace.HotelSpaceId = hotelSpaceDTO.HotelSpaceId;
            hotelSpace.HotelName = hotelSpaceDTO.HotelName;
            hotelSpace.SpaceName = hotelSpaceDTO.SpaceName;
            hotelSpace.TotalCapacity = hotelSpaceDTO.TotalCapacity;
            hotelSpace.OccupiedSpaces = hotelSpaceDTO.OccupiedSpaces;
            hotelSpace.AnimalTypeId = hotelSpaceDTO.AnimalTypeId;
            hotelSpace.CreatedById = hotelSpaceDTO.CreatedById;
            hotelSpace.CreatedDate = hotelSpaceDTO.CreatedDate;
            hotelSpace.LastModifiedById = hotelSpaceDTO.LastModifiedById;
            hotelSpace.LastModifiedDate = hotelSpaceDTO.LastModifiedDate;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteHotelSpaceAsync(int id)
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
            public long HotelSpaceId { get; set; }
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
                HotelSpaceId = hotelSpace.HotelSpaceId,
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
