
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class HotelSpaceExtention
    {
        public static HotelSpaceDto ToDto(this HotelSpace hotelSpace) => new()
        {
            Id = hotelSpace.Id,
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

        public static List<HotelSpaceDto> ToListDto(this List<HotelSpace> hotelSpace) =>
            hotelSpace.Select(hotelSpace => hotelSpace.ToDto()).ToList();

        public static HotelSpace FromDto(AddHotelSpaceDto hotelSpace) => new()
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
        public static HotelSpace FromDto(UpdateHotelSpaceDto hotelSpace) => new()
        {
            Id = hotelSpace.Id,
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
