
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class HotelExtention
    {
        public static HotelDto ToDto(this Hotel hotel) => new()
        {
            Id = hotel.Id,
            HotelName = hotel.HotelName,
            Description = hotel.Description,
        };

        public static List<HotelDto> ToListDto(this List<Hotel> hotel) =>
            hotel.Select(hotel => hotel.ToDto()).ToList();

        public static Hotel FromDto(AddHotelDto hotel) => new()
        {
            HotelName = hotel.HotelName,
            Description = hotel.Description
        }; 
        public static Hotel FromDto(UpdateHotelDto hotel) => new()
        {
            Id = hotel.Id,
            HotelName = hotel.HotelName,
            Description = hotel.Description
        };


    }
}
