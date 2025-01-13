
namespace PetsProject.AbstractPersistence.Dtos
{
    public class AddAnimalDto
    {
        public required string Name { get; set; }
        public required long AnimalTypeId { set; get; }
        public required long ClientId { get; set; }
    }
}
