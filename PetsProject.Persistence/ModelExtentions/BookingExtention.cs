using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class BookingExtention
    {
        public static BookingDto ToDto(this Booking booking) => new()
        {
            Id = booking.Id,
            BookingDateFrom = booking.BookingDateFrom,
            BookingDateTo = booking.BookingDateTo,
            UserId = booking.UserId,
            HotelSpaceId = booking.HotelSpaceId,
            AnimalId = booking.AnimalId,
        };

        public static List<BookingDto> ToListDto(this List<Booking> booking) => 
            booking.Select(booking => booking.ToDto()).ToList();

        public static Booking FromDto(AddBookingDto booking) => new()
        {
            //Id = booking.Id,   I don't have Id!!!
            BookingDateFrom = booking.BookingDateFrom,
            BookingDateTo = booking.BookingDateTo,
            UserId = booking.UserId,
            HotelSpaceId = booking.HotelSpaceId,
            AnimalId = booking.AnimalId,
        };
        public static Booking FromDto(UpdateBookingDto booking) => new()
        {
            Id = booking.Id,
            BookingDateFrom = booking.BookingDateFrom,
            BookingDateTo = booking.BookingDateTo,
            UserId = booking.UserId,
            HotelSpaceId = booking.HotelSpaceId,
            AnimalId = booking.AnimalId,
        };
    }
}
