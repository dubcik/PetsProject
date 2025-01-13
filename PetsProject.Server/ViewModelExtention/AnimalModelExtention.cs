using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.ViewModelExtention
{
    public static class AnimalModelExtention
    {
        public static AnimalViewModels ToView(this AnimalDto animal) => new()
        {
            Id = animal.Id,
            Name = animal.Name,
            AnimalTypeId = animal.AnimalTypeId,
            ClientId = animal.ClientId,
        };

        public static List<AnimalViewModels> ToListView(this IEnumerable<AnimalDto> animals) =>
            animals.Select(animal => animal.ToView()).ToList();
    }
}
