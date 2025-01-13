
namespace PetsProject.AbstractPersistence.Dtos
{
    public class HotelSpaceDto
    {
        public required long Id { get; set; }
        public required string HotelName { get; set; }
        public required string SpaceName { get; set; }
        public required int TotalCapacity { get; set; }
        public required int OccupiedSpaces { get; set; }
        public int FreeSpaces => TotalCapacity - OccupiedSpaces;
        public required long AnimalTypeId { get; set; }
        public required long CreatedById { get; set; }
        public required DateTime CreatedDate { get; set; }
        public required long LastModifiedById { get; set; }
        public required DateTime? LastModifiedDate { get; set; }
    }
}
