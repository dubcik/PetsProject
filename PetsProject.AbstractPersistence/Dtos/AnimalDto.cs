

namespace PetsProject.AbstractPersistence.Dtos
{
    public class AnimalDto
    {
        public required long Id { get; set; }
        public required string Name { get; set; }
        public required long AnimalTypeId { set; get; }
        public required long ClientId { get; set; }

    }
}
