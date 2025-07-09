using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class AnimalExtention //AnimalExtention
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
    public class AnimalConvertor //AnimalExtention
    {
        public AnimalDto ToDto(Animal animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };

        public AnimalFullDto ToFullDto(Animal animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalType = animal.AnimalType.ToDto(),
            Client = animal.Client.ToDto(),
        };

        public List<AnimalDto> ToListDto(List<Animal> animals) =>
            animals.Select(animal => animal.ToDto()).ToList();

        public Animal ToEntity(AddAnimalDto animal) => new()
        {
            //Id = animal.Id,   I don't have Id!!!
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };

        public Animal ToEntity(UpdateAnimalDto animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };
    }
}
