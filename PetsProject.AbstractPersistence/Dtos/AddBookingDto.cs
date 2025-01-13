

namespace PetsProject.AbstractPersistence.Dtos
{
    public class AddBookingDto
    {
        public required DateTimeOffset BookingDateFrom { get; set; }
        public required DateTimeOffset BookingDateTo { get; set; }
        public required long UserId { get; set; }
        public required long HotelSpaceId { get; set; }
        public required long AnimalId { get; set; }
    }
}
