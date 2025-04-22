
using System.ComponentModel.DataAnnotations;

namespace PetsProject.Persistence.Models
{
    [Display(Name = "Booking")]
    public class Booking : IEntity
    {
        public long Id { get; set; }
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
