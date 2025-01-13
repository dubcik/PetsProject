using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class AnimalExtention
    {
        public static AnimalDto ToDto(this Animal animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };

        public static List<AnimalDto> ToListDto(this List<Animal> animals) => 
            animals.Select(animal => animal.ToDto()).ToList();

        public static Animal ToEntity(this AddAnimalDto animal) => new()
        {
            //Id = animal.Id,   I don't have Id!!!
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };

        public static Animal ToEntity(this UpdateAnimalDto animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };
    }
}
