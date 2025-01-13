
namespace PetsProject.AbstractPersistence.Dtos
{
    public class UpdateHotelDto
    {
        public long Id { get; set; }
        public required string HotelName { get; set; }
        public required string Description { get; set; }
    }
}
