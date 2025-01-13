
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class AnimalTypeExtention
    {
        public static AnimalTypeDto ToDto(this AnimalType animalType) => new()
        {
            Id = animalType.Id,
            Description = animalType.Description
        };

        public static List<AnimalTypeDto> ToListDto(this List<AnimalType> animalType) =>
            animalType.Select(animalType => animalType.ToDto()).ToList();

        public static AnimalType FromDto(AddAnimalTypeDto animalType) => new()
        {
            Description = animalType.Description
        };

        public static AnimalType FromDto(UpdateAnimalTypeDto animalType) => new()
        {
            Description = animalType.Description
        };
    }
}
