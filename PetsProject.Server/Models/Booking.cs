using PetsProject.Server.Models;

public class Booking
{
    public int BookingId { get; set; }
    public DateTime BookingDate { get; set; }
    public int UserId { get; set; } 
    public int HotelSpaceId { get; set; } 
    public int AnimalId { get; set; }

    public User User { get; set; }
    public HotelSpace HotelSpace { get; set; }
    public Animal Animal { get; set; }
}
