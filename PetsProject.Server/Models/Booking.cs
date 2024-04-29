using PetsProject.Server.Models;

namespace PetsProject.Server.Models
{
    public class Booking
    {
        public long BookingId { get; set; }
        public DateTimeOffset BookingDateFrom { get; set; }
        public DateTimeOffset BookingDateTo { get; set; }
        public long UserId { get; set; }
        public long HotelSpaceId { get; set; }
        public long AnimalId { get; set; }

        public User User { get; set; }
        public HotelSpace HotelSpace { get; set; }
        public Animal Animal { get; set; }
    }
}
