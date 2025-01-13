
namespace PetsProject.AbstractPersistence.Dtos
{
    public class UpdateAnimalTypeDto
    {
        public long Id { get; set; }
        public required string Description { get; set; }
    }
}
